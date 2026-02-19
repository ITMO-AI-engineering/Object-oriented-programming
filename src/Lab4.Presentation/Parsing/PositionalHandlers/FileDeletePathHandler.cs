using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Builders;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.PositionalHandlers;

public sealed class FileDeletePathHandler
    : IPositionalParameterHandler<FileDeleteCommandBuilder>
{
    public bool TryHandle(string token, FileDeleteCommandBuilder builder)
    {
        if (builder.HasPath)
            return false;

        builder.WithPath(token);
        return true;
    }
}