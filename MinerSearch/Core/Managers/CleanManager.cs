using DBase;
using MSearch.Core.ThreatDecisions;
using MSearch.Core.ThreatObjects;
using MSearch.UI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;

namespace MSearch.Core.Managers
{
    public enum CleanupPhase
    {
        SuspendOnly = 0,
        DisableExecuteOnly,
        Finalize
    }

    public sealed class CleanManager
    {
        readonly Dictionary<ThreatObjectKind, IThreatHandler> _handlers;
        readonly IScanState _state;

        static bool _processingHeaderLogged = false;
        static readonly object _headerLock = new object();

        private readonly LaunchOptions _options;
        private readonly HashSet<string> _recordedLockedPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        public CleanManager(IEnumerable<IThreatHandler> handlers, IScanState state)
        {
            _handlers = handlers.ToDictionary(h => h.Kind);
            _state = state;
            _options = LaunchOptions.GetInstance;
        }

        /// <summary>
        /// Resets per-session state between scan runs (GUI).
        /// </summary>
        public static void ResetSessionState()
        {
            lock (_headerLock)
            {
                _processingHeaderLogged = false;
            }
        }

        public void BeginFinalCleanup()
        {
            _recordedLockedPaths.Clear();

            if (!_processingHeaderLogged)
            {
                lock (_headerLock)
                {
                    if (!_processingHeaderLogged)
                    {
                        Logger.WriteLog("    =======================================", Logger.head, false);
                        AppConfig.GetInstance.LL.LogHeadMessage("_ProcessingThreats");
                        Logger.WriteLog("    =======================================", Logger.head, false);
                        _processingHeaderLogged = true;
                    }
                }
            }
        }

        /// <summary>
        /// Cleanup order of decisions
        /// </summary>
        internal static int GetCleanupOrder(ThreatObjectKind kind)
        {
            switch (kind)
            {
                case ThreatObjectKind.Process: return 0;
                case ThreatObjectKind.RegistryObject: return 1;
                case ThreatObjectKind.Service: return 2;
                case ThreatObjectKind.File: return 3;
                case ThreatObjectKind.Directory: return 4;
                case ThreatObjectKind.FirewallRule: return 5;
                case ThreatObjectKind.UserProfile: return 6;
                case ThreatObjectKind.WmiSubscription: return 7;
                case ThreatObjectKind.ScheduledTask: return 8;
                case ThreatObjectKind.ShellStartupFile: return 9;
                case ThreatObjectKind.Hosts: return 10;
                default: return 11;
            }
        }

        public void ApplyDecisions(IEnumerable<ThreatDecision> decisions, CleanupPhase phase, CancellationToken token)
        {
            if (_options.ScanOnly)
            {
                foreach (ThreatDecision decision in decisions)
                {
                    token.ThrowIfCancellationRequested();

                    if (decision == null || decision.Target == null) continue;
                    if (phase != CleanupPhase.Finalize) continue;

                    // Заблокированные каталоги — служебные находки, в результаты они не попадают.
                    if (IsLockedServiceDirectory(decision.Target)) continue;

                    if (IsCountedThreatType(decision.ObjectType))
                    {
                        _state.AddScanResult(new ScanResult(decision.ObjectType, GetDescription(decision), ScanActionType.Skipped, decision.Note, decision.Target.Id, decision.Target.Kind));
                    }
                }
                return;
            }

            var groupedByKind = decisions
                .Where(d => d != null && d.Target != null)
                .GroupBy(d => d.Target.Kind)
                .OrderBy(g => GetCleanupOrder(g.Key))
                .ToList();

            bool logPhaseHeaders = phase == CleanupPhase.Finalize && groupedByKind.Count > 1;

            foreach (var group in groupedByKind)
            {
                if (logPhaseHeaders)
                {
                    string phaseHeaderResource = GetPhaseHeaderResource(group.Key);
                    if (!string.IsNullOrEmpty(phaseHeaderResource))
                    {
                        AppConfig.GetInstance.LL.LogHeadMessage(phaseHeaderResource);
                    }
                }

                foreach (ThreatDecision decision in group)
                {
                    token.ThrowIfCancellationRequested();

                    IThreatHandler handler;
                    if (!_handlers.TryGetValue(decision.Target.Kind, out handler))
                        continue;

                    ApplyResult result;
                    try
                    {
                        result = handler.Apply(decision, phase, token);
                    }
                    catch (OperationCanceledException)
                    {
                        throw;
                    }
                    catch (Exception ex)
                    {
                        AppConfig.GetInstance.LL.LogErrorMessage("_HandlerApplyError", ex, decision.Target.Kind.ToString());
                        result = ApplyResult.Error;
                    }

                    if (phase == CleanupPhase.SuspendOnly || phase == CleanupPhase.DisableExecuteOnly) continue;
                    if (IsLockedServiceDirectory(decision.Target)) continue;

                    RecordResult(decision, result);
                }
            }
        }

        /// <summary>
        /// Records skipped decisions in scan results without invoking a handler; suspended processes are resumed.
        /// canceled = true is used by Stop, where the scan stopped rather than the user skipping the object.
        /// </summary>
        public void ApplySkippedDecisions(IEnumerable<ThreatDecision> decisions, CancellationToken token, bool canceled = false)
        {
            foreach (var decision in decisions)
            {
                token.ThrowIfCancellationRequested();

                if (decision == null || decision.Target == null) continue;
                if (IsLockedServiceDirectory(decision.Target)) continue;

                string description = GetDescription(decision);

                if (decision.Target is ProcessThreatObject proc)
                {
                    if (proc.WasSuspended)
                    {
                        ProcessManager.ResumeProcess(proc.ProcessId);
                        proc.WasSuspended = false;
                    }

                    _state.AddScanResult(new ScanResult(decision.ObjectType, description, ScanActionType.Active, decision.Note, decision.Target.Id, decision.Target.Kind));

                    if (!canceled)
                        AppConfig.GetInstance.LL.LogWarnMessage("_SkippedByUser", description);

                    if (IsCountedThreatType(decision.ObjectType))
                        _state.IncrementSkippedThreats();
                }
                else
                {
                    _state.AddScanResult(new ScanResult(decision.ObjectType, description, ScanActionType.Skipped, decision.Note, decision.Target.Id, decision.Target.Kind));

                    if (!canceled)
                        AppConfig.GetInstance.LL.LogWarnMessage("_SkippedByUser", description);

                    if (IsCountedThreatType(decision.ObjectType))
                        _state.IncrementSkippedThreats();
                }

                ResetFileAclForSkipped(decision.Target);
            }
        }

        /// <summary>
        /// Types included in the Found/Neutralized/Skipped statistics.
        /// </summary>
        private static bool IsCountedThreatType(ScanObjectType type)
        {
            return type == ScanObjectType.Malware ||
                   type == ScanObjectType.Unsafe ||
                   type == ScanObjectType.Infected ||
                   type == ScanObjectType.Rootkit ||
                   type == ScanObjectType.Suspicious;
        }

        /// <summary>
        /// Locked directories from obfStr5 are expected AV/service directories, not findings.
        /// </summary>
        internal static bool IsLockedServiceDirectory(IThreatObject target)
        {
            DirectoryThreatObject dir = target as DirectoryThreatObject;
            return dir != null && string.Equals(dir.SourceTag, "locked", StringComparison.Ordinal);
        }

        /// <summary>
        /// Resets the ACL of every file linked to a skipped threat.
        /// </summary>
        private void ResetFileAclForSkipped(IThreatObject target)
        {
            var filePaths = new List<string>();

            if (target.Kind == ThreatObjectKind.File)
            {
                var file = target as FileThreatObject;
                if (FileNeedsAclReset(file))
                    filePaths.Add(file.FilePath);
            }

            foreach (var path in filePaths)
            {
                try
                {
                    if (File.Exists(path))
                        UnlockObjectClass.ResetObjectACL(path);
                }
                catch (Exception) { }
            }
        }

        /// <summary>
        /// Checks whether the file was blocked through DisableExecute.
        /// Blocking happens when ShouldDisableExecute or IsMalicious is set.
        /// </summary>
        private static bool FileNeedsAclReset(FileThreatObject file)
        {
            if (file == null || string.IsNullOrEmpty(file.FilePath))
                return false;
            return file.ShouldDisableExecute || (file.AnalysisResult?.IsMalicious == true);
        }

        private string GetPhaseHeaderResource(ThreatObjectKind kind)
        {
            switch (kind)
            {
                case ThreatObjectKind.Process: return "_ProcessingProcesses";
                case ThreatObjectKind.File: return "_ProcessingFiles";
                case ThreatObjectKind.RegistryObject: return "_ProcessingRegistry";
                case ThreatObjectKind.ScheduledTask: return "_ProcessingTasks";
                case ThreatObjectKind.Service: return "_ProcessingServices";
                case ThreatObjectKind.FirewallRule: return "_ProcessingFirewall";
                case ThreatObjectKind.ShellStartupFile: return "_ProcessingShellStartup";
                case ThreatObjectKind.Hosts: return "_ProcessingHosts";
                default: return null;
            }
        }

        private void RecordResult(ThreatDecision decision, ApplyResult result)
        {
            if (result == ApplyResult.NotApplicable)
                return;

            ScanActionType actionType = MapResultToActionType(result, decision);

            // Locked-by-AV отражаем один раз на объект (в т.ч. при разных спеллингах пути)
            if (actionType == ScanActionType.LockedByAntivirus && !_recordedLockedPaths.Add(GetLockedKey(decision)))
                return;

            string description = GetDescription(decision);

            // Если была ошибка — добавляем сообщение в примечание (к тексту от анализатора, если есть)
            string note = decision.Note;
            if (result == ApplyResult.Error && !string.IsNullOrEmpty(decision.ApplyErrorMessage))
                note = string.IsNullOrEmpty(note) ? decision.ApplyErrorMessage : note + " | " + decision.ApplyErrorMessage;

            // Удаление запланировано на перезагрузку — помечаем в столбце Note
            if (actionType == ScanActionType.RebootPending)
            {
                string rebootNote = AppConfig.GetInstance.LL.GetLocalizedString("_RebootPendingNote");
                if (!string.IsNullOrEmpty(rebootNote) &&
                    (string.IsNullOrEmpty(note) || note.IndexOf(rebootNote, StringComparison.Ordinal) < 0))
                {
                    note = string.IsNullOrEmpty(note) ? rebootNote : note + " | " + rebootNote;
                }
            }

            _state.AddScanResult(new ScanResult(decision.ObjectType, description, actionType, note, decision.Target.Id, decision.Target.Kind));

            // Found/Suspicious считаются в ScanWorkflow при обнаружении; здесь — только результат применения.
            bool countedType = IsCountedThreatType(decision.ObjectType);

            if (result == ApplyResult.Success && countedType)
            {
                if (actionType == ScanActionType.Cured ||
                    actionType == ScanActionType.Deleted ||
                    actionType == ScanActionType.Terminated ||
                    actionType == ScanActionType.Quarantine ||
                    actionType == ScanActionType.Disabled ||
                    actionType == ScanActionType.Suspended ||
                    actionType == ScanActionType.RebootPending)
                {
                    _state.IncrementNeutralizedThreats();
                }
            }

            // Заблокированные Defender-ом объекты тоже считаются обезвреженными (их блокирует антивирус),
            // чтобы счётчики не расходились с итогом сканирования.
            if (result == ApplyResult.LockedByAntivirus && countedType)
            {
                _state.IncrementNeutralizedThreats();
            }

            // Пропущенные решения (например, access-denied файлы при auto-accept) учитываем
            // так же, как ApplySkippedDecisions из review.
            if (result == ApplyResult.Skipped && countedType)
            {
                _state.IncrementSkippedThreats();
            }
        }

        /// <summary>
        /// Deduplication key for LockedByAntivirus rows: normalized file path or object Id.
        /// </summary>
        private static string GetLockedKey(ThreatDecision decision)
        {
            var file = decision.Target as FileThreatObject;
            if (file != null && !string.IsNullOrEmpty(file.FilePath))
            {
                string normalized = MSData.NormalizeKnownPath(file.FilePath);
                if (!string.IsNullOrEmpty(normalized))
                    return normalized;
            }

            return decision.Target.Kind + "|" + (decision.Target.Id ?? string.Empty);
        }

        private ScanActionType MapResultToActionType(ApplyResult result, ThreatDecision decision)
        {
            switch (result)
            {
                case ApplyResult.Success:
                    if (decision.Target is FileThreatObject rebootPendingFile && rebootPendingFile.DeleteScheduledOnReboot)
                        return ScanActionType.RebootPending;

                    // Если пользователь выбрал действие в review-UI — маппим на ScanActionType
                    if (decision.UserOverrideAction.HasValue)
                        return MapUserActionToScanAction(decision.UserOverrideAction.Value);
                    return GetActionTypeForSuccess(decision);

                case ApplyResult.Failed:
                    return GetActionTypeForFailed(decision);

                case ApplyResult.LockedByAntivirus:
                    return ScanActionType.LockedByAntivirus;

                case ApplyResult.Error:
                    return ScanActionType.Error;

                default:
                    return ScanActionType.Skipped;
            }
        }

        /// <summary>
        /// Maps the user's choice (ScanActionTypeUserSelected) to the final ScanActionType.
        /// </summary>
        internal static ScanActionType MapUserActionToScanAction(ScanActionTypeUserSelected userAction)
        {
            switch (userAction)
            {
                case ScanActionTypeUserSelected.Cure:
                    return ScanActionType.Cured;
                case ScanActionTypeUserSelected.Quarantine:
                    return ScanActionType.Quarantine;
                case ScanActionTypeUserSelected.Delete:
                    return ScanActionType.Deleted;
                case ScanActionTypeUserSelected.Terminate:
                    return ScanActionType.Terminated;
                case ScanActionTypeUserSelected.Disable:
                    return ScanActionType.Disabled;
                case ScanActionTypeUserSelected.Skip:
                    return ScanActionType.Skipped;
                default:
                    return ScanActionType.Skipped;
            }
        }

        private ScanActionType GetActionTypeForSuccess(ThreatDecision decision)
        {
            switch (decision.Target.Kind)
            {
                case ThreatObjectKind.Process:
                    return ScanActionType.Terminated;

                case ThreatObjectKind.File:
                    var file = decision.Target as FileThreatObject;
                    if (file != null)
                    {
                        if (file.ShouldMoveFileToQuarantine) return ScanActionType.Quarantine;
                        if (file.ShouldDeleteFile) return ScanActionType.Deleted;
                        if (file.ShouldDisableExecute) return ScanActionType.Disabled;
                    }
                    return ScanActionType.Deleted;

                case ThreatObjectKind.Directory:
                    if (decision.ActionType == ScanActionType.RebootPending) return ScanActionType.RebootPending;
                    return ScanActionType.Deleted;

                case ThreatObjectKind.RegistryObject:
                    var reg = decision.Target as RegistryThreatObject;
                    if (reg != null)
                    {
                        // Карантин ветки/значения реестра
                        if (reg.ActionQuarantine) return ScanActionType.Quarantine;
                        // ActionSetData = исправлено значение → Cured
                        if (reg.ActionSetData || reg.ActionSetSibling) return ScanActionType.Cured;
                    }
                    return ScanActionType.Deleted;

                case ThreatObjectKind.ScheduledTask:
                    var task = decision.Target as TaskThreatObject;
                    if (task != null && task.ActionQuarantineTask)
                        return ScanActionType.Quarantine;
                    return ScanActionType.Deleted;

                case ThreatObjectKind.WmiSubscription:
                    return ScanActionType.Deleted;

                case ThreatObjectKind.FirewallRule:
                    return ScanActionType.Deleted;

                case ThreatObjectKind.UserProfile:
                    return ScanActionType.Deleted;

                case ThreatObjectKind.Service:
                    var svc = decision.Target as ServiceThreatObject;
                    if (svc != null)
                    {
                        if (svc.ShouldQuarantineService) return ScanActionType.Quarantine;
                        if (decision.ActionType == ScanActionType.Cured) return ScanActionType.Cured;
                        if (svc.ShouldDeleteService) return ScanActionType.Deleted;
                        if (svc.ShouldDisableService) return ScanActionType.Disabled;
                    }
                    return ScanActionType.Deleted;

                case ThreatObjectKind.ShellStartupFile:
                    var shellFile = decision.Target as ShellStartupFileThreatObject;
                    if (shellFile != null)
                    {
                        if (shellFile.ShouldMoveToQuarantine) return ScanActionType.Quarantine;
                        if (shellFile.ShouldDeleteFile) return ScanActionType.Deleted;
                    }
                    return ScanActionType.Deleted;

                case ThreatObjectKind.Hosts:
                    var hosts = decision.Target as HostsThreatObject;
                    if (hosts != null)
                    {
                        if (hosts.ShouldQuarantineFile) return ScanActionType.Quarantine;
                        if (hosts.ShouldRemoveInfectedLines) return ScanActionType.Cured;
                    }
                    return ScanActionType.Cured;

                default:
                    return decision.ActionType;
            }
        }

        private ScanActionType GetActionTypeForFailed(ThreatDecision decision)
        {
            switch (decision.Target.Kind)
            {
                case ThreatObjectKind.Process:
                    return ScanActionType.Active;

                case ThreatObjectKind.File:
                case ThreatObjectKind.Directory:
                case ThreatObjectKind.ShellStartupFile:
                case ThreatObjectKind.FirewallRule:
                    // Файл/директория/правило не удалены — вероятно заблокированы
                    return ScanActionType.Inaccessible;

                default:
                    // Registry, Task, Firewall, Service, etc.
                    return ScanActionType.Error;
            }
        }

        private string GetDescription(ThreatDecision decision)
        {
            var target = decision.Target;
            switch (target.Kind)
            {
                case ThreatObjectKind.Process:
                    var proc = target as ProcessThreatObject;
                    return $"{proc?.ProcessName} - PID: {proc?.ProcessId}";

                case ThreatObjectKind.ScheduledTask:
                    var task = target as TaskThreatObject;
                    return $"{task?.Info.Path}\\{task?.Info.Name}";

                case ThreatObjectKind.RegistryObject:
                    var reg = target as RegistryThreatObject;
                    string hiveShort = reg?.Hive == "HKEY_LOCAL_MACHINE" ? "HKLM" : "HKCU";
                    return $@"{hiveShort}\{reg?.KeyPath}\{reg?.ValueName}";

                case ThreatObjectKind.File:
                    var file = target as FileThreatObject;
                    return file?.FilePath;

                case ThreatObjectKind.ShellStartupFile:
                    var shellFile = target as ShellStartupFileThreatObject;
                    if (shellFile != null && shellFile.IsShortcut)
                    {
                        return $"{shellFile.FileName} --> {shellFile.ShortcutTargetPath}";
                    }
                    return shellFile?.FilePath;

                case ThreatObjectKind.FirewallRule:
                    var fwRule = target as FirewallRuleThreatObject;
                    return fwRule != null ? $"{fwRule.RuleName} → {fwRule.ApplicationName}" : target.Id;

                case ThreatObjectKind.WmiSubscription:
                    var wmi = target as WmiSubscriptionThreatObject;
                    return wmi != null ? $"{wmi.Name} -> {wmi.CommandLineTemplate}" : target.Id;

                case ThreatObjectKind.Hosts:
                    var hosts = target as HostsThreatObject;
                    return hosts != null ? hosts.HostsFilePath : target.Id;

                default:
                    return target.Id;
            }
        }
    }
}
