@echo off
rem Shows what the bbmod merge in the game's -mods folder holds, and whether it is current. Changes nothing.
rem shadPS4 has no detection: drop the game folder shadPS4 runs (the one holding eboot.bin) on this file,
rem or set "shadps4GameDir" in local.settings.json, then double-click.
setlocal
if "%~1"=="" goto :configured
"%~dp0bb-guidance-rune-fix.exe" status shadps4 --game "%~1"
goto :done
:configured
"%~dp0bb-guidance-rune-fix.exe" status shadps4
:done
echo.
pause
