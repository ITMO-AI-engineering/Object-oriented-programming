namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.ParameterizedHandling;

public abstract class ParameterizedHandlerBase<TBuilder> : IParameterizedHandler<TBuilder>
{
    public IParameterizedHandler<TBuilder>? NextHandler { get; set; }

    public void Handle(CommandIterator iterator, TBuilder builder)
    {
        if (CanHandle(iterator))
        {
            HandleInternal(iterator, builder);
        }

        NextHandler?.Handle(iterator, builder);
    }

    protected abstract bool CanHandle(CommandIterator iterator);

    protected abstract void HandleInternal(CommandIterator iterator, TBuilder builder);
}