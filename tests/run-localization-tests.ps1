$ErrorActionPreference = 'Stop'
$root = Split-Path $PSScriptRoot -Parent
$application = Join-Path $root 'WinFormsLab\bin\Debug\WinFormsLab.exe'
if (-not (Test-Path -LiteralPath $application -PathType Leaf)) {
    throw 'Build the Debug project before running the localization tests.'
}
if ([Threading.Thread]::CurrentThread.ApartmentState -ne 'STA') {
    throw 'Run this test in an STA Windows PowerShell process.'
}
if ([Environment]::Is64BitProcess -and $env:PROCESSOR_ARCHITECTURE -eq 'ARM64') {
    throw 'Run this test in x86 Windows PowerShell on ARM64.'
}

$assembly = [System.Reflection.Assembly]::LoadFrom($application)
$source = Get-Content -LiteralPath (Join-Path $PSScriptRoot 'LocalizationTests.cs') -Raw -Encoding UTF8
Add-Type -TypeDefinition $source -ReferencedAssemblies @('System.dll', 'System.Core.dll', 'System.Windows.Forms.dll')

$directory = Join-Path ([System.IO.Path]::GetTempPath()) ('WinFormsLabLocalization-' + [Guid]::NewGuid().ToString('N'))
try {
    [LocalizationTests]::Run($assembly, (Join-Path $directory 'inventory.sqlite'))
    Write-Output 'Localization tests passed.'
}
finally {
    if (Test-Path -LiteralPath $directory) {
        Remove-Item -LiteralPath $directory -Recurse -Force
    }
}
