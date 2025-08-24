using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace _15.VideojetControl
{
    public class ConfigManager
    {
        public string ConfigFilePath { get; private set; }

        public ConfigManager(string path = "config.txt")
        {
            ConfigFilePath = path;
        }

        // Read all Config values
        public List<string> LoadConfig()
        {
            var list = new List<string>();
            if (File.Exists(ConfigFilePath))
            {
                foreach (var line in File.ReadAllLines(ConfigFilePath))
                {
                    if (!string.IsNullOrWhiteSpace(line))
                        list.Add(line.Trim());
                }
            }
            return list;
        }

        // Save all Config values
        public void SaveConfig(List<string> ipPorts)
        {
            File.WriteAllLines(ConfigFilePath, ipPorts);
        }

        // Add new device
        public void AddConfig(string ipPort)
        {
            var list = LoadConfig();
            if (!list.Contains(ipPort))
            {
                list.Add(ipPort);
                SaveConfig(list);
            }
        }

        // Delete device
        public void RemoveConfig(string ipPort)
        {
            var list = LoadConfig();
            if (list.Contains(ipPort))
            {
                list.Remove(ipPort);
                SaveConfig(list);
            }
        }
    }

    public class SettingIP
    {
        public string Device { get; set; }
        public string IP = string.Empty;
        public string Port = string.Empty;
    }
}
