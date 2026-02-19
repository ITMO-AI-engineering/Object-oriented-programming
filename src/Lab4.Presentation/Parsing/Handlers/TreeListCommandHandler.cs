using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Builders;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Flags;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.ParameterizedHandling;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Handlers;

public sealed class TreeListCommandHandler
    : ParameterizedCommandHandlerBase<TreeListCommandBuilder>
{
    public TreeListCommandHandler(
        IEnumerable<IFlagHandler<TreeListCommandBuilder>> flags)
        : base(
            flags,
            [])
    {
    }

    protected override bool CanHandle(CommandIterator iterator)
    {
        return string.Equals(iterator.Current, "list", StringComparison.OrdinalIgnoreCase);
    }

    protected override TreeListCommandBuilder CreateBuilder()
    {
        return new TreeListCommandBuilder();
    }
}