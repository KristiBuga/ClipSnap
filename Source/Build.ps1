$ErrorActionPreference = 'Stop'
$applicationRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$compilerPath = Join-Path $env:WINDIR 'Microsoft.NET/Framework64/v4.0.30319/csc.exe'
$sourceFiles = Get-ChildItem -LiteralPath $PSScriptRoot -Recurse -Filter '*.cs' -File | Select-Object -ExpandProperty FullName
$executablePath = Join-Path $applicationRoot 'ClipSnap.exe'
$iconPath = Join-Path $applicationRoot 'ClipSnap.ico'
& $compilerPath /nologo /codepage:65001 /target:winexe "/win32icon:$iconPath" "/out:$executablePath" ("/resource:" + (Join-Path $PSScriptRoot "Assets/MinimalBackground.png") + ",ClipSnap.MinimalBackground.png") /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:System.Web.Extensions.dll $sourceFiles
if ($LASTEXITCODE -ne 0) { throw 'Build failed. Close ClipSnap before rebuilding.' }
