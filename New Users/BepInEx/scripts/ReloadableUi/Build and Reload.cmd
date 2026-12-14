@echo off
rem This is the file you double-click. Lines starting with rem are notes.
rem @echo off keeps Windows from printing each command before running it.

rem Keep the values we set below inside this script.
setlocal

rem Percent signs around a name read its value. TEMP is a folder Windows
rem provides for temporary files. Quotes help when a path contains spaces.
rem Read this folder's name so each mod has its own build log.
for %%I in ("%~dp0.") do set "FIH_MOD_NAME=%%~nxI"
set "FIH_BUILD_LOG=%TEMP%\FIH-%FIH_MOD_NAME%-build.log"

rem Start PowerShell and give it the other build file. The percent-tilde-dp0
rem shortcut on the line below means the folder this CMD file is in.
rem Percent-star forwards any extra options. The arrows send normal output
rem and errors to the same log file, so we can read both after the build.
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0Build and Reload.ps1" %* > "%FIH_BUILD_LOG%" 2>&1

rem Save the result before running another command. A result of 0 means success.
set "FIH_BUILD_EXIT=%ERRORLEVEL%"
type "%FIH_BUILD_LOG%"
echo(
echo Build log: "%FIH_BUILD_LOG%"

rem Pause so a double-clicked window stays open. Automated checks can set
rem FIH_NO_PAUSE to 1. Return the build result to whoever ran this file.
if not "%FIH_NO_PAUSE%"=="1" pause
exit /b %FIH_BUILD_EXIT%
