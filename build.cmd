@echo off
rem Build + test + publish (.NET Framework 4.8, x64), then bump the patch version.
setlocal
cd /d "%~dp0"

if not "%~1"=="" (
  echo unknown option: %~1
  exit /b 1
)

set /p version=<version.txt
echo == Build MyTapeCalc %version% (net48, x64) ==

dotnet build MyTapeCalc.sln -c Release --nologo || exit /b 1
echo == Core tests ==
dotnet run --project CalcTape.Tests -c Release --no-build || exit /b 1
echo == UI tests ==
set "UI_EXE=CalcTape.UiTests\bin\Release\net48\CalcTape.UiTests.exe"
"%UI_EXE%" || exit /b 1

echo == Publish net48 (x64) ==
if exist dist\win-x64 rmdir /s /q dist\win-x64
dotnet publish MyTapeCalc\MyTapeCalc.csproj -c Release -o dist\win-x64 -p:DebugType=None -p:DebugSymbols=false --nologo || exit /b 1

for /f "tokens=1-3 delims=." %%a in ("%version%") do (
  set /a next=%%c+1
  echo|set /p=%%a.%%b.!next!>version.txt
)
echo Build OK: %version% published to dist\win-x64; version.txt bumped.
