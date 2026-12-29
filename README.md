[![License](https://img.shields.io/github/license/SkyCD/SkyCD.Extensions.CommandDotNet.DryIoc?style=flat-square&label=license)](LICENSE)
[![Build](https://img.shields.io/github/actions/workflow/status/SkyCD/SkyCD.Extensions.CommandDotNet.DryIoc/package.yml?style=flat-square&branch=main&label=build)](https://github.com/SkyCD/SkyCD.Extensions.CommandDotNet.DryIoc/actions/workflows/package.yml)

# SkyCD.Extensions.CommandDotNet.DryIoc

A .NET 10 integration for resolving CommandDotNet command classes and argument
models from DryIoc. The adapter works directly with those two libraries.

## Installation

Configure authentication for the [SkyCD NuGet feed](https://docs.github.com/en/packages/working-with-a-github-packages-registry/working-with-the-nuget-registry),
then run this from the consuming project directory.

```sh
dotnet add package SkyCD.Extensions.CommandDotNet.DryIoc --version 0.1.0
```

The package accepts CommandDotNet 8.1.1 through 9.x and DryIoc.dll 5.4.3
through 6.x. NuGet resolves both dependencies when you install the adapter.

## Usage

```csharp
using CommandDotNet;
using DryIoc;
using SkyCD.Extensions.CommandDotNet.DryIoc;

using var container = new Container();
// Register your application services here.
var runner = new AppRunner<CatalogCommands>();
foreach (var (type, _) in runner.GetCommandClassTypes())
{
    container.Register(type, ifAlreadyRegistered: IfAlreadyRegistered.Keep);
}

return runner.UseDryIoc(container).Run(args);
```

CommandDotNet discovers the command classes from the runner. Pass an existing
DryIoc container or scope to `UseDryIoc`. The caller owns its lifetime.
Unregistered commands and argument models use CommandDotNet's normal
activation. Errors resolving explicitly registered services still surface.

## Testing & Quality

```sh
dotnet restore --locked-mode
dotnet format --verify-no-changes --no-restore
dotnet test -c Release --no-restore
```

CI runs on Linux, Windows, and macOS. Version tags publish to GitHub Packages.
The [BSD-2-Clause license](LICENSE) is included in the package.
