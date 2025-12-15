using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.File;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Builders;

public class FileCopyCommandBuilder : ICommandBuilder
{
    public string? SourcePath { get; set; }

    public string? DestinationPath { get; set; }

    public CommandParsingResult Build()
    {
        if (string.IsNullOrWhiteSpace(SourcePath) || string.IsNullOrWhiteSpace(DestinationPath))
            return new CommandParsingResult.Failure("file copy requires source and destination paths");

        return new CommandParsingResult.Success(new FileCopyCommand(SourcePath, DestinationPath));
    }
}