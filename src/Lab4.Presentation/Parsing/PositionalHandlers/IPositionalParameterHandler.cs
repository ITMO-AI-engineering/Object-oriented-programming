namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.PositionalHandlers;

public interface IPositionalParameterHandler<TBuilder>
{
    void SetNext(IPositionalParameterHandler<TBuilder>? nextHandler);

    bool Handle(string token, TBuilder builder);
}