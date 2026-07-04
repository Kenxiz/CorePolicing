using System.Globalization;
using System.IO;

namespace CorePolicing.Installer
{
    internal sealed class ConfigurationModel
    {
        public string DispatchProvider { get; set; }
        public string VoiceCommandProvider { get; set; }
        public string AIConversationProvider { get; set; }
        public string UiTheme { get; set; }
        public decimal UiScale { get; set; }
        public string LogLevel { get; set; }
        public bool CompatibilityScanning { get; set; }
        public bool AutomaticBackups { get; set; }
        public bool DeveloperMode { get; set; }

        public static ConfigurationModel Load(string gtaDirectory)
        {
            string path = GetConfigPath(gtaDirectory);
            IniFile ini = IniFile.Load(path);

            return new ConfigurationModel
            {
                DispatchProvider = ini.Get("Providers", "DispatchProvider", "CorePolicing"),
                VoiceCommandProvider = ini.Get("Providers", "VoiceCommandProvider", "Disabled"),
                AIConversationProvider = ini.Get("Providers", "AIConversationProvider", "Disabled"),
                UiTheme = ini.Get("Interface", "UiTheme", "Classic"),
                UiScale = ParseDecimal(ini.Get("Interface", "UiScale", "1.00"), 1.00m),
                LogLevel = ini.Get("Diagnostics", "LogLevel", "Info"),
                CompatibilityScanning = ParseBool(ini.Get("Diagnostics", "CompatibilityScanning", "true"), true),
                AutomaticBackups = ParseBool(ini.Get("Diagnostics", "AutomaticBackups", "true"), true),
                DeveloperMode = ParseBool(ini.Get("Diagnostics", "DeveloperMode", "false"), false)
            };
        }

        public void Save(string gtaDirectory)
        {
            string path = GetConfigPath(gtaDirectory);
            IniFile ini = IniFile.Load(path);

            ini.Set("CorePolicing", "Version", "0.1.0");
            ini.Set("CorePolicing", "FirstRun", "false");
            ini.Set("CorePolicing", "Profile", "Default");
            ini.Set("Providers", "DispatchProvider", DispatchProvider);
            ini.Set("Providers", "VoiceCommandProvider", VoiceCommandProvider);
            ini.Set("Providers", "AIConversationProvider", AIConversationProvider);
            ini.Set("Interface", "UiTheme", UiTheme);
            ini.Set("Interface", "UiScale", UiScale.ToString("0.00", CultureInfo.InvariantCulture));
            ini.Set("Diagnostics", "LogLevel", LogLevel);
            ini.Set("Diagnostics", "CompatibilityScanning", CompatibilityScanning ? "true" : "false");
            ini.Set("Diagnostics", "AutomaticBackups", AutomaticBackups ? "true" : "false");
            ini.Set("Diagnostics", "DeveloperMode", DeveloperMode ? "true" : "false");

            ini.Save(path);
        }

        public static string GetConfigPath(string gtaDirectory)
        {
            return Path.Combine(gtaDirectory, "plugins", "LSPDFR", "CorePolicing", "CorePolicing.ini");
        }

        private static decimal ParseDecimal(string value, decimal fallback)
        {
            decimal parsed;
            return decimal.TryParse(value, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out parsed)
                ? parsed
                : fallback;
        }

        private static bool ParseBool(string value, bool fallback)
        {
            bool parsed;
            return bool.TryParse(value, out parsed) ? parsed : fallback;
        }
    }
}
