using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Navisworks.Api;
using ClashTestCreator.Models;

namespace ClashTestCreator.Core
{
    public class SearchSetManager
    {
        private readonly Document _document;

        public SearchSetManager(Document document)
        {
            _document = document ?? throw new ArgumentNullException(nameof(document));
        }

        /// <summary>
        /// Finds all root folders in the document's saved searches
        /// </summary>
        public List<GroupItem> GetAllRootFolders()
        {
            var folders = new List<GroupItem>();

            try
            {
                // Access saved search sets through the document
                var root = _document.SelectionSets.RootItem;

                if (root != null)
                {
                    foreach (SavedItem item in root.Children)
                    {
                        if (item is GroupItem groupItem)
                        {
                            folders.Add(groupItem);
                        }
                    }
                }
            }
            catch
            {
                // Return empty list if unable to access
            }

            return folders;
        }

        /// <summary>
        /// Finds a folder by name, supporting flexible naming
        /// </summary>
        public GroupItem FindFolderByName(string folderName, bool exactMatch = false)
        {
            try
            {
                var root = _document.SelectionSets.RootItem;
                if (root == null) return null;

                return FindFolderRecursive(root.Children, folderName, exactMatch);
            }
            catch
            {
                return null;
            }
        }

        private GroupItem FindFolderRecursive(SavedItemCollection parent, string folderName, bool exactMatch)
        {
            foreach (SavedItem item in parent)
            {
                if (item is GroupItem groupItem)
                {
                    bool isMatch = exactMatch
                        ? groupItem.DisplayName.Equals(folderName, StringComparison.Ordinal)
                        : groupItem.DisplayName.IndexOf(folderName, StringComparison.OrdinalIgnoreCase) >= 0;

                    if (isMatch)
                        return groupItem;

                    // Search recursively in children
                    var found = FindFolderInGroup(groupItem, folderName, exactMatch);
                    if (found != null)
                        return found;
                }
            }

            return null;
        }

        private GroupItem FindFolderInGroup(GroupItem parent, string folderName, bool exactMatch)
        {
            var children = parent.Children;
            foreach (SavedItem item in children)
            {
                if (item is GroupItem groupItem)
                {
                    bool isMatch = exactMatch
                        ? groupItem.DisplayName.Equals(folderName, StringComparison.Ordinal)
                        : groupItem.DisplayName.IndexOf(folderName, StringComparison.OrdinalIgnoreCase) >= 0;

                    if (isMatch)
                        return groupItem;

                    var found = FindFolderInGroup(groupItem, folderName, exactMatch);
                    if (found != null)
                        return found;
                }
            }
            return null;
        }

        /// <summary>
        /// Gets all search sets within a folder (non-recursive)
        /// </summary>
        public List<SavedItem> GetSearchSetsInFolder(GroupItem folder)
        {
            var searchSets = new List<SavedItem>();

            if (folder == null)
                return searchSets;

            try
            {
                var children = folder.Children;
                foreach (SavedItem item in children)
                {
                    // Check if it's a search (not a folder)
                    if (!(item is GroupItem))
                    {
                        searchSets.Add(item);
                    }
                }
            }
            catch
            {
                // Return empty list on error
            }

            return searchSets;
        }

        /// <summary>
        /// Gets all immediate child folders within a parent folder
        /// </summary>
        public List<GroupItem> GetChildFolders(GroupItem parentFolder)
        {
            var folders = new List<GroupItem>();

            if (parentFolder == null)
                return folders;

            try
            {
                var children = parentFolder.Children;
                foreach (SavedItem item in children)
                {
                    if (item is GroupItem groupItem)
                    {
                        folders.Add(groupItem);
                    }
                }
            }
            catch
            {
                // Return empty list on error
            }

            return folders;
        }

        /// <summary>
        /// Extracts discipline information from the discipline folder
        /// </summary>
        public List<DisciplineInfo> ExtractDisciplines(string disciplineFolderName, string clashTestFolderName)
        {
            var disciplines = new List<DisciplineInfo>();

            // Find discipline folder
            var disciplineFolder = FindFolderByName(disciplineFolderName);
            if (disciplineFolder == null)
            {
                throw new InvalidOperationException($"Could not find discipline folder: '{disciplineFolderName}'");
            }

            // Find clash test folder
            var clashTestFolder = FindFolderByName(clashTestFolderName);
            if (clashTestFolder == null)
            {
                throw new InvalidOperationException($"Could not find clash test folder: '{clashTestFolderName}'");
            }

            // Get all discipline search sets
            var disciplineSearchSets = GetSearchSetsInFolder(disciplineFolder);

            foreach (var searchSet in disciplineSearchSets)
            {
                var discipline = new DisciplineInfo(searchSet.DisplayName)
                {
                    DisciplineSearchSet = searchSet
                };

                // Try to find corresponding folder in clash test structure
                var disciplineClashFolder = FindChildFolderByName(clashTestFolder, searchSet.DisplayName);

                if (disciplineClashFolder != null)
                {
                    discipline.ClashTestFolder = disciplineClashFolder;
                    discipline.SelectionSearchSets = GetSearchSetsInFolder(disciplineClashFolder);
                }
                else
                {
                    discipline.IsValid = false;
                    discipline.ValidationErrors.Add($"No matching folder found in '{clashTestFolderName}' for discipline '{searchSet.DisplayName}'");
                }

                disciplines.Add(discipline);
            }

            return disciplines;
        }

        /// <summary>
        /// Finds a child folder by name within a parent folder
        /// </summary>
        private GroupItem FindChildFolderByName(GroupItem parentFolder, string folderName)
        {
            if (parentFolder == null)
                return null;

            try
            {
                var children = parentFolder.Children;
                foreach (SavedItem item in children)
                {
                    if (item is GroupItem groupItem)
                    {
                        if (groupItem.DisplayName.Equals(folderName, StringComparison.OrdinalIgnoreCase))
                        {
                            return groupItem;
                        }
                    }
                }
            }
            catch
            {
                // Return null on error
            }

            return null;
        }

        /// <summary>
        /// Validates the search set structure
        /// </summary>
        public ValidationResult ValidateStructure(string disciplineFolderName, string clashTestFolderName)
        {
            var result = new ValidationResult();

            // Check if discipline folder exists
            var disciplineFolder = FindFolderByName(disciplineFolderName);
            if (disciplineFolder == null)
            {
                result.AddError($"Discipline folder '{disciplineFolderName}' not found.");

                // Suggest alternatives
                var rootFolders = GetAllRootFolders();
                if (rootFolders.Any())
                {
                    result.AddSuggestion("Available root folders:");
                    foreach (var folder in rootFolders)
                    {
                        result.AddSuggestion($"  - {folder.DisplayName}");
                    }
                }

                return result;
            }

            // Check if clash test folder exists
            var clashTestFolder = FindFolderByName(clashTestFolderName);
            if (clashTestFolder == null)
            {
                result.AddError($"Clash test folder '{clashTestFolderName}' not found.");

                var rootFolders = GetAllRootFolders();
                if (rootFolders.Any())
                {
                    result.AddSuggestion("Available root folders:");
                    foreach (var folder in rootFolders)
                    {
                        result.AddSuggestion($"  - {folder.DisplayName}");
                    }
                }

                return result;
            }

            // Check if discipline folder has search sets
            var disciplineSearchSets = GetSearchSetsInFolder(disciplineFolder);
            if (!disciplineSearchSets.Any())
            {
                result.AddError($"Discipline folder '{disciplineFolderName}' contains no search sets.");
                return result;
            }

            // Check if each discipline has a corresponding folder
            var clashTestSubFolders = GetChildFolders(clashTestFolder);
            foreach (var searchSet in disciplineSearchSets)
            {
                var matchingFolder = clashTestSubFolders.FirstOrDefault(f =>
                    f.DisplayName.Equals(searchSet.DisplayName, StringComparison.OrdinalIgnoreCase));

                if (matchingFolder == null)
                {
                    result.AddWarning($"No matching folder in '{clashTestFolderName}' for discipline '{searchSet.DisplayName}'");
                }
                else
                {
                    // Check if the folder has search sets
                    var selectionSets = GetSearchSetsInFolder(matchingFolder);
                    if (!selectionSets.Any())
                    {
                        result.AddWarning($"Folder '{clashTestFolderName}/{searchSet.DisplayName}' contains no search sets for selections.");
                        result.AddSuggestion($"Consider adding search sets to '{searchSet.DisplayName}' folder. Suggested types:");
                        result.AddSuggestion("  - Level-based search sets (e.g., 'Level 1', 'Level 2')");
                        result.AddSuggestion("  - Category-based search sets (e.g., 'Walls', 'Floors', 'Structural Framing')");
                        result.AddSuggestion("  - Property-based search sets (e.g., by Department, System)");
                        result.AddSuggestion("  - Layer-based search sets (for CAD models)");
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// Suggests search set creation options when folders are empty
        /// </summary>
        public List<string> GetSearchSetSuggestions()
        {
            return new List<string>
            {
                "Level-based search sets (e.g., 'Level 1', 'Level 2', 'Level 3')",
                "Category-based search sets (e.g., 'Walls', 'Floors', 'Columns', 'Beams')",
                "System Type search sets (e.g., 'Domestic Water', 'Sanitary', 'HVAC Supply')",
                "Custom Property search sets (e.g., by Department, Phase, Designer)",
                "Layer-based search sets (for CAD/DWG models)",
                "File/Model-based search sets (by source file)",
                "Material-based search sets"
            };
        }
    }
}
