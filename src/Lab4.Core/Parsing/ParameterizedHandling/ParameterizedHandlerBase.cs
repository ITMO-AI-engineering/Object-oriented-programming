namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.ParameterizedHandling;

public abstract class ParameterizedHandlerBase<TBuilder> : IParameterizedHandler<TBuilder>
{
    private IParameterizedHandler<TBuilder>? _nextHandler;

    public IParameterizedHandler<TBuilder> NextHandler
    {
        get => _nextHandler ?? EmptyParameterizedHandler<TBuilder>.Instance;
        set => _nextHandler = value;
    }

    public void Handle(CommandIterator iterator, TBuilder builder)
    {
        if (CanHandle(iterator))
        {
            HandleInternal(iterator, builder);
        }
        else
        {
            NextHandler.Handle(iterator, builder);
        }
    }

    protected abstract bool CanHandle(CommandIterator iterator);

    protected abstract void HandleInternal(CommandIterator iterator, TBuilder builder);
}
