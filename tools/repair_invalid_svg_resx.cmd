@echo off
setlocal
cd /d "%~dp0\.."
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0Repair-InvalidSvgResx.ps1" -Root "%CD%"
set ERR=%ERRORLEVEL%
if not "%ERR%"=="0" (
  echo.
  echo [FAILED] Khong the sua RESX/SVG. ErrorLevel=%ERR%
  pause
  exit /b %ERR%
)
echo.
echo [OK] Da sua RESX/SVG loi.
endlocal
