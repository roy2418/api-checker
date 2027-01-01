param(
    [string]$OutputDir = ''
)

$ErrorActionPreference = 'Stop'
$scriptsDir = $PSScriptRoot
$root = (Resolve-Path (Join-Path $scriptsDir '..')).Path
if ([string]::IsNullOrWhiteSpace($OutputDir)) {
    $OutputDir = Join-Path $root 'dist'
} elseif (-not [System.IO.Path]::IsPathRooted($OutputDir)) {
    $OutputDir = Join-Path $root $OutputDir
}
$OutputDir = [System.IO.Path]::GetFullPath($OutputDir)

$required = @(
    'index.html',
    'logo.png',
    'logo.ico',
    'assets\demo-en.gif',
    'assets\demo-fa.gif',
    'assets\providers\google-ai-studio.svg',
    'scripts\web-bundle-README.txt'
)
foreach ($name in $required) {
    $path = Join-Path $root $name
    if (-not (Test-Path -LiteralPath $path)) { throw "Missing web bundle input: $path" }
}

$zipPath = Join-Path $OutputDir 'API.Checker-web-bundle.zip'
$stage = Join-Path $OutputDir 'API.Checker-web'

if (Test-Path -LiteralPath $stage) { Remove-Item -LiteralPath $stage -Recurse -Force }
New-Item -ItemType Directory -Force -Path (Join-Path $stage 'assets') | Out-Null
New-Item -ItemType Directory -Force -Path (Join-Path $stage 'assets\providers') | Out-Null
New-Item -ItemType Directory -Force -Path $OutputDir | Out-Null

Copy-Item -LiteralPath (Join-Path $root 'index.html') -Destination (Join-Path $stage 'index.html')
Copy-Item -LiteralPath (Join-Path $root 'logo.png') -Destination (Join-Path $stage 'logo.png')
Copy-Item -LiteralPath (Join-Path $root 'logo.ico') -Destination (Join-Path $stage 'logo.ico')
Copy-Item -LiteralPath (Join-Path $root 'assets\demo-en.gif') -Destination (Join-Path $stage 'assets\demo-en.gif')
Copy-Item -LiteralPath (Join-Path $root 'assets\demo-fa.gif') -Destination (Join-Path $stage 'assets\demo-fa.gif')
Copy-Item -Path (Join-Path $root 'assets\providers\*') -Destination (Join-Path $stage 'assets\providers') -Recurse -Force
Copy-Item -LiteralPath (Join-Path $root 'scripts\web-bundle-README.txt') -Destination (Join-Path $stage 'README.txt')

if (Test-Path -LiteralPath $zipPath) { Remove-Item -LiteralPath $zipPath -Force }
# Keep the folder and archive it as the single root folder: API.Checker-web\.
Compress-Archive -Path $stage -DestinationPath $zipPath -CompressionLevel Optimal

Write-Host "Created $zipPath"
Get-ChildItem -LiteralPath $OutputDir | Select-Object Name, Length | Format-Table -AutoSize
