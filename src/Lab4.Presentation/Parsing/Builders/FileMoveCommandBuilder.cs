using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.File;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Builders;

public sealed class FileMoveCommandBuilder : ICommandBuilder
{
    private string? _sourcePath;
    private string? _destinationPath;

    public bool HasSource => _sourcePath is not null;

    public bool HasDestination => _destinationPath is not null;

    public void WithSource(string sourcePath)
    {
        _sourcePath = sourcePath;
    }

    public void WithDestination(string destinationPath)
    {
        _destinationPath = destinationPath;
    }

    public CommandParsingResult Build()
    {
        if (string.IsNullOrWhiteSpace(_sourcePath) ||
            string.IsNullOrWhiteSpace(_destinationPath))
        {
            return new CommandParsingResult.Failure();
        }

        return new CommandParsingResult.Success(
            new FileMoveCommand(_sourcePath, _destinationPath));
    }
}