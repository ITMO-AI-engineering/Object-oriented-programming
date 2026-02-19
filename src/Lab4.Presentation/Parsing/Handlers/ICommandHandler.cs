namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Handlers;

public interface ICommandHandler
{
    CommandParsingResult Handle(CommandIterator iterator);

    void SetNext(ICommandHandler nextHandler);
}