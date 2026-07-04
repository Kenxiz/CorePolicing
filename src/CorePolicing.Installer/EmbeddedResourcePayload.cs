using System;
using System.IO;
using System.Reflection;

namespace CorePolicing.Installer
{
    internal static class EmbeddedResourcePayload
    {
        public static bool TryWrite(string sourceRelativePath, string targetPath)
        {
            string normalized = sourceRelativePath.Replace('\\', '/');
            if (!StringComparer.OrdinalIgnoreCase.Equals(normalized, "plugins/LSPDFR/CorePolicing.dll"))
            {
                return false;
            }

            Assembly assembly = Assembly.GetExecutingAssembly();
            using (Stream input = assembly.GetManifestResourceStream("CorePolicing.dll"))
            {
                if (input == null)
                {
                    return false;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(targetPath));
                using (FileStream output = File.Create(targetPath))
                {
                    input.CopyTo(output);
                }
            }

            return true;
        }
    }
}
