#!/usr/bin/env bash
# Build + test + publish (win-x64), then bump the patch version.
# Works from WSL (uses the Windows dotnet.exe) and from Git Bash on Windows.
# Pass --no-bump to publish the current version as a fixed release.
set -euo pipefail
cd "$(dirname "${BASH_SOURCE[0]}")"

no_bump=false
for arg in "$@"; do
  case "$arg" in
    --no-bump) no_bump=true ;;
    *) echo "unknown option: $arg" >&2; exit 1 ;;
  esac
done

if command -v dotnet >/dev/null 2>&1; then
  dotnet_cmd="dotnet"
else
  dotnet_cmd="/mnt/c/Program Files/dotnet/dotnet.exe"
fi

version="$(tr -d '[:space:]' < version.txt)"
echo "== Build MyCalcTape $version (win-x64) =="

"$dotnet_cmd" build MyCalcTape.sln -c Release --nologo
echo "== Core tests =="
"$dotnet_cmd" run --project tests/CalcTape.Tests -c Release --no-build
echo "== UI tests =="
ui_exe="tests/CalcTape.UiTests/bin/x64/Release/net8.0-windows/win-x64/CalcTape.UiTests.exe"
if [[ ! -f "$ui_exe" ]]; then
  ui_exe="tests/CalcTape.UiTests/bin/Release/net8.0-windows/win-x64/CalcTape.UiTests.exe"
fi
./"$ui_exe"

echo "== Publish win-x64 (self-contained, single file) =="
rm -rf dist/win-x64
"$dotnet_cmd" publish src/CalcTape.App -c Release -r win-x64 --self-contained true \
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true \
  -p:EnableCompressionInSingleFile=true -p:DebugType=None -p:DebugSymbols=false \
  -o dist/win-x64 --nologo

# version.txt bumps only after a fully successful build + tests + publish.
if $no_bump; then
  echo "Build OK: $version published to dist/win-x64 (release build, version unchanged)"
  exit 0
fi

IFS=. read -r major minor patch <<< "$version"
if [[ -z "${patch:-}" ]]; then
  echo "version.txt must be X.Y.Z, found '$version'" >&2
  exit 1
fi
next="$major.$minor.$((10#$patch + 1))"
printf '%s' "$next" > version.txt
echo "Build OK: $version published to dist/win-x64; version.txt -> $next"
