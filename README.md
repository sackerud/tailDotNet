tailDotNet
==========

Build status: ![]([![.NET](https://github.com/sackerud/tailDotNet/actions/workflows/dotnet.yml/badge.svg)](https://github.com/sackerud/tailDotNet/actions/workflows/dotnet.yml))

An implementation of the UNIX tail command in .Net.

# Usage

If you just want to try it out I recommend installing tailDotNet using Chocolatey: https://chocolatey.org/packages/taildotnet.
Simply open a command prompt with administrative privileges and type:
```
choco install taildotnet
```

Start tailing a file by typing `tail -f someFileName.log` in a command prompt.

Only interested of changes that contains "error"? Use the includefilter parameter:

`tail -f someFileName.log --includefilter error` or the shorthand form `tail -f someFileName.log -i error`

You can also exclude stuff from the tail output by using the excludefilter. Like so:

`tail -f someFileName.log --excludefilter aCommonErrorMessageThatOccursAllTheTimeButYouDontBotherToFix`

## Build 🛠️

The solution targets .NET 11. Build it with `dotnet build tailDotNet.sln` and run the test suite
with `dotnet test tailDotNet.Test\tailDotNet.Test.csproj`.

## Publishing to Chocolatey

### Create the executable

To create a compressed, self-contained single-file Windows executable, run this from the repository root:

```powershell
.\tailDotNet.Console\publish-windows.ps1
```

The script publishes `tailDotNet.Console\publish\win-x64\tail.exe`. It can run without installing the .NET runtime.
The publish is trimmed to reduce the executable size. For a different Windows architecture, pass its .NET
runtime identifier, for example `-RuntimeIdentifier win-arm64`.

### Push to the Chocolatey repository
1. Update the the version number and release notes in `tailDotNet.Console\tailDotNet.nuspec`.

2. From the repository root, run:
```powershell
Push-Location .\tailDotNet.Console
choco pack .\tailDotNet.nuspec
Pop-Location
```

3. Push the package to Chocolatey:
```powershell
choco push .\tailDotNet.Console\taildotnet.<major.minor.patch>.nupkg `
  --source https://push.chocolatey.org/ `
  --api-key="$env:CHOCO_API_KEY"
```