tailDotNet
==========

Build status: [![.NET](https://github.com/sackerud/tailDotNet/actions/workflows/dotnet.yml/badge.svg)](https://github.com/sackerud/tailDotNet/actions/workflows/dotnet.yml)

Code coverage: [![Coverage](https://sackerud.github.io/tailDotNet/coverage.svg)](https://sackerud.github.io/tailDotNet/coverage-report/index.html) · [Detailed HTML report](https://sackerud.github.io/tailDotNet/coverage-report/index.html)

An implementation of the UNIX tail command in .Net.

# Installation

If you just want to try it out I recommend installing tailDotNet using Chocolatey: https://chocolatey.org/packages/taildotnet.
Simply open a command prompt with administrative privileges and type:
```
choco install taildotnet
```

After the WinGet package is accepted, it can also be installed with:
```
winget install --id Sackerud.tailDotNet --exact
```

# Usage

Start tailing a file by typing `tail -f someFileName.log` in a command prompt.

Only interested of changes that contains "error"? Use the includefilter parameter:

`tail -f someFileName.log --includefilter error` or the shorthand form `tail -f someFileName.log -i error`

You can also exclude stuff from the tail output by using the excludefilter. Like so:

`tail -f someFileName.log --excludefilter aCommonErrorMessageThatOccursAllTheTimeButYouDontBotherToFix`

Use `-ir <regex>` to include lines matching a regular expression, or `-er <regex>` to exclude matching lines. Regex matching is case-insensitive:

`tail -f someFileName.log -ir "error\s+\d+"`

## Build 🛠️

The solution targets .NET 11. Build it with `dotnet build` and run the test suite with `dotnet test`.

The release version is defined once in `Directory.Build.props` and is used for the assembly versions and package metadata.

## Publishing

1. Update `<Version>` in `Directory.Build.props` and add the release notes to `tailDotNet.Console\tailDotNet.nuspec`.
2. From the repository root, publish the self-contained Windows executable and prepare the Chocolatey package and WinGet manifests:

   ```powershell
   .\src\tailDotNet.Console\publish-windows.ps1
   .\prepare-release.ps1
   ```

   The executable is written to `tailDotNet.Console\publish\win-x64\tail.exe`. The release script reads the version from `Directory.Build.props`, passes it to `choco pack`, and generates and validates manifests under `manifests\s\Sackerud\tailDotNet\<version>` using the executable's SHA-256 checksum.
3. Upload that exact `tail.exe` as an asset named `tail.exe` on the matching `v<version>` GitHub release, then submit the generated manifests to the [WinGet community repository](https://github.com/microsoft/winget-pkgs).
4. Push the Chocolatey package from `tailDotNet.Console`:

   ```powershell
   choco push .\taildotnet.<version>.nupkg `
     --source https://push.chocolatey.org/ `
     --api-key="$env:CHOCO_API_KEY"
   ```