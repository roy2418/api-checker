param(
    [string]$OutputDir = '',
    [switch]$DebugPort,
    [switch]$SkipZip
)

$ErrorActionPreference = 'Stop'
$desktopDir = $PSScriptRoot
$root = (Resolve-Path (Join-Path $desktopDir '..')).Path
if ([string]::IsNullOrWhiteSpace($OutputDir)) {
    $OutputDir = Join-Path $root 'portable\API Checker'
} elseif (-not [System.IO.Path]::IsPathRooted($OutputDir)) {
    $OutputDir = Join-Path $root $OutputDir
}
$OutputDir = [System.IO.Path]::GetFullPath($OutputDir)

$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path -LiteralPath $csc)) {
    throw "C# compiler not found: $csc"
}

$vendor = Join-Path $desktopDir 'vendor'
$required = @(
    'Microsoft.Web.WebView2.Core.dll',
    'Microsoft.Web.WebView2.WinForms.dll',
    'WebView2Loader.dll'
)
foreach ($name in $required) {
    $path = Join-Path $vendor $name
    if (-not (Test-Path -LiteralPath $path)) { throw "Missing vendored WebView2 file: $path" }
}
foreach ($name in @('mscorlib.dll', 'System.dll', 'System.Core.dll', 'System.Drawing.dll', 'System.Windows.Forms.dll', 'System.Net.Http.dll', 'System.Security.dll', 'System.Web.Extensions.dll')) {
    $path = Join-Path $vendor "net462\$name"
    if (-not (Test-Path -LiteralPath $path)) { throw "Missing .NET Framework 4.6.2 reference assembly: $path" }
}
foreach ($name in @('index.html', 'logo.png', 'logo.ico')) {
    $path = Join-Path $root $name
    if (-not (Test-Path -LiteralPath $path)) { throw "Missing project file: $path" }
}
foreach ($name in @('demo-en.gif', 'demo-fa.gif')) {
    $path = Join-Path $root "assets\$name"
    if (-not (Test-Path -LiteralPath $path)) { throw "Missing media asset: $path" }
}

Write-Host "Building API Checker portable into $OutputDir"
if (Test-Path -LiteralPath $OutputDir) {
    Remove-Item -LiteralPath $OutputDir -Recurse -Force
}
$appDir = Join-Path $OutputDir 'app'
New-Item -ItemType Directory -Force -Path $appDir | Out-Null
$appAssets = Join-Path $appDir 'assets'
New-Item -ItemType Directory -Force -Path $appAssets | Out-Null

Copy-Item -LiteralPath (Join-Path $root 'index.html') -Destination (Join-Path $appDir 'index.html')
Copy-Item -LiteralPath (Join-Path $root 'logo.png') -Destination (Join-Path $appDir 'logo.png')
Copy-Item -LiteralPath (Join-Path $root 'assets\demo-en.gif') -Destination (Join-Path $appAssets 'demo-en.gif')
Copy-Item -LiteralPath (Join-Path $root 'assets\demo-fa.gif') -Destination (Join-Path $appAssets 'demo-fa.gif')
Copy-Item -LiteralPath (Join-Path $root 'logo.ico') -Destination (Join-Path $OutputDir 'logo.ico')
Copy-Item -LiteralPath (Join-Path $root 'logo.png') -Destination (Join-Path $OutputDir 'logo.png')
$portableReadme = Join-Path $desktopDir 'portable-README.txt'
if (Test-Path -LiteralPath $portableReadme) {
    Copy-Item -LiteralPath $portableReadme -Destination (Join-Path $OutputDir 'README.txt')
}
foreach ($name in $required) {
    Copy-Item -LiteralPath (Join-Path $vendor $name) -Destination (Join-Path $OutputDir $name)
}
Copy-Item -LiteralPath (Join-Path $vendor 'LICENSE.txt') -Destination (Join-Path $OutputDir 'WebView2-LICENSE.txt')
Copy-Item -LiteralPath (Join-Path $vendor 'NOTICE.txt') -Destination (Join-Path $OutputDir 'WebView2-NOTICE.txt')
Copy-Item -LiteralPath (Join-Path $vendor 'VERSION.txt') -Destination (Join-Path $OutputDir 'WebView2-VERSION.txt')

$cscArgs = @(
    '/nologo',
    '/noconfig',
    '/nostdlib+',
    '/target:winexe',
    '/platform:x64',
    '/optimize+',
    "/r:$(Join-Path $vendor 'net462\mscorlib.dll')",
    "/r:$(Join-Path $vendor 'net462\System.dll')",
    "/r:$(Join-Path $vendor 'net462\System.Core.dll')",
    "/r:$(Join-Path $vendor 'net462\System.Drawing.dll')",
    "/r:$(Join-Path $vendor 'net462\System.Windows.Forms.dll')",
    "/r:$(Join-Path $vendor 'net462\System.Net.Http.dll')",
    "/r:$(Join-Path $vendor 'net462\System.Security.dll')",
    "/r:$(Join-Path $vendor 'net462\System.Web.Extensions.dll')",
    "/r:$(Join-Path $vendor 'Microsoft.Web.WebView2.Core.dll')",
    "/r:$(Join-Path $vendor 'Microsoft.Web.WebView2.WinForms.dll')",
    "/win32icon:$(Join-Path $root 'logo.ico')",
    "/win32manifest:$(Join-Path $desktopDir 'app.manifest')",
    "/out:$(Join-Path $OutputDir 'API Checker.exe')"
)
if ($DebugPort) {
    $cscArgs += '/define:APICHECKER_DEBUG_PORT'
}
$cscArgs += (Join-Path $desktopDir 'Program.cs')

& $csc @cscArgs
if ($LASTEXITCODE -ne 0) { throw "csc failed with exit code $LASTEXITCODE" }

if (-not $SkipZip) {
    $zipPath = Join-Path $root 'portable\API Checker-portable-win-x64.zip'
    if (Test-Path -LiteralPath $zipPath) { Remove-Item -LiteralPath $zipPath -Force }
    Compress-Archive -Path (Join-Path $OutputDir '*') -DestinationPath $zipPath -CompressionLevel Optimal
    Write-Host "Created $zipPath"
}
Get-ChildItem -LiteralPath $OutputDir | Select-Object Name, Length | Format-Table -AutoSize
Write-Host 'Portable build finished.'
