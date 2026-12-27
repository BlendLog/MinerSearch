using DBase;
using MSearch.Core.Managers;
using MSearch.Core.ThreatObjects;
using MSearch.Infrastructure;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security;
using System.Text.RegularExpressions;
using System.Threading;

namespace MSearch.Core.Scanners
{
    /// <summary>
    /// SRP: detection of files and directories only. Does NOT decide on removal.
    /// Returns discovered objects with metadata (SourceTag) for the analyzer.
    /// </summary>
    public class FileSystemThreatScanner : IThreatScanner
    {
        private static readonly string[] ScriptExtensions =
        {
            ".ps1", ".psm1", ".psd1", ".vbs", ".vbe", ".js", ".jse", ".wsf", ".wsh", ".hta"
        };

        private static readonly Regex VendorDirectoryRegex =
            new Regex(@"^EzzVPN[A-Za-z0-9_-]*$", RegexOptions.Compiled | RegexOptions.IgnoreCase);

        private static readonly Regex UnsignedVendorExeRegex =
            new Regex(@"^[a-z0-9]+(?:-[a-z0-9]+)+-[0-9a-f]{2}\.exe$", RegexOptions.Compiled | RegexOptions.IgnoreCase);

        public IEnumerable<IThreatObject> Scan(CancellationToken token)
        {
            var results = new List<IThreatObject>();

            ScanKnownDirectories(results, token);
            ScanLockedDirectories(results, token);
            ScanKnownFiles(results, token);
            ScanPatternBasedDirectories(results, token);
            ScanUnsignedVendorDirectories(results, token);
            ScanDoubleDotDirectories(results, token);
            ScanBloatedFiles(results, token);
            ScanCommonAppDataFiles(results, token);
            ScanSpecificLocations(results, token);
            ScanExecBadLocation(results, token);

            return results;
        }

        private void ScanKnownDirectories(List<IThreatObject> results, CancellationToken token)
        {
            foreach (string dir in MSData.GetInstance.obfStr1)
            {
                token.ThrowIfCancellationRequested();

                if (Directory.Exists(dir))
                {
                    var dirThreat = new DirectoryThreatObject(dir, Path.GetFileName(dir), sourceTag: "obfStr1");
                    results.Add(dirThreat);
                }
            }
        }

        private void ScanLockedDirectories(List<IThreatObject> results, CancellationToken token)
        {
            foreach (string dir in MSData.GetInstance.obfStr5)
            {
                token.ThrowIfCancellationRequested();

                if (Directory.Exists(dir))
                {
                    try
                    {
                        bool isLocked = UnlockObjectClass.IsLockedObject(dir);

                        if (isLocked)
                        {
                            var dirThreat = new DirectoryThreatObject(dir, Path.GetFileName(dir), sourceTag: "locked");
                            results.Add(dirThreat);
                        }
                    }
                    catch (SecurityException)
                    {
                        var dirThreat = new DirectoryThreatObject(dir, Path.GetFileName(dir), sourceTag: "locked");
                        results.Add(dirThreat);
                    }
                }
            }
        }

        private void ScanKnownFiles(List<IThreatObject> results, CancellationToken token)
        {
            foreach (string filePath in MSData.GetInstance.obfStr2)
            {
                token.ThrowIfCancellationRequested();

                ScanActivity.Report(filePath);
                if (File.Exists(filePath))
                {
                    long fileSize = 0;
                    string originalName = "";
                    string description = "";
                    string hash = "";
                    WinVerifyTrustResult trustResult = WinVerifyTrustResult.Error;

                    try { fileSize = new FileInfo(filePath).Length; } catch { }
                    try
                    {
                        var fvi = FileVersionInfo.GetVersionInfo(filePath);
                        originalName = fvi.OriginalFilename ?? "";
                        description = fvi.FileDescription ?? "";
                    } catch { }
                    try { hash = FileChecker.CalculateSHA1(filePath); } catch { }

                    var fileThreat = new FileThreatObject(filePath, Path.GetFileName(filePath), fileSize, originalName, description, hash, trustResult)
                    {
                        SourceTag = "obfStr2"
                    };

                    results.Add(fileThreat);
                }
            }
        }

        private void ScanPatternBasedDirectories(List<IThreatObject> results, CancellationToken token)
        {
            string baseDirectory = AppConfig.GetInstance.drive_letter + @":\ProgramData";
            
            if (!Directory.Exists(baseDirectory))
                return;

            string pattern = @"^[a-zA-Z0-9_\-]+-[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}$";
            Regex regex = new Regex(pattern);

            foreach (string directory in Directory.EnumerateDirectories(baseDirectory))
            {
                token.ThrowIfCancellationRequested();

                string directoryName = Path.GetFileName(directory);

                if (regex.IsMatch(directoryName))
                {
                    bool hasMaliciousFile = false;
                    try
                    {
                        foreach (string file in Directory.EnumerateFiles(directory, "*.*", SearchOption.AllDirectories))
                        {
                            token.ThrowIfCancellationRequested();

                            ScanActivity.Report(file);
                            if (FileChecker.CalculateMD5(file).Equals("0c0195c48b6b8582fa6f6373032118da"))
                            {
                                hasMaliciousFile = true;
                                break;
                            }
                        }
                    }
                    catch (OperationCanceledException)
                    {
                        throw;
                    }
                    catch { }

                    if (hasMaliciousFile)
                    {
                        MSData.GetInstance.obfStr1.Add(directory);

                        var dirThreat = new DirectoryThreatObject(directory, directoryName, sourceTag: "obfStr1");
                        results.Add(dirThreat);
                    }
                }
            }
        }

        private void ScanUnsignedVendorDirectories(List<IThreatObject> results, CancellationToken token)
        {
            var roots = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            void AddRoot(string path)
            {
                if (!string.IsNullOrEmpty(path) && Directory.Exists(path))
                    roots.Add(path);
            }

            AddRoot(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles));
            AddRoot(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86));
            AddRoot(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData));
            AddRoot(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData));
            AddRoot(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData));

            try
            {
                foreach (DriveInfo drive in DriveInfo.GetDrives())
                {
                    if (drive.DriveType == DriveType.Fixed && drive.IsReady)
                        AddRoot(drive.RootDirectory.FullName);
                }
            }
            catch { }

            foreach (string root in roots)
            {
                token.ThrowIfCancellationRequested();

                try
                {
                    foreach (string directory in Directory.EnumerateDirectories(root))
                    {
                        token.ThrowIfCancellationRequested();

                        string directoryName = Path.GetFileName(directory);
                        if (!VendorDirectoryRegex.IsMatch(directoryName))
                            continue;

                        if (!HasUnsignedVendorExe(directory, token))
                            continue;

                        ScanActivity.Report(directory);

                        if (!MSData.GetInstance.obfStr1.Contains(directory, StringComparer.OrdinalIgnoreCase))
                            MSData.GetInstance.obfStr1.Add(directory);

                        results.Add(new DirectoryThreatObject(directory, directoryName, sourceTag: "obfStr1"));
                    }
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    if (LaunchOptions.GetInstance.verbose)
                        AppConfig.GetInstance.LL.LogErrorMessage("_Error", ex);
                }
            }
        }

        private static bool HasUnsignedVendorExe(string directory, CancellationToken token)
        {
            try
            {
                foreach (string file in FileEnumerator.GetFiles(directory, "*.exe", 0, LaunchOptions.GetInstance.maxSubfolders, token))
                {
                    token.ThrowIfCancellationRequested();

                    if (!UnsignedVendorExeRegex.IsMatch(Path.GetFileName(file)))
                        continue;

                    if (FileSystemManager.IsReparsePoint(file))
                        continue;

                    ScanActivity.Report(file);
                    if (WinTrust.GetInstance.VerifyEmbeddedSignature(file, false) != WinVerifyTrustResult.Success)
                        return true;
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch { }

            return false;
        }

        /// <summary>
        /// Finds ProgramData directories with a trailing "..".
        /// Access uses the UNC form with the \\?\ prefix.
        /// </summary>
        private void ScanDoubleDotDirectories(List<IThreatObject> results, CancellationToken token)
        {
            string baseDirectory = AppConfig.GetInstance.drive_letter + @":\ProgramData";

            if (!Directory.Exists(baseDirectory))
                return;

            try
            {
                foreach (string directory in Directory.EnumerateDirectories(baseDirectory))
                {
                    token.ThrowIfCancellationRequested();

                    string directoryName = Path.GetFileName(directory);

                    if (directoryName.EndsWith("..", StringComparison.Ordinal))
                    {
                        string uncPath = @"\\?\" + directory;

                        if (Directory.Exists(uncPath))
                        {
                            var dirThreat = new DirectoryThreatObject(uncPath, directoryName, sourceTag: "double_dot_dir");
                            results.Add(dirThreat);
                        }
                    }
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                AppConfig.GetInstance.LL.LogErrorMessage("_Error", ex);
            }
        }

        private void ScanBloatedFiles(List<IThreatObject> results, CancellationToken token)
        {
            string windir = AppConfig.GetInstance.drive_letter + @":\Windows";
            
            if (!Directory.Exists(windir))
                return;

            foreach (string file in Directory.EnumerateFiles(windir, "*.exe", SearchOption.TopDirectoryOnly))
            {
                token.ThrowIfCancellationRequested();

                ScanActivity.Report(file);
                if (FileChecker.IsFileSizeBloated(file))
                {
                    MSData.GetInstance.obfStr2.Add(file);

                    long fileSize = 0;
                    string originalName = "";
                    string description = "";
                    string hash = "";
                    WinVerifyTrustResult trustResult = WinVerifyTrustResult.Error;

                    try { fileSize = new FileInfo(file).Length; } catch { }
                    try
                    {
                        var fvi = FileVersionInfo.GetVersionInfo(file);
                        originalName = fvi.OriginalFilename ?? "";
                        description = fvi.FileDescription ?? "";
                    } catch { }
                    try { hash = FileChecker.CalculateSHA1(file); } catch { }

                    var fileThreat = new FileThreatObject(file, Path.GetFileName(file), fileSize, originalName, description, hash, trustResult)
                    {
                        SourceTag = "bloated"
                    };

                    results.Add(fileThreat);
                }
            }
        }

        private void ScanCommonAppDataFiles(List<IThreatObject> results, CancellationToken token)
        {
            string _baseDirectory = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData)
                .Replace("x:", $@"{AppConfig.GetInstance.drive_letter}:");

            if (!Directory.Exists(_baseDirectory))
                return;

            try
            {
                IEnumerable<string> batFiles = FileEnumerator.GetFiles(_baseDirectory, "*.bat", 0, 3, token);

                foreach (string file in batFiles)
                {
                    token.ThrowIfCancellationRequested();

                    ScanActivity.Report(file);
                    if (FileSystemManager.IsReparsePoint(Path.GetDirectoryName(file)) || !FileSystemManager.IsAccessibleFile(file))
                    {
                        continue;
                    }

                    if (FileChecker.IsBatchFileBad(file))
                    {
                        long fileSize = 0;
                        try { fileSize = new FileInfo(file).Length; } catch { }

                        var fileThreat = new FileThreatObject(file, Path.GetFileName(file), fileSize, "", "", "", WinVerifyTrustResult.Error)
                        {
                            SourceTag = "bad_bat"
                        };

                        results.Add(fileThreat);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                AppConfig.GetInstance.LL.LogErrorMessage("_Error", ex);
            }

            try
            {
                foreach (string exeFile in FileEnumerator.GetFiles(_baseDirectory, "*.exe", 0, LaunchOptions.GetInstance.maxSubfolders, token))
                {
                    token.ThrowIfCancellationRequested();

                    ScanActivity.Report(exeFile);
                    if (!FileChecker.IsSfxArchive(exeFile))
                        continue;

                    WinVerifyTrustResult trustResult = WinTrust.GetInstance.VerifyEmbeddedSignature(exeFile);

                    // Пропускаем файлы с валидной подписью или ошибкой проверки
                    if (trustResult == WinVerifyTrustResult.Success || trustResult == WinVerifyTrustResult.Error)
                        continue;

                    long fileSize = 0;
                    string originalName = "";
                    string description = "";
                    string hash = "";

                    try { fileSize = new FileInfo(exeFile).Length; } catch { }
                    try
                    {
                        var fvi = FileVersionInfo.GetVersionInfo(exeFile);
                        originalName = fvi.OriginalFilename ?? "";
                        description = fvi.FileDescription ?? "";
                    } catch { }
                    try { hash = FileChecker.CalculateSHA1(exeFile); } catch { }

                    // Определяем тег по уровню доверия подписи
                    string sourceTag;
                    if (trustResult == WinVerifyTrustResult.FileNotSigned)
                    {
                        sourceTag = "sfx_unsigned";
                    }
                    else
                    {
                        // SubjectCertExpired, UntrustedRoot, SignatureOrFileCorrupt и т.д. —
                        // подписан, но сертификат проблемный, тоже подозрительно
                        sourceTag = "sfx_bad_cert";
                    }

                    var fileThreat = new FileThreatObject(exeFile, Path.GetFileName(exeFile), fileSize, originalName, description, hash, trustResult)
                    {
                        SourceTag = sourceTag
                    };

                    results.Add(fileThreat);
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                AppConfig.GetInstance.LL.LogErrorMessage("_Error", ex);
            }
        }

        internal void ScanSpecificLocations(List<IThreatObject> results, CancellationToken token)
        {
            var specificDirs = new[]
            {
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),           // %AppData%
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),      // %LocalAppData%
                Environment.GetFolderPath(Environment.SpecialFolder.CommonProgramFiles)         // %Public% / %ProgramFiles%
            };

            foreach (var baseDir in specificDirs)
            {
                token.ThrowIfCancellationRequested();

                if (string.IsNullOrEmpty(baseDir))
                    continue;

                try
                {
                    foreach (string filePath in Directory.EnumerateFiles(baseDir, "*.*", SearchOption.TopDirectoryOnly))
                    {
                        token.ThrowIfCancellationRequested();

                        ScanActivity.Report(filePath);
                        if (FileSystemManager.IsReparsePoint(filePath) || !FileSystemManager.IsAccessibleFile(filePath))
                            continue;

                        if (!FileChecker.IsExecutable(filePath))
                            continue;

                        WinVerifyTrustResult trustResult = WinTrust.GetInstance.VerifyEmbeddedSignature(filePath);

                        if (trustResult == WinVerifyTrustResult.Success)
                            continue;

                        long fileSize = 0;
                        string originalName = "";
                        string description = "";
                        string hash = "";

                        try { fileSize = new FileInfo(filePath).Length; } catch { }
                        try
                        {
                            var fvi = FileVersionInfo.GetVersionInfo(filePath);
                            originalName = fvi.OriginalFilename ?? "";
                            description = fvi.FileDescription ?? "";
                        }
                        catch { }
                        try { hash = FileChecker.CalculateSHA1(filePath); }
                        catch { }

                        var fileThreat = new FileThreatObject(filePath, Path.GetFileName(filePath), fileSize, originalName, description, hash, trustResult)
                        {
                            SourceTag = "specific_location_unsigned_exe"
                        };

                        results.Add(fileThreat);
                    }
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    AppConfig.GetInstance.LL.LogErrorMessage("_Error", ex);
                }
            }
        }

        private void ScanExecBadLocation(List<IThreatObject> results, CancellationToken token)
        {
            foreach (string cachesDir in MSData.GetInstance.exeForbiddenDirs)
            {
                token.ThrowIfCancellationRequested();

                if (string.IsNullOrEmpty(cachesDir) || !Directory.Exists(cachesDir))
                    continue;

                try
                {
                    foreach (string filePath in FileEnumerator.GetFiles(cachesDir, "*.*", 0, LaunchOptions.GetInstance.maxSubfolders, token))
                    {
                        token.ThrowIfCancellationRequested();

                        ScanActivity.Report(filePath);

                        bool isScript = IsScriptFile(filePath);
                        if (!isScript && !FileChecker.IsExecutableWithFallback(filePath))
                            continue;

                        if (FileSystemManager.IsReparsePoint(filePath))
                            continue;

                        if (isScript && !FileSystemManager.IsAccessibleFile(filePath))
                            continue;

                        if (isScript)
                        {
                            long scriptSize = 0;
                            string scriptHash = "";

                            try { scriptSize = new FileInfo(filePath).Length; } catch { }
                            try { scriptHash = FileChecker.CalculateSHA1(filePath); } catch { }

                            results.Add(new FileThreatObject(filePath, Path.GetFileName(filePath), scriptSize, "", "", scriptHash, WinVerifyTrustResult.FileNotSigned)
                            {
                                SourceTag = "bad_location_script"
                            });
                            continue;
                        }

                        WinVerifyTrustResult trustResult = WinTrust.GetInstance.VerifyEmbeddedSignature(filePath);

                        long fileSize = 0;
                        string originalName = "";
                        string description = "";
                        string hash = "";

                        try { fileSize = new FileInfo(filePath).Length; } catch { }
                        try
                        {
                            var fvi = FileVersionInfo.GetVersionInfo(filePath);
                            originalName = fvi.OriginalFilename ?? "";
                            description = fvi.FileDescription ?? "";
                        }
                        catch { }
                        try { hash = FileChecker.CalculateSHA1(filePath); } catch { }

                        var fileThreat = new FileThreatObject(filePath, Path.GetFileName(filePath), fileSize, originalName, description, hash, trustResult)
                        {
                            SourceTag = "bad_location_exec"
                        };

                        results.Add(fileThreat);
                    }
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    AppConfig.GetInstance.LL.LogErrorMessage("_Error", ex);
                }
            }
        }

        private static bool IsScriptFile(string filePath)
        {
            if (ScriptExtensions.Any(ext => filePath.EndsWith(ext, StringComparison.OrdinalIgnoreCase)))
                return true;

            return MSData.GetInstance.batchExtensions.Any(
                ext => filePath.EndsWith(ext, StringComparison.OrdinalIgnoreCase));
        }
    }
}
