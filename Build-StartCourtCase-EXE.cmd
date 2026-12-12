@echo off
setlocal
chcp 65001 >nul

set "ROOT=%~dp0"
set "PROJECT=%ROOT%StartCourtCaseLauncher\StartCourtCaseLauncher.csproj"
set "DIST=%ROOT%dist"
set "PUBLISH=%ROOT%_StartCourtCase_publish"

if not exist "%PROJECT%" (
  echo ERROR: StartCourtCaseLauncher project was not found.
  echo Extract this kit into the CourtCase-Management-System root folder.
  pause
  exit /b 1
)

if not exist "%DIST%\CourtCase.API.exe" (
  echo ERROR: dist\CourtCase.API.exe was not found.
  pause
  exit /b 1
)

if not exist "%DIST%\CourtCaseSystem.Frontend.exe" (
  echo ERROR: dist\CourtCaseSystem.Frontend.exe was not found.
  pause
  exit /b 1
)

where dotnet >nul 2>&1
if errorlevel 1 (
  echo ERROR: .NET SDK is required to BUILD the launcher.
  echo Install .NET 8 SDK. The target PC only needs .NET 8 Desktop Runtime.
  pause
  exit /b 1
)

echo Building single-file StartCourtCase.exe for Windows x64...
if exist "%PUBLISH%" rmdir /s /q "%PUBLISH%"

dotnet publish "%PROJECT%" -c Release -r win-x64 --self-contained false ^
  -p:PublishSingleFile=true ^
  -p:IncludeNativeLibrariesForSelfExtract=true ^
  -p:DebugType=None ^
  -p:DebugSymbols=false ^
  -o "%PUBLISH%"

if errorlevel 1 (
  echo.
  echo BUILD FAILED. Check the .NET 8 SDK installation and errors above.
  pause
  exit /b 1
)

if not exist "%PUBLISH%\StartCourtCase.exe" (
  echo ERROR: Publish completed but StartCourtCase.exe was not created.
  pause
  exit /b 1
)

copy /y "%PUBLISH%\StartCourtCase.exe" "%DIST%\StartCourtCase.exe" >nul
if errorlevel 1 (
  echo ERROR: Could not copy the EXE into dist.
  pause
  exit /b 1
)

rmdir /s /q "%PUBLISH%"
echo.
echo SUCCESS: "%DIST%\StartCourtCase.exe"
echo This is a single-file launcher. It still uses the API, WPF files and SQL Server already in dist.
pause
