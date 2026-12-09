#!/usr/bin/env bash
# Build + test + publish (.NET Framework 4.8, x64), then bump the patch version.
# Works from WSL (uses the Windows dotnet.exe) and from Git Bash on Windows.
set -euo pipefail
cd "$(dirname "${BASH_SOURCE[0]}")"

if [[ $# -gt 0 ]]; then
  echo "unknown option: $1" >&2
  exit 1
fi

if command -v dotnet >/dev/null 2>&1; then
  dotnet_cmd="dotnet"
else
  dotnet_cmd="/mnt/c/Program Files/dotnet/dotnet.exe"
fi

version="$(tr -d '[:space:]' < version.txt)"
echo "== Build MyTapeCalc $version (net48, x64) =="

"$dotnet_cmd" build MyTapeCalc.sln -c Release --nologo
echo "== Core tests =="
"$dotnet_cmd" run --project CalcTape.Tests -c Release --no-build
echo "== UI tests =="
ui_exe="CalcTape.UiTests/bin/Release/net48/CalcTape.UiTests.exe"
./"$ui_exe"

echo "== Publish net48 (x64) =="
rm -rf dist/win-x64
"$dotnet_cmd" publish MyTapeCalc/MyTapeCalc.csproj -c Release -o dist/win-x64 \
  -p:DebugType=None -p:DebugSymbols=false --nologo

# version.txt bumps only after a fully successful build + tests + publish.
IFS=. read -r major minor patch <<< "$version"
if [[ -z "${patch:-}" ]]; then
  echo "version.txt must be X.Y.Z, found '$version'" >&2
  exit 1
fi
next="$major.$minor.$((10#$patch + 1))"
printf '%s' "$next" > version.txt
echo "Build OK: $version published to dist/win-x64; version.txt -> $next"
