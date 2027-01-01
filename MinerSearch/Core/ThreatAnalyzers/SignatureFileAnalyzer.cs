using DBase;
using MSearch.Core.ThreatDecisions;
using MSearch.Core.ThreatObjects;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

using MSearch;

namespace MSearch.Core.ThreatAnalyzers
{

    public interface IFileContentAnalyzer
    {
        FileContentAnalysisResult Analyze(FileThreatObject fileThreat, bool displayProgress);
        IEnumerable<ThreatDecision> AnalyzeFiles(IEnumerable<FileThreatObject> fileThreats, CancellationToken token);
        FileContentAnalysisResult AnalyzeAndDisable(FileThreatObject fileThreat, bool displayProgress);
    }

    public sealed class FileContentAnalysisResult
    {
        public bool IsMalicious { get; private set; }
        public bool IsSuspicious { get; private set; }
        public bool IsLockedByAntivirus { get; private set; }
        public bool ErrorResult { get; private set; }
        public bool IsAccessDenied { get; private set; }
        public bool RecommendQuarantine { get; private set; }

        public FileContentAnalysisResult(
            bool isMalicious,
            bool isSuspicious,
            bool isLockedByAntivirus,
            bool error)
        {
            IsMalicious = isMalicious;
            IsSuspicious = isSuspicious;
            IsLockedByAntivirus = isLockedByAntivirus;
            ErrorResult = error;
        }

        public static FileContentAnalysisResult Clean()
        {
            return new FileContentAnalysisResult(false, false, false, false);
        }

        public static FileContentAnalysisResult Malicious()
        {
            return new FileContentAnalysisResult(true, false, false, false);
        }

        public static FileContentAnalysisResult Suspicious()
        {
            return new FileContentAnalysisResult(false, true, false, false);
        }

        public static FileContentAnalysisResult SuspiciousQuarantine()
        {
            return new FileContentAnalysisResult(false, true, false, false)
            {
                RecommendQuarantine = true
            };
        }

        public static FileContentAnalysisResult LockedByAv()
        {
            return new FileContentAnalysisResult(false, false, true, false);
        }

        public static FileContentAnalysisResult Error()
        {
            return new FileContentAnalysisResult(false, false, false, true);
        }

        public static FileContentAnalysisResult AccessDenied()
        {
            return new FileContentAnalysisResult(false, false, false, false)
            {
                IsAccessDenied = true
            };
        }
    }

    public class SignatureFileAnalyzer : IFileContentAnalyzer
    {
        readonly byte[] startBadSequence = { 0xFF, 0xC7, 0x05, 0xC5 };
        readonly byte[] endBadSequence = { 0xE8, 0x54, 0xFF, 0xFF, 0xFF };

        public FileContentAnalysisResult Analyze(FileThreatObject fileThreat, bool displayProgress = true)
        {
            if (fileThreat.IsAlreadyAnalyzed)
            {
                return fileThreat.AnalysisResult ?? FileContentAnalysisResult.Clean();
            }

            if (fileThreat.FilePath.Length > 240)
            {
                return FileContentAnalysisResult.Clean();
            }

            if (displayProgress)
            {
                LocalizedLogger.LogAnalyzingFile(fileThreat.FilePath);
            }

            try
            {

                if (fileThreat.FileSize > fileThreat.MAX_FILE_SIZE || fileThreat.FileSize < fileThreat.MIN_FILE_SIZE)
                {
                    if (displayProgress)
                    {
                        LocalizedLogger.LogOK();
                    }
                    return FileContentAnalysisResult.Clean();
                }


                if (fileThreat.TrustResult == WinVerifyTrustResult.Success)
                {
                    if (displayProgress)
                    {
                        LocalizedLogger.LogOK();
                    }
                    return FileContentAnalysisResult.Clean();
                }


                if (FileChecker.IsSfxArchive(fileThreat.FilePath))
                {
                    AppConfig.GetInstance.LL.LogWarnMessage("_sfxArchive", fileThreat.FilePath);
                    var sfxLevel = FileChecker.GetSfxTrustLevel(fileThreat.FilePath);
                    
                    switch (sfxLevel)
                    {
                        case SfxTrustLevel.Unsigned:
                            if (FileSystemManager.IsUnderPublicDirectory(fileThreat.FilePath))
                                return FileContentAnalysisResult.Malicious();
                            if (FileSystemManager.HasHiddenAndSystemAttributesSafe(fileThreat.FilePath))
                                return FileContentAnalysisResult.SuspiciousQuarantine();
                            // Неподписанный SFX подозрителен только в нехарактерных для установщиков местах
                            if (FileSystemManager.IsSuspiciousSfxLocation(fileThreat.FilePath))
                                return FileContentAnalysisResult.Suspicious();
                            break;

                        case SfxTrustLevel.BadCert:
                            if (FileSystemManager.IsUnderPublicDirectory(fileThreat.FilePath))
                                return FileContentAnalysisResult.Malicious();
                            if (FileSystemManager.HasHiddenAndSystemAttributesSafe(fileThreat.FilePath))
                                return FileContentAnalysisResult.SuspiciousQuarantine();
                            // Проблемная подпись — всегда немного подозрительно
                            return FileContentAnalysisResult.Suspicious();

                        case SfxTrustLevel.SignedValid:
                            // Валидная подпись — не помечать как подозрительный
                            if (displayProgress)
                            {
                                LocalizedLogger.LogOK();
                            }
                            return FileContentAnalysisResult.Clean();

                        default:
                            // Unknown или NotSfx — игнорируем
                            break;
                    }
                }


                bool sequenceFound = FileChecker.CheckSignature(fileThreat.FilePath, MSData.GetInstance.signatures);

                if (sequenceFound)
                {
                    AppConfig.GetInstance.LL.LogCautionMessage("_Found", fileThreat.FilePath);
                    fileThreat.IsAlreadyAnalyzed = true;
                    return FileContentAnalysisResult.Malicious();
                }


                bool computedSequence = FileChecker.CheckDynamicSignature(fileThreat.FilePath, 16, 100);
                if (computedSequence)
                {
                    AppConfig.GetInstance.LL.LogCautionMessage("_Found", fileThreat.FilePath);
                    fileThreat.IsAlreadyAnalyzed = true;
                    return FileContentAnalysisResult.Malicious();
                }

                bool computedSequence2 = FileChecker.CheckDynamicSignature(fileThreat.FilePath, 2096, startBadSequence, endBadSequence);
                if (computedSequence2)
                {
                    AppConfig.GetInstance.LL.LogCautionMessage("_Found", fileThreat.FilePath);
                    fileThreat.IsAlreadyAnalyzed = true;
                    return FileContentAnalysisResult.Malicious();
                }

                if (displayProgress)
                {
                    LocalizedLogger.LogOK();
                }
            }
            catch (DirectoryNotFoundException)
            {
            }
            catch (Exception e) when (e.HResult.Equals(unchecked((int)0x8007016A)))
            {
                AppConfig.GetInstance.LL.LogWarnMediumMessage("_ErrorFileOnlineOnly", fileThreat.FilePath);
                return FileContentAnalysisResult.Error();

            }
            catch (Exception e) when (e.HResult.Equals(unchecked((int)0x800700E1)))
            {
                fileThreat.IsLockedByAntivirus = true;
                AppConfig.GetInstance.LL.LogWarnMessage("_ErrorLockedByWD", fileThreat.FilePath);
                return FileContentAnalysisResult.LockedByAv();
            }
            catch (Exception e) when (FileChecker.IsSharingViolation(e))
            {
                // Файл удерживается другим процессом с write/delete-доступом даже после
                // ослабления share-режима (эксклюзивный держатель) — не рискуем, просто пропускаем
                AppConfig.GetInstance.LL.LogCautionMessage("_ErrorLockedByAnotherProcess", fileThreat.FilePath);
                return FileContentAnalysisResult.Error();
            }
            catch (UnauthorizedAccessException)
            {
                AppConfig.GetInstance.LL.LogWarnMediumMessage("_WarnFileAccessDenied", fileThreat.FilePath);
                return FileContentAnalysisResult.AccessDenied();
            }
            catch (Exception e) when (e.HResult.Equals(unchecked((int)0x80070005)))
            {
                AppConfig.GetInstance.LL.LogWarnMediumMessage("_WarnFileAccessDenied", fileThreat.FilePath);
                return FileContentAnalysisResult.AccessDenied();
            }
            catch (Exception e) when (FileChecker.IsDataReadError(e))
            {
                AppConfig.GetInstance.LL.LogWarnMediumMessage("_FileReadCorrupted", fileThreat.FilePath);
                return FileContentAnalysisResult.Error();
            }
            catch (Exception ex)
            {
                AppConfig.GetInstance.LL.LogErrorMessage("_ErrorAnalyzingFile", ex, fileThreat.FilePath);
                return FileContentAnalysisResult.Error();
            }
            
            fileThreat.IsAlreadyAnalyzed = true;
            return FileContentAnalysisResult.Clean();
        }

        public FileContentAnalysisResult AnalyzeAndDisable(FileThreatObject fileThreat, bool displayProgress = true)
        {
            var result = Analyze(fileThreat, displayProgress);
            
            if (result.IsMalicious && !fileThreat.IsValidSignature && !fileThreat.IsLockedByAntivirus &&
                !LaunchOptions.GetInstance.ScanOnly)
            {
                try
                {
                    UnlockObjectClass.DisableExecute(fileThreat.FilePath);
#if DEBUG
                    Console.WriteLine($"[DBG] DisableExecute applied: {fileThreat.FilePath}");
#endif
                }
                catch (Exception ex)
                {
                    AppConfig.GetInstance.LL.LogWarnMessage("_WarnCannotDisableExecution", 
                        $"{fileThreat.FilePath}: {ex.Message}");
                }
            }
            
            return result;
        }

        public IEnumerable<ThreatDecision> AnalyzeFiles(IEnumerable<FileThreatObject> fileThreats, CancellationToken token)
        {
            return AnalyzeFiles(fileThreats, null, token);
        }

        /// <summary>
        /// Analyzes files in parallel; <paramref name="onDecision"/> is called for every produced decision
        /// (from worker threads) so progress counters can update while the stage is still running.
        /// </summary>
        public IEnumerable<ThreatDecision> AnalyzeFiles(IEnumerable<FileThreatObject> fileThreats, Action<ThreatDecision> onDecision, CancellationToken token)
        {
            var fileList = fileThreats.ToList();
            int total = fileList.Count;
            int current = 0;
            int analyzedCount = 0;

            AppConfig.GetInstance.LL.LogMessage($"\t[{total}]", "_FilesCount_PreparingAnalysis", "", ConsoleColor.White, false);

            AppConfig.GetInstance.LL.LogHeadMessage("_StartSignatureScan");

            var decisionsByIndex = new ThreatDecision[total];

            ParallelOptions parallelOptions = new ParallelOptions { CancellationToken = token };
            Parallel.For(0, total, parallelOptions, i =>
            {
                token.ThrowIfCancellationRequested();

                var fileThreat = fileList[i];
                Interlocked.Increment(ref current);

                if (ScanActivity.HasSubscribers)
                    ScanActivity.Report(fileThreat.FilePath);

                if (fileThreat.IsAlreadyAnalyzed)
                {
                    if (LaunchOptions.GetInstance.verbose)
                    {
                        LocalizedLogger.LogSignatureScanSkipped(current, total, fileThreat.FilePath);
                    }
                    return;
                }

                try
                {
                    LocalizedLogger.LogSignatureScanProgress(Interlocked.Increment(ref analyzedCount), total, fileThreat.FilePath);

                    try
                    {
                        fileThreat.TrustResult = WinTrust.GetInstance.VerifyEmbeddedSignature(fileThreat.FilePath, LaunchOptions.GetInstance.verbose, false);
                    }
                    catch
                    {
                        fileThreat.TrustResult = WinVerifyTrustResult.Error;
                    }

                    if (LaunchOptions.GetInstance.verbose)
                    {
                        FileChecker.LogUnsignedSha1(fileThreat);
                    }

                    if (IsHiddenUpx(fileThreat))
                    {
                        fileThreat.IsAlreadyAnalyzed = true;
                        fileThreat.AnalysisResult = FileContentAnalysisResult.Malicious();
                        fileThreat.ShouldMoveFileToQuarantine = true;
                        AppConfig.GetInstance.LL.LogCautionMessage("_Malici0usFile", fileThreat.FilePath);

                        var upxDecision = new ThreatDecision(fileThreat, riskLevel: 3, ScanObjectType.Malware);
                        upxDecision.ActionType = ScanActionType.Quarantine;
                        decisionsByIndex[i] = upxDecision;

                        if (onDecision != null)
                            onDecision(upxDecision);

                        return;
                    }

                    var result = AnalyzeAndDisable(fileThreat, displayProgress: false);
                    fileThreat.AnalysisResult = result;

                    if (result.IsMalicious)
                    {
                        fileThreat.ShouldMoveFileToQuarantine = true;
                        AppConfig.GetInstance.LL.LogCautionMessage("_Malici0usFile", fileThreat.FilePath);

                        var decision = new ThreatDecision(fileThreat, riskLevel: 3, ScanObjectType.Malware);
                        decision.ActionType = ScanActionType.Quarantine;
                        decisionsByIndex[i] = decision;
                    }
                    else if (result.IsSuspicious)
                    {
                        AppConfig.GetInstance.LL.LogWarnMessage("_SuspiciousFile", fileThreat.FilePath);
                        if (result.RecommendQuarantine)
                            fileThreat.ShouldMoveFileToQuarantine = true;

                        var decision = new ThreatDecision(fileThreat, riskLevel: 2, ScanObjectType.Suspicious);
                        decision.ActionType = result.RecommendQuarantine ? ScanActionType.Quarantine : ScanActionType.Skipped;
                        decisionsByIndex[i] = decision;
                    }
                    else if (result.IsLockedByAntivirus)
                    {
                        fileThreat.IsLockedByAntivirus = true;
                        var decision = new ThreatDecision(fileThreat, riskLevel: 1, ScanObjectType.Malware);
                        decision.ActionType = ScanActionType.LockedByAntivirus;
                        decisionsByIndex[i] = decision;
                    }
                    else if (result.IsAccessDenied)
                    {
                        if (!FileSystemManager.IsProtectedStoreFile(fileThreat.FilePath))
                        {
                            var decision = new ThreatDecision(fileThreat, riskLevel: 1, ScanObjectType.Suspicious);
                            decision.ActionType = ScanActionType.Skipped;
                            decisionsByIndex[i] = decision;
                        }
                    }

                    ThreatDecision detected = decisionsByIndex[i];
                    if (detected != null && onDecision != null)
                        onDecision(detected);
                }
                catch (OperationCanceledException)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    AppConfig.GetInstance.LL.LogErrorMessage("_ErrorAnalyzingFile", ex, fileThreat.FilePath);
                }
            });

            string completeMessage = AppConfig.GetInstance.LL.GetLocalizedString("_SignatureScanComplete");
            Logger.WriteLog($"[#] {completeMessage}", ConsoleColor.White, true);

            return decisionsByIndex.Where(decision => decision != null).ToList();
        }

        private static bool IsHiddenUpx(FileThreatObject fileThreat)
        {
            if (fileThreat.TrustResult == WinVerifyTrustResult.Success)
                return false;

            if (!fileThreat.FilePath.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
                return false;

            try
            {
                if (!FileSystemManager.HasHiddenAndSystemAttributes(fileThreat.FilePath))
                    return false;
            }
            catch
            {
                return false;
            }

            return FileChecker.IsUpxPacked(fileThreat.FilePath);
        }
    }
}
