# How To Pay Your Debt for Windows

A Windows desktop wrapper for How To Pay Your Debt. Requires Windows x64 and the Microsoft Edge WebView2 Runtime. The game and styling are bundled for offline use.

## Download

Download [HowToPayYourDebt.exe](https://github.com/chrischen0707pro/appraisal-lab-desktop/raw/main/HowToPayYourDebt.exe). Move it to a permanent location, then run it to open the app.

To create a desktop shortcut, run `HowToPayYourDebt.exe --install-shortcut` from PowerShell.

## Build

Run `powershell -ExecutionPolicy Bypass -File .\build.ps1` on 64-bit Windows. The script downloads the pinned WebView2 SDK and compiles the executable using the Windows .NET Framework C# compiler.

The original HTML's hosting-provider injected scripts were removed. WebView2 is distributed under Microsoft's SDK terms.