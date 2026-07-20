@echo off
setlocal
set "ROOT=%~dp0.."
if "%DevExpressBin%"=="" set "DevExpressBin=C:\Program Files\DevExpress 23.2\Components\Bin\Framework"
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0Verify-DevExpressReferences.ps1" -DevExpressBin "%DevExpressBin%" -TargetsFile "%ROOT%\Build\DevExpress.WinForms23.2.targets" -UIProjectFile "%ROOT%\src\ITAssetManagement.UI\ITAssetManagement.UI.csproj"
set "EXITCODE=%ERRORLEVEL%"
endlocal & exit /b %EXITCODE%
