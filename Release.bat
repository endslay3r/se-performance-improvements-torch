@echo off
if [%1]==[] goto usage

SET name=PerformanceImprovementsTorch
SET version=%~1

SET torch_dir=Torch\Plugins\%name%
SET torch_pkg=%name%-Torch-%version%

if exist "%torch_pkg%" rd /s /q "%torch_pkg%"
mkdir "%torch_pkg%"

copy /y "%torch_dir%\0Harmony.dll" "%torch_pkg%\" >NUL
copy /y "%torch_dir%\Mono.Cecil.dll" "%torch_pkg%\" >NUL
copy /y "%torch_dir%\SixLabors.ImageSharp.dll" "%torch_pkg%\" >NUL
copy /y "%torch_dir%\System.Runtime.CompilerServices.Unsafe.dll" "%torch_pkg%\" >NUL
copy /y "%torch_dir%\%name%.dll" "%torch_pkg%\" >NUL
copy /y "%torch_dir%\manifest.xml" "%torch_pkg%\" >NUL

if exist "%name%-Torch-%version%.zip" del /q "%name%-Torch-%version%.zip"
if exist "%name%.zip" del /q "%name%.zip"

where 7z >NUL 2>&1
if %ERRORLEVEL% EQU 0 (
    7z a -tzip "%name%-Torch-%version%.zip" "%torch_pkg%" >NUL
    copy /y "%name%-Torch-%version%.zip" "%name%.zip" >NUL
) else if exist "C:\Program Files\7-Zip\7z.exe" (
    "C:\Program Files\7-Zip\7z.exe" a -tzip "%name%-Torch-%version%.zip" "%torch_pkg%" >NUL
    copy /y "%name%-Torch-%version%.zip" "%name%.zip" >NUL
) else (
    powershell -NoProfile -Command "Compress-Archive -Path '%torch_pkg%\*' -DestinationPath '%name%-Torch-%version%.zip' -Force; Copy-Item '%name%-Torch-%version%.zip' '%name%.zip' -Force"
)

rd /s /q "%torch_pkg%"

echo Created %name%-Torch-%version%.zip and %name%.zip successfully.
goto :eof

:usage
@echo Usage: %0 VERSION
