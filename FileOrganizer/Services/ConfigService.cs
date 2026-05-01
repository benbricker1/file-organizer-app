using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using FileOrganizerApp.Models;

namespace FileOrganizerApp.Services
{
    public class ConfigService
    {
        public AppConfig LoadConfig(string configPath)
        {
            if (!File.Exists(configPath))
            {
                throw new FileNotFoundException($"Config file not found: {configPath}");
            }

            var json = File.ReadAllText(configPath);
            var config = JsonSerializer.Deserialize<AppConfig>(json);

            if (config == null)
            {
                throw new Exception("Failed to load configuration.");
            }

            return config;
        }
    }
}
