@echo off
rem Builds the mod from your own game files and merges it into bbport's zz-bbmod folder.
rem Double-click: finds bbport above the game its launcher plays, or above this folder. Close the game first.
rem Elsewhere? Drop your bbport folder (the one holding Bloodborne.exe) on this file, or set "bbportDir" in local.settings.json.
setlocal
if "%~1"=="" goto :configured
"%~dp0bb-guidance-rune-fix.exe" install bbport --bbport "%~1"
goto :done
:configured
"%~dp0bb-guidance-rune-fix.exe" install bbport
:done
echo.
pause
