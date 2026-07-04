using System;
using System.Collections.Generic;
using System.IO;
using CorePolicing.Framework.Diagnostics;
using CorePolicing.Framework.Events;

namespace CorePolicing.Framework.Compatibility
{
    public sealed class CompatibilityManager
    {
        private readonly string _gameDirectory;
        private readonly CoreEventBus _events;
        private readonly StructuredLogger _logger;

        public CompatibilityManager(string gameDirectory, CoreEventBus events, StructuredLogger logger)
        {
            _gameDirectory = gameDirectory;
            _events = events;
            _logger = logger;
        }

        public CompatibilityReport Scan()
        {
            CompatibilityReport report = new CompatibilityReport();
            Add(report, "LSPDFR", "plugins/LSPDFR/LSPD First Response.dll", CompatibilityCategory.Integrated, "Required base framework.");
            Add(report, "ELS", "ELS.asi", CompatibilityCategory.Optional, "Emergency lighting integration is available when ELS is installed.");
            Add(report, "EUP", "plugins/EUPMenu.dll", CompatibilityCategory.Optional, "Uniform packs can be used by agency configuration.");
            Add(report, "NPCI", "plugins/LSPDFR/NPCI.dll", CompatibilityCategory.Optional, "Context can be shared with NPCI when enabled.");
            Add(report, "Grammar Police", "plugins/LSPDFR/GrammarPolice.dll", CompatibilityCategory.Optional, "Voice commands can register through Grammar Police.");
            Add(report, "Nexus Dispatch", "plugins/LSPDFR/NexusDispatch.dll", CompatibilityCategory.Integrated, "Dispatch provider can route through Nexus Dispatch.");
            Add(report, "StopThePed", "plugins/LSPDFR/StopThePed.dll", CompatibilityCategory.Redundant, "Traffic stop/search workflows are provided by CorePolicing.");
            Add(report, "Ultimate Backup", "plugins/LSPDFR/UltimateBackup.dll", CompatibilityCategory.Redundant, "Backup coordination is provided by CorePolicing.");
            Add(report, "CompuLite", "plugins/LSPDFR/CompuLite.dll", CompatibilityCategory.Redundant, "Records and reports are provided by CorePolicing.");

            _events.Publish(new CompatibilityScannedEvent(report));
            _logger.Info("Compatibility", "Detected " + report.Plugins.Count + " known plugin entries.");
            return report;
        }

        private void Add(CompatibilityReport report, string name, string relativePath, CompatibilityCategory category, string recommendation)
        {
            string path = Path.Combine(_gameDirectory, relativePath.Replace('/', Path.DirectorySeparatorChar));
            bool installed = File.Exists(path);
            report.Plugins.Add(new PluginCompatibility(name, installed, installed ? category : CompatibilityCategory.Unknown, recommendation));
        }
    }

    public sealed class CompatibilityReport
    {
        public List<PluginCompatibility> Plugins = new List<PluginCompatibility>();

        public bool IsInstalled(string pluginName)
        {
            for (int i = 0; i < Plugins.Count; i++)
            {
                if (StringComparer.OrdinalIgnoreCase.Equals(Plugins[i].Name, pluginName))
                {
                    return Plugins[i].Installed;
                }
            }

            return false;
        }
    }

    public sealed class PluginCompatibility
    {
        public string Name;
        public bool Installed;
        public CompatibilityCategory Category;
        public string Recommendation;

        public PluginCompatibility(string name, bool installed, CompatibilityCategory category, string recommendation)
        {
            Name = name;
            Installed = installed;
            Category = category;
            Recommendation = recommendation;
        }
    }

    public enum CompatibilityCategory
    {
        Integrated,
        Compatible,
        Redundant,
        Incompatible,
        Optional,
        Unknown
    }

    public sealed class CompatibilityScannedEvent
    {
        public CompatibilityReport Report;
        public CompatibilityScannedEvent(CompatibilityReport report) { Report = report; }
    }
}
