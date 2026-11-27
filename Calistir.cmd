@echo off
cd /d "%~dp0"
dotnet run --project "src\KeyEventLogger\KeyEventLogger.csproj"
if errorlevel 1 pause
