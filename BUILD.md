# Build Instructions

## Development Environment Setup

### Required Software

1. **Visual Studio 2019 or 2022**
   - Workload: .NET desktop development
   - Component: .NET Framework 4.8 targeting pack

2. **Autodesk Navisworks 2024**
   - Manage or Simulate edition
   - SDK installed automatically with Navisworks

3. **WiX Toolset 3.11+** (for installer)
   - Download: https://wixtoolset.org/releases/
   - Install WiX Toolset build tools
   - Add to PATH or use full path in build script

### Navisworks API References

The project references these DLLs (typically at):
`C:\Program Files\Autodesk\Navisworks Manage 2024\`

- `Autodesk.Navisworks.Api.dll`
- `Autodesk.Navisworks.ComApi.dll`
- `Autodesk.Navisworks.Clash.dll`
- `Autodesk.Navisworks.Interop.ComApi.dll`

**If your installation path differs:**
1. Open `ClashTestCreator.csproj`
2. Update `<HintPath>` for each reference
3. Save and rebuild

## Building the Plugin

### Option 1: Visual Studio

1. Open `ClashTestCreator.sln`
2. Set configuration to **Release**
3. Build → Build Solution (Ctrl+Shift+B)
4. Output: `src\ClashTestCreator\bin\Release\ClashTestCreator.dll`

### Option 2: MSBuild Command Line

```batch
"C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe" ^
  ClashTestCreator.sln ^
  /p:Configuration=Release ^
  /t:Rebuild
```

### Option 3: Use Build Script

```batch
build-installer.bat
```

This will:
1. Build the plugin (Release)
2. Build the MSI installer
3. Open output folder

## Manual Installation (for Testing)

### Quick Install (for Development)

The project has a post-build event that copies files to:
`%APPDATA%\Autodesk\ApplicationPlugins\ClashTestCreator.bundle\`

**To enable:**
1. Create the bundle folder structure manually first:
   ```
   %APPDATA%\Autodesk\ApplicationPlugins\ClashTestCreator.bundle\
   %APPDATA%\Autodesk\ApplicationPlugins\ClashTestCreator.bundle\Contents\
   ```

2. Build the project
3. Files are auto-copied
4. Restart Navisworks

### Manual Copy Method

1. Build in Release mode

2. Navigate to:
   `src\ClashTestCreator\bin\Release\`

3. Create bundle folder:
   ```batch
   mkdir "%APPDATA%\Autodesk\ApplicationPlugins\ClashTestCreator.bundle"
   mkdir "%APPDATA%\Autodesk\ApplicationPlugins\ClashTestCreator.bundle\Contents"
   ```

4. Copy files:
   ```batch
   copy ClashTestCreator.dll "%APPDATA%\Autodesk\ApplicationPlugins\ClashTestCreator.bundle\Contents\"
   copy ClashTestCreator.addin "%APPDATA%\Autodesk\ApplicationPlugins\ClashTestCreator.bundle\"
   ```

5. Restart Navisworks

## Building the Installer

### Prerequisites

- Plugin built successfully (Release configuration)
- WiX Toolset 3.11+ installed
- Visual Studio 2019+ (for MSBuild)

### Using Build Script (Easiest)

```batch
build-installer.bat
```

Output: `installer\bin\ClashTestCreator-Setup.msi`

### Manual Build

1. **Build the plugin first:**
   ```batch
   MSBuild.exe src\ClashTestCreator\ClashTestCreator.csproj /p:Configuration=Release
   ```

2. **Compile WiX source:**
   ```batch
   cd installer
   "%WIX%bin\candle.exe" Product.wxs -out obj\
   ```

3. **Link to create MSI:**
   ```batch
   "%WIX%bin\light.exe" obj\Product.wixobj -out bin\ClashTestCreator-Setup.msi -ext WixUIExtension
   ```

## Debugging

### Debug in Visual Studio

1. Open project properties
2. Debug tab
3. **Start external program:**
   `C:\Program Files\Autodesk\Navisworks Manage 2024\Roamer.exe`

4. Set breakpoints in code
5. Press F5 to debug
6. Navisworks will launch with debugger attached

### Debug Tips

- Use `System.Diagnostics.Debug.WriteLine()` for output
- View output in Visual Studio Output window
- Check Navisworks journal file for errors:
  `%APPDATA%\Autodesk\Navisworks Manage 2024\journal.txt`

### Common Debug Issues

**Plugin not loading:**
- Check `.addin` file is in bundle root
- Check DLL is in bundle Contents folder
- Verify .NET Framework 4.8 target
- Check Navisworks version matches

**API errors:**
- Ensure you're using Navisworks 2024 API version
- Check reference paths in .csproj
- Verify `CopyLocal=False` for Navisworks DLLs

## Project Structure

```
ClashTestCreator/
│
├── src/
│   └── ClashTestCreator/
│       ├── Core/                  # Business logic
│       │   ├── ClashTestGenerator.cs
│       │   ├── SearchSetManager.cs
│       │   └── ConfigurationManager.cs
│       │
│       ├── Models/                # Data models
│       │   ├── ClashTestConfig.cs
│       │   ├── DisciplineInfo.cs
│       │   └── ValidationResult.cs
│       │
│       ├── UI/                    # User interface
│       │   ├── MainDialog.xaml
│       │   └── MainDialog.xaml.cs
│       │
│       ├── Properties/
│       │   └── AssemblyInfo.cs
│       │
│       ├── ClashTestCreatorPlugin.cs
│       ├── ClashTestCreatorCommand.cs
│       ├── ClashTestCreator.csproj
│       └── ClashTestCreator.addin
│
├── installer/
│   ├── Product.wxs               # WiX installer definition
│   ├── ClashTestCreatorInstaller.wixproj
│   ├── License.rtf
│   └── icon.ico (optional)
│
├── ClashTestCreator.sln
├── README.md
├── QUICKSTART.md
├── BUILD.md
└── build-installer.bat
```

## Version Update Process

When releasing a new version:

1. **Update Assembly Version:**
   - Edit `Properties\AssemblyInfo.cs`
   - Change `[AssemblyVersion("1.0.0.0")]`
   - Change `[AssemblyFileVersion("1.0.0.0")]`

2. **Update Installer Version:**
   - Edit `installer\Product.wxs`
   - Change `<?define ProductVersion="1.0.0.0" ?>`
   - Change `UpgradeCode` GUID if breaking changes

3. **Update Documentation:**
   - Update version in README.md
   - Add to version history

4. **Build & Test:**
   - Build installer
   - Test installation on clean machine
   - Verify upgrade from previous version

## Troubleshooting Build Errors

### "Navisworks API reference not found"

**Solution:**
1. Verify Navisworks 2024 is installed
2. Check reference paths in `.csproj`
3. Update `<HintPath>` to match your installation

### "WiX Toolset not found"

**Solution:**
1. Install WiX Toolset from https://wixtoolset.org/
2. Verify `%WIX%` environment variable is set
3. Restart Visual Studio after install

### "Post-build event failed"

**Solution:**
1. Manually create bundle directory structure
2. Or disable post-build event in project properties

### "Could not load file or assembly 'Autodesk.Navisworks.Api'"

**Cause:** CopyLocal=True for Navisworks DLLs

**Solution:**
1. Open `.csproj`
2. Set `<Private>False</Private>` for all Navisworks references
3. Rebuild

## Contributing

### Code Style

- Use C# naming conventions
- Document public methods with XML comments
- Keep classes focused (single responsibility)
- Use async/await for long operations (future enhancement)

### Testing

Before committing:
1. Build in Release mode (no warnings)
2. Test installation from MSI
3. Test in Navisworks with sample file
4. Verify all features work
5. Check error handling

### Pull Request Process

1. Create feature branch
2. Make changes
3. Update documentation
4. Test thoroughly
5. Submit PR with description

## Release Checklist

- [ ] Version numbers updated
- [ ] Code builds without warnings
- [ ] All features tested
- [ ] Documentation updated
- [ ] Installer builds successfully
- [ ] Installer tested on clean machine
- [ ] Upgrade tested from previous version
- [ ] README.md updated
- [ ] CHANGELOG.md updated (if you create one)
- [ ] Git tag created with version number

## Support

For build issues:
1. Check this document
2. Review error messages
3. Check Visual Studio output window
4. Review Navisworks journal file

## License

[Your License Here]
