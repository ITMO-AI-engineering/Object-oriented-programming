using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Builders;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.ParameterizedHandling;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.PositionalHandlers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Handlers;

public sealed class TreeGotoCommandHandler
    : ParameterizedCommandHandlerBase<TreeGotoCommandBuilder>
{
    public TreeGotoCommandHandler(
        IEnumerable<IPositionalParameterHandler<TreeGotoCommandBuilder>> positionals)
        : base([], positionals)
    {
    }

    protected override bool CanHandle(CommandIterator iterator)
    {
        return string.Equals(iterator.Current, "goto", StringComparison.OrdinalIgnoreCase);
    }

    protected override TreeGotoCommandBuilder CreateBuilder()
    {
        return new TreeGotoCommandBuilder();
    }
}