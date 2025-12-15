using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Tree;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Handlers;

public class TreeGotoSubHandler : SubCommandHandlerBase
{
    protected override bool CanHandle(CommandIterator iterator)
    {
        return string.Equals(iterator.Current, "goto", StringComparison.OrdinalIgnoreCase);
    }

    protected override CommandParsingResult HandleInternal(CommandIterator iterator)
    {
        iterator.MoveNext();

        string path = iterator.MoveNext() ?? ".";

        return new CommandParsingResult.Success(new TreeGotoCommand(path));
    }
}