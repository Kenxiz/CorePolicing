using System;
using System.IO;

namespace CorePolicing.Installer
{
    internal sealed class FileInstaller
    {
        private readonly InstallManifest _manifest;

        public FileInstaller(InstallManifest manifest)
        {
            _manifest = manifest;
        }

        public void Install(string gtaDirectory, IProgress<string> progress)
        {
            if (!Directory.Exists(AppPaths.PayloadDirectory))
            {
                Report(progress, "External payload folder was not found. Using embedded CorePolicing starter payload.");
            }

            foreach (string directory in _manifest.Directories)
            {
                string targetDirectory = Path.Combine(gtaDirectory, directory);
                Directory.CreateDirectory(targetDirectory);
                Report(progress, "Ensured folder: " + directory);
            }

            foreach (ManifestFile file in _manifest.Files)
            {
                string source = Path.Combine(AppPaths.PayloadDirectory, file.Source);
                string target = Path.Combine(gtaDirectory, file.Target);

                Directory.CreateDirectory(Path.GetDirectoryName(target));

                if (File.Exists(target))
                {
                    BackupExistingFile(gtaDirectory, target);
                }

                if (!File.Exists(source))
                {
                    if (EmbeddedResourcePayload.TryWrite(file.Source, target))
                    {
                        Report(progress, "Installed embedded resource: " + file.Target);
                        continue;
                    }

                    if (EmbeddedPayload.TryWrite(file.Source, target))
                    {
                        Report(progress, "Installed embedded payload: " + file.Target);
                        continue;
                    }

                    throw new FileNotFoundException("Payload file is missing.", source);
                }

                File.Copy(source, target, true);
                Report(progress, "Installed: " + file.Target);
            }
        }

        public void CopyInstallerToGameDirectory(string gtaDirectory, IProgress<string> progress)
        {
            string target = Path.Combine(gtaDirectory, Path.GetFileName(AppPaths.ExecutablePath));

            if (!StringComparer.OrdinalIgnoreCase.Equals(AppPaths.ExecutablePath, target))
            {
                File.Copy(AppPaths.ExecutablePath, target, true);
                Report(progress, "Copied installer to GTA V directory.");
            }

            string manifestTarget = Path.Combine(gtaDirectory, "install-manifest.xml");
            if (File.Exists(AppPaths.ManifestPath) && !StringComparer.OrdinalIgnoreCase.Equals(AppPaths.ManifestPath, manifestTarget))
            {
                File.Copy(AppPaths.ManifestPath, manifestTarget, true);
                Report(progress, "Copied installer manifest to GTA V directory.");
            }

            string payloadTarget = Path.Combine(gtaDirectory, "Payload");
            if (Directory.Exists(AppPaths.PayloadDirectory) && !StringComparer.OrdinalIgnoreCase.Equals(AppPaths.PayloadDirectory, payloadTarget))
            {
                CopyDirectory(AppPaths.PayloadDirectory, payloadTarget);
                Report(progress, "Copied installer payload to GTA V directory.");
            }
        }

        private static void BackupExistingFile(string gtaDirectory, string filePath)
        {
            string backupDirectory = Path.Combine(gtaDirectory, "plugins", "LSPDFR", "CorePolicing", "Backups");
            Directory.CreateDirectory(backupDirectory);

            string fileName = Path.GetFileName(filePath);
            string stamp = DateTime.Now.ToString("yyyyMMdd-HHmmss");
            string backupPath = Path.Combine(backupDirectory, fileName + "." + stamp + ".bak");
            File.Copy(filePath, backupPath, true);
        }

        private static void Report(IProgress<string> progress, string message)
        {
            if (progress != null)
            {
                progress.Report(message);
            }
        }

        private static void CopyDirectory(string sourceDirectory, string targetDirectory)
        {
            Directory.CreateDirectory(targetDirectory);

            foreach (string directory in Directory.GetDirectories(sourceDirectory, "*", SearchOption.AllDirectories))
            {
                string relativeDirectory = directory.Substring(sourceDirectory.Length).TrimStart(Path.DirectorySeparatorChar);
                Directory.CreateDirectory(Path.Combine(targetDirectory, relativeDirectory));
            }

            foreach (string file in Directory.GetFiles(sourceDirectory, "*", SearchOption.AllDirectories))
            {
                string relativeFile = file.Substring(sourceDirectory.Length).TrimStart(Path.DirectorySeparatorChar);
                string targetFile = Path.Combine(targetDirectory, relativeFile);
                Directory.CreateDirectory(Path.GetDirectoryName(targetFile));
                File.Copy(file, targetFile, true);
            }
        }
    }
}
