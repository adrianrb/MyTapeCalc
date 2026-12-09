# AGENTS.md

## Project
C# WinForms tape calculator (CalcTape-style), .NET Framework 4.8 (`net48`), Windows x64. Solution `MyTapeCalc.sln`, standard Visual Studio 2026 layout (projects directly beside the solution).
- `MyTapeCalc/` — single WinForms project (assembly `MyTapeCalc.exe`). `MainForm.cs`/`SettingsForm.cs` hold behavior, `*.Designer.cs` hold the control tree + `InitializeComponent()`. Keep the designer tree static; theme/language/size/tape placement are re-applied afterwards (`MainForm.ApplySettings`/`ApplyAppearance`, `SettingsForm` ctor + `LoadFromSettings`). All input goes through `Execute(string tag)`; buttons are named `Key_<tag>`. Settings apply and save immediately (`MyTapeCalc.ini` beside the executable; legacy `%APPDATA%\MyTapeCalc` values are imported once). UI languages: English, Portuguese, Spanish, French, German, Italian, Japanese, Chinese, Russian, Korean; `Auto` follows the Windows UI culture (fallback English).
- `MyTapeCalc/Engine/` — `CalcTapeEngine` state machine + `TapeLine` records and `net48` shims; no UI refs, invariant culture. Compiled into `MyTapeCalc.exe` (no separate assembly).
- `CalcTape.Tests/` — console harness for the engine. `CalcTape.UiTests/` — instantiates `MainForm` and invokes `Execute` via reflection (no window). Both exit non-zero on failure; no test framework/NuGet.
- `docs/en_us.md` and `docs/pt_br.md` are kept in sync; update both when behavior changes.

## Build / test
- Canonical: `bash build.sh` (WSL or Git Bash) or `build.cmd` (Windows). It builds, runs both suites, publishes a **single-file** `dist/win-x64/MyTapeCalc.exe` (engine compiled in; no DLLs), then bumps `version.txt`.
- Do NOT bump `version.txt` by hand: the patch is incremented only after a fully successful build+test+publish. `Directory.Build.props` injects it into assembly metadata (title bar shows it).
- In WSL there is no `dotnet` on PATH; `build.sh` falls back to `/mnt/c/Program Files/dotnet/dotnet.exe`. PowerShell is blocked by group policy here — do not add `build.ps1`.
- Fast loop for one suite:
  - `"/mnt/c/Program Files/dotnet/dotnet.exe" build CalcTape.Tests -c Release` then `... run --project CalcTape.Tests -c Release --no-build`
  - UI: build `CalcTape.UiTests`, then run `CalcTape.UiTests/bin/Release/net48/CalcTape.UiTests.exe`
  - Startup smoke test: `dist/win-x64/MyTapeCalc.exe --smoke` (opens ~0.7 s, exits 0).
  - Visual Studio MSBuild check: `"C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe" MyTapeCalc.sln -t:Restore,Build -p:Configuration=Release`.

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
- Visual theme is shared: `ThemePalette.Resolve` feeds both `MainForm` and `SettingsForm`, so the settings dialog follows System/Light/Dark and repaints immediately when the theme radio changes.
- The two forms must keep opening in the Visual Studio designer: control creation stays in `*.Designer.cs`; do not move it back into the main file or build the tree dynamically.
- The published app is a single exe because the engine lives in the same project (no assembly boundary, no resolver, no loose DLLs to ship).

## Environment gotchas
- Checkout is on `/mnt/c` from WSL: git needs `git -c safe.directory='*' <cmd>`; quote paths (contains a space and `#`).
- Release `1.0.0` is the initial commit/tag; every successful build bumps the patch from there.
- `bin/`, `obj/`, `dist/` are build artifacts (git-ignored).
- Windows target is fixed: `net48`, `PlatformTarget x64`, no RID/self-contained publish (copy the Release output).
- `net48` builds with the .NET SDK when the .NET Framework 4.8 targeting pack is installed (it is on this machine). High DPI comes from `app.manifest` (PerMonitorV2); there is no `ApplicationConfiguration.Initialize()`.
- Avoid .NET Core-only APIs, or add shims: `init`/records need `IsExternalInit`, `^`/`..` need `Index`/`Range` (both provided in `MyTapeCalc/Engine`), and `string.Join(char, ...)`, `StartsWith(char)`, `string.Contains(char)`, `Enum.IsDefined<T>(T)`, `Argument*.ThrowIf*`, `Path.TrimEndingDirectorySeparator` are unavailable.
