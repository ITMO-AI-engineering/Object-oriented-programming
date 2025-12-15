using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.File;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Builders;

public class FileDeleteCommandBuilder : ICommandBuilder
{
    public string? Path { get; set; }

    public CommandParsingResult Build()
    {
        if (string.IsNullOrWhiteSpace(Path))
            return new CommandParsingResult.Failure("file delete requires path");

        return new CommandParsingResult.Success(new FileDeleteCommand(Path));
    }
}