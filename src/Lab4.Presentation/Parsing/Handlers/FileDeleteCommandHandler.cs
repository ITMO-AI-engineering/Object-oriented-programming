using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Builders;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.ParameterizedHandling;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.PositionalHandlers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Handlers;

public sealed class FileDeleteCommandHandler
    : ParameterizedCommandHandlerBase<FileDeleteCommandBuilder>
{
    public FileDeleteCommandHandler(
        IEnumerable<IPositionalParameterHandler<FileDeleteCommandBuilder>> positionals)
        : base([], positionals)
    {
    }

    protected override bool CanHandle(CommandIterator iterator)
    {
        return string.Equals(iterator.Current, "delete", StringComparison.OrdinalIgnoreCase);
    }

    protected override FileDeleteCommandBuilder CreateBuilder()
    {
        return new FileDeleteCommandBuilder();
    }
}