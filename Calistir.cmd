@echo off
setlocal
cd /d "%~dp0"
dotnet build "src\KeyEventLogger\KeyEventLogger.csproj" --nologo -v quiet
if errorlevel 1 (
    pause
    exit /b 1
)
start "" "%~dp0src\KeyEventLogger\bin\Debug\net10.0-windows\KeyEventLogger.exe"
exit /b 0
