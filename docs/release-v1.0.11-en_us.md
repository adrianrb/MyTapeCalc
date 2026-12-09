# MyTapeCalc 1.0.11

**English** · [Português](release-v1.0.11-pt_br.md)

The first public release of MyTapeCalc: a CalcTape-style tape calculator for Windows.
Single-file executable, no installer, no DLLs — .NET Framework 4.8 ships with Windows 10/11.

<table>
  <tr>
    <td align="center"><img src="https://raw.githubusercontent.com/adrianrb/MyTapeCalc/main/docs/images/main-light.png" width="240" alt="MyTapeCalc light"><br><sub>Light theme</sub></td>
    <td align="center"><img src="https://raw.githubusercontent.com/adrianrb/MyTapeCalc/main/docs/images/main-dark.png" width="240" alt="MyTapeCalc dark"><br><sub>Dark theme</sub></td>
    <td align="center"><img src="https://raw.githubusercontent.com/adrianrb/MyTapeCalc/main/docs/images/settings-dark.png" width="220" alt="Settings"><br><sub>Settings follow the theme</sub></td>
  </tr>
</table>

## Highlights

- **Running tape** with expression + result columns, `Subtotal` and grand total (`GT`).
- **Desktop-calculator evaluation** (left to right), with parentheses and implicit
  multiplication (`2(3+4)`).
- **Chained calculations** after `=` without duplicated operators.
- **Themes**: System, Light and Dark — the main window **and the settings dialog** repaint
  immediately.
- **Layout options**: tape on Top (default) or Left, always visible, Small/Medium/Large size.
- **10 UI languages** with an Auto mode that follows Windows.
- **Optional text-to-speech** of results using the Windows SAPI voice.
- **Portable settings** in `MyTapeCalc.ini` beside the executable.
- **Save/copy the tape** as text and full keyboard support.

## What changed in this build

- Solution flattened to the Visual Studio 2026 layout: `MyTapeCalc/`, `CalcTape.Tests/` and
  `CalcTape.UiTests/` directly beside `MyTapeCalc.sln`.
- Migrated to .NET Framework 4.8 (x64); the engine is compiled into `MyTapeCalc.exe`, so the
  published output is a single file with no DLLs.
- Added real designer files for `MainForm` and `SettingsForm` (both open in the VS designer).
- Shared `ThemePalette` between the main window and the settings dialog.
- Fixed overlapping controls in the settings dialog (Tape/Size/Language groups).
- Removed the `--no-bump` build option: every successful build bumps the patch version.

## Install

1. Download `MyTapeCalc-1.0.11-win-x64.zip` below.
2. Extract `MyTapeCalc.exe` to any writable folder.
3. Run it. Settings are created as `MyTapeCalc.ini` next to the executable.

## Requirements

- Windows 10 or Windows 11, x64.
- No installation and no .NET download required (.NET Framework 4.8 is part of Windows).

## Quality

- 838 assertions on the calculation engine.
- 228 UI assertions (keypad, tape, settings, languages, icon, themes, layout sizes).
- Builds with `dotnet build` and Visual Studio 2026 MSBuild with 0 warnings and 0 errors.
