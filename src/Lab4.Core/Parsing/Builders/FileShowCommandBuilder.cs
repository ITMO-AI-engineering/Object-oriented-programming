using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.File;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Rendering;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Builders;

public class FileShowCommandBuilder : ICommandBuilder
{
    public string? Path { get; set; }

    public CommandParsingResult Build()
    {
        if (string.IsNullOrWhiteSpace(Path))
            return new CommandParsingResult.Failure("file show requires path");

        IFileRenderer renderer = new ConsoleFileRenderer();
        return new CommandParsingResult.Success(new FileShowCommand(Path, renderer));
    }
}