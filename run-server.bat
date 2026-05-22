@echo off
echo Starting NCMS API Server...
cd /d "%~dp0"
dotnet watch --project ./src/NCMS.API/NCMS.API.csproj --launch-profile http
pause
