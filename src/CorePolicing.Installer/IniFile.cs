using System;
using System.Collections.Generic;
using System.IO;

namespace CorePolicing.Installer
{
    internal sealed class IniFile
    {
        private readonly Dictionary<string, Dictionary<string, string>> _sections;

        private IniFile()
        {
            _sections = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);
        }

        public static IniFile Load(string path)
        {
            IniFile ini = new IniFile();
            string currentSection = "CorePolicing";

            if (!File.Exists(path))
            {
                return ini;
            }

            foreach (string rawLine in File.ReadAllLines(path))
            {
                string line = rawLine.Trim();

                if (line.Length == 0 || line.StartsWith(";") || line.StartsWith("#"))
                {
                    continue;
                }

                if (line.StartsWith("[") && line.EndsWith("]"))
                {
                    currentSection = line.Substring(1, line.Length - 2).Trim();
                    ini.EnsureSection(currentSection);
                    continue;
                }

                int equals = line.IndexOf('=');
                if (equals <= 0)
                {
                    continue;
                }

                string key = line.Substring(0, equals).Trim();
                string value = line.Substring(equals + 1).Trim();
                ini.Set(currentSection, key, value);
            }

            return ini;
        }

        public string Get(string section, string key, string fallback)
        {
            Dictionary<string, string> values;
            string value;
            return _sections.TryGetValue(section, out values) && values.TryGetValue(key, out value)
                ? value
                : fallback;
        }

        public void Set(string section, string key, string value)
        {
            EnsureSection(section);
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

                    foreach (KeyValuePair<string, string> value in section.Value)
                    {
                        writer.WriteLine(value.Key + "=" + value.Value);
                    }

                    writer.WriteLine();
                }
            }
        }

        private void EnsureSection(string section)
        {
            if (!_sections.ContainsKey(section))
            {
                _sections[section] = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            }
        }
    }
}
