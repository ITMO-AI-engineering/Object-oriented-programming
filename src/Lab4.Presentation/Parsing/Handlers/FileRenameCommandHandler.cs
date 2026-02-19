using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Builders;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.ParameterizedHandling;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.PositionalHandlers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Handlers;

public sealed class FileRenameCommandHandler
    : ParameterizedCommandHandlerBase<FileRenameCommandBuilder>
{
    public FileRenameCommandHandler(
        IEnumerable<IPositionalParameterHandler<FileRenameCommandBuilder>> positionals)
        : base([], positionals)
    {
    }

    protected override bool CanHandle(CommandIterator iterator)
    {
        return string.Equals(iterator.Current, "rename", StringComparison.OrdinalIgnoreCase);
    }

    protected override FileRenameCommandBuilder CreateBuilder()
    {
        return new FileRenameCommandBuilder();
    }
}