using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Builders;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.PositionalHandlers;

public sealed class FileCopySourceHandler : PositionalParameterHandlerBase<FileCopyCommandBuilder>
{
    public override bool TryHandle(string token, FileCopyCommandBuilder builder)
    {
        if (builder.HasSource) return false;
        builder.WithSource(token);
        return true;
    }
}