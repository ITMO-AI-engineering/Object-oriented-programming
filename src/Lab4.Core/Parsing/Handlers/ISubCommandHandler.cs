namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Handlers;

public interface ISubCommandHandler
{
    CommandParsingResult Handle(CommandIterator iterator);
}
