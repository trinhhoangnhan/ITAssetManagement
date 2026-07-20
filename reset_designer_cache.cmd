@echo off
setlocal
cd /d "%~dp0"
call tools\repair_invalid_svg_resx.cmd
if errorlevel 1 exit /b %errorlevel%
for /d /r %%D in (bin,obj) do if exist "%%D" rd /s /q "%%D"
if exist ".vs" rd /s /q ".vs"
for /d %%D in ("%LOCALAPPDATA%\Microsoft\VisualStudio\17.*\ComponentModelCache") do if exist "%%~fD" rd /s /q "%%~fD"
echo Da sua RESX SVG loi va xoa bin, obj, .vs, ComponentModelCache.
endlocal
