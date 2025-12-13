using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Connection;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Builders;

public class ConnectCommandBuilder : ICommandBuilder
{
    private string _address = string.Empty;

    public void WithAddress(string address)
    {
        _address = address;
    }

    public CommandParsingResult Build()
    {
        if (string.IsNullOrWhiteSpace(_address))
            return new CommandParsingResult.Failure("connect requires an address");

        return new CommandParsingResult.Success(new ConnectCommand(_address));
    }
}
