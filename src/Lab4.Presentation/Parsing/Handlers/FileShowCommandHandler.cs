using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Builders;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Flags;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.ParameterizedHandling;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.PositionalHandlers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Handlers;

public sealed class FileShowCommandHandler
    : ParameterizedCommandHandlerBase<FileShowCommandBuilder>
{
    public FileShowCommandHandler(
        IEnumerable<IFlagHandler<FileShowCommandBuilder>> flags,
        IEnumerable<IPositionalParameterHandler<FileShowCommandBuilder>> positionals)
        : base(flags, positionals)
    {
    }

    protected override bool CanHandle(CommandIterator iterator)
    {
        return string.Equals(iterator.Current, "show", StringComparison.OrdinalIgnoreCase);
    }

    protected override FileShowCommandBuilder CreateBuilder()
    {
        return new FileShowCommandBuilder();
    }
}