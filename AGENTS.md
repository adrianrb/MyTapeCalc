# AGENTS.md

## Project
C# WinForms tape calculator (CalcTape-style), .NET 8, Windows x64. Solution `MyTapeCalc.sln`.
- `src/CalcTape.Core` — `CalcTapeEngine` state machine + `TapeLine` records; no UI refs, invariant culture.
- `src/CalcTape.App` — WinForms UI, **code-only** (`MainForm.cs`, `SettingsForm.cs`, `AppSettings.cs`, `Localization.cs`, `Speech.cs`, `AppIcon.cs`; no `.Designer.cs`). All input goes through `Execute(string tag)`; buttons are named `Key_<tag>`. Settings apply and save immediately (`MyTapeCalc.ini` beside the executable; legacy `%APPDATA%\MyTapeCalc` values are imported once). UI languages: English, Portuguese, Spanish, French, German, Italian, Japanese, Chinese, Russian, Korean; `Auto` follows the Windows UI culture (fallback English).
- `tests/CalcTape.Tests` — console harness for the engine. `tests/CalcTape.UiTests` — instantiates `MainForm` and invokes `Execute` via reflection (no window). Both exit non-zero on failure; no test framework/NuGet.
- `docs/en_us.md` and `docs/pt_br.md` are kept in sync; update both when behavior changes.

## Build / test
- Canonical: `bash build.sh` (WSL or Git Bash) or `build.cmd` (Windows). It builds, runs both suites, publishes `dist/win-x64`, then bumps `version.txt`. Add `--no-bump` to publish a fixed release (used for `1.0.0`).
- Do NOT bump `version.txt` by hand: the patch is incremented only after a fully successful build+test+publish. `Directory.Build.props` injects it into assembly metadata (title bar shows it).
- In WSL there is no `dotnet` on PATH; `build.sh` falls back to `/mnt/c/Program Files/dotnet/dotnet.exe`. PowerShell is blocked by group policy here — do not add `build.ps1`.
- Fast loop for one suite:
  - `"/mnt/c/Program Files/dotnet/dotnet.exe" build tests/CalcTape.Tests -c Release` then `... run --project tests/CalcTape.Tests -c Release --no-build`
  - UI: build `tests/CalcTape.UiTests`, then run `tests/CalcTape.UiTests/bin/x64/Release/net8.0-windows/win-x64/CalcTape.UiTests.exe` (fallback: `bin/Release/...` when built without Platform=x64)
  - Startup smoke test: `dist/win-x64/MyTapeCalc.exe --smoke` (opens ~0.7 s, exits 0).

## Behavior rules (intentional — don't "fix" without the user asking)
- Evaluation is **left-to-right / immediate execution**: `2+3*4=` → 20. No precedence; parentheses (`OpenParenthesis`/`CloseParenthesis`, group stack) are the only grouping.
- Parentheses: `=` auto-closes open groups; `2(3+4)` implies multiplication; incomplete groups (`(2+`) make `CloseParenthesis` return false.
- Window layout: calc area always 1:2 (min 250×500), tape min 300×calcH (left) or calcW×150 (top); default tape placement is Top; Maximize disabled (`MaximizeBox=false` + `SC_MAXIMIZE` ignored). Layout is manual in `MainForm.LayoutBody` (no TableLayoutPanel percentages).
- Display uses 2 decimals (`CalcTapeEngine.Format`, round half away from zero); the engine keeps full `decimal` precision.
- Default calculator size is Medium (300×600); settings persist in `MyTapeCalc.ini` beside the executable and restore on startup. A missing file is created with the defaults; legacy `%APPDATA%\MyTapeCalc` values are imported once.
- `Backspace` removes digits while typing; with no operand typed it removes the pending operator (`12 +` → `12`) and clears last-operation state so the next digit starts fresh.
- `=` repeats the last operation; grand total sums each completed `=`.
- Division by zero must not crash: the status shows the localized version of "Cannot divide by zero".
- Spoken results are optional (default off), use Windows SAPI voices, and fail silently.

## Environment gotchas
- Checkout is on `/mnt/d` from WSL: git needs `git -c safe.directory='*' <cmd>`; quote paths (contains a space and `#`).
- Release `1.0.0` is the initial commit/tag; `version.txt` must stay `1.0.0` for it (`--no-bump`).
- `bin/`, `obj/`, `dist/` are build artifacts (git-ignored).
- Windows target is fixed: `net8.0-windows`, `PlatformTarget x64`, `RuntimeIdentifier win-x64`, framework-dependent publish.
