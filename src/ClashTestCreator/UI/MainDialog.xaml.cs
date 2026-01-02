using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using Autodesk.Navisworks.Api;
using ClashTestCreator.Core;
using ClashTestCreator.Models;
using Microsoft.Win32;

namespace ClashTestCreator.UI
{
    public partial class MainDialog : Window
    {
        private readonly Document _document;
        private readonly SearchSetManager _searchSetManager;
        private readonly ClashTestGenerator _clashTestGenerator;
        private ClashTestConfig _config;
        private List<DisciplineInfo> _currentDisciplines;
        private List<ClashTestPair> _currentTestPairs;
        private ClashTestCreationResult _lastResult;

        public MainDialog()
        {
            InitializeComponent();

            _document = Autodesk.Navisworks.Api.Application.ActiveDocument;
            _searchSetManager = new SearchSetManager(_document);
            _clashTestGenerator = new ClashTestGenerator(_document);

            LoadConfiguration();
            PopulateFolderDropdowns();
            InitializeEventHandlers();
        }

        private void LoadConfiguration()
        {
            try
            {
                _config = ConfigurationManager.LoadConfig();

                // Set UI from config
                DisciplineFolderCombo.Text = _config.DisciplineFolderName;
                ClashTestFolderCombo.Text = _config.ClashTestFolderName;
                OverwriteCheckBox.IsChecked = _config.OverwriteExistingTests;
                AddTimestampCheckBox.IsChecked = _config.AddTimestampToTests;
                ShowSummaryCheckBox.IsChecked = _config.ShowSummary;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load configuration: {ex.Message}",
                    "Configuration Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                _config = new ClashTestConfig();
            }
        }

        private void SaveConfiguration()
        {
            try
            {
                _config.DisciplineFolderName = DisciplineFolderCombo.Text;
                _config.ClashTestFolderName = ClashTestFolderCombo.Text;
                _config.OverwriteExistingTests = OverwriteCheckBox.IsChecked ?? true;
                _config.AddTimestampToTests = AddTimestampCheckBox.IsChecked ?? false;
                _config.ShowSummary = ShowSummaryCheckBox.IsChecked ?? true;

                ConfigurationManager.SaveConfig(_config);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to save configuration: {ex.Message}",
                    "Configuration Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void PopulateFolderDropdowns()
        {
            try
            {
                var rootFolders = _searchSetManager.GetAllRootFolders();

                DisciplineFolderCombo.Items.Clear();
                ClashTestFolderCombo.Items.Clear();

                foreach (var folder in rootFolders)
                {
                    DisciplineFolderCombo.Items.Add(folder.DisplayName);
                    ClashTestFolderCombo.Items.Add(folder.DisplayName);
                }

                // Add recent items
                if (_config.RecentDisciplineFolders != null)
                {
                    foreach (var recent in _config.RecentDisciplineFolders)
                    {
                        if (!DisciplineFolderCombo.Items.Contains(recent))
                            DisciplineFolderCombo.Items.Add(recent);
                    }
                }

                if (_config.RecentClashTestFolders != null)
                {
                    foreach (var recent in _config.RecentClashTestFolders)
                    {
                        if (!ClashTestFolderCombo.Items.Contains(recent))
                            ClashTestFolderCombo.Items.Add(recent);
                    }
                }
            }
            catch (Exception ex)
            {
                UpdateStatus($"Error loading folders: {ex.Message}", true);
            }
        }

        private void InitializeEventHandlers()
        {
            DisciplineFolderCombo.SelectionChanged += (s, e) => PreviewButton.IsEnabled = false;
            ClashTestFolderCombo.SelectionChanged += (s, e) => PreviewButton.IsEnabled = false;
        }

        private void BrowseDisciplineButton_Click(object sender, RoutedEventArgs e)
        {
            var folder = ShowFolderSelectionDialog("Select Discipline Folder");
            if (folder != null)
            {
                DisciplineFolderCombo.Text = folder.DisplayName;
            }
        }

        private void BrowseClashTestButton_Click(object sender, RoutedEventArgs e)
        {
            var folder = ShowFolderSelectionDialog("Select Clash Test Folder");
            if (folder != null)
            {
                ClashTestFolderCombo.Text = folder.DisplayName;
            }
        }

        private Autodesk.Navisworks.Api.GroupItem ShowFolderSelectionDialog(string title)
        {
            var folders = _searchSetManager.GetAllRootFolders();

            if (!folders.Any())
            {
                MessageBox.Show("No folders found in the document's search sets.",
                    "No Folders", MessageBoxButton.OK, MessageBoxImage.Information);
                return null;
            }

            var dialog = new FolderSelectionDialog(folders, title);
            if (dialog.ShowDialog() == true)
            {
                return dialog.SelectedFolder;
            }

            return null;
        }

        private void ValidateButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                UpdateStatus("Validating structure...", false);
                PreviewTextBox.Clear();

                var disciplineFolder = DisciplineFolderCombo.Text;
                var clashTestFolder = ClashTestFolderCombo.Text;

                if (string.IsNullOrWhiteSpace(disciplineFolder) || string.IsNullOrWhiteSpace(clashTestFolder))
                {
                    MessageBox.Show("Please enter both discipline folder and clash test folder names.",
                        "Missing Information", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Validate structure
                var validationResult = _searchSetManager.ValidateStructure(disciplineFolder, clashTestFolder);

                // Display results
                var sb = new StringBuilder();
                sb.AppendLine("=== Validation Results ===");
                sb.AppendLine();

                if (validationResult.IsValid)
                {
                    sb.AppendLine("✓ Structure is valid!");
                    sb.AppendLine();

                    // Extract disciplines
                    _currentDisciplines = _searchSetManager.ExtractDisciplines(disciplineFolder, clashTestFolder);

                    sb.AppendLine($"Found {_currentDisciplines.Count} disciplines:");
                    foreach (var disc in _currentDisciplines)
                    {
                        sb.AppendLine($"  • {disc.Name}");
                        if (disc.SelectionSearchSets.Any())
                        {
                            sb.AppendLine($"    - {disc.SelectionSearchSets.Count} selection search sets");
                        }
                        else
                        {
                            sb.AppendLine($"    - No selection search sets (will use discipline search set)");
                        }
                    }

                    UpdateStatus($"Validation successful - {_currentDisciplines.Count} disciplines found", false);
                    PreviewButton.IsEnabled = true;
                }
                else
                {
                    sb.AppendLine("✗ Validation failed");
                    sb.AppendLine();
                    sb.AppendLine(validationResult.GetFormattedMessage());

                    UpdateStatus("Validation failed - see details", true);
                    PreviewButton.IsEnabled = false;
                }

                PreviewTextBox.Text = sb.ToString();

                // Show warnings/suggestions even if valid
                if (validationResult.HasWarnings || validationResult.HasSuggestions)
                {
                    sb.AppendLine();
                    sb.AppendLine("--- Additional Information ---");
                    sb.AppendLine(validationResult.GetFormattedMessage());
                    PreviewTextBox.Text = sb.ToString();
                }
            }
            catch (Exception ex)
            {
                UpdateStatus($"Error: {ex.Message}", true);
                MessageBox.Show($"Validation error:\n\n{ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void PreviewButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_currentDisciplines == null || !_currentDisciplines.Any())
                {
                    MessageBox.Show("Please validate the structure first.",
                        "No Data", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                UpdateStatus("Generating preview...", false);

                // Generate test pairs
                _currentTestPairs = _clashTestGenerator.GenerateTestPairs(_currentDisciplines);

                // Display preview
                var sb = new StringBuilder();
                sb.AppendLine("=== Clash Test Preview ===");
                sb.AppendLine();
                sb.AppendLine($"Will create {_currentTestPairs.Count} clash tests:");
                sb.AppendLine();

                foreach (var pair in _currentTestPairs)
                {
                    sb.AppendLine($"Test: {pair.TestName}");
                    sb.AppendLine($"  Left:  {pair.LeftDiscipline.Name} ({pair.LeftDiscipline.SelectionSearchSets.Count} search sets)");
                    sb.AppendLine($"  Right: {pair.RightDiscipline.Name} ({pair.RightDiscipline.SelectionSearchSets.Count} search sets)");
                    sb.AppendLine();
                }

                PreviewTextBox.Text = sb.ToString();
                UpdateStatus($"Preview ready - {_currentTestPairs.Count} tests to create", false);

                CreateButton.IsEnabled = true;
            }
            catch (Exception ex)
            {
                UpdateStatus($"Error: {ex.Message}", true);
                MessageBox.Show($"Preview error:\n\n{ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (_currentTestPairs == null || !_currentTestPairs.Any())
                {
                    MessageBox.Show("Please preview tests first.",
                        "No Tests", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Confirm with user
                var result = MessageBox.Show(
                    $"Create {_currentTestPairs.Count} clash tests?\n\nThis action will modify your document.",
                    "Confirm Creation",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result != MessageBoxResult.Yes)
                    return;

                // Update config from UI
                _config.OverwriteExistingTests = OverwriteCheckBox.IsChecked ?? true;
                _config.SkipExistingTests = !_config.OverwriteExistingTests;
                _config.AddTimestampToTests = AddTimestampCheckBox.IsChecked ?? false;

                // Show progress
                ProgressBar.Visibility = Visibility.Visible;
                ProgressBar.Maximum = _currentTestPairs.Count;
                ProgressBar.Value = 0;

                // Disable UI
                SetUIEnabled(false);

                // Create tests
                _lastResult = _clashTestGenerator.CreateClashTests(
                    _currentTestPairs,
                    _config,
                    (current, total, message) =>
                    {
                        Dispatcher.Invoke(() =>
                        {
                            ProgressBar.Value = current;
                            UpdateStatus($"{message} ({current}/{total})", false);
                        });
                    });

                // Hide progress
                ProgressBar.Visibility = Visibility.Collapsed;

                // Re-enable UI
                SetUIEnabled(true);

                // Show summary
                if (_config.ShowSummary)
                {
                    PreviewTextBox.Text = _lastResult.GetSummary();
                }

                // Update status
                if (_lastResult.IsSuccessful)
                {
                    UpdateStatus($"Successfully created {_lastResult.CreatedTests.Count + _lastResult.OverwrittenTests.Count} clash tests", false);
                    MessageBox.Show(
                        $"Successfully created {_lastResult.CreatedTests.Count + _lastResult.OverwrittenTests.Count} clash tests!",
                        "Success",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
                else if (_lastResult.HasFailures)
                {
                    UpdateStatus($"Completed with {_lastResult.FailedTests.Count} failures", true);
                    MessageBox.Show(
                        $"Created {_lastResult.CreatedTests.Count} tests, but {_lastResult.FailedTests.Count} failed.\n\nSee summary for details.",
                        "Partial Success",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }

                // Save configuration
                _config.AddToRecent(DisciplineFolderCombo.Text, ClashTestFolderCombo.Text);
                SaveConfiguration();
            }
            catch (Exception ex)
            {
                ProgressBar.Visibility = Visibility.Collapsed;
                SetUIEnabled(true);
                UpdateStatus($"Error: {ex.Message}", true);
                MessageBox.Show($"Error creating clash tests:\n\n{ex.Message}\n\n{ex.StackTrace}",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadPresetButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var presets = ConfigurationManager.GetPresetNames();

                if (!presets.Any())
                {
                    MessageBox.Show("No presets available.", "No Presets",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var dialog = new PresetSelectionDialog(presets, "Load Preset");
                if (dialog.ShowDialog() == true && !string.IsNullOrEmpty(dialog.SelectedPreset))
                {
                    _config = ConfigurationManager.LoadPreset(dialog.SelectedPreset);
                    LoadConfiguration();
                    MessageBox.Show($"Loaded preset: {dialog.SelectedPreset}", "Success",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading preset:\n\n{ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SavePresetButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var dialog = new SavePresetDialog();
                if (dialog.ShowDialog() == true && !string.IsNullOrEmpty(dialog.PresetName))
                {
                    SaveConfiguration();
                    ConfigurationManager.SavePreset(_config, dialog.PresetName);
                    MessageBox.Show($"Saved preset: {dialog.PresetName}", "Success",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving preset:\n\n{ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            SaveConfiguration();
            Close();
        }

        private void UpdateStatus(string message, bool isError)
        {
            StatusTextBlock.Text = message;
            StatusTextBlock.Foreground = new System.Windows.Media.SolidColorBrush(
                isError ? System.Windows.Media.Colors.Red : System.Windows.Media.Colors.Green);
        }

        private void SetUIEnabled(bool enabled)
        {
            DisciplineFolderCombo.IsEnabled = enabled;
            ClashTestFolderCombo.IsEnabled = enabled;
            BrowseDisciplineButton.IsEnabled = enabled;
            BrowseClashTestButton.IsEnabled = enabled;
            ValidateButton.IsEnabled = enabled;
            PreviewButton.IsEnabled = enabled && _currentDisciplines != null;
            CreateButton.IsEnabled = enabled && _currentTestPairs != null;
            OverwriteCheckBox.IsEnabled = enabled;
            AddTimestampCheckBox.IsEnabled = enabled;
            ShowSummaryCheckBox.IsEnabled = enabled;
            LoadPresetButton.IsEnabled = enabled;
            SavePresetButton.IsEnabled = enabled;
        }
    }

    // Simple folder selection dialog
    public class FolderSelectionDialog : Window
    {
        public Autodesk.Navisworks.Api.GroupItem SelectedFolder { get; private set; }

        public FolderSelectionDialog(List<Autodesk.Navisworks.Api.GroupItem> folders, string title)
        {
            Title = title;
            Width = 400;
            Height = 300;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;

            var grid = new Grid { Margin = new Thickness(10) };
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            var listBox = new ListBox { Margin = new Thickness(0, 0, 0, 10) };
            foreach (var folder in folders)
            {
                listBox.Items.Add(folder.DisplayName);
            }
            Grid.SetRow(listBox, 0);
            grid.Children.Add(listBox);

            var buttonPanel = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
            var okButton = new Button { Content = "OK", Width = 75, Margin = new Thickness(5) };
            var cancelButton = new Button { Content = "Cancel", Width = 75, Margin = new Thickness(5) };

            okButton.Click += (s, e) =>
            {
                if (listBox.SelectedIndex >= 0)
                {
                    SelectedFolder = folders[listBox.SelectedIndex];
                    DialogResult = true;
                    Close();
                }
            };

            cancelButton.Click += (s, e) => { DialogResult = false; Close(); };

            buttonPanel.Children.Add(okButton);
            buttonPanel.Children.Add(cancelButton);
            Grid.SetRow(buttonPanel, 1);
            grid.Children.Add(buttonPanel);

            Content = grid;
        }
    }

    // Preset selection dialog
    public class PresetSelectionDialog : Window
    {
        public string SelectedPreset { get; private set; }

        public PresetSelectionDialog(string[] presets, string title)
        {
            Title = title;
            Width = 400;
            Height = 300;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;

            var grid = new Grid { Margin = new Thickness(10) };
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            var listBox = new ListBox { Margin = new Thickness(0, 0, 0, 10) };
            foreach (var preset in presets)
            {
                listBox.Items.Add(preset);
            }
            Grid.SetRow(listBox, 0);
            grid.Children.Add(listBox);

            var buttonPanel = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
            var okButton = new Button { Content = "Load", Width = 75, Margin = new Thickness(5) };
            var cancelButton = new Button { Content = "Cancel", Width = 75, Margin = new Thickness(5) };

            okButton.Click += (s, e) =>
            {
                if (listBox.SelectedIndex >= 0)
                {
                    SelectedPreset = listBox.SelectedItem.ToString();
                    DialogResult = true;
                    Close();
                }
            };

            cancelButton.Click += (s, e) => { DialogResult = false; Close(); };

            buttonPanel.Children.Add(okButton);
            buttonPanel.Children.Add(cancelButton);
            Grid.SetRow(buttonPanel, 1);
            grid.Children.Add(buttonPanel);

            Content = grid;
        }
    }

    // Save preset dialog
    public class SavePresetDialog : Window
    {
        public string PresetName { get; private set; }

        public SavePresetDialog()
        {
            Title = "Save Preset";
            Width = 400;
            Height = 150;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;

            var grid = new Grid { Margin = new Thickness(10) };
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            var label = new TextBlock { Text = "Preset Name:", Margin = new Thickness(0, 0, 0, 5) };
            Grid.SetRow(label, 0);
            grid.Children.Add(label);

            var textBox = new TextBox { Margin = new Thickness(0, 0, 0, 10) };
            Grid.SetRow(textBox, 1);
            grid.Children.Add(textBox);

            var buttonPanel = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
            var saveButton = new Button { Content = "Save", Width = 75, Margin = new Thickness(5) };
            var cancelButton = new Button { Content = "Cancel", Width = 75, Margin = new Thickness(5) };

            saveButton.Click += (s, e) =>
            {
                if (!string.IsNullOrWhiteSpace(textBox.Text))
                {
                    PresetName = textBox.Text;
                    DialogResult = true;
                    Close();
                }
            };

            cancelButton.Click += (s, e) => { DialogResult = false; Close(); };

            buttonPanel.Children.Add(saveButton);
            buttonPanel.Children.Add(cancelButton);
            Grid.SetRow(buttonPanel, 2);
            grid.Children.Add(buttonPanel);

            Content = grid;
        }
    }
}
