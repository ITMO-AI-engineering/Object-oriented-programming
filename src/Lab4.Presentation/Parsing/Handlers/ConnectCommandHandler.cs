using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Abstractions;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Builders;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Flags;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.ParameterizedHandling;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.PositionalHandlers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Handlers;

public sealed class ConnectCommandHandler
    : ParameterizedCommandHandlerBase<ConnectCommandBuilder>
{
    private readonly IFileSystemFactoryProvider _provider;

    public ConnectCommandHandler(
        IFileSystemFactoryProvider provider,
        IEnumerable<IFlagHandler<ConnectCommandBuilder>> flags,
        IEnumerable<IPositionalParameterHandler<ConnectCommandBuilder>> positionals)
        : base(flags, positionals)
    {
        _provider = provider;
    }

    protected override bool CanHandle(CommandIterator iterator)
    {
        return string.Equals(iterator.Current, "connect", StringComparison.OrdinalIgnoreCase);
    }

    protected override ConnectCommandBuilder CreateBuilder()
    {
        return new ConnectCommandBuilder(_provider);
    }
}