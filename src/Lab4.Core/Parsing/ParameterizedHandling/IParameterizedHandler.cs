namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.ParameterizedHandling;

public interface IParameterizedHandler<TBuilder>
{
    IParameterizedHandler<TBuilder>? NextHandler { get; set; }

    void Handle(CommandIterator iterator, TBuilder builder);
}