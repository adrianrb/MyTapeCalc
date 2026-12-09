# MyTapeCalc

**English** · [Português](README.pt_br.md)

A CalcTape-style **tape calculator for Windows**, written in C# / WinForms
(.NET Framework 4.8, x64). Every operation stays on a scrollable tape, so you can
review, save and copy the whole calculation instead of losing it after `=`.

[![Platform](https://img.shields.io/badge/platform-Windows%2010%2F11-0078D6)](#)
[![.NET](https://img.shields.io/badge/.NET%20Framework-4.8-512BD4)](https://dotnet.microsoft.com/download/dotnet-framework)
[![Architecture](https://img.shields.io/badge/arch-x64-lightgrey)](#)
[![Downloads](https://img.shields.io/github/v/release/adrianrb/MyTapeCalc)](https://github.com/adrianrb/MyTapeCalc/releases)

## Screenshots

<table>
  <tr>
    <td align="center"><img src="docs/images/main-light.png" width="250" alt="MyTapeCalc light theme"><br><sub>Main window · Light</sub></td>
    <td align="center"><img src="docs/images/main-dark.png" width="250" alt="MyTapeCalc dark theme"><br><sub>Main window · Dark</sub></td>
    <td align="center"><img src="docs/images/settings-light.png" width="230" alt="Settings dialog light"><br><sub>Settings · Light</sub></td>
    <td align="center"><img src="docs/images/settings-dark.png" width="230" alt="Settings dialog dark"><br><sub>Settings · Dark</sub></td>
  </tr>
</table>

## Features

- **Running tape** with expression + result columns: memos, `Subtotal` and `GT`.
- **All the basics**: add, subtract, multiply, divide, percent, sign toggle and backspace.
- **Backspace** removes digits while typing; with no operand typed it removes the pending
  operator (`12 +` → `12`).
- **Parentheses** with nesting and implicit multiplication (`2(3+4)`).
- **Left-to-right evaluation** (like a desktop printing calculator), no hidden precedence.
- **Chained calculations** after `=` (`4 * 5 = + 13 =` → `33`) without duplicated operators.
- **Grand total** accumulated over every completed `=`.
- **Full keyboard support**: digits, `+ - * /`, `,` or `.` decimals, `Enter`, `Esc`, `Backspace`.
- **Save tape** to `.txt` and **copy** the whole tape to the clipboard.
- **Themes**: System (follows Windows), Light and Dark — the settings dialog follows the
  selected theme too.
- **Layout options**: tape on Top (default) or Left, always visible (on top), and
  Small / Medium (default) / Large calculator sizes.
- **10 UI languages**: English, Português, Español, Français, Deutsch, Italiano, 日本語,
  中文, Русский and 한국어; **Auto** follows the Windows UI language.
- **Optional text-to-speech** of `=`, `Subtotal` and `GT` results using the Windows SAPI
  voice of the selected language.
- **Portable settings** in `MyTapeCalc.ini` next to the executable; older `%APPDATA%`
  settings are imported once.
- **Single exe**: the engine is compiled into the app, no DLLs to ship.

## Download

Grab the latest `MyTapeCalc.exe` from
[**Releases**](https://github.com/adrianrb/MyTapeCalc/releases), put it in any writable
folder and run it. The .NET Framework 4.8 runtime ships with Windows 10/11, so nothing else
needs to be installed.

> The published file is a single executable; settings are stored in `MyTapeCalc.ini`
> beside it, so keep the app in a writable folder (not `Program Files`).

## Build

Requires Windows and a .NET SDK (8 or newer) with the .NET Framework 4.8 reference
assemblies.

```bash
bash build.sh     # WSL or Git Bash: build + tests + publish
```

```bat
build.cmd         :: Windows cmd: build + tests + publish
```

Both scripts build the solution, run the core and UI test suites, publish a **single
self-contained executable** to `dist/win-x64/MyTapeCalc.exe`, and only then bump the patch
number in `version.txt`.

Solution layout (Visual Studio 2026, projects beside the solution):

```
MyTapeCalc.sln
MyTapeCalc/          app (WinForms + Engine/ compiled into MyTapeCalc.exe)
CalcTape.Tests/      console harness for CalcTapeEngine
CalcTape.UiTests/    instantiates MainForm/SettingsForm and drives them
```

## Tests

- `CalcTape.Tests` – console harness for `CalcTapeEngine` (838 assertions).
- `CalcTape.UiTests` – creates `MainForm`/`SettingsForm`, clicks keypad buttons, and checks
  the tape, settings (INI), languages, icon, themes, tape placement, minimum sizes and the
  1:2 layout ratio (228 assertions).

No NuGet packages and no test framework: plain exit codes (`0` = pass).

## Documentation

- English: [docs/en_us.md](docs/en_us.md)
- Português: [docs/pt_br.md](docs/pt_br.md)

## Versioning

`version.txt` holds `X.Y.Z`. Regular builds increment the patch (`Z`) after every build
that passes tests and publish. The value is compiled into the assembly, so the title bar
always shows the last successful build.

## About

© 2026 by [adrian.barbosa@gmail.com](mailto:adrian.barbosa@gmail.com).
