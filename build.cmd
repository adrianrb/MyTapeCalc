@echo off
rem Build + test + publish (win-x64), then bump the patch version.
setlocal
cd /d "%~dp0"

set /p version=<version.txt
set no_bump=0
if /i "%~1"=="--no-bump" set no_bump=1
echo == Build MyCalcTape %version% (win-x64) ==

dotnet build MyCalcTape.sln -c Release --nologo || exit /b 1
echo == Core tests ==
dotnet run --project tests\CalcTape.Tests -c Release --no-build || exit /b 1
echo == UI tests ==
set "UI_EXE=tests\CalcTape.UiTests\bin\x64\Release\net8.0-windows\win-x64\CalcTape.UiTests.exe"
if not exist "%UI_EXE%" set "UI_EXE=tests\CalcTape.UiTests\bin\Release\net8.0-windows\win-x64\CalcTape.UiTests.exe"
"%UI_EXE%" || exit /b 1

echo == Publish win-x64 (self-contained, single file) ==
if exist dist\win-x64 rmdir /s /q dist\win-x64
dotnet publish src\CalcTape.App -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -p:DebugType=None -p:DebugSymbols=false -o dist\win-x64 --nologo || exit /b 1

if "%no_bump%"=="1" (
  echo Build OK: %version% published to dist\win-x64 ^(release build, version unchanged^)
  exit /b 0
)

for /f "tokens=1-3 delims=." %%a in ("%version%") do (
  set /a next=%%c+1
  echo|set /p=%%a.%%b.!next!>version.txt
)
echo Build OK: %version% published to dist\win-x64; version.txt bumped.
