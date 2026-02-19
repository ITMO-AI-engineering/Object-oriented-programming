using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Builders;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.ParameterizedHandling;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.PositionalHandlers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Handlers;

public sealed class FileMoveCommandHandler
    : ParameterizedCommandHandlerBase<FileMoveCommandBuilder>
{
    public FileMoveCommandHandler(
        IEnumerable<IPositionalParameterHandler<FileMoveCommandBuilder>> positionals)
        : base([], positionals)
    {
    }

    protected override bool CanHandle(CommandIterator iterator)
    {
        return string.Equals(iterator.Current, "move", StringComparison.OrdinalIgnoreCase);
    }

    protected override FileMoveCommandBuilder CreateBuilder()
    {
        return new FileMoveCommandBuilder();
    }
}