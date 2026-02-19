using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Builders;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.PositionalHandlers;

public sealed class FileMoveDestinationHandler
    : IPositionalParameterHandler<FileMoveCommandBuilder>
{
    public bool TryHandle(string token, FileMoveCommandBuilder builder)
    {
        if (!builder.HasSource || builder.HasDestination)
            return false;

        builder.WithDestination(token);
        return true;
    }
}