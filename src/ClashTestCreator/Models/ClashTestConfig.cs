using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

namespace ClashTestCreator.Models
{
    [Serializable]
    public class ClashTestConfig
    {
        public string DisciplineFolderName { get; set; }
        public string ClashTestFolderName { get; set; }
        public bool OverwriteExistingTests { get; set; }
        public bool SkipExistingTests { get; set; }
        public bool AddTimestampToTests { get; set; }
        public bool ShowPreview { get; set; }
        public bool ShowProgressBar { get; set; }
        public bool ShowSummary { get; set; }
        public DateTime LastUsed { get; set; }
        public List<string> RecentDisciplineFolders { get; set; }
        public List<string> RecentClashTestFolders { get; set; }

        public ClashTestConfig()
        {
            // Defaults
            DisciplineFolderName = "1. DISCIPLINES";
            ClashTestFolderName = "2. CLASH TEST";
            OverwriteExistingTests = true;
            SkipExistingTests = false;
            AddTimestampToTests = false;
            ShowPreview = true;
            ShowProgressBar = true;
            ShowSummary = true;
            LastUsed = DateTime.Now;
            RecentDisciplineFolders = new List<string>();
            RecentClashTestFolders = new List<string>();
        }

        public void Save(string filePath)
        {
            LastUsed = DateTime.Now;
            var serializer = new XmlSerializer(typeof(ClashTestConfig));
            using (var writer = new StreamWriter(filePath))
            {
                serializer.Serialize(writer, this);
            }
        }

        public static ClashTestConfig Load(string filePath)
        {
            if (!File.Exists(filePath))
                return new ClashTestConfig();

            try
            {
                var serializer = new XmlSerializer(typeof(ClashTestConfig));
                using (var reader = new StreamReader(filePath))
                {
                    return (ClashTestConfig)serializer.Deserialize(reader);
                }
            }
            catch
            {
                return new ClashTestConfig();
            }
        }

        public void AddToRecent(string disciplineFolder, string clashTestFolder)
        {
            if (!string.IsNullOrEmpty(disciplineFolder))
            {
                RecentDisciplineFolders.Remove(disciplineFolder);
                RecentDisciplineFolders.Insert(0, disciplineFolder);
                if (RecentDisciplineFolders.Count > 10)
                    RecentDisciplineFolders.RemoveAt(10);
            }

            if (!string.IsNullOrEmpty(clashTestFolder))
            {
                RecentClashTestFolders.Remove(clashTestFolder);
                RecentClashTestFolders.Insert(0, clashTestFolder);
                if (RecentClashTestFolders.Count > 10)
                    RecentClashTestFolders.RemoveAt(10);
            }
        }
    }
}
