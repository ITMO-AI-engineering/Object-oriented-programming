using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Builders;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.PositionalHandlers;

public sealed class FileRenameNewNameHandler : PositionalParameterHandlerBase<FileRenameCommandBuilder>
{
    public override bool TryHandle(string token, FileRenameCommandBuilder builder)
    {
        if (!builder.HasPath || builder.HasNewName)
            return false;

        builder.WithNewName(token);
        return true;
    }
}