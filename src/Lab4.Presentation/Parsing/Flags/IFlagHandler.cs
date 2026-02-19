namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Flags;

public interface IFlagHandler<TBuilder>
{
    bool CanHandle(string flag);

    bool TryHandle(CommandIterator iterator, TBuilder builder);
}