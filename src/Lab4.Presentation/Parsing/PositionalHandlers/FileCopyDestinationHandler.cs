using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Builders;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.PositionalHandlers;

public sealed class FileCopyDestinationHandler : PositionalParameterHandlerBase<FileCopyCommandBuilder>
{
    public override bool TryHandle(string token, FileCopyCommandBuilder builder)
    {
        if (!builder.HasSource || builder.HasDestination) return false;
        builder.WithDestination(token);
        return true;
    }
}