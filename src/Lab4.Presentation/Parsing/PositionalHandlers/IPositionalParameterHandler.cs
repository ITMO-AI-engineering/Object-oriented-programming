namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.PositionalHandlers;

public interface IPositionalParameterHandler<TBuilder>
{
    bool TryHandle(string token, TBuilder builder);
}