using System;
using System.Net.Http;

namespace netlib
{
    public class UpdateChecker
    {
        public static string GetLatestVersion(string endpoint)
        {
            string url;

            if (endpoint == "primary")
                url = "https://msch3295connect.ru/version.txt";
            else
                url = "https://raw.githubusercontent.com/BlendLog/MinerSearch/refs/heads/master/version.txt";

            using (var client = new HttpClient())
            {
                client.Timeout = TimeSpan.FromSeconds(5);
                client.DefaultRequestHeaders.UserAgent.ParseAdd("request");
                return client.GetStringAsync(url).GetAwaiter().GetResult();
            }
        }


        public static bool IsLatestVersion(string currentVersion, string latestVersion)
        {
            int[] current = ParseVersion(currentVersion);
            int[] latest = ParseVersion(latestVersion);

            int length = Math.Max(current.Length, latest.Length);
            for (int i = 0; i < length; i++)
            {
                int c = i < current.Length ? current[i] : 0;
                int l = i < latest.Length ? latest[i] : 0;
                if (c != l)
                    return c > l;
            }

            return true;
        }

        private static int[] ParseVersion(string version)
        {
            if (string.IsNullOrWhiteSpace(version))
                return new int[0];

            string[] parts = version.Trim().TrimStart('v', 'V').Split('.');
            int[] result = new int[parts.Length];
            for (int i = 0; i < parts.Length; i++)
            {
                int value;
                result[i] = int.TryParse(parts[i], out value) && value >= 0 ? value : 0;
            }

            return result;
        }
    }
}
