$ErrorActionPreference = 'Stop'

if ($env:OS -ne 'Windows_NT' -or -not [Environment]::UserInteractive) {
    throw 'WinForms requires an interactive Windows desktop.'
}

$project = Join-Path $PSScriptRoot '..\WinFormsLab\WinFormsLab.csproj'
$executable = Join-Path $PSScriptRoot '..\WinFormsLab\bin\Debug\WinFormsLab.exe'
$vswhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'

if (-not (Test-Path -LiteralPath $project -PathType Leaf)) {
    throw "WinForms project not found: $project"
}
if (-not (Test-Path -LiteralPath $vswhere -PathType Leaf)) {
    throw 'Visual Studio Installer (vswhere.exe) was not found. Install Visual Studio with .NET desktop development.'
}

$msbuild = & $vswhere -latest -products '*' -requires Microsoft.Component.MSBuild -find 'MSBuild\Current\Bin\MSBuild.exe' | Select-Object -First 1
if (-not $msbuild) {
    throw 'Visual Studio MSBuild was not found. Install Visual Studio with .NET desktop development.'
}

& $msbuild $project /restore /t:Build /p:Configuration=Debug /p:Platform=AnyCPU /nologo
if ($LASTEXITCODE -ne 0) {
    throw "WinForms build failed with exit code $LASTEXITCODE."
}
if (-not (Test-Path -LiteralPath $executable -PathType Leaf)) {
    throw "Build output not found: $executable"
}

Start-Process -FilePath $executable -WorkingDirectory (Split-Path $executable) -Wait
