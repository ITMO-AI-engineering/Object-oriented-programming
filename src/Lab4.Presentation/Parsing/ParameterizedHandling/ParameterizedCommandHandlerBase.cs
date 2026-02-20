using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Builders;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Flags;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Handlers;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.PositionalHandlers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.ParameterizedHandling;

public abstract class ParameterizedCommandHandlerBase<TBuilder> : CommandHandlerBase
    where TBuilder : ICommandBuilder
{
    private readonly IReadOnlyCollection<IFlagHandler<TBuilder>> _flagHandlers;
    private readonly IPositionalParameterHandler<TBuilder>? _positionalChain;

    protected ParameterizedCommandHandlerBase(
        IEnumerable<IFlagHandler<TBuilder>> flagHandlers,
        IEnumerable<IPositionalParameterHandler<TBuilder>> positionalHandlers)
    {
        _flagHandlers = flagHandlers.ToArray();
        _positionalChain = BuildChain(positionalHandlers);
    }

    public override CommandParsingResult Handle(CommandIterator iterator)
    {
        if (!CanHandle(iterator))
            return PassToNext(iterator);

        iterator.MoveNext();

        TBuilder builder = CreateBuilder();

        while (iterator.HasNext)
        {
            string? token = iterator.MoveNext();
            if (token is null)
                return new CommandParsingResult.Failure();

            if (token.StartsWith('-'))
            {
                IFlagHandler<TBuilder>? flagHandler =
                    _flagHandlers.FirstOrDefault(h => h.CanHandle(token));

                if (flagHandler is null)
                    return new CommandParsingResult.Failure();

                if (!flagHandler.TryHandle(iterator, builder))
                    return new CommandParsingResult.Failure();
            }
            else
            {
                if (_positionalChain is null || !_positionalChain.Handle(token, builder))
                    return new CommandParsingResult.Failure();
            }
        }

        return builder.Build();
    }

    protected abstract bool CanHandle(CommandIterator iterator);

    protected abstract TBuilder CreateBuilder();

    private static IPositionalParameterHandler<TBuilder>? BuildChain(IEnumerable<IPositionalParameterHandler<TBuilder>> handlers)
    {
        IPositionalParameterHandler<TBuilder>? first = null;
        IPositionalParameterHandler<TBuilder>? previous = null;

        foreach (IPositionalParameterHandler<TBuilder> handler in handlers)
        {
            if (previous is not null)
            {
                previous.SetNext(handler);
            }
            else
            {
                first = handler;
            }

            previous = handler;
        }

        return first;
    }
}