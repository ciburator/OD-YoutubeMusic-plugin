@echo off
SETLOCAL

:: ===================== CONFIGURATION =====================
SET PLUGIN_UUID=dev.krusna.ytmusic
SET RUNTIME=win-x64
SET CONFIG=Release
:: =========================================================

:: Auto-resolve paths relative to this script
SET SCRIPT_DIR=%~dp0
SET ASSETS_DIR=%SCRIPT_DIR%assets
SET BUILD_DIR=%SCRIPT_DIR%publish\%PLUGIN_UUID%.sdPlugin
SET PLUGIN_INSTALL_DIR=%APPDATA%\opendeck\plugins\%PLUGIN_UUID%.sdPlugin

echo.
echo [1/5] Stopping OpenDeck...
taskkill /f /im opendeck.exe 2>nul
taskkill /f /im streamdeck.exe 2>nul
timeout /t 2 >nul

echo [2/5] Building plugin...

rmdir /s /q %SCRIPT_DIR%publish

dotnet publish ^
  -c %CONFIG% ^
  -r %RUNTIME% ^
  --self-contained true ^
  -p:PublishSingleFile=true ^
  -o "%BUILD_DIR%"

IF ERRORLEVEL 1 (
  echo [ERROR] Build failed. Aborting.
  pause
  exit /b 1
)

echo [3/5] Copying assets...
xcopy /E /I /Y "%ASSETS_DIR%\images"             "%BUILD_DIR%\images\"
xcopy /E /I /Y "%ASSETS_DIR%\property_inspector" "%BUILD_DIR%\property_inspector\"
copy  /Y        "%ASSETS_DIR%\manifest.json"      "%BUILD_DIR%\manifest.json"

echo [4/5] Installing plugin to OpenDeck...
IF EXIST "%PLUGIN_INSTALL_DIR%" rmdir "%PLUGIN_INSTALL_DIR%" /s /q
xcopy /E /I /Y "%BUILD_DIR%" "%PLUGIN_INSTALL_DIR%\"

IF ERRORLEVEL 1 (
  echo [ERROR] Failed to copy plugin. Check permissions.
  pause
  exit /b 1
)

echo [5/5] Restarting OpenDeck...
start "" "%LOCALAPPDATA%\OpenDeck\OpenDeck.exe"

echo.
echo Done! Plugin deployed to:
echo   %PLUGIN_INSTALL_DIR%
pause