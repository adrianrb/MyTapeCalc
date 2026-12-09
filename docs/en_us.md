# MyTapeCalc — English

**English** · [Português](pt_br.md)

Tape calculator for Windows (C# / WinForms, .NET Framework 4.8, x64). Operations are appended to a
running tape with two columns: expression and result.

## Screenshots

<table>
  <tr>
    <td align="center"><img src="images/main-light.png" width="230" alt="Light theme"><br><sub>Main window · Light</sub></td>
    <td align="center"><img src="images/main-dark.png" width="230" alt="Dark theme"><br><sub>Main window · Dark</sub></td>
    <td align="center"><img src="images/settings-light.png" width="215" alt="Settings light"><br><sub>Settings · Light</sub></td>
    <td align="center"><img src="images/settings-dark.png" width="215" alt="Settings dark"><br><sub>Settings · Dark</sub></td>
  </tr>
</table>

## Usage

| Key | Action |
| --- | --- |
| `0`-`9`, `.` or `,` | Number entry (both separators accepted) |
| `+` `-` `*` `/` | Operator (`Shift+=` for `+`, `Shift+8` for `*`, `Shift+5` for `%`) |
| `(` `)` buttons | Grouping (`Shift+9` / `Shift+0` on the keyboard) |
| `Enter` / `=` | Evaluate |
| `%` button | Percent of the accumulator for `+` / `-`, otherwise value / 100 |
| `±` | Toggle sign |
| `Backspace` | Delete last digit; with a pending operator and no operand, deletes the operator |
| `Delete` | Clear entry (CE) |
| `Esc` | Clear everything (C) |
| `Ctrl+S` | Save tape to text file |
| `Ctrl+C` | Copy tape |
| `Ctrl+M` | Add memo |
| `Ctrl+Delete` | Clear tape |
| `Ctrl+,` | Open Settings |

Buttons: `Memo` inserts a free-text note line, `Subtotal` prints the current accumulator,
`GT` prints the accumulated grand total.

## Settings

`Edit → Settings…` (or `Ctrl+,`) opens a dialog where every change is applied and saved
immediately — there is no OK/Apply step:

| Setting | Options |
| --- | --- |
| Theme | System (follows Windows), Light, Dark |
| Tape | Top (default, above the keypad) or Left (side by side with the keypad) |
| Always visible | Keeps the window on top of other windows |
| Size | Small (calc 250×500), Medium (calc 300×600, default), Large (calc 350×700) |
| Language | Auto (system) or one of 10 languages: English, Português, Español, Français, Deutsch, Italiano, 日本語, 中文, Русский, 한국어 |
| Speak results | Reads `=`, `Subtotal` and `GT` results aloud with the Windows SAPI voice of the current language |

Settings are stored as `MyTapeCalc.ini` **next to the executable**, so the app stays
portable, and reloaded on the next start. If the file does not exist, it is created on
startup with the default options. Older builds stored settings in `%APPDATA%\MyTapeCalc`;
those values (INI or JSON) are imported automatically the first time. The
window, the settings dialog and all colors update as soon as an option changes. With
**Language = Auto** the interface follows the Windows UI language and falls back to English
when it is not one of the 10 supported languages.

## Window layout

- The calculator area always keeps a **1:2 width:height ratio**, no matter how the window
  is resized. Its minimum size is **250×500**.
- Tape on the **left**: minimum **300 × calculator height** (extra window width goes to the tape).
- Tape on **top**: minimum **calculator width × 150** (extra window height goes to the calculator).
- **Maximize is disabled** (`MaximizeBox = false` and the `SC_MAXIMIZE` command is ignored).
  The window can still be resized and minimized.
- The minimum window size is derived from those values plus the menu, status bar and margins.

## Semantics

- **Immediate execution, left to right**: `2 + 3 × 4 =` yields `20`, not `14`.
  This matches adding-machine/tape behavior and is intentional.
- Every operator press writes a tape line with the running result.
- An operator pressed after `=` continues from the previous result (`4 * 5 = + 13 =` → `33`).
- Consecutive operators replace the pending one (`2 + * 3 =` → `6`), never producing `**` or `++`.
- `Backspace` deletes the pending operator when no operand has been typed yet (`12 +` → `12`),
  then typing a new digit starts a fresh value; with an operand in progress it deletes digits first.
- `=` repeated repeats the last operation (`2 + 3 = =` → `8`).
- Parentheses group subexpressions and nest: `(2 + 3) * 4 =` → `20`, `2 * (3 + (4 * 5)) =` → `46`.
  A group left open is closed automatically by `=`; `2(3+4)` implies `2*(3+4)`.
- Grand total sums the result of each completed `=`.
- Display is fixed to 2 decimals (rounded half away from zero); the engine keeps the
  full `decimal` precision internally and formats only for display.
- Division by zero keeps the current entry and shows the localized message ("Cannot divide by zero" in English).

## Architecture

| Path | Purpose |
| --- | --- |
| `MyTapeCalc/` | Single WinForms project (WinExe). `MainForm`/`SettingsForm` are split into code + `.Designer.cs` (classic designer files); dynamic behavior (theme, language, size, tape placement) is applied after `InitializeComponent`. All input funnels through one `Execute(string tag)` method. |
| `MyTapeCalc/Engine/` | `CalcTapeEngine` (state machine + group stack) + `TapeLine` records and `net48` shims. Plain C#, no UI types; uses invariant culture. |
| `CalcTape.Tests/` | Console assertions against the engine. |
| `CalcTape.UiTests/` | Builds `MainForm` off-screen, clicks keypad buttons by `Name` (`Key_<tag>`), asserts tape/display, settings (INI), languages, icon and layout. |

The solution uses the standard Visual Studio layout (projects directly beside
`MyTapeCalc.sln`) and opens in Visual Studio 2026.

## Build and test

```bash
bash build.sh    # WSL/Git Bash
```

```bat
build.cmd
```

Steps: `dotnet build MyTapeCalc.sln -c Release` → core tests → UI tests →
`dotnet publish MyTapeCalc/MyTapeCalc.csproj -c Release -o dist/win-x64` → bump patch in
`version.txt`.

The output targets **.NET Framework 4.8** (x64) and is a **single self-contained file**:
`dist/win-x64/` contains only `MyTapeCalc.exe`. The engine is compiled directly into the
executable (no separate assembly, no DLLs). The .NET Framework 4.8 runtime is part of
Windows 10/11, so nothing has to be installed on the target machine; building requires
Windows plus a .NET SDK (8 or newer) with the .NET Framework 4.8 reference assemblies.

## Versioning

`version.txt` = `X.Y.Z`; development started at `0.0.1` and `1.0.0` is the first stable
release. Regular builds increment `Z` after each fully successful build.
`Directory.Build.props` injects the value as `Version`/`AssemblyVersion`/`FileVersion`, so
the window title shows the last successful build.

## Known limitations

- No operator precedence: evaluation stays left to right — use parentheses to group.
- No memory keys (M+, MR, ...) yet.
- Tape resets when the app closes; use File → Save tape to keep it.
- Windows only (WinForms, x64).
- Spoken results need a SAPI voice for the language installed on Windows; when absent, speech is silently skipped.
- Settings are portable (`MyTapeCalc.ini` beside the executable); that folder must be writable.

## About

Help → About shows the version and:

© (2026) by adrian.barbosa@gmail.com
