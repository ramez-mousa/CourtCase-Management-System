
@echo off
title CourtCase Launcher
setlocal

set "ROOT=%~dp0"
set "API_DIR=%ROOT%backend\CourtCase.API"
set "FRONTEND_EXE=%ROOT%frontend\bin\Release\net8.0-windows7.0\win-x64\publish\CourtCaseSystem.Frontend.exe"

echo =====================================
echo       COURT CASE MANAGEMENT
echo =====================================
echo.

if not exist "%FRONTEND_EXE%" (
    echo ERROR: Frontend EXE not found.
    pause
    exit /b 1
)

if not exist "%API_DIR%\CourtCase.API.csproj" (
    echo ERROR: Backend project not found.
    pause
    exit /b 1
)

echo Checking SQL Server...

sc query "MSSQL$SQLEXPRESS" | findstr /I "RUNNING" >nul

if errorlevel 1 (
    echo Starting SQL Server...
    net start "MSSQL$SQLEXPRESS"
    if errorlevel 1 (
        echo Could not start SQL Server.
        echo Try running this launcher as Administrator.
        pause
        exit /b 1
    )
)

echo Checking Backend...

powershell -NoProfile -Command "try {$c=New-Object Net.Sockets.TcpClient; $c.Connect('127.0.0.1',5062); $c.Close(); exit 0} catch {exit 1}" >nul 2>&1

if errorlevel 1 (
    echo Starting Backend...

    pushd "%API_DIR%"
    start "CourtCase Backend" /min cmd /c "dotnet run --project CourtCase.API.csproj -c Release --no-build --no-launch-profile --urls http://localhost:5062"
    popd
)

echo Waiting for Backend...

powershell -NoProfile -Command "$ok=$false; for($i=0;$i -lt 60;$i++){try{$c=New-Object Net.Sockets.TcpClient; $c.Connect('127.0.0.1',5062); $c.Close(); $ok=$true; break}catch{}; Start-Sleep -Milliseconds 500}; if($ok){exit 0}else{exit 1}"

if errorlevel 1 (
    echo Backend failed to start.
    echo Check SQL Server and .NET installation.
    pause
    exit /b 1
)

echo Opening CourtCase...

start "" "%FRONTEND_EXE%"

exit /b 0
