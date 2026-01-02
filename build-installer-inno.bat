@echo off
echo ========================================
echo Clash Test Creator - Build with Inno Setup
echo ========================================
echo.

REM Change to script directory
cd /d "%~dp0"

REM Step 1: Build the main project
echo [1/2] Building ClashTestCreator project...
echo.

REM Try different MSBuild paths
set MSBUILD_PATH=""

REM Visual Studio 2022
if exist "C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe" (
    set MSBUILD_PATH="C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe"
)
if exist "C:\Program Files\Microsoft Visual Studio\2022\Professional\MSBuild\Current\Bin\MSBuild.exe" (
    set MSBUILD_PATH="C:\Program Files\Microsoft Visual Studio\2022\Professional\MSBuild\Current\Bin\MSBuild.exe"
)
if exist "C:\Program Files\Microsoft Visual Studio\2022\Enterprise\MSBuild\Current\Bin\MSBuild.exe" (
    set MSBUILD_PATH="C:\Program Files\Microsoft Visual Studio\2022\Enterprise\MSBuild\Current\Bin\MSBuild.exe"
)

REM Visual Studio 2019
if exist "C:\Program Files (x86)\Microsoft Visual Studio\2019\Community\MSBuild\Current\Bin\MSBuild.exe" (
    set MSBUILD_PATH="C:\Program Files (x86)\Microsoft Visual Studio\2019\Community\MSBuild\Current\Bin\MSBuild.exe"
)
if exist "C:\Program Files (x86)\Microsoft Visual Studio\2019\Professional\MSBuild\Current\Bin\MSBuild.exe" (
    set MSBUILD_PATH="C:\Program Files (x86)\Microsoft Visual Studio\2019\Professional\MSBuild\Current\Bin\MSBuild.exe"
)

if %MSBUILD_PATH%=="" (
    echo ERROR: MSBuild not found!
    echo Please install Visual Studio 2019 or 2022
    pause
    exit /b 1
)

echo Using MSBuild: %MSBUILD_PATH%
echo.

REM Build the project
%MSBUILD_PATH% "src\ClashTestCreator\ClashTestCreator.csproj" /p:Configuration=Release /t:Rebuild /v:minimal

if %ERRORLEVEL% NEQ 0 (
    echo.
    echo ERROR: Build failed!
    echo Check the error messages above.
    pause
    exit /b 1
)

echo.
echo Build successful!
echo.

REM Step 2: Build the installer with Inno Setup
echo [2/2] Building installer with Inno Setup...
echo.

REM Find Inno Setup Compiler
set ISCC_PATH=""

if exist "C:\Program Files (x86)\Inno Setup 6\ISCC.exe" (
    set ISCC_PATH="C:\Program Files (x86)\Inno Setup 6\ISCC.exe"
)
if exist "C:\Program Files\Inno Setup 6\ISCC.exe" (
    set ISCC_PATH="C:\Program Files\Inno Setup 6\ISCC.exe"
)
if exist "C:\Program Files (x86)\Inno Setup 5\ISCC.exe" (
    set ISCC_PATH="C:\Program Files (x86)\Inno Setup 5\ISCC.exe"
)
if exist "C:\Program Files\Inno Setup 5\ISCC.exe" (
    set ISCC_PATH="C:\Program Files\Inno Setup 5\ISCC.exe"
)

if %ISCC_PATH%=="" (
    echo ERROR: Inno Setup Compiler (ISCC.exe) not found!
    echo Please install Inno Setup from https://jrsoftware.org/isinfo.php
    echo.
    echo Searched locations:
    echo   C:\Program Files (x86)\Inno Setup 6\ISCC.exe
    echo   C:\Program Files\Inno Setup 6\ISCC.exe
    echo   C:\Program Files (x86)\Inno Setup 5\ISCC.exe
    echo   C:\Program Files\Inno Setup 5\ISCC.exe
    pause
    exit /b 1
)

echo Using Inno Setup: %ISCC_PATH%
echo.

REM Create output directory
if not exist "installer\output" mkdir "installer\output"

REM Create dummy icon if it doesn't exist
if not exist "installer\icon.ico" (
    echo Creating placeholder icon...
    REM Copy a system icon as placeholder
    if exist "C:\Windows\System32\imageres.dll" (
        echo Note: Using system icon as placeholder. Replace installer\icon.ico with your custom icon.
    )
)

REM Compile the Inno Setup script
%ISCC_PATH% "installer\ClashTestCreator.iss"

if %ERRORLEVEL% NEQ 0 (
    echo.
    echo ERROR: Inno Setup compilation failed!
    echo Check the error messages above.
    pause
    exit /b 1
)

echo.
echo ========================================
echo SUCCESS!
echo ========================================
echo.
echo Installer created successfully!
echo.
echo Location: installer\output\ClashTestCreator-Setup-1.0.0.exe
echo.
echo You can now distribute this EXE file to your coworkers.
echo They just need to:
echo   1. Run the EXE
echo   2. Follow the installation wizard
echo   3. Restart Navisworks 2024
echo.
echo ========================================

REM Open the output folder
explorer "installer\output"

pause
