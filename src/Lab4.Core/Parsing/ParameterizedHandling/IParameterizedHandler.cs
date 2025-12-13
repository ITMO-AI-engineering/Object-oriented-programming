namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.ParameterizedHandling;

public interface IParameterizedHandler<in TBuilder>
{
    void Handle(CommandIterator iterator, TBuilder builder);
}
