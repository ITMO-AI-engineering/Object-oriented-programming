namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing;

public interface ICommandHandler
{
    CommandParsingResult Handle(CommandIterator iterator);
}
