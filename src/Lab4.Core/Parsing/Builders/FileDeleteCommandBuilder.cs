using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.File;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Builders;

public class FileDeleteCommandBuilder : ICommandBuilder
{
    public string? Path { get; set; }

    public CommandParsingResult Build()
    {
        return string.IsNullOrWhiteSpace(Path)
            ? new CommandParsingResult.Failure("file delete requires path")
            : new CommandParsingResult.Success(new FileDeleteCommand(Path));
    }
}