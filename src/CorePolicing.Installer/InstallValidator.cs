using System;
using System.Collections.Generic;
using System.IO;

namespace CorePolicing.Installer
{
    internal sealed class InstallValidator
    {
        private readonly InstallManifest _manifest;

        public InstallValidator(InstallManifest manifest)
        {
            _manifest = manifest;
        }

        public InstallValidationResult Validate(string gtaDirectory)
        {
            InstallValidationResult result = new InstallValidationResult();

            if (string.IsNullOrWhiteSpace(gtaDirectory))
            {
                result.Errors.Add("Select the GTA V directory.");
                return result;
            }

            if (!Directory.Exists(gtaDirectory))
            {
                result.Errors.Add("The selected directory does not exist.");
                return result;
            }

            string gtaExecutable = Path.Combine(gtaDirectory, _manifest.RequiredGameFile);
            if (!File.Exists(gtaExecutable))
            {
                result.Errors.Add("GTA5.exe was not found in the selected directory.");
            }

            foreach (ManifestFile file in _manifest.Files)
            {
                string target = Path.Combine(gtaDirectory, file.Target);
                if (file.Required && !File.Exists(target))
                {
                    result.MissingFiles.Add(file.Target);
                }
            }

            foreach (string directory in _manifest.Directories)
            {
                string target = Path.Combine(gtaDirectory, directory);
                if (!Directory.Exists(target))
                {
                    result.MissingDirectories.Add(directory);
                }
            }

            return result;
        }
    }

    internal sealed class InstallValidationResult
    {
        public List<string> Errors { get; private set; }
        public List<string> MissingFiles { get; private set; }
        public List<string> MissingDirectories { get; private set; }

        public InstallValidationResult()
        {
            Errors = new List<string>();
            MissingFiles = new List<string>();
            MissingDirectories = new List<string>();
        }

        public bool IsHealthy
        {
            get { return Errors.Count == 0 && MissingFiles.Count == 0 && MissingDirectories.Count == 0; }
        }

        public string ToStatusText()
        {
            if (IsHealthy)
            {
                return "CorePolicing installation is healthy.";
            }

            List<string> lines = new List<string>();
            lines.Add("CorePolicing installation needs attention.");
            lines.Add(string.Empty);

            foreach (string error in Errors)
            {
                lines.Add("- " + error);
            }

            foreach (string file in MissingFiles)
            {
                lines.Add("- Missing file: " + file);
            }

            foreach (string directory in MissingDirectories)
            {
                lines.Add("- Missing folder: " + directory);
            }

            return string.Join(Environment.NewLine, lines.ToArray());
        }
    }
}
