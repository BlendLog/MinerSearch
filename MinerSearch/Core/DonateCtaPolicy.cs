using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace MSearch.Core
{
    public enum DonateCtaOutcome
    {
        ScanOnly,
        NoFindings,
        NotNeutralized,
        RepeatedHash,
        Show
    }

    internal static class DonateCtaPolicy
    {
        internal const string DonateUrl = "https://blendlog.github.io/donate.html";
        private const string LastFindingsHashValueName = "lastfindingshash";

        internal static DonateCtaOutcome Evaluate(IList<ScanResult> results)
        {
            if (LaunchOptions.GetInstance.ScanOnly)
                return DonateCtaOutcome.ScanOnly;

            List<string> keys = new List<string>();
            bool allNeutralized = true;
            if (results != null)
            {
                foreach (ScanResult result in results)
                {
                    if (result == null || !IsCountedType(result.RawType))
                        continue;

                    if (!IsNeutralizedAction(result.RawAction))
                        allNeutralized = false;

                    string stableId = GetStableIdentifier(result);
                    if (!string.IsNullOrEmpty(stableId))
                        keys.Add(result.RawClass + "|" + stableId);
                }
            }

            if (keys.Count == 0)
            {
                WriteLastHash(string.Empty);
                return DonateCtaOutcome.NoFindings;
            }

            if (!allNeutralized)
                return DonateCtaOutcome.NotNeutralized;

            string currentHash = ComputeHash(keys);
            string previousHash = ReadLastHash();
            if (!string.IsNullOrEmpty(previousHash) &&
                string.Equals(previousHash, currentHash, StringComparison.OrdinalIgnoreCase))
            {
                return DonateCtaOutcome.RepeatedHash;
            }

            WriteLastHash(currentHash);
            return DonateCtaOutcome.Show;
        }

        private static string GetStableIdentifier(ScanResult result)
        {
            string path = result.Path ?? string.Empty;
            if (result.RawClass == ThreatObjectKind.Process)
            {
                int pidIndex = path.LastIndexOf(" - PID: ", StringComparison.Ordinal);
                if (pidIndex > 0)
                    path = path.Substring(0, pidIndex);
            }

            return path;
        }

        private static string ComputeHash(IEnumerable<string> keys)
        {
            string canonical = string.Join("\n", keys
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(key => key, StringComparer.OrdinalIgnoreCase)
                .Select(key => key.ToLowerInvariant()));

            using (SHA256 sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(canonical));
                StringBuilder sb = new StringBuilder(hash.Length * 2);
                foreach (byte b in hash)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        private static bool IsCountedType(ScanObjectType type)
        {
            return type == ScanObjectType.Malware ||
                   type == ScanObjectType.Unsafe ||
                   type == ScanObjectType.Infected ||
                   type == ScanObjectType.Rootkit ||
                   type == ScanObjectType.Suspicious;
        }

        private static bool IsNeutralizedAction(ScanActionType action)
        {
            return action == ScanActionType.Deleted ||
                   action == ScanActionType.Terminated ||
                   action == ScanActionType.Quarantine ||
                   action == ScanActionType.Cured ||
                   action == ScanActionType.Disabled ||
                   action == ScanActionType.Suspended ||
                   action == ScanActionType.RebootPending ||
                   action == ScanActionType.LockedByAntivirus;
        }

        private static string ReadLastHash()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(AppConfig.GetInstance.RegistryPathMain))
                {
                    return key != null ? (key.GetValue(LastFindingsHashValueName) as string ?? string.Empty) : string.Empty;
                }
            }
            catch
            {
                return string.Empty;
            }
        }

        private static void WriteLastHash(string hash)
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(AppConfig.GetInstance.RegistryPathMain))
                {
                    if (key != null)
                        key.SetValue(LastFindingsHashValueName, hash ?? string.Empty, RegistryValueKind.String);
                }
            }
            catch { }
        }
    }
}
