using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using CorePolicing.Framework.Diagnostics;

namespace CorePolicing.Framework.Configuration
{
    public sealed class ConfigurationService
    {
        private readonly string _configPath;
        private readonly StructuredLogger _logger;

        public ConfigurationService(string gameDirectory, StructuredLogger logger)
        {
            _configPath = Path.Combine(gameDirectory, "plugins", "LSPDFR", "CorePolicing", "CorePolicing.ini");
            _logger = logger;
        }

        public CorePolicingConfiguration Load()
        {
            CorePolicingConfiguration config = CorePolicingConfiguration.CreateDefault();
            if (!File.Exists(_configPath))
            {
                Save(config);
                return config;
            }

            try
            {
                IniDocument ini = IniDocument.Load(_configPath);
                config.Providers.DispatchProvider = ini.Get("Providers", "DispatchProvider", config.Providers.DispatchProvider);
                config.Providers.VoiceCommandProvider = ini.Get("Providers", "VoiceCommandProvider", config.Providers.VoiceCommandProvider);
                config.Providers.AIConversationProvider = ini.Get("Providers", "AIConversationProvider", config.Providers.AIConversationProvider);
                config.Interface.UiTheme = ini.Get("Interface", "UiTheme", config.Interface.UiTheme);
                config.Interface.UiScale = ReadDecimal(ini.Get("Interface", "UiScale", "1.00"), 1.00m);
                config.Diagnostics.LogLevel = ini.Get("Diagnostics", "LogLevel", config.Diagnostics.LogLevel);
                config.Diagnostics.CompatibilityScanning = ReadBool(ini.Get("Diagnostics", "CompatibilityScanning", "true"), true);
                config.Diagnostics.AutomaticBackups = ReadBool(ini.Get("Diagnostics", "AutomaticBackups", "true"), true);
                config.Diagnostics.DeveloperMode = ReadBool(ini.Get("Diagnostics", "DeveloperMode", "false"), false);
                config.Performance.OptimizationLevel = ini.Get("Performance", "OptimizationLevel", config.Performance.OptimizationLevel);
                config.Performance.AdaptiveUpdateFrequency = ReadBool(ini.Get("Performance", "AdaptiveUpdateFrequency", "true"), true);
                config.Performance.DiagnosticsOverlay = ReadBool(ini.Get("Performance", "DiagnosticsOverlay", "false"), false);
            }
            catch (Exception ex)
            {
                _logger.Error("Configuration", "Configuration load failed. Safe defaults are being used.", ex);
            }

            Save(config);
            return config;
        }

        public void Save(CorePolicingConfiguration config)
        {
            IniDocument ini = new IniDocument();
            ini.Set("CorePolicing", "Version", config.Version);
            ini.Set("CorePolicing", "FirstRun", "false");
            ini.Set("CorePolicing", "Profile", config.Profile);
            ini.Set("Providers", "DispatchProvider", config.Providers.DispatchProvider);
            ini.Set("Providers", "VoiceCommandProvider", config.Providers.VoiceCommandProvider);
            ini.Set("Providers", "AIConversationProvider", config.Providers.AIConversationProvider);
            ini.Set("Interface", "UiTheme", config.Interface.UiTheme);
            ini.Set("Interface", "UiScale", config.Interface.UiScale.ToString("0.00", CultureInfo.InvariantCulture));
            ini.Set("Interface", "Opacity", config.Interface.Opacity.ToString("0.00", CultureInfo.InvariantCulture));
            ini.Set("Diagnostics", "LogLevel", config.Diagnostics.LogLevel);
            ini.Set("Diagnostics", "CompatibilityScanning", config.Diagnostics.CompatibilityScanning ? "true" : "false");
            ini.Set("Diagnostics", "AutomaticBackups", config.Diagnostics.AutomaticBackups ? "true" : "false");
            ini.Set("Diagnostics", "DeveloperMode", config.Diagnostics.DeveloperMode ? "true" : "false");
            ini.Set("Performance", "OptimizationLevel", config.Performance.OptimizationLevel);
            ini.Set("Performance", "AdaptiveUpdateFrequency", config.Performance.AdaptiveUpdateFrequency ? "true" : "false");
            ini.Set("Performance", "DiagnosticsOverlay", config.Performance.DiagnosticsOverlay ? "true" : "false");
            ini.Save(_configPath);
        }

        private static bool ReadBool(string value, bool fallback)
        {
            bool parsed;
            return bool.TryParse(value, out parsed) ? parsed : fallback;
        }

        private static decimal ReadDecimal(string value, decimal fallback)
        {
            decimal parsed;
            return decimal.TryParse(value, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out parsed) ? parsed : fallback;
        }
    }

    public sealed class CorePolicingConfiguration
    {
        public string Version;
        public string Profile;
        public ProviderSettings Providers;
        public InterfaceSettings Interface;
        public DiagnosticSettings Diagnostics;
        public PerformanceSettings Performance;
        public List<ModuleSetting> Modules;

        public static CorePolicingConfiguration CreateDefault()
        {
            CorePolicingConfiguration config = new CorePolicingConfiguration();
            config.Version = "0.1.0";
            config.Profile = "Default";
            config.Providers = new ProviderSettings();
            config.Interface = new InterfaceSettings();
            config.Diagnostics = new DiagnosticSettings();
            config.Performance = new PerformanceSettings();
            config.Modules = new List<ModuleSetting>();
            config.Modules.Add(new ModuleSetting("compatibility-manager", true));
            config.Modules.Add(new ModuleSetting("dispatch", true));
            config.Modules.Add(new ModuleSetting("interaction-system", true));
            config.Modules.Add(new ModuleSetting("ai-behavior", true));
            config.Modules.Add(new ModuleSetting("traffic-stop", true));
            config.Modules.Add(new ModuleSetting("search-evidence", true));
            config.Modules.Add(new ModuleSetting("backup-coordination", true));
            config.Modules.Add(new ModuleSetting("pursuit-management", true));
            config.Modules.Add(new ModuleSetting("records", true));
            return config;
        }

        public ModuleSetting GetModule(string id)
        {
            for (int i = 0; i < Modules.Count; i++)
            {
                if (StringComparer.OrdinalIgnoreCase.Equals(Modules[i].Id, id))
                {
                    return Modules[i];
                }
            }

            return null;
        }
    }

    public sealed class ProviderSettings
    {
        public string DispatchProvider = "CorePolicing";
        public string VoiceCommandProvider = "Disabled";
        public string AIConversationProvider = "Disabled";
    }

    public sealed class InterfaceSettings
    {
        public string UiTheme = "Classic";
        public decimal UiScale = 1.00m;
        public decimal Opacity = 1.00m;
    }

    public sealed class DiagnosticSettings
    {
        public string LogLevel = "Info";
        public bool CompatibilityScanning = true;
        public bool AutomaticBackups = true;
        public bool DeveloperMode = false;
    }

    public sealed class PerformanceSettings
    {
        public string OptimizationLevel = "Balanced";
        public bool AdaptiveUpdateFrequency = true;
        public bool DiagnosticsOverlay = false;
    }

    public sealed class ModuleSetting
    {
        public string Id;
        public bool Enabled;

        public ModuleSetting(string id, bool enabled)
        {
            Id = id;
            Enabled = enabled;
        }
    }

    internal sealed class IniDocument
    {
        private readonly Dictionary<string, Dictionary<string, string>> _sections = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);

        public static IniDocument Load(string path)
        {
            IniDocument document = new IniDocument();
            string section = "CorePolicing";

            foreach (string raw in File.ReadAllLines(path))
            {
                string line = raw.Trim();
                if (line.Length == 0 || line.StartsWith(";") || line.StartsWith("#"))
                {
                    continue;
                }

                if (line.StartsWith("[") && line.EndsWith("]"))
                {
                    section = line.Substring(1, line.Length - 2).Trim();
                    continue;
                }

                int equals = line.IndexOf('=');
                if (equals > 0)
                {
                    document.Set(section, line.Substring(0, equals).Trim(), line.Substring(equals + 1).Trim());
                }
            }

            return document;
        }

        public string Get(string section, string key, string fallback)
        {
            Dictionary<string, string> values;
            string value;
            return _sections.TryGetValue(section, out values) && values.TryGetValue(key, out value) ? value : fallback;
        }

        public void Set(string section, string key, string value)
        {
            if (!_sections.ContainsKey(section))
            {
                _sections[section] = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            }

            _sections[section][key] = value;
        }

        public void Save(string path)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            using (StreamWriter writer = new StreamWriter(path, false))
            {
                foreach (KeyValuePair<string, Dictionary<string, string>> section in _sections)
                {
                    writer.WriteLine("[" + section.Key + "]");
                    foreach (KeyValuePair<string, string> item in section.Value)
                    {
                        writer.WriteLine(item.Key + "=" + item.Value);
                    }
                    writer.WriteLine();
                }
            }
        }
    }
}
