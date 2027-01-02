using DBase;
using MSearch.Core.Managers;
using MSearch.Core.ThreatDecisions;
using MSearch.Core.ThreatObjects;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.ServiceProcess;
using System.Threading;
using Win32Wrapper;

namespace MSearch.Core.ThreatHandlers
{
    internal sealed class FileThreatHandler : IThreatHandler
    {
        public ThreatObjectKind Kind => ThreatObjectKind.File;

        public ApplyResult Apply(ThreatDecision decision, CleanupPhase phase, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();

            var fileThreat = decision.Target as FileThreatObject;
            if (fileThreat == null) return ApplyResult.NotApplicable;

            string path = fileThreat.FilePath;

            // Файл заблокирован Defender (ERROR_VIRUS_INFECTED) — не трогаем вообще:
            // ни ACL/атрибуты, ни карантин, ни удаление, ни отложенное удаление, ни Deny-Execute.
            if (fileThreat.IsLockedByAntivirus)
            {
                decision.ActionType = ScanActionType.LockedByAntivirus;
                if (phase == CleanupPhase.Finalize)
                    AppConfig.GetInstance.LL.LogWarnMessage("_ErrorLockedByWD", path);
                return ApplyResult.LockedByAntivirus;
            }

#if DEBUG
            Console.WriteLine($"[DBG FileSystemThreatHandler] Phase={phase}, Path={path}, Delete={fileThreat.ShouldDeleteFile}, Quarantine={fileThreat.ShouldMoveFileToQuarantine}, DisableExec={fileThreat.ShouldDisableExecute}");
#endif

            if (phase == CleanupPhase.DisableExecuteOnly || phase == CleanupPhase.SuspendOnly)
            {
                if (!fileThreat.ShouldDisableExecute) return ApplyResult.Skipped;
                return HandleDisableExecutePhase(path, decision);
            }

            if (phase == CleanupPhase.Finalize)
            {
                if (fileThreat.ShouldMoveFileToQuarantine)
                    return HandleMoveToQuarantine(path, decision, token);

                if (fileThreat.ShouldDeleteFile)
                    return HandleDeleteFile(path, decision);

                // Deny-Execute уже применён в промежуточной фазе — фиксируем результат
                if (fileThreat.ShouldDisableExecute)
                {
                    decision.ActionType = ScanActionType.Disabled;
                    return ApplyResult.Success;
                }

#if DEBUG
                Console.WriteLine($"[DBG FileSystemThreatHandler] SKIPPED — no flags set");
#endif
                return ApplyResult.Skipped;
            }

            return ApplyResult.NotApplicable;
        }

        /// <summary>
        /// Safety net for files that failed content analysis: tries to open them and catches ERROR_VIRUS_INFECTED.
        /// When triggered, marks the file and forbids any operation on it.
        /// </summary>
        private static bool IsDefenderLocked(string path, ThreatDecision decision, bool log = true)
        {
            if (!FileChecker.IsBlockedByDefender(path))
                return false;

            var fileThreat = decision.Target as FileThreatObject;
            if (fileThreat != null)
                fileThreat.IsLockedByAntivirus = true;

            decision.ActionType = ScanActionType.LockedByAntivirus;
            if (log)
                AppConfig.GetInstance.LL.LogWarnMessage("_ErrorLockedByWD", path);
            return true;
        }

        private ApplyResult HandleMoveToQuarantine(string path, ThreatDecision decision, CancellationToken token)
        {
            if (!File.Exists(path))
            {
                AppConfig.GetInstance.LL.LogMessage("[_]", "_FileIsNotFound", path, ConsoleColor.Gray);
                return ApplyResult.NotApplicable;
            }

            if (IsDefenderLocked(path, decision))
                return ApplyResult.LockedByAntivirus;

            try
            {
                Utils.AddToQuarantine(path, quiet: true);
                if (!File.Exists(path))
                {
                    decision.ActionType = ScanActionType.Quarantine;
                    return ApplyResult.Success;
                }

                StopServicesHoldingFile(path, token);

                UnlockObjectClass.ResetObjectACL(new FileInfo(path).DirectoryName);
                Native.SetFileAttributes(path, FileAttributes.Normal);

                Utils.AddToQuarantine(path);

                if (File.Exists(path))
                {
                    if (KillHolderAndRetryQuarantine(path))
                    {
                        decision.ActionType = ScanActionType.Quarantine;
                        return ApplyResult.Success;
                    }

                    if (decision.Target is FileThreatObject fileThreat &&
                        fileThreat.AllowRebootDeleteOnQuarantineFailure &&
                        CanScheduleDeleteOnReboot() &&
                        NativeFileOperations.ScheduleDeleteOnReboot(path))
                    {
                        MarkRebootPending(decision, path);
                        return ApplyResult.Success;
                    }

                    decision.ActionType = ScanActionType.Error;
                    return ApplyResult.Failed;
                }
                else
                {
                    decision.ActionType = ScanActionType.Quarantine;
                    return ApplyResult.Success;
                }
            }
            catch (Exception ex)
            {
                decision.ApplyErrorMessage = ex.Message;
                decision.ActionType = ScanActionType.Error;
                AppConfig.GetInstance.LL.LogErrorMessage("_ErrorCannotRemove", ex, path, "_ObjectType_File");
                return ApplyResult.Error;
            }
        }

        private static void StopServicesHoldingFile(string path, CancellationToken token)
        {
            string normalizedPath = MSData.NormalizeKnownPath(path);
            if (string.IsNullOrEmpty(normalizedPath))
                return;

            foreach (string serviceName in ServiceHelper.GetAllServiceNamesFromRegistry())
            {
                if (token.IsCancellationRequested)
                {
                    token.ThrowIfCancellationRequested();
                }

                string image = ServiceHelper.GetImagePathFromRegistryDirect(serviceName);
                if (string.IsNullOrEmpty(image))
                    continue;

                string executable = FileSystemManager.ExtractExecutableFromCommand(image);
                if (string.IsNullOrEmpty(executable))
                    continue;

                if (!string.Equals(MSData.NormalizeKnownPath(executable), normalizedPath, StringComparison.OrdinalIgnoreCase))
                    continue;

                StopServiceIfRunning(serviceName, normalizedPath, token);
            }
        }

        private static void StopServiceIfRunning(string serviceName, string filePath, CancellationToken token)
        {
            try
            {
                using (ServiceController service = new ServiceController(serviceName))
                {
                    if (service.Status != ServiceControllerStatus.Running &&
                        service.Status != ServiceControllerStatus.StartPending &&
                        service.Status != ServiceControllerStatus.ContinuePending)
                    {
                        return;
                    }

                    service.Stop();

                    Stopwatch wait = Stopwatch.StartNew();
                    while (wait.ElapsedMilliseconds < 30000)
                    {
                        token.ThrowIfCancellationRequested();
                        service.Refresh();

                        bool held = false;
                        try
                        {
                            held = ProcessManager.GetProcessIdByFilePath(filePath) != 0;
                        }
                        catch { }

                        if (service.Status == ServiceControllerStatus.Stopped && (!held || !File.Exists(filePath)))
                        {
                            AppConfig.GetInstance.LL.LogSuccessMessage("_ServiceStopped", serviceName);
                            return;
                        }

                        token.WaitHandle.WaitOne(200);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                AppConfig.GetInstance.LL.LogWarnMessage("_ErrorCannotProceed", $"{serviceName}: {ex.Message}");
            }
        }

        private static bool KillHolderAndRetryQuarantine(string path)
        {
            for (int attempt = 0; attempt < 3; attempt++)
            {
                uint holderPid;
                try
                {
                    holderPid = ProcessManager.GetProcessIdByFilePath(path);
                }
                catch
                {
                    return false;
                }

                if (holderPid == 0 || !ProcessManager.ProcessHoldsFile((int)holderPid, path))
                    break;

                if (ProcessManager.IsCriticalProcess((int)holderPid))
                    return false;

                ProcessManager.UnProtect((int)holderPid);

                if (ProcessManager.IsCriticalProcess((int)holderPid))
                    return false;

                bool killed = false;
                try
                {
                    using (Process holder = Process.GetProcessById((int)holderPid))
                    {
                        if (!holder.HasExited && ProcessManager.ProcessHoldsFile((int)holderPid, path))
                        {
                            string holderName = holder.ProcessName;
                            holder.Kill();
                            holder.WaitForExit(1000);
                            AppConfig.GetInstance.LL.LogSuccessMessage("_BlockingProcessClosed", $"{holderName} | PID: {holderPid}");
                            killed = true;
                        }
                    }
                }
                catch
                {
                    return false;
                }

                if (!killed)
                    break;
            }

            Utils.AddToQuarantine(path);
            return !File.Exists(path);
        }

        private ApplyResult HandleDeleteFile(string path, ThreatDecision decision)
        {
            if (!File.Exists(path))
            {
                AppConfig.GetInstance.LL.LogMessage("[_]", "_FileIsNotFound", path, ConsoleColor.Gray);
                return ApplyResult.NotApplicable;
            }

            if (IsDefenderLocked(path, decision))
                return ApplyResult.LockedByAntivirus;

            try
            {
                UnlockObjectClass.ResetObjectACL(path);

                int lastError = 0;
                if (!NativeFileOperations.DeleteFileWithRetry(path))
                    lastError = Marshal.GetLastWin32Error();

                if (!File.Exists(path))
                {
                    decision.ActionType = ScanActionType.Deleted;
                    AppConfig.GetInstance.LL.LogSuccessMessage("_MaliciousFileDeleted", path);
                    return ApplyResult.Success;
                }

                UnlockObjectClass.KillAndDelete(path);
                if (!File.Exists(path))
                {
                    decision.ActionType = ScanActionType.Deleted;
                    AppConfig.GetInstance.LL.LogSuccessMessage("_MaliciousFileDeleted", path);
                    return ApplyResult.Success;
                }

                if (CanScheduleDeleteOnReboot() && NativeFileOperations.ScheduleDeleteOnReboot(path))
                {
                    MarkRebootPending(decision, path);
                    return ApplyResult.Success;
                }

                decision.ApplyErrorMessage = lastError != 0 ? new Win32Exception(lastError).Message : null;
                decision.ActionType = ScanActionType.Error;
                AppConfig.GetInstance.LL.LogErrorMessage("_ErrorCannotRemove", null, path, "_ObjectType_File");
                return ApplyResult.Failed;
            }
            catch (Exception ex)
            {
                decision.ApplyErrorMessage = ex.Message;
                decision.ActionType = ScanActionType.Error;
                AppConfig.GetInstance.LL.LogErrorMessage("_ErrorCannotRemove", ex, path, "_ObjectType_File");
                return ApplyResult.Error;
            }
        }

        private static void MarkRebootPending(ThreatDecision decision, string path)
        {
            var fileThreat = decision.Target as FileThreatObject;
            if (fileThreat != null)
                fileThreat.DeleteScheduledOnReboot = true;

            decision.ActionType = ScanActionType.RebootPending;
            string rebootPendingNote = AppConfig.GetInstance.LL.GetLocalizedString("_RebootPendingNote");
            if (!string.IsNullOrEmpty(rebootPendingNote) &&
                (string.IsNullOrEmpty(decision.Note) || decision.Note.IndexOf(rebootPendingNote, StringComparison.Ordinal) < 0))
            {
                decision.Note = string.IsNullOrEmpty(decision.Note) ? rebootPendingNote : decision.Note + " | " + rebootPendingNote;
            }

            AppConfig.GetInstance.LL.LogWarnMessage("_FileScheduledDeleteOnReboot", path);
        }

        private ApplyResult HandleDisableExecutePhase(string path, ThreatDecision decision)
        {
            // Промежуточная фаза неинформативна: о блокировке ACL сообщаем только в Finalize
            if (IsDefenderLocked(path, decision, log: false))
                return ApplyResult.LockedByAntivirus;

            try
            {
                UnlockObjectClass.DisableExecute(path);
                decision.ActionType = ScanActionType.Skipped;
                return ApplyResult.Success;
            }
            catch (Exception ex)
            {
                decision.ApplyErrorMessage = ex.Message;
                decision.ActionType = ScanActionType.Error;
                AppConfig.GetInstance.LL.LogErrorMessage("_WarnCannotDisableExecution", ex, path, "_ObjectType_File");
                return ApplyResult.Error;
            }
        }

        private static bool CanScheduleDeleteOnReboot()
        {
            return !LaunchOptions.GetInstance.winpemode &&
                   AppConfig.GetInstance.bootMode == BootMode.Normal;
        }
    }
}
