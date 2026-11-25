using MSearch.Core.Managers;
using MSearch.Core.ThreatDecisions;
using MSearch.Core.ThreatObjects;
using System;
using System.ComponentModel;
using System.IO;
using System.Threading;
using Win32Wrapper;

namespace MSearch.Core.ThreatHandlers
{
    internal sealed class DirectoryThreatHandler : IThreatHandler
    {
        public ThreatObjectKind Kind => ThreatObjectKind.Directory;

        public ApplyResult Apply(ThreatDecision decision, CleanupPhase phase, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();

            var dirThreat = decision.Target as DirectoryThreatObject;
            if (dirThreat == null) return ApplyResult.NotApplicable;

            string dirPath = dirThreat.DirectoryPath;

#if DEBUG
            Console.WriteLine($"[DBG DirectoryThreatHandler] Phase={phase}, Path={dirPath}, Delete={dirThreat.ShouldDeleteDirectory}, Unlock={dirThreat.ShouldUnlockAndDelete}");
#endif

            if (phase == CleanupPhase.SuspendOnly || phase == CleanupPhase.DisableExecuteOnly)
            {
                return ApplyResult.Skipped;
            }

            if (phase == CleanupPhase.Finalize)
            {
                if (dirThreat.ShouldUnlockAndDelete)
                    return HandleUnlockAndDelete(dirPath, decision);

                if (dirThreat.ShouldDeleteDirectory)
                    return HandleDeleteDirectory(dirPath, decision, token);

#if DEBUG
                Console.WriteLine($"[DBG DirectoryThreatHandler] SKIPPED — no flags set");
#endif
                return ApplyResult.Skipped;
            }

            return ApplyResult.NotApplicable;
        }

        private ApplyResult HandleDeleteDirectory(string dirPath, ThreatDecision decision, CancellationToken token)
        {
            // Для каталогов с ".." на конце — проверяем по UNC-пути
            string checkPath = dirPath;
            if (!dirPath.StartsWith(@"\\?\", StringComparison.Ordinal))
            {
                checkPath = @"\\?\" + dirPath;
            }

            if (!Directory.Exists(checkPath))
            {
                AppConfig.GetInstance.LL.LogMessage("[_]", "_DirectoryIsNotFound", dirPath, ConsoleColor.DarkGray);
                return ApplyResult.NotApplicable;
            }

            try
            {
                FileSystemManager.ResetAttributes(checkPath);
                Directory.Delete(checkPath, true);

                if (Directory.Exists(checkPath))
                {
                    decision.ActionType = ScanActionType.Error;
                    return ApplyResult.Failed;
                }
                else
                {
                    decision.ActionType = ScanActionType.Deleted;
                    return ApplyResult.Success;
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                return HandleDeniedDirectory(checkPath, dirPath, decision, token, ex);
            }
            catch (Win32Exception ex) when (ex.NativeErrorCode == 5)
            {
                return HandleDeniedDirectory(checkPath, dirPath, decision, token, ex);
            }
            catch (IOException ex)
            {
                return HandleDeniedDirectory(checkPath, dirPath, decision, token, ex);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                decision.ApplyErrorMessage = ex.Message;
                decision.ActionType = ScanActionType.Error;
                AppConfig.GetInstance.LL.LogErrorMessage("_ErrorCannotRemove", ex, dirPath, "_ObjectType_Directory");
                return ApplyResult.Error;
            }
        }

        private ApplyResult HandleDeniedDirectory(string checkPath, string dirPath, ThreatDecision decision, CancellationToken token, Exception deniedEx)
        {
            if (UnlockObjectClass.IsFileAclResetAllowed(checkPath))
            {
                try
                {
                    if (UnlockObjectClass.ResetObjectACL(checkPath))
                    {
                        FileSystemManager.ResetAttributes(checkPath);
                        Directory.Delete(checkPath, true);
                    }
                }
                catch (Exception retryEx)
                {
                    decision.ApplyErrorMessage = retryEx.Message;
                }

                if (!Directory.Exists(checkPath))
                {
                    decision.ActionType = ScanActionType.Deleted;
                    return ApplyResult.Success;
                }
            }

            int scheduled = 0;
            if (CanScheduleDeleteOnReboot())
            {
                try
                {
                    foreach (string file in Directory.EnumerateFiles(checkPath, "*", SearchOption.AllDirectories))
                    {
                        token.ThrowIfCancellationRequested();

                        try
                        {
                            if (NativeFileOperations.ScheduleDeleteOnReboot(file))
                                scheduled++;
                        }
                        catch
                        {
                        }
                    }
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch
                {
                }
            }

            if (scheduled > 0)
            {
                MarkDirectoryRebootPending(decision, dirPath);
                return ApplyResult.Success;
            }

            decision.ApplyErrorMessage = deniedEx.Message;
            decision.ActionType = ScanActionType.Error;
            AppConfig.GetInstance.LL.LogErrorMessage("_ErrorCannotRemove", deniedEx, dirPath, "_ObjectType_Directory");
            return ApplyResult.Error;
        }

        private static void MarkDirectoryRebootPending(ThreatDecision decision, string dirPath)
        {
            decision.ActionType = ScanActionType.RebootPending;
            string rebootPendingNote = AppConfig.GetInstance.LL.GetLocalizedString("_RebootPendingNote");
            if (!string.IsNullOrEmpty(rebootPendingNote) &&
                (string.IsNullOrEmpty(decision.Note) || decision.Note.IndexOf(rebootPendingNote, StringComparison.Ordinal) < 0))
            {
                decision.Note = string.IsNullOrEmpty(decision.Note) ? rebootPendingNote : decision.Note + " | " + rebootPendingNote;
            }

            AppConfig.GetInstance.LL.LogWarnMessage("_FileScheduledDeleteOnReboot", dirPath);
        }

        private static bool CanScheduleDeleteOnReboot()
        {
            return !LaunchOptions.GetInstance.winpemode &&
                   AppConfig.GetInstance.bootMode == BootMode.Normal;
        }

        private ApplyResult HandleUnlockAndDelete(string dirPath, ThreatDecision decision)
        {
            // Для каталогов с ".." на конце — используем UNC-путь
            string checkPath = dirPath;
            if (!dirPath.StartsWith(@"\\?\", StringComparison.Ordinal))
            {
                checkPath = @"\\?\" + dirPath;
            }

            if (!Directory.Exists(checkPath))
            {
                AppConfig.GetInstance.LL.LogMessage("[_]", "_DirectoryIsNotFound", dirPath, ConsoleColor.DarkGray);
                return ApplyResult.NotApplicable;
            }

            try
            {
                if (UnlockObjectClass.IsLockedObject(checkPath))
                {
                    if (UnlockObjectClass.ResetObjectACL(checkPath))
                    {
                        AppConfig.GetInstance.LL.LogSuccessMessage("_UnlockSuccess", dirPath);
                    }
                }

                FileSystemManager.ResetAttributes(checkPath);

                if (!FileSystemManager.IsDirectoryEmpty(checkPath)) return ApplyResult.NotApplicable;

                Directory.Delete(checkPath, true);

                if (Directory.Exists(checkPath))
                {
                    decision.ActionType = ScanActionType.Error;
                    return ApplyResult.Failed;
                }
                else
                {
                    decision.ActionType = ScanActionType.Deleted;
                    return ApplyResult.Success;
                }
            }
            catch (Exception ex)
            {
                decision.ApplyErrorMessage = ex.Message;
                decision.ActionType = ScanActionType.Error;
                AppConfig.GetInstance.LL.LogErrorMessage("_ErrorCannotRemove", ex, dirPath, "_ObjectType_Directory");
                return ApplyResult.Error;
            }
        }
    }
}
