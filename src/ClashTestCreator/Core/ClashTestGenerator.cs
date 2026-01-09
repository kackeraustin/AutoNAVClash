using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.Navisworks.Api;
using Autodesk.Navisworks.Api.Clash;
using Autodesk.Navisworks.Api.Interop.ComApi;
using Autodesk.Navisworks.Api.DocumentParts;
using ClashTestCreator.Models;
using ComApiBridge = Autodesk.Navisworks.Api.ComApi.ComApiBridge;

namespace ClashTestCreator.Core
{
    public class ClashTestGenerator
    {
        private readonly Document _document;
        private readonly DocumentClash _documentClash;
        private readonly SearchSetManager _searchSetManager;

        public event EventHandler<ProgressEventArgs> ProgressChanged;
        public event EventHandler<TestCreatedEventArgs> TestCreated;

        public ClashTestGenerator(Document document)
        {
            _document = document ?? throw new ArgumentNullException(nameof(document));
            _documentClash = document.GetClash();
            _searchSetManager = new SearchSetManager(document);
        }

        /// <summary>
        /// Generates all unique discipline pair combinations
        /// </summary>
        public List<ClashTestPair> GenerateTestPairs(List<DisciplineInfo> disciplines)
        {
            var pairs = new List<ClashTestPair>();

            // Only include valid disciplines
            var validDisciplines = disciplines.Where(d => d.IsValid).ToList();

            for (int i = 0; i < validDisciplines.Count; i++)
            {
                for (int j = i + 1; j < validDisciplines.Count; j++)
                {
                    pairs.Add(new ClashTestPair(validDisciplines[i], validDisciplines[j]));
                }
            }

            return pairs;
        }

        /// <summary>
        /// Creates clash tests for all discipline pairs
        /// </summary>
        public ClashTestCreationResult CreateClashTests(
            List<ClashTestPair> testPairs,
            ClashTestConfig config,
            Action<int, int, string> progressCallback = null)
        {
            var result = new ClashTestCreationResult();
            int current = 0;
            int total = testPairs.Count;

            foreach (var pair in testPairs)
            {
                current++;
                string testName = pair.TestName;

                if (config.AddTimestampToTests)
                {
                    testName += $" [{DateTime.Now:yyyy-MM-dd HH-mm}]";
                }

                progressCallback?.Invoke(current, total, $"Creating test: {testName}");

                try
                {
                    // Check if test already exists
                    ClashTest existingTest = FindClashTestByName(testName);
                    bool testExists = existingTest != null;

                    if (testExists)
                    {
                        if (config.SkipExistingTests)
                        {
                            result.SkippedTests.Add(testName);
                            continue;
                        }
                        else if (config.OverwriteExistingTests)
                        {
                            // Will delete later, for now skip
                            existingTest = null;
                            result.OverwrittenTests.Add(testName);
                        }
                    }

                    // Create a fresh new clash test
                    ClashTest newTestCopy = new ClashTest();
                    newTestCopy.DisplayName = testName;
                    newTestCopy.TestType = ClashTestType.Hard;

                    // Set left selection using search set references
                    if (pair.LeftDiscipline.SelectionSearchSets.Any())
                    {
                        // Reference the search sets directly
                        var leftSearchSets = pair.LeftDiscipline.SelectionSearchSets
                            .Where(ss => ss is SelectionSet)
                            .Cast<SelectionSet>()
                            .ToList();

                        if (leftSearchSets.Any())
                        {
                            newTestCopy.SelectionA.SelectionSource.SearchSets.Clear();
                            foreach (var searchSet in leftSearchSets)
                            {
                                newTestCopy.SelectionA.SelectionSource.SearchSets.Add(searchSet);
                            }
                        }
                    }
                    else if (pair.LeftDiscipline.DisciplineSearchSet is SelectionSet discSet)
                    {
                        newTestCopy.SelectionA.SelectionSource.SearchSets.Clear();
                        newTestCopy.SelectionA.SelectionSource.SearchSets.Add(discSet);
                    }

                    // Set right selection using search set references
                    if (pair.RightDiscipline.SelectionSearchSets.Any())
                    {
                        // Reference the search sets directly
                        var rightSearchSets = pair.RightDiscipline.SelectionSearchSets
                            .Where(ss => ss is SelectionSet)
                            .Cast<SelectionSet>()
                            .ToList();

                        if (rightSearchSets.Any())
                        {
                            newTestCopy.SelectionB.SelectionSource.SearchSets.Clear();
                            foreach (var searchSet in rightSearchSets)
                            {
                                newTestCopy.SelectionB.SelectionSource.SearchSets.Add(searchSet);
                            }
                        }
                    }
                    else if (pair.RightDiscipline.DisciplineSearchSet is SelectionSet discSet)
                    {
                        newTestCopy.SelectionB.SelectionSource.SearchSets.Clear();
                        newTestCopy.SelectionB.SelectionSource.SearchSets.Add(discSet);
                    }

                    // Add the new test to the document
                    if (existingTest != null && config.OverwriteExistingTests)
                    {
                        _documentClash.TestsData.TestsEditTestFromCopy(existingTest, newTestCopy);
                    }
                    else
                    {
                        _documentClash.TestsData.TestsAddCopy(newTestCopy);
                    }

                    result.CreatedTests.Add(testName);

                    // Get the managed ClashTest object for event
                    ClashTest managedTest = FindClashTestByName(testName);
                    if (managedTest != null)
                    {
                        TestCreated?.Invoke(this, new TestCreatedEventArgs(testName, managedTest));
                    }
                }
                catch (Exception ex)
                {
                    result.FailedTests.Add(testName, ex.Message);
                }
            }

            return result;
        }

        /// <summary>
        /// Finds an existing clash test by name
        /// </summary>
        private ClashTest FindClashTestByName(string testName)
        {
            foreach (ClashTest test in _documentClash.TestsData.Tests)
            {
                if (test.DisplayName.Equals(testName, StringComparison.OrdinalIgnoreCase))
                {
                    return test;
                }
            }
            return null;
        }

        /// <summary>
        /// Deletes all clash tests that were created by this tool
        /// </summary>
        public int DeleteTestsByPattern(List<string> testNames)
        {
            // Note: Deletion is not implemented in this version
            // Users should manually delete tests from Clash Detective if needed
            return 0;
        }
    }

    public class ClashTestCreationResult
    {
        public List<string> CreatedTests { get; set; }
        public List<string> SkippedTests { get; set; }
        public List<string> OverwrittenTests { get; set; }
        public Dictionary<string, string> FailedTests { get; set; }

        public ClashTestCreationResult()
        {
            CreatedTests = new List<string>();
            SkippedTests = new List<string>();
            OverwrittenTests = new List<string>();
            FailedTests = new Dictionary<string, string>();
        }

        public int TotalProcessed => CreatedTests.Count + SkippedTests.Count + OverwrittenTests.Count + FailedTests.Count;
        public bool HasFailures => FailedTests.Any();
        public bool IsSuccessful => !HasFailures && (CreatedTests.Any() || OverwrittenTests.Any());

        public string GetSummary()
        {
            var lines = new List<string>
            {
                "=== Clash Test Creation Summary ===",
                "",
                $"Total Processed: {TotalProcessed}",
                $"Successfully Created: {CreatedTests.Count}",
                $"Overwritten: {OverwrittenTests.Count}",
                $"Skipped: {SkippedTests.Count}",
                $"Failed: {FailedTests.Count}",
                ""
            };

            if (CreatedTests.Any())
            {
                lines.Add("Created Tests:");
                lines.AddRange(CreatedTests.Select(t => $"  + {t}"));
                lines.Add("");
            }

            if (OverwrittenTests.Any())
            {
                lines.Add("Overwritten Tests:");
                lines.AddRange(OverwrittenTests.Select(t => $"  * {t}"));
                lines.Add("");
            }

            if (SkippedTests.Any())
            {
                lines.Add("Skipped Tests:");
                lines.AddRange(SkippedTests.Select(t => $"  - {t}"));
                lines.Add("");
            }

            if (FailedTests.Any())
            {
                lines.Add("Failed Tests:");
                lines.AddRange(FailedTests.Select(kvp => $"  X {kvp.Key}: {kvp.Value}"));
            }

            return string.Join("\n", lines);
        }
    }

    public class ProgressEventArgs : EventArgs
    {
        public int Current { get; set; }
        public int Total { get; set; }
        public string Message { get; set; }
        public double Percentage => Total > 0 ? (double)Current / Total * 100 : 0;

        public ProgressEventArgs(int current, int total, string message)
        {
            Current = current;
            Total = total;
            Message = message;
        }
    }

    public class TestCreatedEventArgs : EventArgs
    {
        public string TestName { get; set; }
        public ClashTest ClashTest { get; set; }

        public TestCreatedEventArgs(string testName, ClashTest clashTest)
        {
            TestName = testName;
            ClashTest = clashTest;
        }
    }
}
