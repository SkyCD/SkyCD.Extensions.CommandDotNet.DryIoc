using System;
using CommandDotNet;
using CommandDotNet.Builders;
using CommandDotNet.Execution;
using global::DryIoc;

namespace SkyCD.Extensions.CommandDotNet.DryIoc;

public static class DryIocExtensions
{
    /// <summary>Resolves command classes and argument models from a caller-owned DryIoc container or scope.</summary>
    public static AppRunner UseDryIoc(this AppRunner runner, IResolver resolver)
    {
        ArgumentNullException.ThrowIfNull(runner);
        ArgumentNullException.ThrowIfNull(resolver);

        return runner.UseDependencyResolver(
            new DryIocDependencyResolver(resolver),
            commandClassResolveStrategy: ResolveStrategy.TryResolve);
    }

    private sealed class DryIocDependencyResolver(IResolver resolver) : IDependencyResolver
    {
        public object Resolve(Type type) => resolver.Resolve(type, IfUnresolved.ReturnDefaultIfNotRegistered)!;

        public bool TryResolve(Type type, out object instance)
        {
            instance = Resolve(type);
            return instance is not null;
        }
    }
}
