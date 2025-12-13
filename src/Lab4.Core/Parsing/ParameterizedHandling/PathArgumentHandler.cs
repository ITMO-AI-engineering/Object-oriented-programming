namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.ParameterizedHandling;

public class PathArgumentHandler<TBuilder> : ParameterizedHandlerBase<TBuilder>
{
    private readonly Action<TBuilder, string> _setter;

    public PathArgumentHandler(Action<TBuilder, string> setter)
    {
        _setter = setter;
    }

    protected override bool CanHandle(CommandIterator iterator)
    {
        return iterator.HasNext;
    }

    protected override void HandleInternal(CommandIterator iterator, TBuilder builder)
    {
        string path = iterator.MoveNext();
        _setter(builder, path);
    }
}
