using System.IO;
using System.Xml.Linq;

namespace CorePolicing.Installer
{
    internal sealed class InstallerSettings
    {
        public string LastGtaDirectory { get; set; }

        public static InstallerSettings Load()
        {
            InstallerSettings settings = new InstallerSettings();

            if (!File.Exists(AppPaths.InstallerSettingsPath))
            {
                return settings;
            }

            XDocument document = XDocument.Load(AppPaths.InstallerSettingsPath);
            XElement root = document.Root;
            if (root == null)
            {
                return settings;
            }

            XElement lastDirectory = root.Element("lastGtaDirectory");
            settings.LastGtaDirectory = lastDirectory == null ? null : lastDirectory.Value;
            return settings;
        }

        public void Save()
        {
            XDocument document = new XDocument(
                new XElement("installerSettings",
                    new XElement("lastGtaDirectory", LastGtaDirectory ?? string.Empty)));

            document.Save(AppPaths.InstallerSettingsPath);
        }
    }
}
