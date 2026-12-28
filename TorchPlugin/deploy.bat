@echo off
if [%2] == [] goto EOF

echo Parameters: %*

set SRC=%~dp1
set NAME=%~2

set TARGET=%~dp0..\Torch\Plugins\%NAME%
if not exist "%TARGET%" mkdir "%TARGET%" >NUL 2>&1

echo.
echo Deploying TORCH SERVER plugin binary:
echo.
:RETRY
ping -n 2 127.0.0.1 >NUL 2>&1
echo From %1 to "%TARGET%\%NAME%.dll"
copy /y %1 "%TARGET%\%NAME%.dll"
IF %ERRORLEVEL% NEQ 0 GOTO :RETRY
echo Copying "%SRC%manifest.xml" into "%TARGET%\"
copy /y "%SRC%manifest.xml" "%TARGET%\"
if exist "%SRC%System.Runtime.CompilerServices.Unsafe.dll" copy /y "%SRC%System.Runtime.CompilerServices.Unsafe.dll" "%TARGET%\"
if exist "%SRC%0Harmony.dll" copy /y "%SRC%0Harmony.dll" "%TARGET%\"
if exist "%SRC%Mono.Cecil.dll" copy /y "%SRC%Mono.Cecil.dll" "%TARGET%\"
if exist "%SRC%SixLabors.ImageSharp.dll" copy /y "%SRC%SixLabors.ImageSharp.dll" "%TARGET%\"

echo Done
echo.
exit 0

:EOF
