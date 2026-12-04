@echo off
setlocal
set "FIH_BUILD_LOG=%TEMP%\FIH-JumpHeightDemo-build.log"
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0Build and Reload.ps1" %* > "%FIH_BUILD_LOG%" 2>&1
set "FIH_BUILD_EXIT=%ERRORLEVEL%"
type "%FIH_BUILD_LOG%"
if not "%FIH_BUILD_EXIT%"=="0" (
    echo(
    echo Build or deploy failed with exit code %FIH_BUILD_EXIT%.
    echo Log: "%FIH_BUILD_LOG%"
    if not "%FIH_NO_PAUSE%"=="1" pause
)
exit /b %FIH_BUILD_EXIT%
