param(
    [string]$ManifestRoot = (Join-Path $PSScriptRoot "manifests")
)

$ErrorActionPreference = "Stop"

$repositoryRoot = $PSScriptRoot
$versionFile = Join-Path $repositoryRoot "Directory.Build.props"
$versionProperties = [xml][System.IO.File]::ReadAllText($versionFile)
$version = [string]$versionProperties.Project.PropertyGroup.Version

if ([string]::IsNullOrWhiteSpace($version)) {
	throw "Version is missing from $versionFile."
}

$versionParts = $null
if (-not [version]::TryParse($version, [ref]$versionParts)) {
	throw "Version '$version' must be a numeric version supported by WinGet."
}

$installerPath = Join-Path $repositoryRoot "src\tailDotNet.Console\publish\win-x64\tail.exe"
if (-not (Test-Path -LiteralPath $installerPath -PathType Leaf)) {
	throw "Published executable not found at '$installerPath'. Run src\tailDotNet.Console\publish-windows.ps1 first."
}

$installerSha256 = (Get-FileHash -LiteralPath $installerPath -Algorithm SHA256).Hash
$manifestDirectory = Join-Path $ManifestRoot "s\Sackerud\tailDotNet\$version"
[System.IO.Directory]::CreateDirectory($manifestDirectory) | Out-Null

$manifestFiles = @{
	"Sackerud.tailDotNet.yaml" = @"
# yaml-language-server: `$schema=https://aka.ms/winget-manifest.version.1.28.0.schema.json
PackageIdentifier: Sackerud.tailDotNet
PackageVersion: $version
DefaultLocale: en-US
ManifestType: version
ManifestVersion: 1.28.0
"@
	"Sackerud.tailDotNet.installer.yaml" = @"
# yaml-language-server: `$schema=https://aka.ms/winget-manifest.installer.1.28.0.schema.json
PackageIdentifier: Sackerud.tailDotNet
PackageVersion: $version
InstallerType: portable
Installers:
  - Architecture: x64
	InstallerUrl: https://github.com/sackerud/tailDotNet/releases/download/v$version/tail.exe
	InstallerSha256: $installerSha256
	Commands:
	  - tail
ManifestType: installer
ManifestVersion: 1.28.0
"@
	"Sackerud.tailDotNet.locale.en-US.yaml" = @"
# yaml-language-server: `$schema=https://aka.ms/winget-manifest.defaultLocale.1.28.0.schema.json
PackageIdentifier: Sackerud.tailDotNet
PackageVersion: $version
PackageLocale: en-US
Publisher: Sackerud
PublisherUrl: https://github.com/sackerud
PackageName: tailDotNet
PackageUrl: https://github.com/sackerud/tailDotNet
License: MIT
LicenseUrl: https://github.com/sackerud/tailDotNet/blob/master/LICENSE
ShortDescription: A .NET implementation of the Unix tail command.
Description: An implementation of the Unix tail command written in .NET.
Tags:
  - tail
  - logs
  - command-line
ManifestType: defaultLocale
ManifestVersion: 1.28.0
"@
}

foreach ($file in $manifestFiles.Keys) {
	$path = Join-Path $manifestDirectory $file
	$content = $manifestFiles[$file].Replace([string][char]9, "    ")
	[System.IO.File]::WriteAllText($path, ($content -replace '^\r?\n', ''))
}

$winget = Get-Command winget -ErrorAction SilentlyContinue
if ($null -ne $winget) {
	& $winget.Source validate --manifest $manifestDirectory --disable-interactivity
	if ($LASTEXITCODE -ne 0) {
		throw "WinGet manifest validation failed for version $version."
	}
}
else {
	Write-Warning "winget was not found; generated manifests were not validated."
}

$consoleDirectory = Join-Path $repositoryRoot "src\tailDotNet.Console"
Push-Location $consoleDirectory
try {
	& choco pack ".\tailDotNet.nuspec" "--version=$version"
	if ($LASTEXITCODE -ne 0) {
		throw "Chocolatey packaging failed for version $version."
	}
}
finally {
	Pop-Location
}

Write-Host "Prepared release $version."
Write-Host "WinGet manifests: $manifestDirectory"
Write-Host "Chocolatey package: $consoleDirectory\taildotnet.$version.nupkg"
