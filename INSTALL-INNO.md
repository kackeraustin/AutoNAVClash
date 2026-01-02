# Building the Installer with Inno Setup

## Quick Build (2 Steps)

### Prerequisites
- ✅ Inno Setup installed (you already have this)
- ✅ Visual Studio 2019 or 2022 installed

### Build the Installer

Simply run:
```batch
build-installer-inno.bat
```

This script will:
1. ✅ Build the ClashTestCreator.dll (Release configuration)
2. ✅ Compile the Inno Setup installer
3. ✅ Create `ClashTestCreator-Setup-1.0.0.exe`
4. ✅ Open the output folder

**Output Location:**
```
installer\output\ClashTestCreator-Setup-1.0.0.exe
```

## What the Script Does

The `build-installer-inno.bat` script automatically:

1. **Finds MSBuild** (Visual Studio build tool)
   - Searches for VS 2022 and VS 2019
   - Uses the first one found

2. **Builds your plugin**
   - Compiles `ClashTestCreator.csproj` in Release mode
   - Outputs to `src\ClashTestCreator\bin\Release\`

3. **Finds Inno Setup Compiler (ISCC.exe)**
   - Searches common installation locations
   - Reports error if not found

4. **Compiles the installer**
   - Runs Inno Setup on `ClashTestCreator.iss`
   - Creates the setup EXE

5. **Opens output folder**
   - Shows you where the installer was created

## Customization (Optional)

### Add a Custom Icon

1. Create or find a `.ico` file (icon for your installer)
2. Save it as: `installer\icon.ico`
3. Re-run the build script

The installer will use your custom icon instead of the default.

### Change Version Number

Edit `installer\ClashTestCreator.iss` and change:
```
#define MyAppVersion "1.0.0"
```

### Change Company Name

Edit `installer\ClashTestCreator.iss` and change:
```
#define MyAppPublisher "Your Company Name"
#define MyAppURL "https://yourwebsite.com"
```

## Distribution

After building, distribute the EXE to your coworkers:

### For Users to Install:

1. **Run the EXE**
   - Double-click `ClashTestCreator-Setup-1.0.0.exe`

2. **Follow the wizard**
   - Accept license
   - Click Install

3. **Restart Navisworks**
   - Close Navisworks completely
   - Reopen Navisworks 2024

4. **Find the plugin**
   - Look for "Clash Tools" tab in ribbon
   - Click "Clash Test Creator" button

## What the Installer Does

The Inno Setup installer:

✅ **Checks prerequisites**
   - Verifies Navisworks 2024 is installed
   - Verifies .NET Framework 4.8 is installed
   - Shows error if missing

✅ **Installs plugin**
   - Copies files to: `%APPDATA%\Autodesk\ApplicationPlugins\ClashTestCreator.bundle\`
   - Creates proper folder structure
   - Includes documentation

✅ **Creates uninstaller**
   - Adds to Windows Programs & Features
   - Creates Start Menu shortcuts
   - Clean uninstall removes all files

✅ **Shows completion message**
   - Reminds user to restart Navisworks

## Troubleshooting Build

### "MSBuild not found"

**Problem:** Visual Studio not found

**Solution:**
- Install Visual Studio 2019 or 2022
- OR manually set the path in the batch file
- OR build manually in Visual Studio

### "ISCC.exe not found"

**Problem:** Inno Setup not installed or not in expected location

**Solution:**
- Install Inno Setup from https://jrsoftware.org/isinfo.php
- OR update the batch file with your Inno Setup path

### "Build failed"

**Problem:** Compilation errors in the C# code

**Solution:**
1. Open `ClashTestCreator.sln` in Visual Studio
2. Build → Build Solution
3. Fix any errors shown
4. Re-run the batch file

### "Missing Navisworks API references"

**Problem:** Navisworks 2024 not installed or different path

**Solution:**
1. Open `src\ClashTestCreator\ClashTestCreator.csproj`
2. Update `<HintPath>` for Navisworks DLL references
3. Point to your Navisworks installation folder

## Manual Build (If Script Fails)

### Step 1: Build Plugin

```batch
cd src\ClashTestCreator
"C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe" ClashTestCreator.csproj /p:Configuration=Release
```

### Step 2: Build Installer

```batch
cd ..\..\installer
"C:\Program Files (x86)\Inno Setup 6\ISCC.exe" ClashTestCreator.iss
```

### Step 3: Get Output

Look in: `installer\output\ClashTestCreator-Setup-1.0.0.exe`

## Files Included in Installer

The installer packages:

📦 **Plugin Files**
- `ClashTestCreator.dll` (main plugin)
- `ClashTestCreator.addin` (manifest)

📦 **Documentation**
- `README.md` (full documentation)
- `QUICKSTART.md` (quick start guide)

📦 **Icon** (optional)
- Custom icon for the installer

## Installation Location

The installer places files here:
```
%APPDATA%\Autodesk\ApplicationPlugins\ClashTestCreator.bundle\
├── ClashTestCreator.addin
├── README.md
├── QUICKSTART.md
├── icon.ico
└── Contents\
    └── ClashTestCreator.dll
```

This is the standard Navisworks plugin location and will be automatically discovered by Navisworks on startup.

## Testing the Installer

Before distributing:

1. ✅ Build the installer
2. ✅ Run the installer EXE
3. ✅ Restart Navisworks
4. ✅ Verify plugin appears in ribbon
5. ✅ Test plugin functionality
6. ✅ Uninstall via Windows Settings
7. ✅ Verify clean uninstall

## Next Steps

After building:

1. Test the installer on your machine
2. Distribute `ClashTestCreator-Setup-1.0.0.exe` to coworkers
3. Provide them with `QUICKSTART.md` for usage instructions

---

**Ready to build?** Just run `build-installer-inno.bat`
