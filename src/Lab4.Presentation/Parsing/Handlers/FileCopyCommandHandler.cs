using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Builders;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.ParameterizedHandling;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.PositionalHandlers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Handlers;

public sealed class FileCopyCommandHandler
    : ParameterizedCommandHandlerBase<FileCopyCommandBuilder>
{
    public FileCopyCommandHandler(
        IEnumerable<IPositionalParameterHandler<FileCopyCommandBuilder>> positionals)
        : base([], positionals)
    {
    }

    protected override bool CanHandle(CommandIterator iterator)
    {
        return string.Equals(iterator.Current, "copy", StringComparison.OrdinalIgnoreCase);
    }

    protected override FileCopyCommandBuilder CreateBuilder()
    {
        return new FileCopyCommandBuilder();
    }
}