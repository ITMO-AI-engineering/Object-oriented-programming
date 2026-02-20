namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.PositionalHandlers;

public abstract class PositionalParameterHandlerBase<TBuilder> : IPositionalParameterHandler<TBuilder>
{
    private IPositionalParameterHandler<TBuilder>? _next;

    public void SetNext(IPositionalParameterHandler<TBuilder>? nextHandler)
    {
        _next = nextHandler;
    }

    public bool Handle(string token, TBuilder builder)
    {
        if (TryHandle(token, builder))
            return true;

        return _next?.Handle(token, builder) ?? false;
    }

    public abstract bool TryHandle(string token, TBuilder builder);
}