# Navisworks 2024 Clash Test Creator

Automates the creation of clash tests in Autodesk Navisworks 2024 based on your search set folder structure.

## Features

- **Automatic Test Generation**: Creates all unique discipline pair combinations automatically
- **Smart Selection**: Automatically populates clash test selections from search sets
- **Flexible Structure**: Works with any discipline naming convention
- **Validation**: Validates your search set structure before creating tests
- **Preview**: See exactly what tests will be created before running
- **Configuration**: Save and load presets for different projects
- **Error Handling**: Intelligent error messages with suggestions
- **Progress Tracking**: Real-time progress indication during test creation
- **Undo Support**: Ability to delete created tests
- **Export/Import**: Export configurations for team sharing

## Installation

### Method 1: MSI Installer (Recommended)

1. Download the latest `ClashTestCreator-Setup.msi` from releases
2. Double-click to run the installer
3. Follow the installation wizard
4. Restart Navisworks 2024
5. The "Clash Tools" tab will appear in the ribbon

### Method 2: Manual Installation

1. Build the project in Visual Studio (Release configuration)
2. Copy the following files to:
   `%APPDATA%\Autodesk\ApplicationPlugins\ClashTestCreator.bundle\Contents\`
   - `ClashTestCreator.dll`

3. Copy the `.addin` file to:
   `%APPDATA%\Autodesk\ApplicationPlugins\ClashTestCreator.bundle\`
   - `ClashTestCreator.addin`

4. Restart Navisworks 2024

## Usage

### Search Set Structure

Your document must have the following search set structure:

```
+ 1. DISCIPLINES (Folder)
    ARCH (Search Set)
    STRC (Search Set)
    MEP (Search Set)

+ 2. CLASH TEST (Folder)
  + ARCH (Folder)
      Floors (Search Set)
      Walls (Search Set)
  + STRC (Folder)
      Structural Columns (Search Set)
      Structural Framing (Search Set)
  + MEP (Folder)
      Domestic Water (Search Set)
      Conduit (Search Set)
      Exhaust Air (Search Set)
```

**Key Points:**
- The discipline folder contains search sets representing each discipline
- The clash test folder contains subfolders named after each discipline
- Each discipline subfolder contains search sets for selection

### Workflow

1. **Open Navisworks** with your model (NWF or NWD file)

2. **Click the "Clash Test Creator" button** in the Clash Tools ribbon tab

3. **Configure folders:**
   - Enter or select your "Discipline Folder" name (e.g., "1. DISCIPLINES")
   - Enter or select your "Clash Test Folder" name (e.g., "2. CLASH TEST")

4. **Click "Validate"** to check your structure
   - The tool will verify folders exist
   - It will check for matching discipline folders
   - Suggestions will be provided if anything is missing

5. **Click "Preview Tests"** to see what will be created
   - Shows all test pairs that will be generated
   - Displays how many search sets will be selected for each side

6. **Configure options:**
   - ✓ Overwrite existing clash tests (default: Yes)
   - ☐ Add timestamp to test names
   - ✓ Show summary after creation (default: Yes)

7. **Click "Create Tests"** to generate clash tests
   - Progress bar shows creation status
   - Summary displays results

### Example Output

From the structure above, the tool will create:

- **ARCH vs STRC** (ARCH: Floors, Walls | STRC: Columns, Framing)
- **ARCH vs MEP** (ARCH: Floors, Walls | MEP: Water, Conduit, Exhaust)
- **STRC vs MEP** (STRC: Columns, Framing | MEP: Water, Conduit, Exhaust)

## Configuration

### Presets

Save commonly used configurations:
1. Configure your settings
2. Click "Save Preset..."
3. Enter a name (e.g., "Standard Hospital Project")
4. Click "Load Preset..." to restore later

### Export/Import

Share configurations with team members:
- **Export**: File → Export Configuration
- **Import**: File → Import Configuration

Configuration files are stored in:
`%APPDATA%\ClashTestCreator\`

## Requirements

- Autodesk Navisworks Manage or Simulate 2024
- .NET Framework 4.8
- Windows 10 or later

## Troubleshooting

### "Discipline folder not found"

**Solution:**
- Check the exact name of your folder in Manage Search Sets
- Folder names are case-insensitive
- Try using the "Browse..." button to select from available folders

### "No matching folder in Clash Test folder"

**Solution:**
- Ensure you have a subfolder in your Clash Test folder for each discipline
- Folder names must match the discipline search set names
- The tool will suggest creating missing folders

### "Folder contains no search sets for selections"

**Solution:**
- Add search sets to your discipline subfolders
- Suggested search set types:
  - Level-based (Level 1, Level 2, etc.)
  - Category-based (Walls, Floors, Columns, etc.)
  - System-based (HVAC Supply, Domestic Water, etc.)
  - Property-based (by Department, Phase, etc.)

### Tests not selecting correct geometry

**Cause:** Search sets might not be properly configured

**Solution:**
- Verify your search sets select the correct geometry manually first
- Run the search sets to ensure they return results
- Check that search criteria are properly configured

## Building from Source

### Prerequisites

- Visual Studio 2019 or later
- Navisworks 2024 SDK (installed with Navisworks)
- .NET Framework 4.8 Developer Pack
- WiX Toolset 3.11+ (for installer)

### Build Steps

1. Clone the repository
2. Open `ClashTestCreator.sln` in Visual Studio
3. Update Navisworks API reference paths in `.csproj` if needed
4. Build in Release configuration
5. Output will be in `bin\Release\`

### Creating Installer

1. Install WiX Toolset
2. Run `build-installer.bat`
3. MSI will be created in `installer\bin\Release\`

## API Reference

Key classes for customization:

### `SearchSetManager`
- `ExtractDisciplines()`: Gets disciplines from search sets
- `ValidateStructure()`: Validates folder structure
- `GetSearchSetsInFolder()`: Retrieves search sets

### `ClashTestGenerator`
- `GenerateTestPairs()`: Creates discipline combinations
- `CreateClashTests()`: Generates clash tests
- `DeleteTestsByPattern()`: Removes tests

### `ClashTestConfig`
- `Save()`: Saves configuration
- `Load()`: Loads configuration
- `AddToRecent()`: Updates recent folder list

## Support & Contribution

### Reporting Issues

Please include:
- Navisworks version
- Search set structure (screenshot)
- Error message (if applicable)
- Steps to reproduce

### Feature Requests

Open an issue with the "enhancement" label

## License

[Your License Here]

## Version History

### v1.0.0 (2026-01-02)
- Initial release
- Automatic clash test creation
- Search set folder validation
- Configuration presets
- MSI installer

## Credits

Developed by [Your Name/Company]

## Contact

[Your Contact Information]
