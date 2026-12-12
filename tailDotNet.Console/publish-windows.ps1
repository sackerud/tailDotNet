param(
	[string]$RuntimeIdentifier = "win-x64"
)

$ErrorActionPreference = "Stop"
$projectPath = Join-Path $PSScriptRoot "tailDotNet.Console.csproj"
$outputPath = Join-Path $PSScriptRoot "publish\$RuntimeIdentifier"

dotnet publish $projectPath `
	--configuration Release `
	--runtime $RuntimeIdentifier `
	--self-contained true `
	-p:PublishSingleFile=true `
	-p:IncludeNativeLibrariesForSelfExtract=true `
	-p:EnableCompressionInSingleFile=true `
	-p:PublishTrimmed=true `
	-p:TrimMode=link `
	-p:DebugType=None `
	--output $outputPath

if ($LASTEXITCODE -ne 0) {
	exit $LASTEXITCODE
}

Write-Host "Published executable: $(Join-Path $outputPath 'tail.exe')"
