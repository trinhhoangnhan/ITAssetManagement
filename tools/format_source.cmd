@echo off
setlocal
set "ROOT=%~dp0.."
where dotnet-format >nul 2>nul
if %ERRORLEVEL%==0 (
    dotnet-format "%ROOT%\ITAssetManagement.sln" --no-restore
    exit /b %ERRORLEVEL%
)
where dotnet >nul 2>nul
if %ERRORLEVEL%==0 (
    dotnet format "%ROOT%\ITAssetManagement.sln" --no-restore
    exit /b %ERRORLEVEL%
)
echo [THONG BAO] May chua cai dotnet-format. Source van duoc rang buoc boi .editorconfig.
echo Cai bang: dotnet tool install -g dotnet-format
exit /b 0
