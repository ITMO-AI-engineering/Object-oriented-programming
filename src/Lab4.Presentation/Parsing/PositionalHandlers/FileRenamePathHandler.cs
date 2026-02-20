using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Builders;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.PositionalHandlers;

public sealed class FileRenamePathHandler : PositionalParameterHandlerBase<FileRenameCommandBuilder>
{
    public override bool TryHandle(string token, FileRenameCommandBuilder builder)
    {
        if (builder.HasPath)
            return false;

        builder.WithPath(token);
        return true;
    }
}