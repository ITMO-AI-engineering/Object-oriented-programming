using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Builders;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.PositionalHandlers;

public sealed class FileMoveSourceHandler : PositionalParameterHandlerBase<FileMoveCommandBuilder>
{
    public override bool TryHandle(string token, FileMoveCommandBuilder builder)
    {
        if (builder.HasSource)
            return false;

        builder.WithSource(token);
        return true;
    }
}