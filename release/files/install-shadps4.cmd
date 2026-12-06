@echo off
rem Builds the mod from your own game files and merges it into the game's -mods folder for shadPS4.
rem shadPS4 has no detection: drop the game folder shadPS4 runs (the one holding eboot.bin) on this file,
rem or set "shadps4GameDir" in local.settings.json, then double-click. Close the game first.
setlocal
if "%~1"=="" goto :configured
"%~dp0bb-guidance-rune-fix.exe" install shadps4 --game "%~1"
goto :done
:configured
"%~dp0bb-guidance-rune-fix.exe" install shadps4
:done
echo.
pause
