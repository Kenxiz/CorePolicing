using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace CorePolicing.Installer
{
    internal static class EmbeddedPayload
    {
        private static readonly Dictionary<string, string> Files = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            {
                Normalize("plugins/LSPDFR/CorePolicing/CorePolicing.ini"),
                @"[CorePolicing]
Version=0.1.0
FirstRun=true
Profile=Default

[Providers]
DispatchProvider=CorePolicing
VoiceCommandProvider=Disabled
AIConversationProvider=Disabled

[Interface]
UiTheme=Classic
UiScale=1.00
Opacity=1.00

[Diagnostics]
LogLevel=Info
CompatibilityScanning=true
AutomaticBackups=true
DeveloperMode=false

[Performance]
OptimizationLevel=Balanced
AdaptiveUpdateFrequency=true
DiagnosticsOverlay=false
"
            },
            {
                Normalize("plugins/LSPDFR/CorePolicing/modules.json"),
                @"{
  ""schemaVersion"": 1,
  ""modules"": [
    {
      ""id"": ""incident-engine"",
      ""name"": ""Incident Engine"",
      ""enabled"": true,
      ""required"": true
    },
    {
      ""id"": ""compatibility-manager"",
      ""name"": ""Compatibility Manager"",
      ""enabled"": true,
      ""required"": true
    },
    {
      ""id"": ""configuration-center"",
      ""name"": ""Configuration Center"",
      ""enabled"": true,
      ""required"": true
    }
  ]
}
"
            },
            {
                Normalize("plugins/LSPDFR/CorePolicing/Localization/en-US.json"),
                @"{
  ""CorePolicing.ProductName"": ""CorePolicing"",
  ""CorePolicing.ConfigurationCenter"": ""Configuration Center"",
  ""CorePolicing.InstallationHealthy"": ""CorePolicing installation is healthy."",
  ""CorePolicing.InstallationNeedsRepair"": ""CorePolicing installation needs repair.""
}
"
            }
        };

        public static bool TryWrite(string sourceRelativePath, string targetPath)
        {
            string content;
            if (!Files.TryGetValue(Normalize(sourceRelativePath), out content))
            {
                return false;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(targetPath));
            File.WriteAllText(targetPath, content, new UTF8Encoding(false));
            return true;
        }

        private static string Normalize(string relativePath)
        {
            return relativePath.Replace('/', Path.DirectorySeparatorChar).Replace('\\', Path.DirectorySeparatorChar);
        }
    }
}
