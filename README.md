[![NuGet](https://img.shields.io/nuget/v/SkyCD.Extensions.CommandDotNet.DryIoc?style=flat-square&logo=nuget)](https://www.nuget.org/packages/SkyCD.Extensions.CommandDotNet.DryIoc)
[![License](https://img.shields.io/github/license/SkyCD/SkyCD.Extensions.CommandDotNet.DryIoc?style=flat-square&label=license)](https://github.com/SkyCD/SkyCD.Extensions.CommandDotNet.DryIoc/blob/main/LICENSE)
[![Build](https://img.shields.io/github/actions/workflow/status/SkyCD/SkyCD.Extensions.CommandDotNet.DryIoc/package.yml?style=flat-square&branch=main&label=build)](https://github.com/SkyCD/SkyCD.Extensions.CommandDotNet.DryIoc/actions/workflows/package.yml)

# SkyCD.Extensions.CommandDotNet.DryIoc

A .NET 10 integration for resolving CommandDotNet command classes and argument
models from DryIoc. The adapter works directly with those two libraries.

## Installation

Install the [NuGet.org package](https://www.nuget.org/packages/SkyCD.Extensions.CommandDotNet.DryIoc) in your .NET 10 project.

```sh
dotnet add package SkyCD.Extensions.CommandDotNet.DryIoc --version 0.1.1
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

## Related packages

- [SkyCD.Extensions.CommandDotNet](https://www.nuget.org/packages/SkyCD.Extensions.CommandDotNet)
- [SkyCD.Extensions.CommandDotNet.I18Next](https://www.nuget.org/packages/SkyCD.Extensions.CommandDotNet.I18Next)

## Testing & Quality

```sh
dotnet restore --locked-mode
dotnet format --verify-no-changes --no-restore
dotnet test -c Release --no-restore
```

CI runs on Linux, Windows, and macOS ARM64. Version tags publish to NuGet.org.
The [BSD-2-Clause license](https://github.com/SkyCD/SkyCD.Extensions.CommandDotNet.DryIoc/blob/main/LICENSE) is included in the package.
