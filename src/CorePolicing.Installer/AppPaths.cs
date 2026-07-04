using System;
using System.IO;
using System.Windows.Forms;

namespace CorePolicing.Installer
{
    internal static class AppPaths
    {
        public static string ApplicationDirectory
        {
            get { return AppDomain.CurrentDomain.BaseDirectory.TrimEnd(Path.DirectorySeparatorChar); }
        }

        public static string ManifestPath
        {
            get { return Path.Combine(ApplicationDirectory, "install-manifest.xml"); }
        }

        public static string PayloadDirectory
        {
            get { return Path.Combine(ApplicationDirectory, "Payload"); }
        }

        public static string SettingsDirectory
        {
            get
            {
                string path = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "CorePolicing");
                Directory.CreateDirectory(path);
                return path;
            }
        }

        public static string InstallerSettingsPath
        {
            get { return Path.Combine(SettingsDirectory, "installer.settings.xml"); }
        }

        public static string ExecutablePath
        {
            get { return Application.ExecutablePath; }
        }
    }
}
