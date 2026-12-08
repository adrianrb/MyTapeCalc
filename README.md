# MyTapeCalc

A CalcTape-style **tape calculator** for Windows, written in C# / WinForms (.NET 8, x64).
Every operation is appended to a scrollable tape, so you can review, save, and copy
the whole calculation instead of losing it after `=`.

## Features

- Running tape with expression + result columns (memos, subtotal, grand total)
- Add, subtract, multiply, divide, percent, sign toggle, backspace
- Backspace removes the pending operator when no operand has been typed yet
- Parentheses with nesting and implicit multiplication (`2(3+4)`)
- Full keyboard support (digits, `+ - * /`, `,` or `.` decimals, `Enter`, `Esc`, `Backspace`)
- Chained calculations after `=` (`4 * 5 = + 13 =` → `33`) without duplicated operators
- Save tape to `.txt`, copy tape to the clipboard
- Grand Total accumulates every completed calculation
- Settings (Edit → Settings…, `Ctrl+,`), applied and saved automatically:
  theme (System/Light/Dark), tape position (Top default/Left), always visible, calculator size
  (Small/Medium/Large, default Medium), language and spoken results
- 10 UI languages (English, Portuguese, Spanish, French, German, Italian, Japanese,
  Chinese, Russian, Korean); the default follows the Windows UI language
- Optional text-to-speech of results using the Windows SAPI voice of the selected language
- Settings stored in `MyTapeCalc.ini` beside the executable (portable) and restored on startup;
  a missing file is created with the defaults, and older `%APPDATA%` settings are imported once
- Fixed 1:2 calculator area (250×500 minimum); maximized window disabled
- Minimum layout: calculator 250×500, tape 300×calcHeight on the left or calcWidth×150 on top
- Version shown in the title, derived from `version.txt`
- Application and dialog icon generated from `res/icon192x192.png`
- About: © (2026) by adrian.barbosa@gmail.com

## Build

Requires the .NET 8 SDK (or newer) and Windows.

```bash
bash build.sh     # WSL or Git Bash: build + tests + publish
```

```bat
build.cmd         :: Windows cmd: build + tests + publish
```

Both scripts build, run the core and UI test suites, publish a **self-contained single
file** to `dist/win-x64/MyTapeCalc.exe` (no DLLs, no .NET runtime required on the target),
and only then bump the patch number in `version.txt`.

For a fixed release build (keeps `version.txt` unchanged): `bash build.sh --no-bump`
(or `build.cmd --no-bump`).

Run the app: `dist/win-x64/MyTapeCalc.exe`.

## Tests

- `tests/CalcTape.Tests` – console harness for `CalcTapeEngine` (838 assertions)
- `tests/CalcTape.UiTests` – instantiates `MainForm`, clicks keypad buttons, checks the tape,
  settings (INI), languages, icon, themes, tape placement, minimum sizes and the 1:2 ratio
  (212 assertions)

No NuGet packages, no test framework: plain exit codes (`0` = pass).

## Documentation

- English: [docs/en_us.md](docs/en_us.md)
- Português: [docs/pt_br.md](docs/pt_br.md)

## Versioning

`version.txt` holds `X.Y.Z`. It started at `0.0.1` and reached `1.0.0`, the first stable
release. Regular builds increment the patch (`Z`) after every build that passes tests and
publish; `--no-bump` publishes a release without changing the version. The value is
compiled into the assembly version, so the title bar always matches the last successful
build.
