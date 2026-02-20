using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Builders;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.PositionalHandlers;

public sealed class ConnectAddressHandler : PositionalParameterHandlerBase<ConnectCommandBuilder>
{
    public override bool TryHandle(string token, ConnectCommandBuilder builder)
    {
        if (builder.HasAddress)
            return false;

        builder.WithAddress(token);
        return true;
    }
}