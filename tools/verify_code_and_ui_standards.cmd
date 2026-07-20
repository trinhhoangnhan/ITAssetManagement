@echo off
setlocal
set "ROOT=%~dp0.."
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0Verify-CodeAndUiStandards.ps1" -RootPath "%ROOT%"
set "EXITCODE=%ERRORLEVEL%"
endlocal & exit /b %EXITCODE%
