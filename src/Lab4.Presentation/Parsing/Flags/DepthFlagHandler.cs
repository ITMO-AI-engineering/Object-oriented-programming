using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Builders;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Flags;

public sealed class DepthFlagHandler : IFlagHandler<TreeListCommandBuilder>
{
    public bool CanHandle(string flag)
    {
        return string.Equals(flag, "-d", StringComparison.OrdinalIgnoreCase);
    }

    public bool TryHandle(CommandIterator iterator, TreeListCommandBuilder builder)
    {
        if (!iterator.HasNext) return false;

        string? value = iterator.MoveNext();
        if (!int.TryParse(value, out int depth) || depth <= 0) return false;

        builder.WithDepth(depth);
        return true;
    }
}