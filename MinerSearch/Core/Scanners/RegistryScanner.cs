using DBase;
using Microsoft.Win32;
using MSearch.Core.Managers;
using MSearch.Core.ThreatObjects;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Security;
using System.Security.Principal;
using System.Text;
using System.Threading;

namespace MSearch.Core.Scanners
{
    public class RegistryScanner : IThreatScanner
    {
        private CancellationToken _token;

        public IEnumerable<IThreatObject> Scan(CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            _token = token;

            const string HKLM = "HKEY_LOCAL_MACHINE";
            const string HKCU = "HKEY_CURRENT_USER";

            List<IThreatObject> results = new List<IThreatObject>();
            var msData = MSData.GetInstance;

            // --- 1. DisallowRun (HKCU) ---
            CollectKeyAndValues(results, HKCU, msData.queries["ExplorerDisallowRun"], sectionName: "DisallowRun");

            // --- 2. Appinit_dlls (HKLM) ---
            CollectKeyAndValues(results, HKLM, msData.queries["WindowsNT_CurrentVersion_Windows"], sectionName: "AppInitDLL");

            // --- 3. IFEO и WOW6432_IFEO (HKLM) ---
            // IFEO — shared-ключ WOW64: 64-bit и WOW6432Node пути указывают на одно хранилище.
            // Собираем имена 64-битного прохода и пропускаем их во втором, чтобы не дублировать угрозы.
            var ifeo64Names = GetSubKeyNames(HKLM, msData.queries["IFEO"]);
            CollectSubkeysAndTheirValues(results, HKLM, msData.queries["IFEO"], "IFEO");
            CollectSubkeysAndTheirValues(results, HKLM, msData.queries["Wow6432Node_IFEO"], "IFEO WOW6432", ifeo64Names);

            // --- 4. SilentProcessExit (HKLM) ---
            CollectSubkeysAndTheirValues(results, HKLM, msData.queries["SilentProcessExit"], "Silent_Exit_Process");

            // --- 5. Autorun (HKLM, HKCU, WOW6432) ---
            CollectKeyAndValues(results, HKLM, msData.queries["StartupRun"], attachFiles: true, sectionName: "HKLM Autorun");
            CollectKeyAndValues(results, HKCU, msData.queries["StartupRun"], attachFiles: true, sectionName: "HKCU Autorun");
            CollectKeyAndValues(results, HKLM, msData.queries["Wow6432Node_StartupRun"], attachFiles: true, sectionName: "Wow64Node Autorun");

            // --- 6. Winlogon System settings (HKLM) ---
            CollectKeyAndValues(results, HKLM, msData.queries["WindowsNT_CurrentVersion_Winlogon"], sectionName: "HKLM System settings");

            // --- 7. System policies (HKCU) ---
            CollectKeyAndValues(results, HKCU, msData.queries["SystemPolicies"], sectionName: "HKCU System policies");

            // --- 8. Tekt0nit (RMS) (HKCU) ---
            CollectKeyAndValues(results, HKCU, msData.queries["Tekt0nitParameters"], sectionName: "TektonIT");

            // --- 9. Lsa Authentication Packages (HKLM) ---
            CollectKeyAndValues(results, HKLM, msData.queries["LsaAuthenticationPackages"], sectionName: "LSA Authentication Packages");

            // --- 10. Applocker (HKLM) ---
            CollectSubkeysOnly(results, HKLM, msData.queries["appl0cker"], "Applocker");

            // --- 11. Windows Defender Exclusions (HKLM - Local и Policies) ---
            string[] wdBaseKeys = { msData.queries["WDExclusionsLocal"], msData.queries["WDExclusionsPolicies"] };
            string[] wdSubKeys = {
                msData.regValueNames[MSKeys.DefenderPaths],
                msData.regValueNames[MSKeys.DefenderProcesses],
                msData.regValueNames[MSKeys.DefenderExtensions]
            };

            foreach (string wdBaseKey in wdBaseKeys)
            {
                foreach (string subKey in wdSubKeys)
                {
                    CollectKeyAndValues(results, HKLM, $@"{wdBaseKey}\{subKey}", sectionName: $"WindowsDefender ({subKey})");
                }
            }

            // --- 12. App Paths (HKLM) ---
            CollectSubkeysAndSpecifiedValue(results, HKLM, msData.queries["AppPaths"], "App Paths");

            // --- 13. Custom CLSIDs (пользовательские COM-обработчики, HKCU + HKU) ---
            var clsidLinkedFileCache = new Dictionary<string, FileThreatObject>(StringComparer.OrdinalIgnoreCase);
            CollectHkuClsidHandlers(results, clsidLinkedFileCache);

            // --- 14. Custom CLSIDs (общие COM-обработчики, HKLM) ---
            CollectHklmClsidHandlers(results, clsidLinkedFileCache);

            // --- 15. Known malicious registry entries ---
            CollectKnownMaliciousRegistry(results, msData);

            return results;
        }


        RegistryKey GetBaseHive(string hiveName)
        {
            return hiveName == "HKEY_LOCAL_MACHINE" ? Registry.LocalMachine : Registry.CurrentUser;
        }

        FileThreatObject TryExtractLinkedFile(string commandLine, bool showUnsigned = true)
        {
            if (string.IsNullOrEmpty(commandLine)) return null;

            try
            {
                string path = FileSystemManager.ExtractExecutableFromCommand(commandLine);
                if (string.IsNullOrEmpty(path) || !File.Exists(path) || FileSystemManager.IsAppExecutionAlias(path))
                {
                    return null;
                }

                WinVerifyTrustResult trustResult = WinTrust.GetInstance.VerifyEmbeddedSignature(path, showUnsigned);
                long fileSize = new FileInfo(path).Length;

                var fileInfo = FileVersionInfo.GetVersionInfo(path);
                string fileDescription = fileInfo.FileDescription;
                string fileOriginalName = fileInfo.OriginalFilename;

                string hash = trustResult != WinVerifyTrustResult.Success ? FileChecker.CalculateSHA1(path) : "";
                return new FileThreatObject(path, Path.GetFileName(path), fileSize, fileOriginalName, fileDescription, hash, trustResult);
            }
            catch (ArgumentException)
            {
            }
            catch (Exception)
            {
            }
            return null;
        }

        void CollectKeyAndValues(List<IThreatObject> results, string hive, string keyPath, bool attachFiles = false, string sectionName = null)
        {
            if (_token.IsCancellationRequested)
                return;

            RegistryKey baseReg = GetBaseHive(hive);
            try
            {
                using (RegistryKey key = baseReg.OpenSubKey(keyPath))
                {
                    if (key != null)
                    {
                        var regObj = new RegistryThreatObject(hive, keyPath, RegistryNodeType.Key, null, null, RegistryValueKind.Unknown, false, null)
                        {
                            SectionName = sectionName
                        };
                        results.Add(regObj);

                        if (ScanActivity.HasSubscribers)
                            ScanActivity.Report(hive + "\\" + keyPath);

                        foreach (string valName in key.GetValueNames())
                        {
                            if (_token.IsCancellationRequested)
                                return;

                            if (ScanActivity.HasSubscribers)
                                ScanActivity.Report(hive + "\\" + keyPath + "\\" + valName);

                            object rawValue = key.GetValue(valName);
                            if (rawValue != null)
                            {
                                RegistryValueKind kind = key.GetValueKind(valName);
                                string stringVal = rawValue.ToString();
                                FileThreatObject linkedFile = attachFiles ? TryExtractLinkedFile(stringVal) : null;
                                var valRegObj = new RegistryThreatObject(hive, keyPath, RegistryNodeType.Value, valName, stringVal, kind, false, linkedFile)
                                {
                                    SectionName = sectionName
                                };
                                
                                // Для MULTI_SZ заполняем массив элементов
                                if (kind == RegistryValueKind.MultiString && rawValue is string[] arr)
                                {
                                    valRegObj.ValueDataArray = arr;
                                }
                                
                                results.Add(valRegObj);
                            }
                        }

                        foreach (string subKeyName in key.GetSubKeyNames())
                        {
                            if (_token.IsCancellationRequested)
                                return;

                            var subRegObj = new RegistryThreatObject(hive, $@"{keyPath}\{subKeyName}", RegistryNodeType.Key, null, null, RegistryValueKind.Unknown, false, null)
                            {
                                SectionName = sectionName
                            };
                            results.Add(subRegObj);
                        }
                    }
                }
            }
            catch (SecurityException se)
            {
                AppConfig.GetInstance.LL.LogErrorMessage("_AccessDenied", se, $"{hive}\\{keyPath}");
                var regObj = new RegistryThreatObject(hive, keyPath, RegistryNodeType.Key, null, null, RegistryValueKind.Unknown, true, null)
                {
                    SectionName = sectionName
                };
                results.Add(regObj);
            }
            catch (Exception) { /* Игнорируем недоступные/сломанные пути */ }
        }

        /// <summary>
        /// Immediate subkey names (for deduplicating shared WOW64 keys).
        /// </summary>
        HashSet<string> GetSubKeyNames(string hive, string parentPath)
        {
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (_token.IsCancellationRequested)
                return names;

            try
            {
                RegistryKey baseReg = GetBaseHive(hive);
                using (RegistryKey parentKey = baseReg.OpenSubKey(parentPath))
                {
                    if (parentKey != null)
                    {
                        foreach (string name in parentKey.GetSubKeyNames())
                        {
                            if (_token.IsCancellationRequested)
                                return names;

                            names.Add(name);
                        }
                    }
                }
            }
            catch { }
            return names;
        }

        void CollectSubkeysAndTheirValues(List<IThreatObject> results, string hive, string parentPath, string sectionName, HashSet<string> skipNames = null)
        {
            if (_token.IsCancellationRequested)
                return;

            RegistryKey baseReg = GetBaseHive(hive);
            try
            {
                using (RegistryKey parentKey = baseReg.OpenSubKey(parentPath))
                {
                    if (parentKey != null)
                    {
                        foreach (string subKeyName in parentKey.GetSubKeyNames())
                        {
                            if (_token.IsCancellationRequested)
                                return;

                            // shared-ключи WOW64 (IFEO) уже отданы 64-битным проходом — не дублируем
                            if (skipNames != null && skipNames.Contains(subKeyName))
                                continue;

                            CollectKeyAndValues(results, hive, $@"{parentPath}\{subKeyName}", false, sectionName);
                        }
                    }
                }
            }
            catch (SecurityException se)
            {
                AppConfig.GetInstance.LL.LogErrorMessage("_AccessDenied", se, $"{hive}\\{parentPath}");
                var regObj = new RegistryThreatObject(hive, parentPath, RegistryNodeType.Key, null, null, RegistryValueKind.Unknown, true, null)
                {
                    SectionName = sectionName
                };
                results.Add(regObj);
            }
            catch (Exception) { }
        }

        void CollectSubkeysOnly(List<IThreatObject> results, string hive, string parentPath, string sectionName)
        {
            if (_token.IsCancellationRequested)
                return;

            RegistryKey baseReg = GetBaseHive(hive);
            try
            {
                using (RegistryKey parentKey = baseReg.OpenSubKey(parentPath))
                {
                    if (parentKey != null)
                    {
                        foreach (string subKeyName in parentKey.GetSubKeyNames())
                        {
                            if (_token.IsCancellationRequested)
                                return;

                            if (ScanActivity.HasSubscribers)
                                ScanActivity.Report(hive + "\\" + parentPath + "\\" + subKeyName);

                            var regObj = new RegistryThreatObject(hive, $@"{parentPath}\{subKeyName}", RegistryNodeType.Key, null, null, RegistryValueKind.Unknown, false, null)
                            {
                                SectionName = sectionName
                            };
                            results.Add(regObj);
                        }
                    }
                }
            }
            catch (SecurityException se)
            {
                AppConfig.GetInstance.LL.LogErrorMessage("_AccessDenied", se, $"{hive}\\{parentPath}");
                var regObj = new RegistryThreatObject(hive, parentPath, RegistryNodeType.Key, null, null, RegistryValueKind.Unknown, true, null)
                {
                    SectionName = sectionName
                };
                results.Add(regObj);
            }
            catch (Exception) { }
        }

        void CollectSubkeysAndSpecifiedValue(List<IThreatObject> results, string hive, string parentPath, string sectionName)
        {
            if (_token.IsCancellationRequested)
                return;

            RegistryKey baseReg = GetBaseHive(hive);
            try
            {
                using (RegistryKey parentKey = baseReg.OpenSubKey(parentPath))
                {
                    if (parentKey != null)
                    {
                        foreach (string subKeyName in parentKey.GetSubKeyNames())
                        {
                            if (_token.IsCancellationRequested)
                                return;

                            string subKeyPath = $@"{parentPath}\{subKeyName}";

                            if (ScanActivity.HasSubscribers)
                                ScanActivity.Report(hive + "\\" + subKeyPath);

                            try
                            {
                                using (RegistryKey subKey = baseReg.OpenSubKey(subKeyPath))
                                {
                                    if (subKey != null)
                                    {
                                        object defaultValue = subKey.GetValue(null);
                                        string valueData = defaultValue?.ToString() ?? string.Empty;

                                        var regObj = new RegistryThreatObject(hive, subKeyPath, RegistryNodeType.Key, MSData.GetInstance.regValueNames[MSKeys.Default], valueData, RegistryValueKind.Unknown, false, null)
                                        {
                                            SectionName = sectionName
                                        };
                                        results.Add(regObj);
                                    }
                                }
                            }
                            catch (SecurityException se)
                            {
                                AppConfig.GetInstance.LL.LogErrorMessage("_AccessDenied", se, $@"{hive}\{subKeyPath}");
                                var regObj = new RegistryThreatObject(hive, subKeyPath, RegistryNodeType.Key, null, null, RegistryValueKind.Unknown, true, null)
                                {
                                    SectionName = sectionName
                                };
                                results.Add(regObj);
                            }
                            catch (Exception) { /* Игнорируем недоступные/сломанные пути */ }
                        }
                    }
                }
            }
            catch (SecurityException se)
            {
                AppConfig.GetInstance.LL.LogErrorMessage("_AccessDenied", se, $"{hive}\\{parentPath}");
                var regObj = new RegistryThreatObject(hive, parentPath, RegistryNodeType.Key, null, null, RegistryValueKind.Unknown, true, null)
                {
                    SectionName = sectionName
                };
                results.Add(regObj);
            }
            catch (Exception) { }
        }

        /// <summary>
        /// Per-user COM handlers (the default value of the InprocServer32 subkey) from
        /// HKCU\Software\Classes and Classes branches of other loaded profiles.
        /// Only the current user's HKCU view is actionable; other profiles are read-only.
        /// </summary>
        void CollectHkuClsidHandlers(List<IThreatObject> results, Dictionary<string, FileThreatObject> linkedFileCache)
        {
            const string sectionName = "HKU Custom CLSIDs";
            const string currentUserSectionName = "HKCU Custom CLSIDs";

            if (_token.IsCancellationRequested)
                return;

            string currentUserClasses = null;
            try
            {
                string currentSid = WindowsIdentity.GetCurrent()?.User?.Value;
                if (!string.IsNullOrEmpty(currentSid))
                    currentUserClasses = currentSid + "_Classes";
            }
            catch { }

            // HKCU is always available and is the only profile whose handler can be quarantined.
            try
            {
                CollectClsidHandlers(results, "HKEY_CURRENT_USER", "HKCU", Registry.CurrentUser,
                    @"Software\Classes\CLSID", currentUserSectionName, linkedFileCache);
            }
            catch (SecurityException se)
            {
                AppConfig.GetInstance.LL.LogErrorMessage("_AccessDenied", se, @"HKEY_CURRENT_USER\Software\Classes\CLSID");
            }
            catch (Exception) { }

            try
            {
                RegistryKey users = Registry.Users;
                if (users == null) return;

                foreach (string sidKeyName in users.GetSubKeyNames())
                {
                    if (_token.IsCancellationRequested)
                        return;

                    if (!sidKeyName.EndsWith("_Classes", StringComparison.OrdinalIgnoreCase))
                        continue;

                    if (!string.IsNullOrEmpty(currentUserClasses) &&
                        sidKeyName.Equals(currentUserClasses, StringComparison.OrdinalIgnoreCase))
                        continue;

                    string clsidPath = $@"{sidKeyName}\CLSID";

                    try
                    {
                        CollectClsidHandlers(results, "HKEY_USERS", "HKU", users, clsidPath, sectionName, linkedFileCache);
                    }
                    catch (SecurityException se)
                    {
                        AppConfig.GetInstance.LL.LogErrorMessage("_AccessDenied", se, $@"HKEY_USERS\{clsidPath}");
                    }
                    catch (Exception) { }
                }
            }
            catch (Exception) { }
        }

        /// <summary>
        /// Machine-wide COM handlers from HKLM\SOFTWARE\Classes\CLSID (64-bit view, no Wow6432Node).
        /// </summary>
        void CollectHklmClsidHandlers(List<IThreatObject> results, Dictionary<string, FileThreatObject> linkedFileCache)
        {
            const string sectionName = "HKLM Custom CLSIDs";
            const string clsidPath = @"SOFTWARE\Classes\CLSID";

            if (_token.IsCancellationRequested)
                return;

            try
            {
                CollectClsidHandlers(results, "HKEY_LOCAL_MACHINE", "HKLM", Registry.LocalMachine, clsidPath, sectionName, linkedFileCache);
            }
            catch (SecurityException se)
            {
                AppConfig.GetInstance.LL.LogErrorMessage("_AccessDenied", se, $@"HKEY_LOCAL_MACHINE\{clsidPath}");
            }
            catch (Exception) { }
        }

        void CollectKnownMaliciousRegistry(List<IThreatObject> results, MSData msData)
        {
            foreach (string entry in msData.knownMaliciousRegistry)
            {
                if (_token.IsCancellationRequested)
                    return;

                string[] parts = entry.Split(new[] { '|' }, 3);
                if (parts.Length < 2)
                    continue;

                string hive = parts[0];
                string keyPath = parts[1];
                string valueName = parts.Length > 2 ? parts[2] : string.Empty;
                bool wholeKey = string.IsNullOrEmpty(valueName);

                try
                {
                    RegistryKey baseReg = GetBaseHive(hive);
                    using (RegistryKey key = baseReg.OpenSubKey(keyPath))
                    {
                        if (key == null)
                            continue;

                        if (wholeKey)
                        {
                            if (ScanActivity.HasSubscribers)
                                ScanActivity.Report(hive + "\\" + keyPath);

                            var regObj = new RegistryThreatObject(hive, keyPath, RegistryNodeType.Key, null, null, RegistryValueKind.Unknown, false, null)
                            {
                                SectionName = MSData.KnownMaliciousRegistrySection
                            };
                            results.Add(regObj);
                        }
                        else
                        {
                            if (ScanActivity.HasSubscribers)
                                ScanActivity.Report(hive + "\\" + keyPath + "\\" + valueName);

                            object rawValue = key.GetValue(valueName, null, RegistryValueOptions.DoNotExpandEnvironmentNames);
                            if (rawValue == null)
                                continue;

                            RegistryValueKind kind = key.GetValueKind(valueName);
                            var regObj = new RegistryThreatObject(hive, keyPath, RegistryNodeType.Value, valueName, rawValue.ToString(), kind, false, null)
                            {
                                SectionName = MSData.KnownMaliciousRegistrySection
                            };
                            if (kind == RegistryValueKind.MultiString && rawValue is string[] arr)
                                regObj.ValueDataArray = arr;
                            results.Add(regObj);
                        }
                    }
                }
                catch (SecurityException se)
                {
                    AppConfig.GetInstance.LL.LogErrorMessage("_AccessDenied", se, $"{hive}\\{keyPath}");
                }
                catch (Exception) { }
            }
        }

        /// <summary>
        /// Enumerates CLSID\{GUID}\InprocServer32 under the given root.
        /// linkedFileCache prevents repeated WinTrust/SHA1/FileVersionInfo calls for the same paths.
        /// </summary>
        void CollectClsidHandlers(
            List<IThreatObject> results,
            string hive,
            string hiveShort,
            RegistryKey baseKey,
            string clsidPath,
            string sectionName,
            Dictionary<string, FileThreatObject> linkedFileCache)
        {
            if (_token.IsCancellationRequested)
                return;

            using (RegistryKey clsidKey = baseKey.OpenSubKey(clsidPath))
            {
                if (clsidKey == null)
                    return;

                foreach (string guidName in clsidKey.GetSubKeyNames())
                {
                    if (_token.IsCancellationRequested)
                        return;

                    string guidPath = $@"{clsidPath}\{guidName}";
                    string inprocPath = $@"{guidPath}\{MSData.GetInstance.regValueNames[MSKeys.InprocServer32]}";

                    if (ScanActivity.HasSubscribers)
                        ScanActivity.Report(hive + "\\" + inprocPath);

                    try
                    {
                        using (RegistryKey inprocKey = baseKey.OpenSubKey(inprocPath))
                        {
                            if (inprocKey == null)
                                continue;

                            // Путь к DLL хранится в default-значении подраздела InprocServer32
                            object rawValue = inprocKey.GetValue(null);
                            if (rawValue == null)
                                continue;

                            string valueData = rawValue.ToString();
                            if (string.IsNullOrWhiteSpace(valueData))
                                continue;

                            RegistryValueKind kind = inprocKey.GetValueKind(null);

                            FileThreatObject linkedFile;
                            if (!linkedFileCache.TryGetValue(valueData, out linkedFile))
                            {
                                // showUnsigned: false — выводом управляет анализатор (по verbose)
                                linkedFile = TryExtractLinkedFile(valueData, showUnsigned: false);
                                linkedFileCache[valueData] = linkedFile;
                            }

                            var regObj = new RegistryThreatObject(
                                hive, guidPath, RegistryNodeType.Key,
                                MSData.GetInstance.regValueNames[MSKeys.InprocServer32], valueData, kind, false, linkedFile)
                            {
                                SectionName = sectionName
                            };
                            results.Add(regObj);
                        }
                    }
                    catch (SecurityException se)
                    {
                        AppConfig.GetInstance.LL.LogErrorMessage("_AccessDenied", se, $@"{hiveShort}\{inprocPath}");

                        if (hive == "HKEY_LOCAL_MACHINE" || hive == "HKEY_CURRENT_USER")
                        {
                            var regObj = new RegistryThreatObject(
                                hive, guidPath, RegistryNodeType.Key,
                                MSData.GetInstance.regValueNames[MSKeys.InprocServer32],
                                null, RegistryValueKind.Unknown, true, null)
                            {
                                SectionName = sectionName
                            };
                            results.Add(regObj);
                        }
                    }
                    catch (Exception) { /* Игнорируем недоступные/сломанные пути */ }
                }
            }
        }
    }
}
