namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.ParameterizedHandling;

public class EmptyParameterizedHandler<TBuilder> : IParameterizedHandler<TBuilder>
{
    private static EmptyParameterizedHandler<TBuilder>? _instance;

    public static EmptyParameterizedHandler<TBuilder> Instance => _instance ??= new EmptyParameterizedHandler<TBuilder>();

    private IParameterizedHandler<TBuilder>? _nextHandler;

    private EmptyParameterizedHandler()
    {
    }

    public IParameterizedHandler<TBuilder> NextHandler
    {
        get => _nextHandler ?? Instance;
        set => _nextHandler = value;
    }

    public void Handle(CommandIterator iterator, TBuilder builder)
    {
    }
}
