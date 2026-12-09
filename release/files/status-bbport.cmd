@echo off
rem Shows what bbport's zz-bbmod merge holds, and whether it is current. Changes nothing.
rem Double-click: finds bbport above the game its launcher plays, or above this folder.
rem Elsewhere? Drop your bbport folder (the one holding Bloodborne.exe) on this file, or set "bbportDir" in local.settings.json.
setlocal
if "%~1"=="" goto :configured
"%~dp0bb-guidance-rune-fix.exe" status bbport --bbport "%~1"
goto :done
:configured
"%~dp0bb-guidance-rune-fix.exe" status bbport
:done
echo.
pause
