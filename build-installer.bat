@echo off
echo ========================================
echo Clash Test Creator - Build Installer
echo ========================================
echo.

REM Step 1: Build the main project
echo [1/3] Building ClashTestCreator project...
cd "%~dp0"
"C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe" "src\ClashTestCreator\ClashTestCreator.csproj" /p:Configuration=Release /t:Rebuild
if %ERRORLEVEL% NEQ 0 (
    echo ERROR: Build failed!
    pause
    exit /b 1
)
echo Build successful!
echo.

REM Step 2: Build the installer
echo [2/3] Building MSI installer...
cd installer

REM Check if WiX is installed
if not exist "%WIX%bin\candle.exe" (
    echo ERROR: WiX Toolset not found!
    echo Please install WiX Toolset 3.11 or later from https://wixtoolset.org/
    pause
    exit /b 1
)

REM Clean previous build
if exist "obj" rmdir /s /q "obj"
if exist "bin" rmdir /s /q "bin"

REM Build with WiX
"%WIX%bin\candle.exe" Product.wxs -out obj\
if %ERRORLEVEL% NEQ 0 (
    echo ERROR: WiX compilation failed!
    pause
    exit /b 1
)

"%WIX%bin\light.exe" obj\Product.wixobj -out bin\ClashTestCreator-Setup.msi -ext WixUIExtension
if %ERRORLEVEL% NEQ 0 (
    echo ERROR: WiX linking failed!
    pause
    exit /b 1
)

echo Installer built successfully!
echo.

REM Step 3: Show output location
echo [3/3] Complete!
echo.
echo ========================================
echo Installer created successfully:
echo %~dp0installer\bin\ClashTestCreator-Setup.msi
echo ========================================
echo.

REM Open folder
explorer "%~dp0installer\bin"

pause
