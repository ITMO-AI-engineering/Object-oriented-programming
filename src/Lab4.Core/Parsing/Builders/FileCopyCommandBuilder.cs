using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.File;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Builders;

public class FileCopyCommandBuilder : ICommandBuilder
{
    private string _sourcePath = string.Empty;
    private string _destinationPath = string.Empty;

    public void WithSourcePath(string sourcePath)
    {
        _sourcePath = sourcePath;
    }

    public void WithDestinationPath(string destinationPath)
    {
        _destinationPath = destinationPath;
    }

    public CommandParsingResult Build()
    {
        if (string.IsNullOrWhiteSpace(_sourcePath) || string.IsNullOrWhiteSpace(_destinationPath))
            return new CommandParsingResult.Failure("file copy requires source and destination paths");

        return new CommandParsingResult.Success(new FileCopyCommand(_sourcePath, _destinationPath));
    }
}
