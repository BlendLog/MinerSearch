using DBase;
using Microsoft.Win32;
using MSearch.Core.Managers;
using MSearch.Core.ThreatObjects;
using MSearch.Infrastructure;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.ServiceProcess;
using System.Threading;
using Win32Wrapper;

namespace MSearch.Core.Scanners
{
    public class ServiceScanner : IThreatScanner
    {
        public IEnumerable<IThreatObject> Scan(CancellationToken token)
        {
            var results = new List<IThreatObject>();

            // Единый проход: собираем все службы из реестра + опрашиваем статус точечно
            var allRegistryServices = ServiceHelper.GetAllServiceNamesFromRegistry();

            foreach (string serviceName in allRegistryServices.OrderBy(name => name))
            {
                token.ThrowIfCancellationRequested();

                try
                {


                    string servicePathWithArgs = ServiceHelper.GetImagePathFromRegistryDirect(serviceName);

                    if (string.IsNullOrEmpty(servicePathWithArgs)) continue;
                    if (servicePathWithArgs.EndsWith(".sys", StringComparison.OrdinalIgnoreCase))
                    {
#if DEBUG
                        Console.WriteLine($"\t[DBG] {serviceName} is kernel driver. Skipping.");
#endif
                        continue;
                    }


                    string servicePath = FileSystemManager.ExtractExecutableFromCommand(servicePathWithArgs);
                    ScanActivity.Report(string.IsNullOrEmpty(servicePath) ? serviceName : servicePath);
                    NativeServiceController.ServiceStartMode startMode = ServiceHelper.GetStartTypeFromRegistryDirect(serviceName);

                    ServiceControllerStatus status = ServiceControllerStatus.Stopped;
                    bool scmUnavailable = false;
                    bool scmKnowsService = true;
                    try
                    {
                        var sc = new ServiceController(serviceName);
                        status = sc.Status;
                        sc.Dispose();
                    }
                    catch (InvalidOperationException)
                    {
#if DEBUG
                        Console.WriteLine($"\t[DBG] \"{serviceName}\" SCM Unavailable (Invalid operation)");
#endif
                        // Status открывает службу: "not found" приходит сюда (ServiceController
                        // оборачивает Win32 1060/1072 в InvalidOperationException) — SCM её не знает.
                        scmUnavailable = true;
                        scmKnowsService = false;
                    }
                    catch (UnauthorizedAccessException)
                    {
#if DEBUG
                        Console.WriteLine($"\t[DBG] \"{serviceName}\" SCM Unavailable (SACL)");
#endif
                        scmUnavailable = true;
                    }
                    catch (Win32Exception ex) when (ex.NativeErrorCode == 5)
                    {
#if DEBUG
                        Console.WriteLine($"\t[DBG] \"{serviceName}\" SCM Unavailable (Access Denied)");
#endif
                        scmUnavailable = true;
                    }

                    FileThreatObject linkedFile = null;
                    if (File.Exists(servicePath))
                    {
                        var trustResult = WinTrust.GetInstance.VerifyEmbeddedSignature(Environment.ExpandEnvironmentVariables(servicePath));
                        long fileSize = 0;
                        string originalName = "";
                        string description = "";
                        string hash = "";

                        try { fileSize = new FileInfo(servicePath).Length; } catch { }
                        try
                        {
                            var fvi = FileVersionInfo.GetVersionInfo(servicePath);
                            originalName = fvi.OriginalFilename ?? "";
                            description = fvi.FileDescription ?? "";
                        }
                        catch { }
                        try { hash = FileChecker.CalculateSHA1(servicePath); } catch { }

                        linkedFile = new FileThreatObject(servicePath, Path.GetFileName(servicePath), fileSize, originalName, description, hash, trustResult);
                    }

                    bool hasInMinimal = false;
                    bool hasInNetwork = false;
                    try
                    {
                        using (var minimalKey = Registry.LocalMachine.OpenSubKey(MSData.GetInstance.queries["SafeBootMinimal"]))
                        {
                            if (minimalKey != null)
                            {
                                hasInMinimal = minimalKey.GetSubKeyNames().Any(name => string.Equals(name, serviceName, StringComparison.OrdinalIgnoreCase));
                            }
                        }
                    }
                    catch { }

                    try
                    {
                        using (var networkKey = Registry.LocalMachine.OpenSubKey(MSData.GetInstance.queries["SafeBootNetwork"]))
                        {
                            if (networkKey != null)
                            {
                                hasInNetwork = networkKey.GetSubKeyNames().Any(name => string.Equals(name, serviceName, StringComparison.OrdinalIgnoreCase));
                            }
                        }
                    }
                    catch { }

                    bool inSafeMode = hasInMinimal || hasInNetwork;

                    var serviceThreat = new ServiceThreatObject(
                        serviceName,
                        servicePath,
                        servicePathWithArgs,
                        status,
                        inSafeMode,
                        startMode)
                    {
                        LinkedServiceFile = linkedFile,
                        SCMUnavailable = scmUnavailable,
                        ScmKnowsService = scmKnowsService
                    };

                    results.Add(serviceThreat);

                    // Если есть связанный файл — добавляем отдельно для FileSystemThreatHandler
                    if (linkedFile != null)
                    {
                        results.Add(linkedFile);
                    }
                }
                catch (Exception ex)
                {
                    AppConfig.GetInstance.LL.LogErrorMessage("_ErrorCannotProceed", ex, serviceName, "_ObjectType_Service");
                }
            }

            return results;
        }
    }
}
