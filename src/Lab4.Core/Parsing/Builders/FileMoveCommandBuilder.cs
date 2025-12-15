using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.File;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Builders;

public class FileMoveCommandBuilder : ICommandBuilder
{
    public string? SourcePath { get; set; }

    public string? DestinationPath { get; set; }

    public CommandParsingResult Build()
    {
        return string.IsNullOrWhiteSpace(SourcePath) || string.IsNullOrWhiteSpace(DestinationPath)
            ? new CommandParsingResult.Failure("file move requires source and destination paths")
            : new CommandParsingResult.Success(new FileMoveCommand(SourcePath, DestinationPath));
    }
}