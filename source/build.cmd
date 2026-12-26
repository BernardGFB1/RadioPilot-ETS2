@echo off
setlocal
cd /d "%~dp0"
if not exist build mkdir build
if not exist build\package mkdir build\package
for /f "usebackq tokens=*" %%i in (`"%ProgramFiles(x86)%\Microsoft Visual Studio\Installer\vswhere.exe" -latest -products * -requires Microsoft.VisualStudio.Component.VC.Tools.x86.x64 -property installationPath`) do set "VSROOT=%%i"
if not defined VSROOT exit /b 1
call "%VSROOT%\VC\Auxiliary\Build\vcvars64.bat" >nul || exit /b 1
if not exist build\package\files mkdir build\package\files
if not exist build\sdk\include\scssdk_input.h (echo Extract SCS SDK 1.17 into source\build\sdk first. & exit /b 1)
cl /nologo /O2 /MT /W4 /EHsc /std:c++17 /Ibuild\sdk\include /LD src\RadioInput.cpp /Fo:build\RadioInput.obj /link /out:build\package\files\RadioPilotInput.dll /implib:build\RadioPilotInput.lib /export:scs_input_init /export:scs_input_shutdown || exit /b 1
copy /Y build\sdk\sdk_license.txt build\package\files\sdk_license.txt >nul || exit /b 1
copy /Y build\package\files\RadioPilotInput.dll build\RadioPilotInput.dll >nul
cl /nologo /MT /EHsc /std:c++17 /Ibuild\sdk\include tests\PluginTest.cpp /Fo:build\PluginTest.obj /Fe:build\PluginTest.exe build\RadioPilotInput.lib || exit /b 1
if not exist build\package\docs mkdir build\package\docs
copy /Y ..\docs\README.pl.md build\package\docs\README.pl.md >nul || exit /b 1
copy /Y ..\docs\*.png build\package\docs\ >nul || exit /b 1
copy /Y ..\README.md build\package\README.md >nul || exit /b 1
cl /nologo /O2 /MT /W4 /EHsc /std:c++17 /DUNICODE /D_UNICODE /DNOMINMAX /LD src\Bridge.cpp /Fo:build\Bridge.obj /link /out:build\package\files\WheelAudio.dll /implib:build\WheelAudio.lib dinput8.lib dxguid.lib ole32.lib user32.lib || exit /b 1
powershell.exe -NoProfile -ExecutionPolicy Bypass -File compile.ps1 -OutputDir build\package || exit /b 1
build\PluginTest.exe
exit /b %errorlevel%
