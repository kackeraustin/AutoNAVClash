using System;
using System.IO;
using ClashTestCreator.Models;

namespace ClashTestCreator.Core
{
    public class ConfigurationManager
    {
        private static readonly string ConfigDirectory =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "ClashTestCreator");

        private static readonly string ConfigFilePath =
            Path.Combine(ConfigDirectory, "config.xml");

        private static readonly string PresetsDirectory =
            Path.Combine(ConfigDirectory, "Presets");

        static ConfigurationManager()
        {
            // Ensure directories exist
            if (!Directory.Exists(ConfigDirectory))
                Directory.CreateDirectory(ConfigDirectory);

            if (!Directory.Exists(PresetsDirectory))
                Directory.CreateDirectory(PresetsDirectory);
        }

        /// <summary>
        /// Loads the default configuration
        /// </summary>
        public static ClashTestConfig LoadConfig()
        {
            try
            {
                return ClashTestConfig.Load(ConfigFilePath);
            }
            catch
            {
                return new ClashTestConfig();
            }
        }

        /// <summary>
        /// Saves the default configuration
        /// </summary>
        public static void SaveConfig(ClashTestConfig config)
        {
            try
            {
                config.Save(ConfigFilePath);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to save configuration: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Saves a configuration preset
        /// </summary>
        public static void SavePreset(ClashTestConfig config, string presetName)
        {
            if (string.IsNullOrWhiteSpace(presetName))
                throw new ArgumentException("Preset name cannot be empty", nameof(presetName));

            // Sanitize filename
            var safeFileName = GetSafeFileName(presetName);
            var presetPath = Path.Combine(PresetsDirectory, $"{safeFileName}.xml");

            try
            {
                config.Save(presetPath);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to save preset '{presetName}': {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Loads a configuration preset
        /// </summary>
        public static ClashTestConfig LoadPreset(string presetName)
        {
            if (string.IsNullOrWhiteSpace(presetName))
                throw new ArgumentException("Preset name cannot be empty", nameof(presetName));

            var safeFileName = GetSafeFileName(presetName);
            var presetPath = Path.Combine(PresetsDirectory, $"{safeFileName}.xml");

            if (!File.Exists(presetPath))
                throw new FileNotFoundException($"Preset '{presetName}' not found");

            try
            {
                return ClashTestConfig.Load(presetPath);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to load preset '{presetName}': {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Gets all available preset names
        /// </summary>
        public static string[] GetPresetNames()
        {
            try
            {
                var files = Directory.GetFiles(PresetsDirectory, "*.xml");
                var names = new string[files.Length];

                for (int i = 0; i < files.Length; i++)
                {
                    names[i] = Path.GetFileNameWithoutExtension(files[i]);
                }

                return names;
            }
            catch
            {
                return new string[0];
            }
        }

        /// <summary>
        /// Deletes a preset
        /// </summary>
        public static void DeletePreset(string presetName)
        {
            if (string.IsNullOrWhiteSpace(presetName))
                throw new ArgumentException("Preset name cannot be empty", nameof(presetName));

            var safeFileName = GetSafeFileName(presetName);
            var presetPath = Path.Combine(PresetsDirectory, $"{safeFileName}.xml");

            if (File.Exists(presetPath))
            {
                File.Delete(presetPath);
            }
        }

        /// <summary>
        /// Exports configuration to a file
        /// </summary>
        public static void ExportConfig(ClashTestConfig config, string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path cannot be empty", nameof(filePath));

            try
            {
                config.Save(filePath);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to export configuration: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Imports configuration from a file
        /// </summary>
        public static ClashTestConfig ImportConfig(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path cannot be empty", nameof(filePath));

            if (!File.Exists(filePath))
                throw new FileNotFoundException("Configuration file not found", filePath);

            try
            {
                return ClashTestConfig.Load(filePath);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to import configuration: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Sanitizes a filename
        /// </summary>
        private static string GetSafeFileName(string fileName)
        {
            var invalid = Path.GetInvalidFileNameChars();
            foreach (var c in invalid)
            {
                fileName = fileName.Replace(c, '_');
            }
            return fileName;
        }

        /// <summary>
        /// Resets configuration to defaults
        /// </summary>
        public static ClashTestConfig ResetToDefaults()
        {
            return new ClashTestConfig();
        }
    }
}
