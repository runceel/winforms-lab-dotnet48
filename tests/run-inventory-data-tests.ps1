$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$output = Join-Path $root 'WinFormsLab\bin\Debug'
$provider = Join-Path $output 'System.Data.SQLite.dll'
if (-not (Test-Path -LiteralPath $provider -PathType Leaf)) {
    throw 'Build the Debug project before running the inventory data tests.'
}
if ([Environment]::Is64BitProcess -and $env:PROCESSOR_ARCHITECTURE -eq 'ARM64') {
    throw 'Run this test in x86 Windows PowerShell on ARM64, because the SQLite provider ships x86/x64 native binaries.'
}

[System.Reflection.Assembly]::LoadFrom($provider) | Out-Null
$source = (Get-Content -LiteralPath (Join-Path $root 'WinFormsLab\ProductsRepository.cs') -Raw) +
    "`n" + (Get-Content -LiteralPath (Join-Path $PSScriptRoot 'InventoryDataTests.cs') -Raw)
Add-Type -TypeDefinition $source -ReferencedAssemblies @('System.dll', 'System.Data.dll', 'System.Xml.dll', $provider)

$directory = Join-Path ([System.IO.Path]::GetTempPath()) ('WinFormsLabTests-' + [Guid]::NewGuid().ToString('N'))
try {
    [WinFormsLab.InventoryDataTests]::Run((Join-Path $directory 'inventory.sqlite'))
    Write-Output 'Inventory data tests passed.'
}
finally {
    if (Test-Path -LiteralPath $directory) {
        Remove-Item -LiteralPath $directory -Recurse -Force
    }
}
