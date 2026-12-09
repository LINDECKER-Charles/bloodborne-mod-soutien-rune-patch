@echo off
rem Removes the mod from bbport's zz-bbmod merge, and merges the other bbmod mods again.
rem Double-click: finds bbport above the game its launcher plays, or above this folder. Close the game first.
rem Elsewhere? Drop your bbport folder (the one holding Bloodborne.exe) on this file, or set "bbportDir" in local.settings.json.
setlocal
if "%~1"=="" goto :configured
"%~dp0bb-guidance-rune-fix.exe" uninstall bbport --bbport "%~1"
goto :done
:configured
"%~dp0bb-guidance-rune-fix.exe" uninstall bbport
:done
echo.
pause
