param(
    [Parameter(Mandatory = $true)][string]$ApplicationDirectory,
    [Parameter(Mandatory = $true)][string]$CompilerPath
)
$ErrorActionPreference = 'Stop'
$appFiles = (Resolve-Path -LiteralPath $ApplicationDirectory).Path
$compiler = (Resolve-Path -LiteralPath $CompilerPath).Path
& $compiler "/DAppFiles=$appFiles" (Join-Path $PSScriptRoot 'ClipSnap.iss')
if ($LASTEXITCODE -ne 0) { throw "Installer build failed: $LASTEXITCODE" }
