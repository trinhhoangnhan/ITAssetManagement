@echo off
setlocal
cd /d "%~dp0\.."
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0Format-Source-v1.9.4.ps1" -RootPath "%CD%"
set ERR=%ERRORLEVEL%
if not "%ERR%"=="0" (
  echo.
  echo [FAILED] Format source that bai. ErrorLevel=%ERR%
  pause
  exit /b %ERR%
)
echo.
echo [OK] Da format source IT Asset Management v1.9.4.
endlocal
