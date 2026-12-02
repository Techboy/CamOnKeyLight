using System.Reflection;
using CamOnKeyLight.Core;

namespace CamOnKeyLight
{
    internal static class AppVersion
    {
        public static Version Number()
        {
            Version assembly = Assembly.GetExecutingAssembly().GetName().Version ?? new Version(1, 0, 0);
            if (TryLeading(Informational(), out Version parsed) && ReleaseVersion.Compare(parsed, assembly) > 0)
                return parsed;

            return assembly;
        }

        public static string Display()
        {
            string? informational = Informational();
            if (!string.IsNullOrWhiteSpace(informational))
            {
                string text = informational.Split('+')[0].Trim();
                if (text.Length > 0)
                    return text;
            }

            return ReleaseVersion.Format(Number());
        }

        private static string? Informational()
        {
            return Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;
        }

        private static bool TryLeading(string? text, out Version version)
        {
            version = new Version(0, 0, 0);
            if (string.IsNullOrWhiteSpace(text))
                return false;

            string head = text.Split('+')[0].Trim();
            int dash = head.IndexOf('-');
            if (dash >= 0)
                head = head[..dash];

            return ReleaseVersion.TryParseStable(head, out version);
        }
    }
}
