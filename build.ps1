$ErrorActionPreference = 'Stop'
$project = $PSScriptRoot
$cache = Join-Path $project '.build'
New-Item -ItemType Directory -Force -Path $cache | Out-Null
$version = '1.0.4402.50'
$sdk = Join-Path $cache 'sdk'
if (!(Test-Path (Join-Path $sdk 'lib\net462\Microsoft.Web.WebView2.Core.dll'))) {
    $archive = Join-Path $cache 'sdk.zip'
    Invoke-WebRequest "https://api.nuget.org/v3-flatcontainer/microsoft.web.webview2/$version/microsoft.web.webview2.$version.nupkg" -OutFile $archive -UseBasicParsing
    Expand-Archive -LiteralPath $archive -DestinationPath $sdk -Force
}
$compiler = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$lib = Join-Path $sdk 'lib\net462'
$core = Join-Path $lib 'Microsoft.Web.WebView2.Core.dll'
$forms = Join-Path $lib 'Microsoft.Web.WebView2.WinForms.dll'
$loader = Join-Path $sdk 'runtimes\win-x64\native\WebView2Loader.dll'
$out = Join-Path $project 'HowToPayYourDebt.exe'
$arguments = @('/nologo','/target:winexe','/platform:x64',"/out:$out",'/reference:System.dll','/reference:System.Core.dll','/reference:System.Windows.Forms.dll','/reference:System.Drawing.dll',"/reference:$core","/reference:$forms", "/win32icon:$(Join-Path $project 'app.ico')")
foreach ($file in @((Join-Path $project 'index.html'),(Join-Path $project 'tailwind.js'),$core,$forms,$loader,(Join-Path $project 'app.ico'))) {
    $arguments += "/resource:$file,$([IO.Path]::GetFileName($file))"
}
$arguments += (Join-Path $project 'Main.cs')
& $compiler @arguments
if ($LASTEXITCODE -ne 0) { throw "Compilation failed with exit code $LASTEXITCODE" }
Write-Host "Built $out"
