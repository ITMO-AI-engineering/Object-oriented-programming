using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Builders;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.PositionalHandlers;

public sealed class TreeGotoPathHandler : PositionalParameterHandlerBase<TreeGotoCommandBuilder>
{
    public override bool TryHandle(string token, TreeGotoCommandBuilder builder)
    {
        if (builder.HasPath)
            return false;

        builder.WithPath(token);
        return true;
    }
}