using Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Builders;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.ParameterizedHandling;

public class DepthFlagHandler : ParameterizedHandlerBase<TreeListCommandBuilder>
{
    protected override bool CanHandle(CommandIterator iterator)
    {
        return string.Equals(iterator.Current, "-d", StringComparison.OrdinalIgnoreCase);
    }

    protected override void HandleInternal(CommandIterator iterator, TreeListCommandBuilder builder)
    {
        iterator.MoveNext();

        if (iterator.HasNext)
        {
            string? depthValue = iterator.MoveNext();
            if (int.TryParse(depthValue, out int parsedDepth))
            {
                builder.Depth = parsedDepth;
            }
        }
    }
}