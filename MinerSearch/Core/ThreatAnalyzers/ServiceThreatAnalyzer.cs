using DBase;
using Microsoft.Win32;
using MSearch.Core.Managers;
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
using Win32Wrapper;

namespace MSearch.Core.ThreatAnalyzers
{
    public sealed class ServiceThreatAnalyzer : IThreatAnalyzer
    {
        public ThreatObjectKind Kind => ThreatObjectKind.Service;

        private readonly IFileContentAnalyzer _fileAnalyzer;

        public ServiceThreatAnalyzer(IFileContentAnalyzer fileAnalyzer)
        {
            _fileAnalyzer = fileAnalyzer;
        }

        private static bool _headerLogged = false;
        private static readonly object _headerLock = new object();
        private static HashSet<string> _knownUnsignedServiceDlls;
        private static readonly object _knownUnsignedServiceDllsLock = new object();
        private static HashSet<string> _masqueradeNames;
        private static readonly object _masqueradeLock = new object();

        private static readonly Regex EncodedCommandRegex = new Regex(
            MSData.GetInstance.regexPatterns[MSKeys.EncodedCommand],
            RegexOptions.Compiled);

        private static readonly Regex TempDirRegex = new Regex(
            MSData.GetInstance.regexPatterns[MSKeys.TempDirSegment],
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        private static readonly Regex WsclInTempRegex = new Regex(
            MSData.GetInstance.regexPatterns[MSKeys.WsclInTemp],
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        private static readonly Regex RandomServiceNameRegex = new Regex(
            MSData.GetInstance.regexPatterns[MSKeys.RandomServiceName],
            RegexOptions.Compiled);

        private static readonly Regex RandomProgramDataPathRegex = new Regex(
            MSData.GetInstance.regexPatterns[MSKeys.RandomProgramDataPath],
            RegexOptions.Compiled);

        private static readonly Regex FakeWindowsServiceDirRegex = new Regex(
            MSData.GetInstance.regexPatterns[MSKeys.FakeWindowsServiceDir],
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        private static readonly Regex ConnectedDevicesServicePathRegex = new Regex(
            MSData.GetInstance.regexPatterns[MSKeys.ConnectedDevicesServicePath],
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        private static readonly Regex SystemProfileTwServicePathRegex = new Regex(
            MSData.GetInstance.regexPatterns[MSKeys.SystemProfileTwServicePath],
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        private static readonly Regex AppDataServicePathRegex = new Regex(
            MSData.GetInstance.regexPatterns[MSKeys.AppDataServicePath],
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        public IEnumerable<ThreatDecision> Analyze(IThreatObject threat, CancellationToken token)
        {
            token.ThrowIfCancellationRequested();

            if (!_headerLogged)
            {
                lock (_headerLock)
                {
                    if (!_headerLogged)
                    {
                        AppConfig.GetInstance.LL.LogHeadMessage("_ScanServices");
                        _headerLogged = true;
                    }
                }
            }

            var svc = threat as ServiceThreatObject;
            if (svc == null) yield break;

            Logger.WriteLog("------------", ConsoleColor.White, true, true);
            AppConfig.GetInstance.LL.LogMessage("[.]", "_ServiceName", svc.ServiceName, ConsoleColor.White);
            AppConfig.GetInstance.LL.LogMessage("[.]", "_Just_Service", svc.ServicePathWithArgs, ConsoleColor.White);
            AppConfig.GetInstance.LL.LogMessage("[.]", "_State", svc.Status.ToString(), ConsoleColor.White);



            if (svc.LinkedServiceFile != null && svc.LinkedServiceFile.FileSize > 0)
            {
                AppConfig.GetInstance.LL.LogMessage("[.]", "_FileSize", FileChecker.GetFileSize(svc.LinkedServiceFile.FileSize), ConsoleColor.White);
            }

            FileChecker.LogUnsignedSha1(svc.LinkedServiceFile);

            string[] specialScan = { MSData.GetInstance.consts[MSKeys.TermServiceName] };
            foreach (string name in specialScan)
            {
                token.ThrowIfCancellationRequested();

                if (svc.ServiceName.Equals(name, StringComparison.OrdinalIgnoreCase))
                {
                    var decision = CheckTermServiceSpecial(svc);
                    if (decision != null)
                        yield return decision;
                    yield break;
                }
            }

            if (svc.StartMode == NativeServiceController.ServiceStartMode.Disabled &&
                svc.LinkedServiceFile != null && svc.LinkedServiceFile.IsValidSignature)
            {
                Logger.WriteLog($"\t[OK]", Logger.success, true, true);
                yield break;
            }

            int risk = 0;
            bool isMalicious = false;
            bool forceQuarantineService = false;

            string servicePathWithArgs = svc.ServicePathWithArgs;
            string normalized = servicePathWithArgs.ToLowerInvariant();
            normalized = normalized.Replace("^|", "|").Replace("\\\"", "\"").Replace("'", "");

            bool hasDownloadExec =
                MSData.ContainsAnyMarker(normalized, MSData.GetInstance.markerSets[MSKeys.ExecCallMarkers]) &&
                MSData.ContainsAnyMarker(normalized, MSData.GetInstance.markerSets[MSKeys.DownloadCallMarkers]) &&
                Regex.IsMatch(normalized, MSData.GetInstance.regexPatterns[MSKeys.Url]);

            bool hasFilelessPersistence = MSData.ContainsAnyMarker(normalized, MSData.GetInstance.markerSets[MSKeys.FilelessMarkers]);

            bool hasMaliciousPattern = normalized.Contains(MSData.GetInstance.consts[MSKeys.ServiceGuestPattern]);

            // Реальный SACL-блок + подозрительный путь
            bool hasSddlBlocking = svc.SCMUnavailable &&
                                   (normalized.Contains(MSData.GetInstance.consts[MSKeys.ServiceCmdStart]) ||
                                    normalized.StartsWith(MSData.GetInstance.consts[MSKeys.SddlBlockPath], StringComparison.OrdinalIgnoreCase));

            bool hasEncodedCommand = IsEncodedCommandLaunch(normalized);

            bool hasSuspiciousImagePath = IsSuspiciousServiceImagePath(svc);

            // mshta в ImagePath
            bool hasMshtaLauncher = normalized.Contains(MSData.GetInstance.SysFileName[39]);

            bool hasKnownMaliciousPath =
                MSData.GetInstance.IsKnownMaliciousPath(svc.ServicePath) ||
                MSData.GetInstance.ContainsKnownMaliciousDir(servicePathWithArgs) ||
                MSData.GetInstance.IsUnderKnownMaliciousDir(svc.ServicePath);

            string candidateServicePath = GetNormalizedServicePath(svc);
            bool hasHardMaliciousServicePath = IsHardMaliciousServicePath(candidateServicePath) && IsUnsignedOrMissingServiceFile(svc);
            bool hasRandomProgramDataService = IsRandomProgramDataService(svc, candidateServicePath);
            bool hasMasqueradeServiceBinary = !hasSuspiciousImagePath && !hasKnownMaliciousPath &&
                                              IsMasqueradeServiceBinary(svc, candidateServicePath);

            if (hasSddlBlocking)
            {
                AppConfig.GetInstance.LL.LogWarnMediumMessage("_ServiceSCMUnavailable", svc.ServiceName);
            }

            if (hasDownloadExec || hasFilelessPersistence)
            {
                AppConfig.GetInstance.LL.LogCautionMessage("_Found", $"{svc.ServiceName} {svc.ServicePath}");
                risk += 3;
                isMalicious = true;
            }

            if (hasMaliciousPattern)
            {
                AppConfig.GetInstance.LL.LogCautionMessage("_Found", $"{svc.ServiceName} {svc.ServicePath}");
                risk += 3;
                isMalicious = true;
            }

            if (hasEncodedCommand)
            {
                AppConfig.GetInstance.LL.LogCautionMessage("_ServiceEncodedCommand", $"{svc.ServiceName} {svc.ServicePath}");
                risk += 3;
                isMalicious = true;
            }

            if (hasMshtaLauncher)
            {
                AppConfig.GetInstance.LL.LogCautionMessage("_ServiceMshtaLauncher", $"{svc.ServiceName} {svc.ServicePath}");
                risk += 3;
                isMalicious = true;
            }

            if (hasKnownMaliciousPath)
            {
                AppConfig.GetInstance.LL.LogCautionMessage("_Found", $"{svc.ServiceName} {svc.ServicePath}");
                risk += 3;
                isMalicious = true;

                if (svc.LinkedServiceFile != null)
                {
                    MarkFileForAction(svc.LinkedServiceFile);
                }
            }

            if (hasHardMaliciousServicePath || hasRandomProgramDataService || hasMasqueradeServiceBinary)
            {
                AppConfig.GetInstance.LL.LogCautionMessage("_Found", $"{svc.ServiceName} {svc.ServicePath}");
                risk += 3;
                isMalicious = true;

                if (svc.LinkedServiceFile != null)
                {
                    svc.LinkedServiceFile.AnalysisResult = FileContentAnalysisResult.Malicious();
                    MarkFileForAction(svc.LinkedServiceFile);
                }
            }

            if (hasSuspiciousImagePath)
            {
                AppConfig.GetInstance.LL.LogCautionMessage("_ServiceSuspiciousImagePath", $"{svc.ServiceName} {svc.ServicePath}");
                if (svc.LinkedServiceFile == null)
                {
                    risk += 2;
                    forceQuarantineService = true;
                }
                else
                {
                    risk += 3;
                    isMalicious = true;
                    svc.LinkedServiceFile.ShouldDisableExecute = true;
                    svc.LinkedServiceFile.ShouldDeleteFile = true;
                }
            }

            if (hasSddlBlocking)
            {
                AppConfig.GetInstance.LL.LogCautionMessage("_Found", $"{svc.ServiceName} {svc.ServicePath}");
                risk += 3;
                isMalicious = true;
            }

            if (hasSddlBlocking && svc.HasInSafeMode)
            {
                svc.ShouldRemoveFromSafeMode = true;
            }

            bool hasMaliciousSddl = false;
            try
            {
                string currentSddl = ServiceHelper.GetServiceSddl(svc.ServiceName);
                if (!string.IsNullOrEmpty(currentSddl))
                {
                    Regex sddlDenyRegex = new Regex(MSData.GetInstance.regexPatterns[MSKeys.SddlDenyAce], RegexOptions.IgnoreCase);
                    hasMaliciousSddl = sddlDenyRegex.IsMatch(currentSddl.Replace(" ", "").ToUpperInvariant());
                }
            }
            catch { }

            if (hasMaliciousSddl && (HasSuspiciousSddlImage(svc, normalized) || hasKnownMaliciousPath))
            {
                AppConfig.GetInstance.LL.LogCautionMessage("_Found", $"{svc.ServiceName} {svc.ServicePath}");
                risk += 3;
                isMalicious = true;
            }
            else if (hasMaliciousSddl)
            {
                AppConfig.GetInstance.LL.LogWarnMessage("_ServiceSuspiciousSddl", svc.ServiceName);
            }

            if (svc.LinkedServiceFile != null)
            {
                var fileResult = _fileAnalyzer.Analyze(svc.LinkedServiceFile, false);

                if (fileResult.IsMalicious)
                {
                    risk += 3;
                    isMalicious = true;
                    svc.LinkedServiceFile.AnalysisResult = FileContentAnalysisResult.Malicious();
                    MarkFileForAction(svc.LinkedServiceFile);
                }
                else
                {
                    if (!svc.LinkedServiceFile.IsValidSignature)
                    {
                        SfxTrustLevel sfxLevel = FileChecker.GetSfxTrustLevel(svc.LinkedServiceFile.FilePath);
                        if (sfxLevel == SfxTrustLevel.Unsigned || sfxLevel == SfxTrustLevel.BadCert)
                        {
                            AppConfig.GetInstance.LL.LogWarnMediumMessage("_sfxArchive", svc.LinkedServiceFile.FilePath);
                            risk += 1;
                            svc.LinkedServiceFile.AnalysisResult = FileContentAnalysisResult.Suspicious();
                        }
                    }

                    if (!hasRandomProgramDataService &&
                        !svc.LinkedServiceFile.IsValidSignature &&
                        svc.LinkedServiceFile.TrustResult != WinVerifyTrustResult.Error &&
                        svc.LinkedServiceFile.FileSize >= svc.LinkedServiceFile.MAX_FILE_SIZE)
                    {
                        AppConfig.GetInstance.LL.LogWarnMessage("_SuspiciousFileSize",
                            $"{svc.ServiceName} | {FileChecker.GetFileSize(svc.LinkedServiceFile.FileSize)}");

                        risk += 3;
                        isMalicious = true;
                        svc.LinkedServiceFile.AnalysisResult = FileContentAnalysisResult.Malicious();
                        MarkFileForAction(svc.LinkedServiceFile);
                    }
                }
            }

            // DLL Hijacking: sideloadable DLL без подписи
            if (!string.IsNullOrEmpty(svc.ServicePath) && File.Exists(svc.ServicePath))
            {
                string serviceDir = Path.GetDirectoryName(svc.ServicePath);
                if (Directory.Exists(serviceDir))
                {
                    foreach (string dll in Directory.EnumerateFiles(serviceDir, "*.dll"))
                    {
                        token.ThrowIfCancellationRequested();

                        string dllName = Path.GetFileName(dll);
                        if (MSData.GetInstance.sideloadableDlls.Any(s => dllName.IndexOf(s, StringComparison.OrdinalIgnoreCase) >= 0))
                        {
                            var dllSignature = WinTrust.GetInstance.VerifyEmbeddedSignature(dll, true);
                            if (dllSignature != WinVerifyTrustResult.Success)
                            {
                                AppConfig.GetInstance.LL.LogCautionMessage("_Found",
                                    AppConfig.GetInstance.LL.GetLocalizedString("_ValidServiceDLLHijacking")
                                        .Replace("#SERVICENAME#", svc.ServiceName)
                                        .Replace("#DLLNAME#", dllName));

                                svc.LinkedServiceDll = CreateFileObject(dll, dllSignature);
                                if (svc.LinkedServiceDll != null)
                                {
                                    svc.LinkedServiceDll.ShouldDisableExecute = true;
                                    svc.LinkedServiceDll.ShouldMoveFileToQuarantine = true;
                                }

                                risk += 3;
                                isMalicious = true;
                                break;
                            }
                        }
                    }
                }
            }

            CheckServiceDll(svc, ref risk, ref isMalicious);

            if (risk == 0)
            {
                Logger.WriteLog($"\t[OK]", Logger.success, true, true);
                yield break;
            }

            ScanObjectType objType = isMalicious ? ScanObjectType.Malware : ScanObjectType.Suspicious;

            svc.ShouldDisableService = true;

            if (svc.HasUnsignedServiceDll || forceQuarantineService)
            {
                svc.ShouldQuarantineService = true;
                svc.ShouldStopService = true;
            }
            else if (isMalicious)
            {
                svc.ShouldStopService = true;
                svc.ShouldDeleteService = true;
                // SDDL есть только у службы, известной SCM: для registry-only ключа сбрасывать нечего
                svc.ShouldResetSddl = (svc.SCMUnavailable && svc.ScmKnowsService) || hasMaliciousSddl;
            }

            // LinkedServiceFile уже залогирован в шапке службы; здесь остаётся ServiceDll,
            // который становится известен только в ходе анализа
            FileChecker.LogUnsignedSha1(svc.LinkedServiceDll);
            yield return new ThreatDecision(svc, risk, objType);

            if (svc.LinkedServiceFile != null &&
                (svc.LinkedServiceFile.ShouldDeleteFile ||
                 svc.LinkedServiceFile.ShouldMoveFileToQuarantine ||
                 svc.LinkedServiceFile.ShouldDisableExecute))
            {
                yield return new ThreatDecision(svc.LinkedServiceFile, risk, objType);
            }

            if (svc.LinkedServiceDll != null &&
                (svc.LinkedServiceDll.ShouldDeleteFile ||
                 svc.LinkedServiceDll.ShouldMoveFileToQuarantine ||
                 svc.LinkedServiceDll.ShouldDisableExecute))
            {
                yield return new ThreatDecision(svc.LinkedServiceDll, risk, objType);
            }
        }

        private static bool IsEncodedCommandLaunch(string normalizedServicePathWithArgs)
        {
            if (string.IsNullOrEmpty(normalizedServicePathWithArgs)) return false;

            bool hasShell = MSData.ContainsAnyMarker(normalizedServicePathWithArgs, MSData.GetInstance.markerSets[MSKeys.ShellWrapperMarkers]);
            if (!hasShell) return false;

            return EncodedCommandRegex.IsMatch(normalizedServicePathWithArgs);
        }

        private static string GetNormalizedServicePath(ServiceThreatObject svc)
        {
            string raw = svc.ServicePath;
            if (string.IsNullOrEmpty(raw))
                raw = GetRawImagePathToken(svc);
            if (string.IsNullOrEmpty(raw))
                return string.Empty;

            string path = Environment.ExpandEnvironmentVariables(raw.Trim().Trim('"'));
            if (IsNtOrRawDrivePath(path))
                path = StripNtPrefix(path);

            return path.Replace('/', '\\');
        }

        private static bool IsUnsignedOrMissingServiceFile(ServiceThreatObject svc)
        {
            if (svc.LinkedServiceFile == null)
                return true;

            return !svc.LinkedServiceFile.IsValidSignature &&
                   svc.LinkedServiceFile.TrustResult != WinVerifyTrustResult.Error;
        }

        private static bool IsHardMaliciousServicePath(string candidate)
        {
            if (string.IsNullOrEmpty(candidate))
                return false;

            return FakeWindowsServiceDirRegex.IsMatch(candidate) ||
                   ConnectedDevicesServicePathRegex.IsMatch(candidate) ||
                   SystemProfileTwServicePathRegex.IsMatch(candidate);
        }

        private static bool IsRandomProgramDataService(ServiceThreatObject svc, string candidate)
        {
            if (string.IsNullOrEmpty(candidate))
                return false;

            return RandomServiceNameRegex.IsMatch(svc.ServiceName) &&
                   RandomProgramDataPathRegex.IsMatch(candidate) &&
                   IsUnsignedOrMissingServiceFile(svc);
        }

        private static bool IsMasqueradeServiceBinary(ServiceThreatObject svc, string candidate)
        {
            if (string.IsNullOrEmpty(candidate) ||
                svc.LinkedServiceFile == null ||
                !AppDataServicePathRegex.IsMatch(candidate) ||
                !IsUnsignedOrMissingServiceFile(svc))
            {
                return false;
            }

            string fileName = Path.GetFileName(candidate);
            if (string.IsNullOrEmpty(fileName))
                return false;

            string stem = Path.GetFileNameWithoutExtension(fileName);
            if (!string.Equals(svc.ServiceName, stem, StringComparison.OrdinalIgnoreCase))
                return false;

            return IsMasqueradeBinaryName(fileName) || FileChecker.IsUpxPacked(candidate);
        }

        private static bool IsMasqueradeBinaryName(string fileName)
        {
            if (string.IsNullOrEmpty(fileName))
                return false;

            if (_masqueradeNames == null)
            {
                lock (_masqueradeLock)
                {
                    if (_masqueradeNames == null)
                    {
                        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                        AddMasqueradeNames(names, MSData.GetInstance.SysFileName);
                        AddMasqueradeNames(names, MSData.GetInstance.MasqueradeBinaryNames);
                        _masqueradeNames = names;
                    }
                }
            }

            string stem = Path.GetFileNameWithoutExtension(fileName);
            return _masqueradeNames.Contains(stem) || _masqueradeNames.Contains(fileName);
        }

        private static void AddMasqueradeNames(HashSet<string> target, string[] source)
        {
            if (source == null)
                return;

            foreach (string name in source)
            {
                if (string.IsNullOrEmpty(name))
                    continue;

                string trimmed = name.Trim();
                if (trimmed.Length == 0)
                    continue;

                target.Add(trimmed);
                string stem = Path.GetFileNameWithoutExtension(trimmed);
                if (!string.IsNullOrEmpty(stem))
                    target.Add(stem);
            }
        }

        private static bool IsSuspiciousServiceImagePath(ServiceThreatObject svc)
        {
            if (CheckSuspiciousImagePathCandidate(svc, svc.ServicePath)) return true;

            string raw = GetRawImagePathToken(svc);
            if (!string.IsNullOrEmpty(raw) &&
                !string.Equals(raw, svc.ServicePath, StringComparison.OrdinalIgnoreCase))
            {
                return CheckSuspiciousImagePathCandidate(svc, raw);
            }

            return false;
        }

        private static bool CheckSuspiciousImagePathCandidate(ServiceThreatObject svc, string candidate)
        {
            if (string.IsNullOrEmpty(candidate)) return false;

            candidate = candidate.Trim().Trim('"').Replace('/', '\\');
            if (IsNtOrRawDrivePath(candidate))
                candidate = StripNtPrefix(candidate);

            if (WsclInTempRegex.IsMatch(candidate))
                return true;

            if (!TempDirRegex.IsMatch(candidate))
                return false;

            string extension = Path.GetExtension(candidate);
            if (extension.Equals(".tmp", StringComparison.OrdinalIgnoreCase) ||
                extension.Equals(".log", StringComparison.OrdinalIgnoreCase))
                return true;

            string fileStem = Path.GetFileNameWithoutExtension(candidate);
            if (!string.Equals(fileStem, svc.ServiceName, StringComparison.OrdinalIgnoreCase))
                return false;

            return !HasValidSignature(candidate);
        }

        private static bool HasValidSignature(string path)
        {
            try
            {
                if (string.IsNullOrEmpty(path) || !File.Exists(path))
                    return false;

                var trust = WinTrust.GetInstance.VerifyEmbeddedSignature(path);
                return trust == WinVerifyTrustResult.Success ||
                       trust == WinVerifyTrustResult.SubjectCertExpired;
            }
            catch
            {
                return false;
            }
        }

        private static string StripNtPrefix(string path)
        {
            if (string.IsNullOrEmpty(path)) return path;

            if (path.StartsWith(@"\\?\", StringComparison.Ordinal)) return path.Substring(4);
            if (path.StartsWith(@"\??\", StringComparison.Ordinal)) return path.Substring(4);
            if (path.StartsWith(@"\\.\", StringComparison.Ordinal)) return path.Substring(4);
            if (path.StartsWith(@"\\", StringComparison.Ordinal)) return path.Substring(2);

            return path;
        }

        private static bool IsNtOrRawDrivePath(string path)
        {
            if (string.IsNullOrEmpty(path)) return false;

            int i = 0;
            if (path.StartsWith(@"\\?\", StringComparison.Ordinal)) i = 4;
            else if (path.StartsWith(@"\??\", StringComparison.Ordinal)) i = 4;
            else if (path.StartsWith(@"\\.\", StringComparison.Ordinal)) i = 4;
            else if (path.StartsWith(@"\\", StringComparison.Ordinal)) i = 2;

            return path.Length > i + 1 && char.IsLetter(path[i]) && path[i + 1] == ':';
        }

        private static string GetRawImagePathToken(ServiceThreatObject svc)
        {
            string raw = svc.ServicePathWithArgs;
            if (string.IsNullOrEmpty(raw)) return null;

            raw = Environment.ExpandEnvironmentVariables(raw.Trim());

            if (raw.StartsWith("\""))
            {
                int closingQuote = raw.IndexOf('"', 1);
                if (closingQuote > 0)
                    return raw.Substring(1, closingQuote - 1);
            }

            int space = raw.IndexOf(' ');
            return space > 0 ? raw.Substring(0, space) : raw;
        }

        private static bool HasSuspiciousSddlImage(ServiceThreatObject svc, string normalized)
        {
            string rawPath = svc.ServicePathWithArgs ?? string.Empty;
            string imageToken = GetRawImagePathToken(svc);

            if (!string.IsNullOrEmpty(imageToken) && HasNtNamespacePrefix(imageToken))
                return true;

            if (rawPath.IndexOf(@"..\", StringComparison.OrdinalIgnoreCase) >= 0)
                return true;

            return !string.IsNullOrEmpty(normalized) &&
                   normalized.Contains(MSData.GetInstance.consts[MSKeys.ServiceCmdStart]);
        }

        private static bool HasNtNamespacePrefix(string path)
        {
            return path.StartsWith(@"\\?\", StringComparison.Ordinal) ||
                   path.StartsWith(@"\??\", StringComparison.Ordinal) ||
                   path.StartsWith(@"\\.\", StringComparison.Ordinal);
        }

        private static bool IsKnownUnsignedServiceDll(string serviceDll)
        {
            if (_knownUnsignedServiceDlls == null)
            {
                lock (_knownUnsignedServiceDllsLock)
                {
                    if (_knownUnsignedServiceDlls == null)
                    {
                        _knownUnsignedServiceDlls = new HashSet<string>(
                            MSData.GetInstance.legitServiceDllHashes,
                            StringComparer.OrdinalIgnoreCase);
                    }
                }
            }

            string hash = FileChecker.CalculateSHA256(serviceDll);
            return hash != "N/A" && _knownUnsignedServiceDlls.Contains(hash);
        }

        private void CheckServiceDll(ServiceThreatObject svc, ref int risk, ref bool isMalicious)
        {
            string registryPath = MSData.GetInstance.queries["ServicesBase"];

            using (RegistryKey servicesKey = Registry.LocalMachine.OpenSubKey(registryPath))
            {
                if (servicesKey == null) return;

                using (RegistryKey serviceKey = servicesKey.OpenSubKey(svc.ServiceName + "\\" + MSData.GetInstance.regValueNames[MSKeys.Parameters]))
                {
                    if (serviceKey == null) return;

                    object serviceDllValue = serviceKey.GetValue(MSData.GetInstance.regValueNames[MSKeys.ServiceDll]);
                    if (serviceDllValue == null) return;

                    string serviceDll = Environment.ExpandEnvironmentVariables(serviceDllValue.ToString());
                    Logger.WriteLog($"[.] ServiceDll: {serviceDll}", ConsoleColor.White);

                    if (!File.Exists(serviceDll))
                    {
                        AppConfig.GetInstance.LL.LogWarnMessage("_FileIsNotFound", serviceDll);
                        return;
                    }

                    var dllSignature = WinTrust.GetInstance.VerifyEmbeddedSignature(serviceDll, true);
                    if (dllSignature != WinVerifyTrustResult.Success &&
                        dllSignature != WinVerifyTrustResult.SubjectCertExpired &&
                        dllSignature != WinVerifyTrustResult.Error)
                    {
                        if (IsKnownUnsignedServiceDll(serviceDll))
                            return;

                        AppConfig.GetInstance.LL.LogCautionMessage("_Found", $"{svc.ServiceName} {serviceDll}");

                        svc.HasUnsignedServiceDll = true;
                        svc.LinkedServiceDll = CreateFileObject(serviceDll, dllSignature);
                        if (svc.LinkedServiceDll != null)
                        {
                            svc.LinkedServiceDll.ShouldDisableExecute = true;
                            svc.LinkedServiceDll.ShouldMoveFileToQuarantine = true;
                        }

                        risk += 3;
                        isMalicious = true;
                    }
                }
            }
        }

        private ThreatDecision CheckTermServiceSpecial(ServiceThreatObject svc)
        {
            if (MSData.GetInstance.queries == null) return null;

            if (!MSData.GetInstance.queries.ContainsKey("TermServiceParameters") || !MSData.GetInstance.queries.ContainsKey("TermsrvDll"))
                return null;

            string registryPath = MSData.GetInstance.queries["TermServiceParameters"];
            string desiredValue = MSData.GetInstance.queries["TermsrvDll"];
            string paramName = MSData.GetInstance.regValueNames[MSKeys.ServiceDll];

            try
            {
                using (var regkey = Registry.LocalMachine.OpenSubKey(registryPath, true))
                {
                    if (regkey != null)
                    {
                        string currentValue = (string)regkey.GetValue(paramName);
                        if (currentValue != null)
                        {
                            string expandedDesired = Environment.ExpandEnvironmentVariables(desiredValue);
                            if (!string.Equals(currentValue, expandedDesired, StringComparison.OrdinalIgnoreCase))
                            {
                                AppConfig.GetInstance.LL.LogWarnMessage("_TermServiceInvalidPath", currentValue);

                                if (ThreatManager.IsJohnPatternsFound())
                                {
                                    svc.ShouldStopService = true;
                                    svc.ShouldRestoreServiceDll = true;
                                    AppConfig.GetInstance.LL.LogSuccessMessage("_ServiceMarkedForRestore");

                                    return new ThreatDecision(svc, 3, ScanObjectType.Infected);
                                }
                                else
                                {
                                    return new ThreatDecision(svc, 1, ScanObjectType.Suspicious);
                                }
                            }
                        }
                    }
                    else
                    {
                        AppConfig.GetInstance.LL.LogWarnMediumMessage("_ServiceNotInstalled", MSData.GetInstance.consts[MSKeys.TermServiceName]);
                    }
                }
            }
            catch (Exception ex)
            {
                AppConfig.GetInstance.LL.LogErrorMessage("_Error", ex);
            }

            return null;
        }

        private FileThreatObject CreateFileObject(string path, WinVerifyTrustResult? trustResult = null)
        {
            try
            {
                if (!File.Exists(path)) return null;

                var trust = trustResult ?? WinTrust.GetInstance.VerifyEmbeddedSignature(path, true);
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

        private void MarkFileForAction(FileThreatObject file)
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
        }
    }
}
