namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.ParameterizedHandling;

public class PathArgumentHandler<TBuilder> : ParameterizedHandlerBase<TBuilder>
    where TBuilder : class
{
    private readonly Action<TBuilder, string> _pathSetter;

    public PathArgumentHandler(Action<TBuilder, string> pathSetter)
    {
        _pathSetter = pathSetter;
    }

    protected override bool CanHandle(CommandIterator iterator)
    {
        string? current = iterator.Current;
        return !string.IsNullOrWhiteSpace(current) && !current.StartsWith('-');
    }

    protected override void HandleInternal(CommandIterator iterator, TBuilder builder)
    {
        string? path = iterator.MoveNext();
        if (!string.IsNullOrWhiteSpace(path))
        {
            _pathSetter(builder, path);
        }
    }
}