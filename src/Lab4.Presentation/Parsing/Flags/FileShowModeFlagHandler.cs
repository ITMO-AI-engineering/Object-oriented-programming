using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Builders;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Flags;

public sealed class FileShowModeFlagHandler : IFlagHandler<FileShowCommandBuilder>
{
    public bool CanHandle(string flag)
    {
        return string.Equals(flag, "-m", StringComparison.OrdinalIgnoreCase);
    }

    public bool TryHandle(CommandIterator iterator, FileShowCommandBuilder builder)
    {
        if (!iterator.HasNext) return false;

        string? mode = iterator.MoveNext();
        if (string.IsNullOrWhiteSpace(mode)) return false;

        builder.WithMode(mode);
        return true;
    }
}