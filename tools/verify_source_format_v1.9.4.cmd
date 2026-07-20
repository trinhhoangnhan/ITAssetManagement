@echo off
setlocal
cd /d "%~dp0\.."
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0Format-Source-v1.9.4.ps1" -RootPath "%CD%" -VerifyOnly
set ERR=%ERRORLEVEL%
if not "%ERR%"=="0" pause
exit /b %ERR%
