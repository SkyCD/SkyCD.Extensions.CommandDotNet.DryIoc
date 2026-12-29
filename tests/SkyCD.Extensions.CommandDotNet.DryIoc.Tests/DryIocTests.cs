using global::CommandDotNet;
using global::DryIoc;
using SkyCD.Extensions.CommandDotNet.DryIoc;
using Xunit;

namespace SkyCD.Extensions.CommandDotNet.DryIoc.Tests;

public sealed class DryIocTests
{
    [Fact]
    public void Run_ResolvesAttributedCommandsWithDryIoc()
    {
        using var container = new Container();
        container.RegisterInstance(new ExitCode(17));
        var runner = new AppRunner<RootCommand>();
        foreach (var (type, _) in runner.GetCommandClassTypes())
        {
            container.Register(type, ifAlreadyRegistered: IfAlreadyRegistered.Keep);
        }

        Assert.Equal(17, runner.UseDryIoc(container).Run(["network", "ping"]));
    }

    [Fact]
    public void Run_UsesDefaultActivationForUnregisteredCommands()
    {
        using var container = new Container();
        var runner = new AppRunner<RootCommand>().UseDryIoc(container);

        Assert.Equal(19, runner.Run(["fallback"]));
    }

    public sealed record ExitCode(int Value);

    public sealed class RootCommand
    {
        [Command("fallback")]
        public int Fallback() => 19;

        [Subcommand(RenameAs = "network")]
        public sealed class PingCommand(ExitCode exitCode)
        {
            [Command("ping")]
            public int Ping() => exitCode.Value;
        }
    }
}
