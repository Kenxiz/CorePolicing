using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Linq;

namespace CorePolicing.Installer
{
    internal sealed class InstallManifest
    {
        public string Product { get; private set; }
        public string Version { get; private set; }
        public string RequiredGameFile { get; private set; }
        public List<ManifestFile> Files { get; private set; }
        public List<string> Directories { get; private set; }

        private InstallManifest()
        {
            Files = new List<ManifestFile>();
            Directories = new List<string>();
        }

        public static InstallManifest Load(string path)
        {
            if (!File.Exists(path))
            {
                return CreateDefault();
            }

            XDocument document = XDocument.Load(path);
            XElement root = document.Root;
            if (root == null || root.Name != "installManifest")
            {
                throw new InvalidDataException("The install manifest is invalid.");
            }

            InstallManifest manifest = new InstallManifest();
            manifest.Product = ReadAttribute(root, "product", "CorePolicing");
            manifest.Version = ReadAttribute(root, "version", "0.0.0");

            XElement requiredGameFile = root.Element("requiredGameFile");
            manifest.RequiredGameFile = requiredGameFile == null
                ? "GTA5.exe"
                : ReadAttribute(requiredGameFile, "relativePath", "GTA5.exe");

            foreach (XElement file in root.Elements("file"))
            {
                manifest.Files.Add(new ManifestFile(
                    Normalize(ReadAttribute(file, "source", string.Empty)),
                    Normalize(ReadAttribute(file, "target", string.Empty)),
                    ReadBool(file, "required", true),
                    ReadBool(file, "config", false)));
            }

            foreach (XElement directory in root.Elements("directory"))
            {
                manifest.Directories.Add(Normalize(ReadAttribute(directory, "target", string.Empty)));
            }

            return manifest;
        }

        private static InstallManifest CreateDefault()
        {
            InstallManifest manifest = new InstallManifest();
            manifest.Product = "CorePolicing";
            manifest.Version = "0.1.0";
            manifest.RequiredGameFile = "GTA5.exe";
            manifest.Files.Add(new ManifestFile(
                Normalize("plugins/LSPDFR/CorePolicing.dll"),
                Normalize("plugins/LSPDFR/CorePolicing.dll"),
                true,
                false));
            manifest.Files.Add(new ManifestFile(
                Normalize("plugins/LSPDFR/CorePolicing/CorePolicing.ini"),
                Normalize("plugins/LSPDFR/CorePolicing/CorePolicing.ini"),
                true,
                true));
            manifest.Files.Add(new ManifestFile(
                Normalize("plugins/LSPDFR/CorePolicing/modules.json"),
                Normalize("plugins/LSPDFR/CorePolicing/modules.json"),
                true,
                false));
            manifest.Files.Add(new ManifestFile(
                Normalize("plugins/LSPDFR/CorePolicing/Localization/en-US.json"),
                Normalize("plugins/LSPDFR/CorePolicing/Localization/en-US.json"),
                true,
                false));
            manifest.Directories.Add(Normalize("plugins/LSPDFR/CorePolicing/Logs"));
            return manifest;
        }

        private static string ReadAttribute(XElement element, string name, string fallback)
        {
            XAttribute attribute = element.Attribute(name);
            return attribute == null ? fallback : attribute.Value;
        }

        private static bool ReadBool(XElement element, string name, bool fallback)
        {
            XAttribute attribute = element.Attribute(name);
            bool value;
            return attribute != null && bool.TryParse(attribute.Value, out value) ? value : fallback;
        }

        private static string Normalize(string relativePath)
        {
            return relativePath.Replace('/', Path.DirectorySeparatorChar).Replace('\\', Path.DirectorySeparatorChar);
        }
    }

    internal sealed class ManifestFile
    {
        public string Source { get; private set; }
        public string Target { get; private set; }
        public bool Required { get; private set; }
        public bool IsConfig { get; private set; }

        public ManifestFile(string source, string target, bool required, bool isConfig)
        {
            Source = source;
            Target = target;
            Required = required;
            IsConfig = isConfig;
        }
    }
}
