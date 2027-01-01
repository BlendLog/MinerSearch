using DBase;
using MSearch;
using MSearch.Core.ThreatDecisions;
using MSearch.Core.ThreatObjects;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace MSearch.Core.ThreatAnalyzers
{
    public sealed class TaskThreatAnalyzer : IThreatAnalyzer
    {
        public ThreatObjectKind Kind => ThreatObjectKind.ScheduledTask;
        readonly IFileContentAnalyzer _fileAnalyzer;
        readonly PowerShellScriptAnalyzer _scriptInspector;
        FileContentAnalysisResult _analysisResult = FileContentAnalysisResult.Error();
        private CancellationToken _token;

        readonly string[] checkDirectories =
        {
            Environment.SystemDirectory,
            MSData.GetInstance.queries["SysWow64Dir"],
            MSData.GetInstance.queries["WbemDir"],
            MSData.GetInstance.queries["PowerShellPath"],
        };

        readonly Regex IfExistPathRegex = new Regex(MSData.GetInstance.regexPatterns[MSKeys.IfExistPath], RegexOptions.Compiled | RegexOptions.IgnoreCase);

        readonly Regex IfExistHexQuoteRegex = new Regex(MSData.GetInstance.regexPatterns[MSKeys.IfExistHex], RegexOptions.Compiled | RegexOptions.IgnoreCase);

        readonly Regex IfExistHexQuotePathRegex = new Regex(MSData.GetInstance.regexPatterns[MSKeys.IfExistHexPath], RegexOptions.Compiled | RegexOptions.IgnoreCase);

        readonly Regex MshtaRegex = new Regex(@"(^|[\\/""' ])" + Regex.Escape(MSData.GetInstance.SysFileName[39]) + @"(\.exe)?([ ""'/]|$)", RegexOptions.Compiled | RegexOptions.IgnoreCase);

        private static readonly Regex EncodedCommandRegex = new Regex(
            MSData.GetInstance.regexPatterns[MSKeys.EncodedCommand],
            RegexOptions.Compiled);

        private static HashSet<string> _masqueradeNames;
        private static readonly object _masqueradeLock = new object();


        public TaskThreatAnalyzer(IFileContentAnalyzer fileAnalyzer, PowerShellScriptAnalyzer scriptInspector = null)
        {
            _fileAnalyzer = fileAnalyzer;
            _scriptInspector = scriptInspector ?? new PowerShellScriptAnalyzer();
        }

        private static bool _headerLogged = false;
        private static readonly object _headerLock = new object();

        public IEnumerable<ThreatDecision> Analyze(IThreatObject threat, CancellationToken token)
        {
            _token = token;
            token.ThrowIfCancellationRequested();

            if (!_headerLogged)
            {
                lock (_headerLock)
                {
                    if (!_headerLogged)
                    {
                        AppConfig.GetInstance.LL.LogHeadMessage("_ScanTasks");
                        _headerLogged = true;
                    }
                }
            }

            var taskObj = threat as TaskThreatObject;
            if (taskObj == null) yield break;

            var action = taskObj.Info.ExecActions.FirstOrDefault();
            if (action == null) yield break;

            int risk = 0;
            string args = action.Arguments ?? string.Empty;
            string filePathFromTask = taskObj.LinkedFile?.FilePath ?? "";

            AppConfig.GetInstance.LL.LogMessage("[#]", "_Scanning", $"{taskObj.Info.Name} | {taskObj.Info.Path} | {GetPrincipalLogText(taskObj.Info)}", ConsoleColor.White);

            string actionPath = Environment.ExpandEnvironmentVariables((action.Path ?? string.Empty).Trim().Trim('"'));
            if (!string.IsNullOrEmpty(actionPath) &&
                MSData.GetInstance.IsKnownMaliciousPath(actionPath))
            {
                risk += 3;
                taskObj.ActionDeleteTask = true;
                taskObj.DetectionReasonRes = "_Malic1ousTask";

                if (taskObj.LinkedFile != null)
                {
                    MarkFileForAction(taskObj.LinkedFile);
                }
            }

            if (taskObj.Info.Name.StartsWith(MSData.GetInstance.SysFileName[17], StringComparison.Ordinal))
            {
                risk += 3;
                taskObj.ActionDeleteTask = true;
                taskObj.DetectionReasonRes = "_Malic1ousTask";
            }

            foreach (string a in MSData.GetInstance.badArgStrings)
            {
                _token.ThrowIfCancellationRequested();

                if (args.IndexOf(a, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    risk += 3;
                    taskObj.ActionDeleteTask = true;
                    taskObj.DetectionReasonRes = "_Malic1ousTask";
                    break;
                }
            }

            string[] taskCommandMarkers = MSData.GetInstance.markerSets[MSKeys.TaskCommandMarkers];

            if (args.IndexOf(taskCommandMarkers[0], StringComparison.OrdinalIgnoreCase) >= 0)
            {
                risk += 3;
                taskObj.ActionDeleteTask = true;
                taskObj.DetectionReasonRes = "_Malic1ousTask";
            }

            if (args.IndexOf(taskCommandMarkers[1], StringComparison.OrdinalIgnoreCase) >= 0)
            {
                risk += 3;
                taskObj.ActionDeleteTask = true;
                taskObj.DetectionReasonRes = "_Malic1ousTask";
            }

            if (args.IndexOf(MSData.GetInstance.consts[MSKeys.JarArg], StringComparison.OrdinalIgnoreCase) >= 0 && args.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
            {
                risk += 3;
                taskObj.ActionDeleteTask = true;
                taskObj.DetectionReasonRes = "_Malic1ousTask";
            }

            string fullCommand = ((action.Path ?? "") + " " + args).ToLowerInvariant();
            bool hasShellWrapper = MSData.ContainsAnyMarker(fullCommand, MSData.GetInstance.markerSets[MSKeys.ShellWrapperMarkers]);
            if (hasShellWrapper && EncodedCommandRegex.IsMatch(fullCommand))
            {
                risk += 3;
                taskObj.ActionDeleteTask = true;
                taskObj.DetectionReasonRes = "_Malic1ousTask";
            }

            if (taskObj.ActionDeleteTask)
            {
                AppConfig.GetInstance.LL.LogSuccessMessage("_TaskMarkedToDelete", $"{taskObj.Info.Path}\\{taskObj.Info.Name}");
                yield return new ThreatDecision(taskObj, risk, ScanObjectType.Malware);
            }

            // mshta в задаче — подозрительно, задача в карантин
            if (MshtaRegex.IsMatch(fullCommand))
            {
                risk += 3;
                taskObj.DetectionReasonRes = "_MshtaTask";

                if (!LaunchOptions.GetInstance.ScanOnly)
                {
                    taskObj.ActionQuarantineTask = true;
                    taskObj.ActionDeleteTask = true;
                    AppConfig.GetInstance.LL.LogSuccessMessage("_TaskMarkedToQuarantine", $"{taskObj.Info.Path}\\{taskObj.Info.Name}");
                }

                yield return new ThreatDecision(taskObj, risk, ScanObjectType.Suspicious);
            }

            // PowerShell + путь из известного вредоносного каталога (MSData.obfStr1)
            if (hasShellWrapper && MSData.GetInstance.ContainsKnownMaliciousDir(fullCommand))
            {
                risk += 3;
                taskObj.DetectionReasonRes = "_Malic1ousTask";

                if (!LaunchOptions.GetInstance.ScanOnly)
                {
                    taskObj.ActionDeleteTask = true;
                    MarkFileFromArgsIfExists(ExtractFirstAbsolutePath(args), taskObj);
                    AppConfig.GetInstance.LL.LogSuccessMessage("_TaskMarkedToDelete", $"{taskObj.Info.Path}\\{taskObj.Info.Name}");
                }

                yield return new ThreatDecision(taskObj, risk, ScanObjectType.Malware);
            }

            // if exist с hex-кавычками (обфускация пути)
            if (IfExistHexQuoteRegex.IsMatch(args))
            {
                risk += 3;
                taskObj.DetectionReasonRes = "_IfExistHexQuoteTask";

                if (!LaunchOptions.GetInstance.ScanOnly)
                {
                    taskObj.ActionDeleteTask = true;
                    Match hexPathMatch = IfExistHexQuotePathRegex.Match(args);
                    if (hexPathMatch.Success)
                    {
                        MarkFileFromArgsIfExists(hexPathMatch.Groups["filepath"].Value, taskObj);
                    }
                    AppConfig.GetInstance.LL.LogSuccessMessage("_TaskMarkedToDelete", $"{taskObj.Info.Path}\\{taskObj.Info.Name}");
                }

                yield return new ThreatDecision(taskObj, risk, ScanObjectType.Malware);
            }

            // %Temp% в пути к бинарнику
            if (IsTempBinaryPath(action.Path) &&
                (taskObj.LinkedFile == null || !taskObj.LinkedFile.IsValidSignature))
            {
                risk += 3;
                taskObj.DetectionReasonRes = "_TempBinaryTask";

                if (!LaunchOptions.GetInstance.ScanOnly)
                {
                    taskObj.ActionQuarantineTask = true;
                    taskObj.ActionDeleteTask = true;
                    AppConfig.GetInstance.LL.LogSuccessMessage("_TaskMarkedToQuarantine", $"{taskObj.Info.Path}\\{taskObj.Info.Name}");
                }

                yield return new ThreatDecision(taskObj, risk, ScanObjectType.Suspicious);
            }

            string systemProfilePath = null;
            FileThreatObject systemProfileFile = null;

            if (IsSystemProfilePath(filePathFromTask) || IsSystemProfilePath(action.Path))
            {
                systemProfilePath = string.IsNullOrEmpty(filePathFromTask)
                    ? Environment.ExpandEnvironmentVariables(action.Path.Trim().Trim('"'))
                    : filePathFromTask;
                systemProfileFile = taskObj.LinkedFile;
            }
            else
            {
                string argsPath = ExtractFirstAbsolutePath(args);
                if (IsSystemProfilePath(argsPath))
                {
                    systemProfilePath = Environment.ExpandEnvironmentVariables(argsPath.Trim().Trim('"'));
                    systemProfileFile = CreateFileObject(systemProfilePath);
                    if (systemProfileFile != null)
                        taskObj.LinkedFileFromArgs = systemProfileFile;
                }
            }

            if (systemProfilePath != null)
            {
                AppConfig.GetInstance.LL.LogWarnMessage("_SystemProfileTask",
                    $"{taskObj.Info.Path}\\{taskObj.Info.Name} | {systemProfilePath}");

                if (systemProfileFile != null && systemProfileFile.IsValidSignature)
                {
                    risk += 2;
                    taskObj.DetectionReasonRes = "_SystemProfileTask";
                    yield return new ThreatDecision(taskObj, risk, ScanObjectType.Suspicious);
                }
                else
                {
                    risk += 3;
                    taskObj.DetectionReasonRes = "_SystemProfileTask";

                    if (!LaunchOptions.GetInstance.ScanOnly)
                    {
                        taskObj.ActionQuarantineTask = true;
                        taskObj.ActionDeleteTask = true;
                        MarkFileForAction(systemProfileFile);
                        AppConfig.GetInstance.LL.LogSuccessMessage("_TaskMarkedToQuarantine", $"{taskObj.Info.Path}\\{taskObj.Info.Name}");
                    }

                    yield return new ThreatDecision(taskObj, risk, ScanObjectType.Malware);
                }
            }

            string cachesScriptPath = FindCachesScriptPath(filePathFromTask)
                ?? FindCachesScriptPath(action.Path)
                ?? FindCachesScriptPath(args);

            if (cachesScriptPath != null)
            {
                FileThreatObject cachesScriptFile = taskObj.LinkedFile;

                if (cachesScriptFile == null ||
                    !string.Equals(MSData.NormalizeKnownPath(cachesScriptFile.FilePath),
                        MSData.NormalizeKnownPath(cachesScriptPath), StringComparison.OrdinalIgnoreCase))
                {
                    cachesScriptFile = CreateFileObject(cachesScriptPath);
                    if (cachesScriptFile != null)
                        taskObj.LinkedFileFromArgs = cachesScriptFile;
                }

                risk += 3;
                taskObj.DetectionReasonRes = "_CachesScriptTask";

                if (!LaunchOptions.GetInstance.ScanOnly)
                {
                    taskObj.ActionQuarantineTask = true;
                    taskObj.ActionDeleteTask = true;

                    if (cachesScriptFile != null)
                        cachesScriptFile.ShouldMoveFileToQuarantine = true;

                    AppConfig.GetInstance.LL.LogSuccessMessage("_TaskMarkedToQuarantine", $"{taskObj.Info.Path}\\{taskObj.Info.Name}");
                }

                yield return new ThreatDecision(taskObj, risk, ScanObjectType.Malware);
            }

            string powerShellScriptPath = cachesScriptPath == null
                ? FindPowerShellScriptPath(filePathFromTask)
                    ?? FindPowerShellScriptPath(action.Path)
                    ?? FindPowerShellScriptPath(args)
                : null;

            if (powerShellScriptPath != null && FileSystemManager.IsFileExistsLongPath(powerShellScriptPath))
            {
                string taskCommand = ((action.Path ?? "") + " " + args);
                PowerShellScriptAnalysisResult scriptResult = _scriptInspector.Analyze(powerShellScriptPath, taskCommand, _token);

                if (scriptResult.IsMalicious || scriptResult.IsSuspicious)
                {
                    FileThreatObject scriptFile = GetScriptFile(taskObj, powerShellScriptPath);
                    bool malicious = scriptResult.IsMalicious;

                    risk += malicious ? 3 : 2;
                    taskObj.DetectionReasonRes = malicious ? "_PowerShellScriptMalicious" : "_PowerShellScriptSuspicious";

                    if (!LaunchOptions.GetInstance.ScanOnly && malicious)
                    {
                        taskObj.ActionQuarantineTask = true;
                        taskObj.ActionDeleteTask = true;

                        if (scriptFile != null)
                            scriptFile.ShouldMoveFileToQuarantine = true;

                        AppConfig.GetInstance.LL.LogSuccessMessage("_TaskMarkedToQuarantine", $"{taskObj.Info.Path}\\{taskObj.Info.Name}");
                    }

                    if (malicious)
                        AppConfig.GetInstance.LL.LogCautionMessage("_PowerShellScriptMalicious", powerShellScriptPath);
                    else
                        AppConfig.GetInstance.LL.LogWarnMediumMessage("_PowerShellScriptSuspicious", powerShellScriptPath);

                    yield return new ThreatDecision(taskObj, risk, malicious ? ScanObjectType.Malware : ScanObjectType.Suspicious);
                }
            }

            if (taskObj.LinkedFile != null)
            {
                AppConfig.GetInstance.LL.LogMessage("\t[.]", "_Just_File", $"{filePathFromTask} {args}", ConsoleColor.Gray);

                if (taskObj.LinkedFile.IsValidSignature)
                {
                    Logger.WriteLog($"\t[OK]", Logger.success, false);
                }
                else
                {
                    FileChecker.LogUnsignedSha1(taskObj.LinkedFile);
                }

                if (!string.IsNullOrEmpty(args))
                {
                    if (filePathFromTask.IndexOf(MSData.GetInstance.hostNames[MSKeys.Rundll32], StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        List<string> argsList = SplitCommandLineArguments(args);
                        string dllPathCandidate = null;

                        foreach (string arg in argsList)
                        {
                            _token.ThrowIfCancellationRequested();

                            if (!arg.StartsWith("/"))
                            {
                                dllPathCandidate = arg;
                                break;
                            }
                        }

                        if (!string.IsNullOrEmpty(dllPathCandidate))
                        {
                            string dllPath = dllPathCandidate.Split(',')[0];

                            string expandedDllPath = Environment.ExpandEnvironmentVariables(dllPath);

                            string resolvedDllPath = FileSystemManager.ResolveExecutablePath(expandedDllPath);

                            if (File.Exists(resolvedDllPath))
                            {
                                FileThreatObject dll = CreateFileObject(resolvedDllPath);
                                AppConfig.GetInstance.LL.LogMessage("[.]", "_Just_File", resolvedDllPath, ConsoleColor.Gray);
                                if (dll != null && !dll.IsValidSignature)
                                {
                                    AppConfig.GetInstance.LL.LogWarnMediumMessage("_InvalidCertificateSignature", args);
                                    if (!LaunchOptions.GetInstance.ScanOnly)
                                    {
                                        taskObj.ActionQuarantineTask = true;
                                        taskObj.ActionDeleteTask = true;
                                        AppConfig.GetInstance.LL.LogSuccessMessage("_TaskMarkedToQuarantine", $"{taskObj.Info.Path}\\{taskObj.Info.Name}");
                                    }

                                    taskObj.LinkedFileFromArgs = dll;
                                    MarkFileForAction(dll);
                                    taskObj.DetectionReasonRes = "_Rundll32Abuse";
                                    yield return new ThreatDecision(taskObj, risk, ScanObjectType.Malware);

                                }
                                else
                                {
                                    Logger.WriteLog($"\t[OK]", Logger.success, false);
                                }
                            }
                            else
                            {
                                AppConfig.GetInstance.LL.LogWarnMessage("_FileIsNotFound", resolvedDllPath);
                            }

                        }
                    }

                    if (filePathFromTask.IndexOf(MSData.GetInstance.hostNames[MSKeys.Pcalua], StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        Match matchRegex = Regex.Match(args, MSData.GetInstance.regexPatterns[MSKeys.PcaluaArgs], RegexOptions.IgnoreCase);
                        string fileFromArgs = "";


                        if (matchRegex.Success)
                        {
                            fileFromArgs = matchRegex.Groups["filepath"].Value;
                        }


                        if (!string.IsNullOrEmpty(fileFromArgs))
                        {
                            string finalPath = "";

                            if (Path.IsPathRooted(fileFromArgs))
                            {
                                finalPath = fileFromArgs;
                            }
                            else
                            {
                                foreach (string checkDir in checkDirectories)
                                {
                                    _token.ThrowIfCancellationRequested();

                                    string combinedPath = Path.Combine(checkDir, fileFromArgs);
                                    if (File.Exists(combinedPath))
                                    {
                                        finalPath = combinedPath;
                                        break;
                                    }
                                }
                            }


                            if (!string.IsNullOrEmpty(finalPath) && string.IsNullOrEmpty(Path.GetExtension(finalPath)))
                            {
                                if (File.Exists(finalPath + ".exe"))
                                {
                                    finalPath += ".exe";
                                }
                            }

                            if (File.Exists(finalPath))
                            {
                                AppConfig.GetInstance.LL.LogMessage("[.]", "_Just_File", finalPath, ConsoleColor.Gray);
                                FileThreatObject exeFromPcaluaArgs = CreateFileObject(finalPath);
                                if (exeFromPcaluaArgs != null && !exeFromPcaluaArgs.IsValidSignature)
                                {
                                    if (!LaunchOptions.GetInstance.ScanOnly)
                                    {
                                        taskObj.ActionQuarantineTask = true;
                                        taskObj.ActionDeleteTask = true;
                                        AppConfig.GetInstance.LL.LogSuccessMessage("_TaskMarkedToQuarantine", $"{taskObj.Info.Path}\\{taskObj.Info.Name}");

                                    }
                                }

                                taskObj.LinkedFileFromArgs = exeFromPcaluaArgs;
                                MarkFileForAction(exeFromPcaluaArgs);
                                taskObj.DetectionReasonRes = "_PcaluaAbuse";
                                yield return new ThreatDecision(taskObj, risk, ScanObjectType.Malware);

                            }
                            else
                            {
                                AppConfig.GetInstance.LL.LogWarnMessage("_FileIsNotFound", fileFromArgs);
                            }
                        }


                    }

                    if (filePathFromTask.IndexOf(MSData.GetInstance.hostNames[MSKeys.Regsvr32], StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        List<string> argsList = SplitCommandLineArguments(args);

                        if (argsList.Count > 0)
                        {
                            string potentialPath = argsList.Last();

                            string normalizedPath = NormalizePath(potentialPath).Replace("\\\\", "\\");

                            if (MSData.GetInstance.certificateExtensions.Any(ext => normalizedPath.EndsWith(ext, StringComparison.OrdinalIgnoreCase)))
                            {
                                if (File.Exists(normalizedPath))
                                {
                                    FileThreatObject pfx = CreateFileObject(normalizedPath);
                                    if (pfx != null && !pfx.IsValidSignature)
                                    {
                                        if (!LaunchOptions.GetInstance.ScanOnly)
                                        {
                                            taskObj.ActionDeleteTask = true;
                                            AppConfig.GetInstance.LL.LogSuccessMessage("_TaskMarkedToDelete", $"{taskObj.Info.Path}\\{taskObj.Info.Name}");

                                        }
                                    }

                                    taskObj.LinkedFileFromArgs = pfx;
                                    MarkFileForAction(pfx);
                                    taskObj.DetectionReasonRes = "_SuspiciousRegsvr32";
                                    yield return new ThreatDecision(taskObj, risk, ScanObjectType.Malware);

                                }
                                else
                                {
                                    AppConfig.GetInstance.LL.LogWarnMessage("_FileIsNotFound", normalizedPath);
                                }
                            }

                            if (normalizedPath.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
                            {
                                bool isKnownMalicious = MSData.GetInstance.IsKnownMaliciousPath(normalizedPath);

                                if (isKnownMalicious)
                                {
                                    if (!LaunchOptions.GetInstance.ScanOnly)
                                    {
                                        taskObj.ActionDeleteTask = true;
                                        AppConfig.GetInstance.LL.LogSuccessMessage("_TaskMarkedToDelete", $"{taskObj.Info.Path}\\{taskObj.Info.Name}");
                                    }

                                    if (File.Exists(normalizedPath))
                                    {
                                        FileThreatObject knownDll = CreateFileObject(normalizedPath);
                                        if (knownDll != null)
                                        {
                                            taskObj.LinkedFileFromArgs = knownDll;
                                            MarkFileForAction(knownDll);
                                        }
                                    }

                                    taskObj.DetectionReasonRes = "_SuspiciousRegsvr32";
                                    yield return new ThreatDecision(taskObj, risk, ScanObjectType.Malware);
                                }
                                else if (File.Exists(normalizedPath) && MSData.ContainsAnyMarker(normalizedPath, MSData.GetInstance.markerSets[MSKeys.UserWritableMarkers]))
                                {
                                    FileThreatObject dll = CreateFileObject(normalizedPath);
                                    if (dll != null && !dll.IsValidSignature)
                                    {
                                        if (!LaunchOptions.GetInstance.ScanOnly)
                                        {
                                            taskObj.ActionDeleteTask = true;
                                            AppConfig.GetInstance.LL.LogSuccessMessage("_TaskMarkedToDelete", $"{taskObj.Info.Path}\\{taskObj.Info.Name}");

                                        }
                                    }

                                    taskObj.LinkedFileFromArgs = dll;
                                    MarkFileForAction(dll);
                                    taskObj.DetectionReasonRes = "_SuspiciousRegsvr32";
                                    yield return new ThreatDecision(taskObj, risk, ScanObjectType.Malware);
                                }
                            }

                        }

                    }

                    if (MSData.ContainsAnyMarker(args, MSData.GetInstance.markerSets[MSKeys.IfExistMarkers]) && !IfExistHexQuoteRegex.IsMatch(args))
                    {
                        string expectedSuspiciousPath = ExtractFilePathFromIfExist(args);

                        if (File.Exists(expectedSuspiciousPath))
                        {
                            taskObj.LinkedFileFromArgs = CreateFileObject(expectedSuspiciousPath);
                            if (!LaunchOptions.GetInstance.ScanOnly && taskObj.LinkedFileFromArgs != null)
                            {
                                taskObj.ActionDeleteTask = true;
                                taskObj.LinkedFileFromArgs.ShouldDisableExecute = true;
                                AppConfig.GetInstance.LL.LogSuccessMessage("_TaskMarkedToDelete", $"{taskObj.Info.Path}\\{taskObj.Info.Name}");

                            }

                            MarkFileForAction(taskObj.LinkedFileFromArgs);
                            taskObj.DetectionReasonRes = "_Malic1ousTask";
                            yield return new ThreatDecision(taskObj, risk, ScanObjectType.Malware);
                        }
                        else
                        {
                            AppConfig.GetInstance.LL.LogWarnMessage("_FileIsNotFound", expectedSuspiciousPath);
                        }
                    }
                }

                _analysisResult = _fileAnalyzer.Analyze(taskObj.LinkedFile, true);

                if (_analysisResult.IsMalicious)
                {
                    risk += 3;
                    taskObj.ActionDeleteTask = true;
                    taskObj.LinkedFile.ShouldDisableExecute = true;
                    taskObj.DetectionReasonRes = "_Malic1ousTask";
                    MarkFileForAction(taskObj.LinkedFile);

                    AppConfig.GetInstance.LL.LogSuccessMessage("_TaskMarkedToDelete", $"{taskObj.Info.Path}\\{taskObj.Info.Name}");
                    yield return new ThreatDecision(taskObj, risk, ScanObjectType.Malware);
                }


            }
            else
            {
                AppConfig.GetInstance.LL.LogWarnMessage("_FileIsNotFound", $"{action.Path} {action.Arguments}");
                if (LaunchOptions.GetInstance.RemoveEmptyTasks)
                {
                    taskObj.ActionDeleteTask = true;
                    taskObj.DetectionReasonRes = "_EmptyTask";
                    AppConfig.GetInstance.LL.LogSuccessMessage("_TaskMarkedToDelete", $"{taskObj.Info.Path}\\{taskObj.Info.Name}");
                    yield return new ThreatDecision(taskObj, risk, ScanObjectType.Unknown);
                }
            }


            if (filePathFromTask.IndexOf(MSData.GetInstance.hostNames[MSKeys.PowerShell], StringComparison.OrdinalIgnoreCase) >= 0)
            {
                if (args.IndexOf(MSData.GetInstance.queries["disableSmb1Script"], StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    int ps1Index = args.IndexOf(".ps1", StringComparison.OrdinalIgnoreCase);
                    if (ps1Index > 0)
                    {
                        int start = Math.Max(args.LastIndexOf('"', ps1Index), args.LastIndexOf(' ', ps1Index));
                        if (start >= 0)
                        {
                            string ps1Path = args.Substring(start + 1, ps1Index + 4 - start - 1).Trim('"');
                            ps1Path = Environment.ExpandEnvironmentVariables(ps1Path);

                            if (File.Exists(ps1Path))
                            {
                                WinVerifyTrustResult trustResult = WinTrust.GetInstance.VerifyEmbeddedSignature(ps1Path);

                                if (trustResult != WinVerifyTrustResult.Success && trustResult != WinVerifyTrustResult.Error)
                                {
                                    if (!LaunchOptions.GetInstance.ScanOnly)
                                    {
                                        taskObj.ActionDeleteTask = true;
                                        AppConfig.GetInstance.LL.LogSuccessMessage("_TaskMarkedToDelete", $"{taskObj.Info.Path}\\{taskObj.Info.Name}");

                                    }

                                    taskObj.LinkedFileFromArgs = CreateFileObject(ps1Path);
                                    MarkFileForAction(taskObj.LinkedFileFromArgs);
                                    taskObj.DetectionReasonRes = "_Malic1ousTask";
                                    yield return new ThreatDecision(taskObj, risk, ScanObjectType.Malware);
                                }

                            }
                            else
                            {
                                if (LaunchOptions.GetInstance.RemoveEmptyTasks)
                                {
                                    taskObj.ActionDeleteTask = true;
                                    taskObj.DetectionReasonRes = "_EmptyTask";
                                    AppConfig.GetInstance.LL.LogSuccessMessage("_TaskMarkedToDelete", $"{taskObj.Info.Path}\\{taskObj.Info.Name}");

                                    yield return new ThreatDecision(taskObj, risk, ScanObjectType.Unknown);
                                }
                            }
                        }
                    }
                }

                string fileTarget = ExtractPwshStartProcessTarget(args);
                if (fileTarget != null)
                {
                    fileTarget = Environment.ExpandEnvironmentVariables(fileTarget);

                    if (File.Exists(fileTarget))
                    {
                        FileThreatObject additionalFile = CreateFileObject(fileTarget);

                        if ((fileTarget.StartsWith(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), StringComparison.OrdinalIgnoreCase) ||
                            fileTarget.StartsWith(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), StringComparison.OrdinalIgnoreCase)) &&
                            !additionalFile.TrustResult.Equals(WinVerifyTrustResult.Success))
                        {

                            taskObj.LinkedFileFromArgs = additionalFile;
                            if (!LaunchOptions.GetInstance.ScanOnly)
                            {
                                taskObj.ActionDeleteTask = true;
                                taskObj.LinkedFileFromArgs.ShouldDisableExecute = true;
                                AppConfig.GetInstance.LL.LogSuccessMessage("_TaskMarkedToDelete", $"{taskObj.Info.Path}\\{taskObj.Info.Name}");

                            }

                            MarkFileForAction(taskObj.LinkedFileFromArgs);
                            taskObj.DetectionReasonRes = "_Malic1ousTask";
                            yield return new ThreatDecision(taskObj, risk, ScanObjectType.Malware);
                        }
                    }
                    else
                    {
                        if (LaunchOptions.GetInstance.RemoveEmptyTasks)
                        {
                            taskObj.ActionDeleteTask = true;
                            taskObj.DetectionReasonRes = "_EmptyTask";
                            AppConfig.GetInstance.LL.LogSuccessMessage("_TaskMarkedToDelete", $"{taskObj.Info.Path}\\{taskObj.Info.Name}");

                            yield return new ThreatDecision(taskObj, risk, ScanObjectType.Unknown);
                        }
                    }
                }

                string normalizedArgs = args.Replace("'", "");
                if (normalizedArgs.Length >= 500 || MSData.ContainsAnyMarker(normalizedArgs, MSData.GetInstance.markerSets[MSKeys.EncodedArgMarkers]))
                {
                    if (!LaunchOptions.GetInstance.ScanOnly)
                    {
                        taskObj.ActionDeleteTask = true;
                        MarkFileForAction(taskObj.LinkedFile);
                        AppConfig.GetInstance.LL.LogSuccessMessage("_TaskMarkedToDelete", $"{taskObj.Info.Path}\\{taskObj.Info.Name}");

                    }

                    taskObj.DetectionReasonRes = "_Malic1ousTask";
                    yield return new ThreatDecision(taskObj, risk, ScanObjectType.Malware);

                }
            }

            if (MSData.GetInstance.batchExtensions.Any(ext => filePathFromTask.EndsWith(ext, StringComparison.OrdinalIgnoreCase)))
            {
                if (taskObj.LinkedFile != null && taskObj.LinkedFile.FileSize >= 1024 * 1024)
                {
                    if (!LaunchOptions.GetInstance.ScanOnly)
                    {
                        taskObj.ActionDeleteTask = true;
                        taskObj.ActionDeleteFile = true;

                        AppConfig.GetInstance.LL.LogSuccessMessage("_TaskMarkedToDelete", $"{taskObj.Info.Path}\\{taskObj.Info.Name}");
                    }

                    taskObj.LinkedFile.ShouldDisableExecute = true;
                    MarkFileForAction(taskObj.LinkedFile);
                    taskObj.DetectionReasonRes = "_Malic1ousTask";
                    yield return new ThreatDecision(taskObj, risk, ScanObjectType.Malware);
                }

            }

            if (filePathFromTask.IndexOf(MSData.GetInstance.hostNames[MSKeys.Msiexec], StringComparison.OrdinalIgnoreCase) >= 0)
            {
                foreach (string argsPart in args.Split(' '))
                {
                    _token.ThrowIfCancellationRequested();

                    if (argsPart.StartsWith("/", StringComparison.OrdinalIgnoreCase))
                    {
                        continue;
                    }

                    string msiFile = FileSystemManager.ResolveExecutablePath(argsPart);
                    if (msiFile != null && Path.IsPathRooted(msiFile))
                    {
                        if (!LaunchOptions.GetInstance.ScanOnly)
                        {
                            taskObj.LinkedFileFromArgs = CreateFileObject(msiFile);

                            if (taskObj.LinkedFileFromArgs != null)
                            {
                                MarkFileForAction(taskObj.LinkedFileFromArgs);
                                taskObj.LinkedFileFromArgs.ShouldDisableExecute = true;
                            }

                            taskObj.ActionDeleteTask = true;
                            AppConfig.GetInstance.LL.LogSuccessMessage("_TaskMarkedToDelete", $"{taskObj.Info.Path}\\{taskObj.Info.Name}");

                        }

                        taskObj.DetectionReasonRes = "_Malic1ousTask";
                        yield return new ThreatDecision(taskObj, risk, ScanObjectType.Malware);
                    }
                }

            }

            if (filePathFromTask.IndexOf(MSData.GetInstance.hostNames[MSKeys.Forfiles], StringComparison.OrdinalIgnoreCase) >= 0)
            {
                if (args.Count(c => c == '^') == 2)
                {
                    string wsfFile = args.Split('^')[1].Remove(0, 1);

                    if (wsfFile.Remove(0, 1).StartsWith(":\\"))
                    {
                        if (File.Exists(wsfFile))
                        {
                            if (!LaunchOptions.GetInstance.ScanOnly)
                            {
                                taskObj.ActionDeleteTask = true;
                                AppConfig.GetInstance.LL.LogSuccessMessage("_TaskMarkedToDelete", $"{taskObj.Info.Path}\\{taskObj.Info.Name}");

                            }

                            taskObj.LinkedFileFromArgs = CreateFileObject(wsfFile);
                            MarkFileForAction(taskObj.LinkedFileFromArgs);
                            taskObj.DetectionReasonRes = "_Malic1ousTask";
                            yield return new ThreatDecision(taskObj, risk, ScanObjectType.Malware);
                        }
                        else
                        {
                            AppConfig.GetInstance.LL.LogWarnMessage("_FileIsNotFound", wsfFile);
                        }
                    }

                }
            }

            if (filePathFromTask.IndexOf(MSData.GetInstance.hostNames[MSKeys.Wscript], StringComparison.OrdinalIgnoreCase) >= 0)
            {
                if (!LaunchOptions.GetInstance.ScanOnly)
                {
                    taskObj.ActionDeleteTask = true;
                    MarkFileForAction(taskObj.LinkedFile);
                    AppConfig.GetInstance.LL.LogSuccessMessage("_TaskMarkedToDelete", $"{taskObj.Info.Path}\\{taskObj.Info.Name}");

                }

                taskObj.DetectionReasonRes = "_Malic1ousTask";
                yield return new ThreatDecision(taskObj, risk, ScanObjectType.Malware);

            }

            if (filePathFromTask.IndexOf(MSData.GetInstance.hostNames[MSKeys.Regasm], StringComparison.OrdinalIgnoreCase) >= 0)
            {
                string dllPath = FileSystemManager.ExtractDllPath(args);

                taskObj.LinkedFileFromArgs = CreateFileObject(dllPath);
                if (!LaunchOptions.GetInstance.ScanOnly && taskObj.LinkedFileFromArgs != null)
                {
                    taskObj.ActionDeleteTask = true;
                    taskObj.LinkedFileFromArgs.ShouldDisableExecute = true;
                    AppConfig.GetInstance.LL.LogSuccessMessage("_TaskMarkedToDelete", $"{taskObj.Info.Path}\\{taskObj.Info.Name}");

                }

                MarkFileForAction(taskObj.LinkedFileFromArgs);
                taskObj.DetectionReasonRes = "_Malic1ousTask";
                yield return new ThreatDecision(taskObj, risk, ScanObjectType.Malware);

            }

            string[] conhostArgMarkers = MSData.GetInstance.markerSets[MSKeys.ConhostArgMarkers];

            if (filePathFromTask.IndexOf(MSData.GetInstance.hostNames[MSKeys.Conhost], StringComparison.OrdinalIgnoreCase) >= 0 && args.IndexOf(conhostArgMarkers[0], StringComparison.OrdinalIgnoreCase) >= 0)
            {
                bool hasStrongConhostPayload =
                    args.IndexOf(MSData.GetInstance.conhostPatterns["convert-from"], StringComparison.OrdinalIgnoreCase) >= 0 ||
                    args.IndexOf(MSData.GetInstance.conhostPatterns["invoke-pattern"], StringComparison.OrdinalIgnoreCase) >= 0 ||
                    args.IndexOf(MSData.GetInstance.conhostPatterns["policy-bp"], StringComparison.OrdinalIgnoreCase) >= 0;

                if (hasStrongConhostPayload || MSData.ContainsAnyMarker(args, conhostArgMarkers))
                {
                    if (IsSystemPrincipal(taskObj.Info) || hasStrongConhostPayload)
                    {
                        risk += 3;

                        if (!LaunchOptions.GetInstance.ScanOnly)
                        {
                            taskObj.ActionDeleteTask = true;
                            MarkFileForAction(taskObj.LinkedFile);
                            AppConfig.GetInstance.LL.LogSuccessMessage("_TaskMarkedToDelete", $"{taskObj.Info.Path}\\{taskObj.Info.Name}");

                        }

                        taskObj.DetectionReasonRes = "_Malic1ousTask";
                        yield return new ThreatDecision(taskObj, risk, ScanObjectType.Malware);
                    }
                    else if (IsHighestRunLevel(taskObj.Info) && !IsServiceAccountPrincipal(taskObj.Info))
                    {
                        risk += 2;
                        taskObj.DetectionReasonRes = "_ConhostHeadlessElevatedTask";

                        if (OSExtensions.IsUACDisabled())
                        {
                            if (!LaunchOptions.GetInstance.ScanOnly)
                            {
                                taskObj.ActionQuarantineTask = true;
                                taskObj.ActionDeleteTask = true;
                                AppConfig.GetInstance.LL.LogSuccessMessage("_TaskMarkedToQuarantine", $"{taskObj.Info.Path}\\{taskObj.Info.Name}");
                            }
                        }
                        else
                        {
                            AppConfig.GetInstance.LL.LogWarnMediumMessage("_ConhostHeadlessElevatedTask", $"{taskObj.Info.Path}\\{taskObj.Info.Name}");
                        }

                        yield return new ThreatDecision(taskObj, risk, ScanObjectType.Suspicious);
                    }
                }
            }

            if (filePathFromTask.EndsWith("\\" + MSData.GetInstance.hostNames[MSKeys.NodeExe], StringComparison.OrdinalIgnoreCase) && !string.IsNullOrWhiteSpace(args))
            {
                Match m = Regex.Match(args, MSData.GetInstance.regexPatterns[MSKeys.NodeScript]);

                if (m.Success)
                {
                    string scriptPath = m.Groups["script"].Value.Trim('"');

                    string fullPathToJs = string.Empty;
                    bool invalidFullPath = false;
                    try
                    {
                        fullPathToJs = Path.GetFullPath(scriptPath);
                    }
                    catch
                    {
                        invalidFullPath = true;
                    }

                    if (invalidFullPath)
                    {
                        int score = 0;

                        if (!Path.HasExtension(fullPathToJs))
                        {
                            score += 2;
                        }

                        string fileName = Path.GetFileName(fullPathToJs);
                        if (Regex.IsMatch(fileName, MSData.GetInstance.regexPatterns[MSKeys.GuidFile], RegexOptions.IgnoreCase))
                        {
                            score += 2;
                        }

                        string dirName = Path.GetDirectoryName(fullPathToJs) ?? "";
                        if (Regex.IsMatch(dirName, MSData.GetInstance.regexPatterns[MSKeys.GuidAny], RegexOptions.IgnoreCase))
                        {
                            score += 2;
                        }


                        if (fullPathToJs.StartsWith(Environment.GetFolderPath(Environment.SpecialFolder.Windows), StringComparison.OrdinalIgnoreCase))
                        {
                            score += 3;
                        }

                        if (File.Exists(fullPathToJs) && FileChecker.IsJsUnreadable(fullPathToJs))
                        {
                            score += 2;
                        }
                        else if (!File.Exists(fullPathToJs))
                        {
                            if (LaunchOptions.GetInstance.RemoveEmptyTasks)
                            {
                                taskObj.ActionDeleteTask = true;
                                taskObj.DetectionReasonRes = "_EmptyTask";
                                AppConfig.GetInstance.LL.LogSuccessMessage("_TaskMarkedToDelete", $"{taskObj.Info.Path}\\{taskObj.Info.Name}");
                                yield return new ThreatDecision(taskObj, risk, ScanObjectType.Unknown);

                            }
                        }

                        if (score >= 5)
                        {
                            taskObj.LinkedFileFromArgs = CreateFileObject(fullPathToJs);
                            if (!LaunchOptions.GetInstance.ScanOnly && taskObj.LinkedFile != null)
                            {
                                taskObj.ActionDeleteTask = true;
                                taskObj.ActionDeleteFile = true;
                                taskObj.LinkedFile.ShouldDisableExecute = true;
                                MarkFileForAction(taskObj.LinkedFile);
                                AppConfig.GetInstance.LL.LogSuccessMessage("_TaskMarkedToDelete", $"{taskObj.Info.Path}\\{taskObj.Info.Name}");

                            }

                            MarkFileForAction(taskObj.LinkedFileFromArgs);
                            taskObj.DetectionReasonRes = "_Malic1ousTask";
                            yield return new ThreatDecision(taskObj, risk, ScanObjectType.Malware);
                        }
                    }
                }
            }

            if (filePathFromTask.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) &&
                ((filePathFromTask.IndexOf(MSData.GetInstance.consts[MSKeys.ProDirMarker], StringComparison.OrdinalIgnoreCase) >= 0) ||
                args.Equals(MSData.GetInstance.consts[MSKeys.LhsArg], StringComparison.OrdinalIgnoreCase) ||
                args.Equals(MSData.GetInstance.consts[MSKeys.TArg], StringComparison.OrdinalIgnoreCase)))
            {
                if (!LaunchOptions.GetInstance.ScanOnly && taskObj.LinkedFile != null)
                {
                    taskObj.ActionDeleteTask = true;
                    taskObj.ActionDeleteFile = true;
                    taskObj.LinkedFile.ShouldDisableExecute = true;
                    MarkFileForAction(taskObj.LinkedFile);
                    AppConfig.GetInstance.LL.LogSuccessMessage("_TaskMarkedToDelete", $"{taskObj.Info.Path}\\{taskObj.Info.Name}");

                }

                taskObj.DetectionReasonRes = "_Malic1ousTask";
                yield return new ThreatDecision(taskObj, risk, ScanObjectType.Malware);
            }

            if (filePathFromTask.IndexOf(MSData.GetInstance.hostNames[MSKeys.Msbuild], StringComparison.OrdinalIgnoreCase) >= 0 || args.IndexOf(MSData.GetInstance.hostNames[MSKeys.Msbuild], StringComparison.OrdinalIgnoreCase) >= 0)
            {
                if (!LaunchOptions.GetInstance.ScanOnly)
                {
                    taskObj.ActionDeleteTask = true;
                    MarkFileForAction(taskObj.LinkedFile);
                    AppConfig.GetInstance.LL.LogSuccessMessage("_TaskMarkedToDelete", $"{taskObj.Info.Path}\\{taskObj.Info.Name}");

                }

                taskObj.DetectionReasonRes = "_Malic1ousTask";
                yield return new ThreatDecision(taskObj, risk, ScanObjectType.Malware);
            }

            if (filePathFromTask.StartsWith(Environment.GetEnvironmentVariable("AppData"), StringComparison.OrdinalIgnoreCase))
            {
                if (args.Equals(MSData.GetInstance.consts[MSKeys.VerysilentArg], StringComparison.OrdinalIgnoreCase) || (FileChecker.IsExecutable(filePathFromTask) && string.IsNullOrEmpty(Path.GetExtension(filePathFromTask))))
                {
                    if (!LaunchOptions.GetInstance.ScanOnly && taskObj.LinkedFile != null)
                    {
                        taskObj.ActionDeleteTask = true;
                        taskObj.ActionDeleteFile = true;
                        taskObj.LinkedFile.ShouldDisableExecute = true;
                        MarkFileForAction(taskObj.LinkedFile);
                        AppConfig.GetInstance.LL.LogSuccessMessage("_TaskMarkedToDelete", $"{taskObj.Info.Path}\\{taskObj.Info.Name}");

                    }

                    taskObj.DetectionReasonRes = "_Malic1ousTask";
                    yield return new ThreatDecision(taskObj, risk, ScanObjectType.Malware);

                }

            }

            if (IsInSuspiciousLocation(filePathFromTask) && (IsSuspiciousDirectoryNameWithClsid(filePathFromTask) || IsSystemFileName(filePathFromTask)))
            {
                if (!LaunchOptions.GetInstance.ScanOnly && taskObj.LinkedFile != null)
                {
                    taskObj.ActionDeleteTask = true;
                    taskObj.ActionDeleteFile = true;
                    taskObj.LinkedFile.ShouldDisableExecute = true;
                    MarkFileForAction(taskObj.LinkedFile);
                    AppConfig.GetInstance.LL.LogSuccessMessage("_TaskMarkedToDelete", $"{taskObj.Info.Path}\\{taskObj.Info.Name}");

                }

                taskObj.DetectionReasonRes = "_Malic1ousTask";
                yield return new ThreatDecision(taskObj, risk, ScanObjectType.Malware);
            }

            if (IsRootTask(taskObj) && taskObj.LinkedFile != null && !taskObj.LinkedFile.IsValidSignature)
            {
                if (taskObj.LinkedFile.TrustResult == WinVerifyTrustResult.Error)
                {
                    AppConfig.GetInstance.LL.LogWarnMessage("_CertUnknownResult", taskObj.LinkedFile.FilePath);
                }
                else if (!IsInSystemLocation(taskObj.LinkedFile.FilePath))
                {
                    bool isListedBinary = IsMasqueradedBinaryName(taskObj.LinkedFile.FileName);
                    bool isHiddenBinary = FileSystemManager.HasHiddenAttribute(taskObj.LinkedFile.FilePath);

                    if (isListedBinary)
                    {
                        if (!LaunchOptions.GetInstance.ScanOnly)
                        {
                            taskObj.ActionDeleteTask = true;
                            taskObj.ActionDeleteFile = true;
                            taskObj.LinkedFile.ShouldDisableExecute = true;
                            MarkFileForAction(taskObj.LinkedFile);
                            AppConfig.GetInstance.LL.LogSuccessMessage("_TaskMarkedToDelete", $"{taskObj.Info.Path}\\{taskObj.Info.Name}");
                        }

                        taskObj.DetectionReasonRes = "_MasqueradedSystemTask";
                        yield return new ThreatDecision(taskObj, risk, ScanObjectType.Malware);
                    }
                    else if (isHiddenBinary)
                    {
                        if (!LaunchOptions.GetInstance.ScanOnly)
                        {
                            taskObj.ActionQuarantineTask = true;
                            taskObj.ActionDeleteTask = true;
                            taskObj.LinkedFile.ShouldDisableExecute = true;
                            MarkFileForAction(taskObj.LinkedFile);
                            AppConfig.GetInstance.LL.LogSuccessMessage("_TaskMarkedToQuarantine", $"{taskObj.Info.Path}\\{taskObj.Info.Name}");
                        }

                        taskObj.DetectionReasonRes = "_SuspiciousTaskBinary";
                        yield return new ThreatDecision(taskObj, risk, ScanObjectType.Unsafe);
                    }
                }
            }

            if (!string.IsNullOrEmpty(filePathFromTask) && taskObj.LinkedFile != null && ((taskObj.LinkedFile.FileSize >= taskObj.LinkedFile.MAX_FILE_SIZE && !taskObj.LinkedFile.IsValidSignature) || FileChecker.IsJarFile(filePathFromTask) || (FileChecker.IsDotNetAssembly(filePathFromTask) && FileSystemManager.HasHiddenAttribute(filePathFromTask))))
            {
                if (!LaunchOptions.GetInstance.ScanOnly)
                {
                    taskObj.ActionDeleteTask = true;
                    taskObj.ActionDeleteFile = true;
                    taskObj.LinkedFile.ShouldDisableExecute = true;
                    MarkFileForAction(taskObj.LinkedFile);
                    AppConfig.GetInstance.LL.LogSuccessMessage("_TaskMarkedToDelete", $"{taskObj.Info.Path}\\{taskObj.Info.Name}");

                }

                taskObj.DetectionReasonRes = "_Malic1ousTask";
                yield return new ThreatDecision(taskObj, risk, ScanObjectType.Malware);
            }

            bool hasMultiExe = FileSystemManager.HasMultipleExeExtensions(filePathFromTask);
            bool isUpx = FileChecker.IsUpxPacked(filePathFromTask);

            if (isUpx && (FileSystemManager.HasHiddenAttribute(filePathFromTask) || HasGuidIdentifier(filePathFromTask) || hasMultiExe))
            {
                if (!LaunchOptions.GetInstance.ScanOnly && taskObj.LinkedFile != null)
                {
                    taskObj.ActionDeleteTask = true;
                    taskObj.ActionDeleteFile = true;
                    taskObj.LinkedFile.ShouldDisableExecute = true;
                    MarkFileForAction(taskObj.LinkedFile);
                    AppConfig.GetInstance.LL.LogSuccessMessage("_TaskMarkedToDelete", $"{taskObj.Info.Path}\\{taskObj.Info.Name}");

                }

                taskObj.DetectionReasonRes = "_Malic1ousTask";
                yield return new ThreatDecision(taskObj, risk, ScanObjectType.Malware);
            }

            SfxTrustLevel taskSfxLevel = SfxTrustLevel.NotSfx;
            if (!string.IsNullOrEmpty(filePathFromTask) && !_analysisResult.IsMalicious)
                taskSfxLevel = FileChecker.GetSfxTrustLevel(filePathFromTask);

            if (!string.IsNullOrEmpty(filePathFromTask) &&
                (_analysisResult.IsSuspicious ||
                 taskSfxLevel == SfxTrustLevel.Unsigned ||
                 taskSfxLevel == SfxTrustLevel.BadCert))
            {
                // Любой SFX из планировщика задач — подозрителен
                SfxTrustLevel sfxLevel = taskSfxLevel;

                bool shouldQuarantine = false;

                switch (sfxLevel)
                {
                    case SfxTrustLevel.Unsigned:
                    case SfxTrustLevel.BadCert:
                        shouldQuarantine = true;
                        break;

                    case SfxTrustLevel.SignedValid:
                        // Валидная подпись — не удаляем автоматически
                        AppConfig.GetInstance.LL.LogWarnMediumMessage("_sfxArchive", filePathFromTask);
                        yield break;

                    default:
                        yield break;
                }

                if (shouldQuarantine)
                {
                    if (!LaunchOptions.GetInstance.ScanOnly && taskObj.LinkedFile != null)
                    {
                        taskObj.ActionDeleteTask = true;
                        taskObj.ActionDeleteFile = true;
                        taskObj.LinkedFile.ShouldDisableExecute = true;
                        MarkFileForAction(taskObj.LinkedFile);
                        AppConfig.GetInstance.LL.LogSuccessMessage("_TaskMarkedToDelete", $"{taskObj.Info.Path}\\{taskObj.Info.Name}");

                    }

                    taskObj.DetectionReasonRes = "_sfxArchive";
                    yield return new ThreatDecision(taskObj, risk, ScanObjectType.Unsafe);
                }
            }

            int filesCount = 0;
            if (!string.IsNullOrEmpty(filePathFromTask))
            {
                foreach (string file in Directory.EnumerateFiles(Path.GetDirectoryName(filePathFromTask), "*.*", SearchOption.TopDirectoryOnly))
                {
                    _token.ThrowIfCancellationRequested();

                    filesCount++;
                }
            }

            if (filesCount.Equals(1) && FileSystemManager.HasHiddenAttribute(filePathFromTask) && taskObj.LinkedFile != null && taskObj.LinkedFile.FileSize > 1024 * 1024)
            {
                if (!LaunchOptions.GetInstance.ScanOnly)
                {
                    taskObj.ActionDeleteTask = true;
                    taskObj.ActionDeleteFile = true;
                    taskObj.LinkedFile.ShouldDisableExecute = true;
                    MarkFileForAction(taskObj.LinkedFile);
                    AppConfig.GetInstance.LL.LogSuccessMessage("_TaskMarkedToDelete", $"{taskObj.Info.Path}\\{taskObj.Info.Name}");

                }

                taskObj.DetectionReasonRes = "_FileSize";
                yield return new ThreatDecision(taskObj, risk, ScanObjectType.Unsafe);
            }

            if (taskObj.LinkedFile != null &&
                (taskObj.LinkedFile.ShouldDeleteFile ||
                 taskObj.LinkedFile.ShouldMoveFileToQuarantine ||
                 taskObj.LinkedFile.ShouldDisableExecute))
            {
                yield return new ThreatDecision(taskObj.LinkedFile, risk, ScanObjectType.Malware);
            }

            if (taskObj.LinkedFileFromArgs != null &&
                (taskObj.LinkedFileFromArgs.ShouldDeleteFile ||
                 taskObj.LinkedFileFromArgs.ShouldMoveFileToQuarantine ||
                 taskObj.LinkedFileFromArgs.ShouldDisableExecute))
            {
                yield return new ThreatDecision(taskObj.LinkedFileFromArgs, risk, ScanObjectType.Malware);
            }

            // SHA1 неподписанных файлов, извлечённых из аргументов задачи (независимо от детекта)
            FileChecker.LogUnsignedSha1(taskObj.LinkedFileFromArgs);
        }

        FileThreatObject CreateFileObject(string path)
        {
            try
            {
                if (!File.Exists(path)) return null;
                var trust = WinTrust.GetInstance.VerifyEmbeddedSignature(path, true);
                var fileInfo = new FileInfo(path);
                var versionInfo = FileVersionInfo.GetVersionInfo(path);
                string originalName = versionInfo.OriginalFilename ?? string.Empty;
                string description = versionInfo.FileDescription ?? string.Empty;

                return new FileThreatObject(path, Path.GetFileName(path), fileInfo.Length, originalName, description, FileChecker.CalculateSHA1(path), trust);
            }
            catch
            {
                return null;
            }
        }

        string ExtractFilePathFromIfExist(string arguments)
        {
            Match match = IfExistPathRegex.Match(arguments);

            if (match.Success)
            {
                return match.Groups["filepath"].Value;
            }

            return null;
        }

        string ExtractPwshStartProcessTarget(string arguments)
        {
            string startProcessCmd = MSData.GetInstance.consts[MSKeys.StartProcessCmd];

            int idx = arguments.IndexOf(startProcessCmd, StringComparison.OrdinalIgnoreCase);
            if (idx < 0)
                return null;

            string tail = arguments.Substring(idx + startProcessCmd.Length);

            int argListIdx = tail.IndexOf(MSData.GetInstance.consts[MSKeys.ArgumentListArg], StringComparison.OrdinalIgnoreCase);
            if (argListIdx > 0)
                tail = tail.Substring(0, argListIdx);

            tail = Regex.Replace(tail,
                MSData.GetInstance.regexPatterns[MSKeys.StartProcessArgs],
                "",
                RegexOptions.IgnoreCase);

            var m = Regex.Match(tail, MSData.GetInstance.regexPatterns[MSKeys.ArgsSplit]);
            if (!m.Success)
                return null;

            return m.Value.Trim('"');
        }

        bool IsInSuspiciousLocation(string filePath)
        {
            if (string.IsNullOrEmpty(filePath)) return false;

            foreach (string dir in MSData.GetInstance.suspiciousUserDirs)
            {
                _token.ThrowIfCancellationRequested();

                if (!string.IsNullOrEmpty(dir) && filePath.IndexOf(dir, StringComparison.OrdinalIgnoreCase) >= 0)
                    return true;
            }

            return false;
        }

        bool IsSystemFileName(string filePath)
        {
            string fileName = Path.GetFileName(filePath);

            HashSet<string> sysFileNamesHashset = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            sysFileNamesHashset.Clear();

            foreach (string _fileName in MSData.GetInstance.SysFileName)
            {
                _token.ThrowIfCancellationRequested();

                if (!string.IsNullOrEmpty(_fileName))
                {
                    sysFileNamesHashset.Add(_fileName.Trim() + ".exe");
                }
            }

            return sysFileNamesHashset.Contains(fileName.ToLowerInvariant());

        }


        bool IsSuspiciousDirectoryNameWithClsid(string filePath)
        {
            string directory = Path.GetDirectoryName(filePath) ?? string.Empty;
            string directoryName = Path.GetFileName(directory) ?? string.Empty;

            if (!string.IsNullOrEmpty(directoryName) && directoryName.Contains(".{") && directoryName.EndsWith("}"))
            {
                if (Regex.IsMatch(directoryName, MSData.GetInstance.regexPatterns[MSKeys.ClsidDir], RegexOptions.IgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        bool HasGuidIdentifier(string filePath)
        {
            string dir = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir))
            {
                return Directory.EnumerateFiles(dir, "*", SearchOption.TopDirectoryOnly)
                    .Select(Path.GetFileNameWithoutExtension)
                    .Any(n => n != null && Guid.TryParse(n, out _));
            }
            return false;
        }

        List<string> SplitCommandLineArguments(string commandLine)
        {
            var args = new List<string>();
            var matches = Regex.Matches(commandLine, MSData.GetInstance.regexPatterns[MSKeys.ArgsSplit]);
            foreach (Match match in matches)
            {
                _token.ThrowIfCancellationRequested();

                args.Add(match.Value.Trim('"'));
            }
            return args;
        }

        string NormalizePath(string rawPath)
        {
            if (string.IsNullOrEmpty(rawPath))
            {
                return rawPath;
            }

            int driveLetterPos = rawPath.IndexOf(":\\");
            if (driveLetterPos > 0)
            {
                return rawPath.Substring(driveLetterPos - 1);
            }

            return rawPath;
        }

        bool IsRootTask(TaskThreatObject taskObj)
        {
            string path = taskObj.Info?.Path;
            return string.IsNullOrEmpty(path) || path.Trim() == "\\";
        }

        static bool IsSystemPrincipal(ScheduledTaskInfo info)
        {
            string userId = info?.PrincipalUserId;
            if (string.IsNullOrEmpty(userId))
                return false;

            userId = userId.Trim();
            return userId.Equals("S-1-5-18", StringComparison.OrdinalIgnoreCase) ||
                   userId.Equals("SYSTEM", StringComparison.OrdinalIgnoreCase) ||
                   userId.Equals(@"NT AUTHORITY\SYSTEM", StringComparison.OrdinalIgnoreCase) ||
                   userId.Equals("LocalSystem", StringComparison.OrdinalIgnoreCase);
        }

        static bool IsHighestRunLevel(ScheduledTaskInfo info)
        {
            return string.Equals(info?.PrincipalRunLevel?.Trim(), "HighestAvailable", StringComparison.OrdinalIgnoreCase);
        }

        static bool IsServiceAccountPrincipal(ScheduledTaskInfo info)
        {
            string userId = info?.PrincipalUserId;
            if (string.IsNullOrEmpty(userId))
                return false;

            userId = userId.Trim();
            return userId.Equals("S-1-5-19", StringComparison.OrdinalIgnoreCase) ||
                   userId.Equals("S-1-5-20", StringComparison.OrdinalIgnoreCase) ||
                   userId.Equals("LOCAL SERVICE", StringComparison.OrdinalIgnoreCase) ||
                   userId.Equals("NETWORK SERVICE", StringComparison.OrdinalIgnoreCase) ||
                   userId.Equals(@"NT AUTHORITY\LOCAL SERVICE", StringComparison.OrdinalIgnoreCase) ||
                   userId.Equals(@"NT AUTHORITY\NETWORK SERVICE", StringComparison.OrdinalIgnoreCase) ||
                   userId.StartsWith("S-1-5-80-", StringComparison.OrdinalIgnoreCase) ||
                   userId.StartsWith(@"NT SERVICE\", StringComparison.OrdinalIgnoreCase);
        }

        static string GetPrincipalLogText(ScheduledTaskInfo info)
        {
            string principal;
            if (IsSystemPrincipal(info))
                principal = "SYSTEM";
            else if (IsServiceAccountPrincipal(info))
                principal = "service";
            else if (!string.IsNullOrEmpty(info?.PrincipalUserId) || !string.IsNullOrEmpty(info?.PrincipalGroupId))
                principal = "user";
            else
                principal = "unknown";

            string runLevel = IsHighestRunLevel(info) ? "HighestAvailable" : "LeastPrivilege";
            return "principal=" + principal + ", runLevel=" + runLevel;
        }

        bool IsInSystemLocation(string filePath)
        {
            if (string.IsNullOrEmpty(filePath)) return true;

            string path = filePath.Replace('/', '\\');
            if (path.StartsWith(@"\\?\"))
                path = path.Substring(4);
            path = path.ToLowerInvariant();

            string windows = Environment.GetFolderPath(Environment.SpecialFolder.Windows)
                .Replace('/', '\\').TrimEnd('\\').ToLowerInvariant();

            foreach (string fragment in MSData.GetInstance.systemDirFragments)
            {
                _token.ThrowIfCancellationRequested();

                if (path.StartsWith(windows + fragment, StringComparison.Ordinal))
                    return true;
            }

            return false;
        }

        bool IsMasqueradedBinaryName(string fileName)
        {
            if (string.IsNullOrEmpty(fileName)) return false;

            if (_masqueradeNames == null)
            {
                lock (_masqueradeLock)
                {
                    if (_masqueradeNames == null)
                    {
                        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                        foreach (string name in MSData.GetInstance.SysFileName)
                        {
                            if (_token.IsCancellationRequested)
                                return false;

                            if (!string.IsNullOrEmpty(name))
                                names.Add(name.Trim());
                        }

                        foreach (string name in MSData.GetInstance.MasqueradeBinaryNames)
                        {
                            if (_token.IsCancellationRequested)
                                return false;

                            if (!string.IsNullOrEmpty(name))
                                names.Add(name.Trim());
                        }

                        _masqueradeNames = names;
                    }
                }
            }

            string stem = Path.GetFileNameWithoutExtension(fileName);
            return _masqueradeNames.Contains(stem);
        }

        void MarkFileForAction(FileThreatObject file)
        {
            if (file == null) return;

            if (MSData.GetInstance.IsKnownMaliciousPath(file.FilePath))
            {
                file.ShouldDeleteFile = true;
            }
            else if (!file.IsValidSignature)
            {
                file.ShouldMoveFileToQuarantine = true;
                file.AllowRebootDeleteOnQuarantineFailure = true;
            }
            // Если файл подписан — не трогаем его (это может быть системный файл)
        }

        string ExtractFirstAbsolutePath(string arguments)
        {
            if (string.IsNullOrEmpty(arguments))
                return null;

            Match match = Regex.Match(arguments, MSData.GetInstance.regexPatterns[MSKeys.AbsolutePath], RegexOptions.IgnoreCase);
            if (!match.Success)
                return null;

            return match.Value.Trim().TrimEnd('"', '\'', ' ');
        }

        void MarkFileFromArgsIfExists(string candidatePath, TaskThreatObject taskObj)
        {
            if (string.IsNullOrWhiteSpace(candidatePath) || taskObj == null)
                return;

            string expanded = Environment.ExpandEnvironmentVariables(candidatePath.Trim().Trim('"'));

            if (!File.Exists(expanded))
                return;

            FileThreatObject file = CreateFileObject(expanded);
            if (file == null)
                return;

            taskObj.LinkedFileFromArgs = file;
            MarkFileForAction(file);
        }

        bool IsSystemProfilePath(string rawPath)
        {
            if (string.IsNullOrWhiteSpace(rawPath))
                return false;

            string expanded = Environment.ExpandEnvironmentVariables(rawPath.Trim().Trim('"'));
            return expanded.IndexOf(@"\config\systemprofile\", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        string FindCachesScriptPath(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return null;

            string expanded = Environment.ExpandEnvironmentVariables(text);

            foreach (Match match in Regex.Matches(expanded, @"[A-Za-z]:\\[^""'<>|]*?\.ps1", RegexOptions.IgnoreCase))
            {
                string candidate = match.Value.Trim('"', '\'', ' ');
                int driveIndex = candidate.LastIndexOf(":\\", StringComparison.Ordinal);

                if (driveIndex > 0)
                    candidate = candidate.Substring(driveIndex - 1);

                candidate = candidate.Trim('"', '\'', ' ');

                if (Regex.IsMatch(candidate, MSData.GetInstance.regexPatterns[MSKeys.WinCaches], RegexOptions.IgnoreCase))
                    return candidate;
            }

            return null;
        }

        string FindPowerShellScriptPath(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return null;

            string expanded = Environment.ExpandEnvironmentVariables(text);

            foreach (Match match in Regex.Matches(expanded, @"[A-Za-z]:\\[^""'<>|]*?\.ps1", RegexOptions.IgnoreCase))
            {
                string candidate = match.Value.Trim('"', '\'', ' ');
                int driveIndex = candidate.LastIndexOf(":\\", StringComparison.Ordinal);

                if (driveIndex > 0)
                    candidate = candidate.Substring(driveIndex - 1);

                candidate = candidate.Trim('"', '\'', ' ');

                if (!string.IsNullOrEmpty(candidate))
                    return candidate;
            }

            return null;
        }

        FileThreatObject GetScriptFile(TaskThreatObject taskObj, string scriptPath)
        {
            if (taskObj.LinkedFile != null &&
                string.Equals(MSData.NormalizeKnownPath(taskObj.LinkedFile.FilePath),
                    MSData.NormalizeKnownPath(scriptPath), StringComparison.OrdinalIgnoreCase))
            {
                return taskObj.LinkedFile;
            }

            if (taskObj.LinkedFileFromArgs != null &&
                string.Equals(MSData.NormalizeKnownPath(taskObj.LinkedFileFromArgs.FilePath),
                    MSData.NormalizeKnownPath(scriptPath), StringComparison.OrdinalIgnoreCase))
            {
                return taskObj.LinkedFileFromArgs;
            }

            FileThreatObject scriptFile = CreateScriptFileObject(scriptPath);
            if (scriptFile != null)
                taskObj.LinkedFileFromArgs = scriptFile;

            return scriptFile;
        }

        FileThreatObject CreateScriptFileObject(string path)
        {
            try
            {
                var fileInfo = new FileInfo(path);
                return new FileThreatObject(
                    path,
                    Path.GetFileName(path),
                    fileInfo.Length,
                    "",
                    "",
                    FileChecker.CalculateSHA1(path),
                    WinVerifyTrustResult.FileNotSigned);
            }
            catch
            {
                return null;
            }
        }

        bool IsTempBinaryPath(string rawPath)
        {
            if (string.IsNullOrWhiteSpace(rawPath))
                return false;

            string raw = rawPath.Trim().Trim('"');

            if (MSData.ContainsAnyMarker(raw, MSData.GetInstance.markerSets[MSKeys.TempPathMarkers]))
            {
                return true;
            }

            string expanded = Environment.ExpandEnvironmentVariables(raw);
            if (string.IsNullOrEmpty(expanded))
                return false;

            string userTemp = Path.GetTempPath().TrimEnd('\\');
            if (userTemp.Length > 0 && expanded.StartsWith(userTemp, StringComparison.OrdinalIgnoreCase))
                return true;

            string windowsDir = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
            if (!string.IsNullOrEmpty(windowsDir))
            {
                string winTemp = Path.Combine(windowsDir, "Temp").TrimEnd('\\');
                if (expanded.StartsWith(winTemp, StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            return false;
        }
    }
}
