using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Builders;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.PositionalHandlers;

public sealed class FileRenameNewNameHandler
    : IPositionalParameterHandler<FileRenameCommandBuilder>
{
    public bool TryHandle(string token, FileRenameCommandBuilder builder)
    {
        if (!builder.HasPath || builder.HasNewName)
            return false;

        builder.WithNewName(token);
        return true;
    }
}