@echo off
setlocal EnableExtensions DisableDelayedExpansion
cd /d "%~dp0" || exit /b 1
set "CSC=%SystemRoot%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" (
  echo .NET Framework 4.8 x64 derleyicisi bulunamadi.
  goto failed
)
if not exist "build\tests\x64\" (
  mkdir "build\tests\x64" || goto failed
)
"%CSC%" /nologo /codepage:65001 /target:winexe /platform:x64 /optimize+ /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Core.dll /out:"build\PDKS-Tasima.exe" "Kaynak\Tasima.cs"
if errorlevel 1 goto failed
copy /y "Kilavuz.txt" "build\Kilavuz.txt" >nul || goto failed
rem Test.cs locates the application two levels above the test executable.
"%CSC%" /nologo /codepage:65001 /target:exe /main:PDKS.Tests /platform:x64 /optimize+ /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Core.dll /out:"build\tests\x64\DosyaTesti.exe" "Kaynak\Tasima.cs" "Kaynak\Test.cs"
if errorlevel 1 goto failed
"build\tests\x64\DosyaTesti.exe"
if errorlevel 1 goto failed
echo OK - build\PDKS-Tasima.exe
if /i not "%~1"=="--ci" pause
exit /b 0
:failed
echo HATA - Derleme veya testler tamamlanmadi. Tasimaya baslamayin.
if /i not "%~1"=="--ci" pause
exit /b 1
