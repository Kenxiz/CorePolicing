param(
    [string]$Configuration = "Release"
)

$ErrorActionPreference = "Stop"

$Root = Split-Path -Parent $MyInvocation.MyCommand.Path
$SourceDir = Join-Path $Root "src\CorePolicing.Installer"
$CoreSourceDir = Join-Path $Root "src\CorePolicing.Core"
$SmokeSourceDir = Join-Path $Root "src\CorePolicing.SmokeTest"
$BuildDir = Join-Path $Root "build"
$ReleaseDir = Join-Path $Root "release"
$AutoDir = Join-Path $ReleaseDir "CorePolicing-Automatic"
$ManualDir = Join-Path $ReleaseDir "CorePolicing-Manual"
$PayloadDir = Join-Path $Root "installer\payload"
$ManifestPath = Join-Path $Root "installer\install-manifest.xml"
$Compiler = Join-Path $env:WINDIR "Microsoft.NET\Framework64\v4.0.30319\csc.exe"

if (!(Test-Path $Compiler)) {
    throw "C# compiler not found at $Compiler. Install the .NET Framework developer tools or Visual Studio Build Tools."
}

New-Item -ItemType Directory -Force $BuildDir, $AutoDir, $ManualDir | Out-Null

$CoreSources = Get-ChildItem $CoreSourceDir -Filter *.cs -Recurse | ForEach-Object { $_.FullName }
$CoreOutPath = Join-Path $BuildDir "CorePolicing.dll"
$CoreCompilerArgs = @(
    "/nologo",
    "/target:library",
    "/platform:x64",
    "/optimize+",
    "/warn:4",
    "/out:$CoreOutPath",
    "/reference:System.dll",
    "/reference:System.Core.dll"
)
$CoreCompilerArgs += $CoreSources

& $Compiler @CoreCompilerArgs
if ($LASTEXITCODE -ne 0) {
    throw "CorePolicing core build failed with exit code $LASTEXITCODE."
}

$PayloadPluginDir = Join-Path $PayloadDir "plugins\LSPDFR"
New-Item -ItemType Directory -Force $PayloadPluginDir | Out-Null
Copy-Item $CoreOutPath (Join-Path $PayloadPluginDir "CorePolicing.dll") -Force

$Sources = Get-ChildItem $SourceDir -Filter *.cs -Recurse | ForEach-Object { $_.FullName }
$IconPath = Join-Path $SourceDir "CorePolicing.ico"
$OutPath = Join-Path $BuildDir "CorePolicingInstaller.exe"

$CompilerArgs = @(
    "/nologo",
    "/target:winexe",
    "/platform:x64",
    "/optimize+",
    "/warn:4",
    "/out:$OutPath",
    "/reference:System.dll",
    "/reference:System.Core.dll",
    "/reference:System.Data.dll",
    "/reference:System.Drawing.dll",
    "/reference:System.Windows.Forms.dll",
    "/reference:System.Xml.dll",
    "/reference:System.Xml.Linq.dll",
    "/resource:$CoreOutPath,CorePolicing.dll"
)

if (Test-Path $IconPath) {
    $CompilerArgs += "/win32icon:$IconPath"
}

$CompilerArgs += $Sources

& $Compiler @CompilerArgs
if ($LASTEXITCODE -ne 0) {
    throw "Compiler failed with exit code $LASTEXITCODE."
}

$SmokeSources = Get-ChildItem $SmokeSourceDir -Filter *.cs -Recurse | ForEach-Object { $_.FullName }
$SmokeOutPath = Join-Path $BuildDir "CorePolicing.SmokeTest.exe"
$SmokeCompilerArgs = @(
    "/nologo",
    "/target:exe",
    "/platform:x64",
    "/optimize+",
    "/warn:4",
    "/out:$SmokeOutPath",
    "/reference:System.dll",
    "/reference:System.Core.dll",
    "/reference:$CoreOutPath"
)
$SmokeCompilerArgs += $SmokeSources

& $Compiler @SmokeCompilerArgs
if ($LASTEXITCODE -ne 0) {
    throw "Smoke test build failed with exit code $LASTEXITCODE."
}

& $SmokeOutPath
if ($LASTEXITCODE -ne 0) {
    throw "Smoke test failed with exit code $LASTEXITCODE."
}

Remove-Item -Recurse -Force $AutoDir, $ManualDir -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force $AutoDir, $ManualDir | Out-Null

Copy-Item $OutPath (Join-Path $AutoDir "CorePolicingInstaller.exe")
Copy-Item $ManifestPath (Join-Path $AutoDir "install-manifest.xml")
Copy-Item $PayloadDir (Join-Path $AutoDir "Payload") -Recurse
Copy-Item (Join-Path $Root "docs\InstallationGuide.md") (Join-Path $AutoDir "InstallationGuide.md")
Copy-Item (Join-Path $Root "docs\ConfigurationReference.md") (Join-Path $AutoDir "ConfigurationReference.md")
Copy-Item (Join-Path $Root "docs\CoreFramework.md") (Join-Path $AutoDir "CoreFramework.md")

Copy-Item (Join-Path $PayloadDir "*") $ManualDir -Recurse
Copy-Item $ManifestPath (Join-Path $ManualDir "install-manifest.xml")
Copy-Item (Join-Path $Root "docs\ManualInstall.txt") (Join-Path $ManualDir "README-Manual-Install.txt")
Copy-Item (Join-Path $Root "docs\ConfigurationReference.md") (Join-Path $ManualDir "ConfigurationReference.md")
Copy-Item (Join-Path $Root "docs\CoreFramework.md") (Join-Path $ManualDir "CoreFramework.md")

Write-Host "Built $OutPath"
Write-Host "Packaged automatic installer: $AutoDir"
Write-Host "Packaged manual installer: $ManualDir"
