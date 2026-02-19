using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Builders;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Flags;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Handlers;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.PositionalHandlers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.ParameterizedHandling;

public abstract class ParameterizedCommandHandlerBase<TBuilder> : CommandHandlerBase
    where TBuilder : ICommandBuilder
{
    private readonly IReadOnlyCollection<IFlagHandler<TBuilder>> _flagHandlers;
    private readonly IReadOnlyCollection<IPositionalParameterHandler<TBuilder>> _positionalHandlers;

    protected ParameterizedCommandHandlerBase(
        IEnumerable<IFlagHandler<TBuilder>> flagHandlers,
        IEnumerable<IPositionalParameterHandler<TBuilder>> positionalHandlers)
    {
        _flagHandlers = flagHandlers.ToArray();
        _positionalHandlers = positionalHandlers.ToArray();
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

            if (token.Length > 0 && token[0] == '-')
            {
                IFlagHandler<TBuilder>? flagHandler = _flagHandlers.FirstOrDefault(h => h.CanHandle(token));
                if (flagHandler is null)
                    return new CommandParsingResult.Failure();

                if (!flagHandler.TryHandle(iterator, builder))
                    return new CommandParsingResult.Failure();
            }
            else
            {
                bool handled = false;

                foreach (IPositionalParameterHandler<TBuilder> positional in _positionalHandlers)
                {
                    if (positional.TryHandle(token, builder))
                    {
                        handled = true;
                        break;
                    }
                }

                if (!handled)
                    return new CommandParsingResult.Failure();
            }
        }

        return builder.Build();
    }

    protected abstract bool CanHandle(CommandIterator iterator);

    protected abstract TBuilder CreateBuilder();
}