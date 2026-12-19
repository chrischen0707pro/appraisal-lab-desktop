# Appraisal Lab for Windows

A Windows desktop wrapper for the Appraisal Lab HTML game. The application uses Microsoft Edge WebView2 and stores game progress in its local WebView2 profile.

## Run

Download [AppraisalLab.exe](https://github.com/chrischen0707pro/appraisal-lab-desktop/raw/main/AppraisalLab.exe) from this repository or build it from source. Windows x64 and the Microsoft Edge WebView2 Runtime are required. The app extracts its embedded resources under `%LOCALAPPDATA%\AppraisalLab\desktop-v1` on first launch. The game, fonts and styling are bundled for offline use.

To create a desktop shortcut, run `AppraisalLab.exe --install-shortcut` from PowerShell. The shortcut points to the executable's current location, so move it to its permanent location first.

## Build

On 64-bit Windows, run `powershell -ExecutionPolicy Bypass -File .\build.ps1`. The script downloads the pinned WebView2 SDK from NuGet and compiles the executable with the Windows .NET Framework C# compiler. The resulting file is `AppraisalLab.exe`.

The original HTML has hosting-provider injected scripts removed. Tailwind and the fonts are bundled locally. WebView2 is distributed under Microsoft's WebView2 SDK terms.
