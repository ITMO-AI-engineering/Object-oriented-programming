namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.ParameterizedHandling;

public class DepthFlagHandler<TBuilder> : ParameterizedHandlerBase<TBuilder>
{
    private readonly Action<TBuilder, int> _setter;
    private readonly string _flag;

    public DepthFlagHandler(string flag, Action<TBuilder, int> setter)
    {
        _flag = flag;
        _setter = setter;
    }

    protected override bool CanHandle(CommandIterator iterator)
    {
        string current = iterator.Peek();
        return current == _flag && iterator.HasNext;
    }

    protected override void HandleInternal(CommandIterator iterator, TBuilder builder)
    {
        iterator.MoveNext();
        if (iterator.HasNext)
        {
            string value = iterator.MoveNext();
            if (int.TryParse(value, out int depth) && depth > 0)
            {
                _setter(builder, depth);
            }
        }
    }
}
