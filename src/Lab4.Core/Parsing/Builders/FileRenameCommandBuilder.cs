using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.File;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Builders;

public class FileRenameCommandBuilder : ICommandBuilder
{
    public string? Path { get; set; }

    public string? NewName { get; set; }

    public CommandParsingResult Build()
    {
        if (string.IsNullOrWhiteSpace(Path) || string.IsNullOrWhiteSpace(NewName))
            return new CommandParsingResult.Failure("file rename requires path and new name");

        return new CommandParsingResult.Success(new FileRenameCommand(Path, NewName));
    }
}