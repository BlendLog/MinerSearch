using DBase;
using MSearch.Core.Managers;
using MSearch.Core.ThreatDecisions;
using MSearch.Core.ThreatObjects;
using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using Win32Wrapper;

namespace MSearch.Core.ThreatHandlers
{
    internal sealed class TaskThreatHandler : IThreatHandler
    {
        public ThreatObjectKind Kind => ThreatObjectKind.ScheduledTask;

        private bool _taskCacheWarningLogged;

        public ApplyResult Apply(ThreatDecision decision, CleanupPhase phase, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();

            var taskThreat = decision.Target as TaskThreatObject;
            if (taskThreat == null) return ApplyResult.NotApplicable;

            if (phase == CleanupPhase.DisableExecuteOnly)
            {
                if (taskThreat.LinkedFile != null && taskThreat.LinkedFile.ShouldDisableExecute)
                {
                    UnlockObjectClass.DisableExecute(taskThreat.LinkedFile.FilePath);
                }

                if (taskThreat.LinkedFileFromArgs != null && taskThreat.LinkedFileFromArgs.ShouldDisableExecute)
                {
                    UnlockObjectClass.DisableExecute(taskThreat.LinkedFileFromArgs.FilePath);
                }

                decision.ActionType = ScanActionType.Skipped;
            }


            if (phase == CleanupPhase.Finalize)
            {

                // Карантин задачи создаётся до удаления
                if (taskThreat.ActionQuarantineTask)
                {
                    if (!QuarantineManager.AddTask(taskThreat.Info))
                    {
                        AppConfig.GetInstance.LL.LogWarnMediumMessage("_QuarantineSaveFailed", $"{taskThreat.Info.Path}\\{taskThreat.Info.Name}");
                        decision.ActionType = ScanActionType.Error;
                        return ApplyResult.Failed;
                    }
                }

                if (taskThreat.ActionDeleteTask)
                {

                    if (DeleteTaskDirectly(taskThreat.Info, decision))
                    {
                        string reason = !string.IsNullOrEmpty(taskThreat.DetectionReasonRes)
                            ? taskThreat.DetectionReasonRes
                            : "_Malic1ousTask";
                        string actionRes = taskThreat.ActionQuarantineTask ? "_MovedToQuarantine" : "_Deleted";
                        AppConfig.GetInstance.LL.LogSuccessMessage(reason, $"{taskThreat.Info.Path}\\{taskThreat.Info.Name}", actionRes);
                        if (!_taskCacheWarningLogged)
                        {
                            _taskCacheWarningLogged = true;
                            AppConfig.GetInstance.LL.LogWarnMessage("_WarnTaskCacheStale");
                        }
                        decision.ActionType = ScanActionType.Deleted;
                        return ApplyResult.Success;
                    }
                    else
                    {
                        decision.ActionType = ScanActionType.Error;
                        return ApplyResult.Failed;
                    }
                }

            }

            return ApplyResult.NotApplicable;
        }

        bool DeleteTaskDirectly(ScheduledTaskInfo taskToDelete, ThreatDecision decision)
        {

            bool success = true;

            try
            {
                string treeParentPath = MSData.GetInstance.queries["TaskCacheTree"] + taskToDelete.Path;
                string treeKeyNameToDelete = taskToDelete.Name;
                if (!DeleteRegistryKeyNative(treeParentPath, treeKeyNameToDelete))
                {
                    success = false;
                }

                string cacheParentPath = MSData.GetInstance.queries["TaskCacheTasks"];
                string cacheKeyNameToDelete = taskToDelete.Guid.ToString("B");
                if (!DeleteRegistryKeyNative(cacheParentPath, cacheKeyNameToDelete))
                {
                    success = false;
                }
            }
            catch (Exception ex)
            {
                decision.ApplyErrorMessage = ex.Message;
                decision.ActionType = ScanActionType.Error;
                AppConfig.GetInstance.LL.LogErrorMessage("_ErrorTaskDeletion", ex);
                return false;
            }

            try
            {
                if (FileSystemManager.IsFileExistsLongPath(taskToDelete.XmlPath))
                {
                    string longPath = taskToDelete.XmlPath.StartsWith(@"\\?\") ? taskToDelete.XmlPath : @"\\?\" + taskToDelete.XmlPath;

                    if (!Native.SetFileAttributes(longPath, FileAttributes.Normal))
                    {
                        int errorCode = Marshal.GetLastWin32Error();

                        if (errorCode != 0)
                        {
                            AppConfig.GetInstance.LL.LogWarnMessage("_WarnResetAttributes", new System.ComponentModel.Win32Exception(errorCode).Message);
                        }
                    }

                    if (!Native.DeleteFile(longPath))
                    {
                        int errorCode = Marshal.GetLastWin32Error();
                        AppConfig.GetInstance.LL.LogErrorMessage("_ErrorCannotRemove", new System.ComponentModel.Win32Exception(errorCode), taskToDelete.XmlPath, "_ObjectType_File");
                        success = false;
                    }
                }
            }
            catch (Exception ex)
            {
                decision.ApplyErrorMessage = ex.Message;
                AppConfig.GetInstance.LL.LogErrorMessage("_ErrorCannotRemove", ex, taskToDelete.XmlPath, "_ObjectType_File");
                success = false;
            }

            return success;
        }

        bool DeleteRegistryKeyNative(string parentKeyPath, string subKeyToDelete)
        {
            IntPtr hParentKey = IntPtr.Zero;
            try
            {
                int openResult = Native.RegOpenKeyEx((IntPtr)Native.HKEY_LOCAL_MACHINE, parentKeyPath, 0, Native.KEY_ENUMERATE_SUB_KEYS | Native.DELETE, out hParentKey);

                if (openResult != 0)
                {
#if DEBUG
                    Console.WriteLine($"\t[DBG] Error on delete registry task key: {openResult}");
#endif

                    return false;
                }

                int deleteResult = Native.RegDeleteTree(hParentKey, subKeyToDelete);

                return deleteResult == 0;
            }
            finally
            {
                if (hParentKey != IntPtr.Zero)
                {
                    Native.RegCloseKey(hParentKey);
                }
            }
        }

    }
}
