using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Connection;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Builders;

public class ConnectCommandBuilder : ICommandBuilder
{
    public string? Address { get; set; }

    public CommandParsingResult Build()
    {
        return string.IsNullOrWhiteSpace(Address)
            ? new CommandParsingResult.Failure("connect requires address")
            : new CommandParsingResult.Success(new ConnectCommand(Address));
    }
}