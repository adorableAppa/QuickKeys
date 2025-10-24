using System;
using System.IO;
using System.Text.Json;
using QuickKeys.Core;

namespace QuickKeys.Services
{
    /// <summary>
    /// Manages loading and saving of macro configurations
    /// </summary>
    public class ConfigManager
    {
        private readonly string _configPath;
        private const string CONFIG_FILENAME = "quickkeys_config.json";

        public ConfigManager()
        {
            // Store config in AppData\Local\QuickKeys\
            string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string appFolder = Path.Combine(appDataPath, "QuickKeys");
            
            // Create directory if it doesn't exist
            if (!Directory.Exists(appFolder))
            {
                Directory.CreateDirectory(appFolder);
            }

            _configPath = Path.Combine(appFolder, CONFIG_FILENAME);
        }

        /// <summary>
        /// Saves all maps to JSON file
        /// </summary>
        public void SaveMaps(MacroMapManager mapManager)
        {
            try
            {
                var options = new JsonSerializerOptions
                {
                    WriteIndented = true
                };

                string json = JsonSerializer.Serialize(mapManager.Maps, options);
                File.WriteAllText(_configPath, json);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to save configuration: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Loads maps from JSON file
        /// </summary>
        public void LoadMaps(MacroMapManager mapManager)
        {
            try
            {
                if (!File.Exists(_configPath))
                {
                    // No config file yet, use defaults
                    return;
                }

                string json = File.ReadAllText(_configPath);
                var loadedMaps = JsonSerializer.Deserialize<System.Collections.Generic.List<MacroMap>>(json);

                if (loadedMaps != null && loadedMaps.Count == 4)
                {
                    mapManager.Maps.Clear();
                    mapManager.Maps.AddRange(loadedMaps);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to load configuration: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Gets the config file path
        /// </summary>
        public string GetConfigPath()
        {
            return _configPath;
        }

        /// <summary>
        /// Checks if config file exists
        /// </summary>
        public bool ConfigExists()
        {
            return File.Exists(_configPath);
        }
    }
}
