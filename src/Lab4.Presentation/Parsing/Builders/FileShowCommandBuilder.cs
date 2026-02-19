using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.File;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Rendering;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Builders;

public sealed class FileShowCommandBuilder : ICommandBuilder
{
    private string? _path;
    private string _mode = "console";

    public bool HasPath => _path is not null;

    public void WithPath(string path)
    {
        _path = path;
    }

    public void WithMode(string mode)
    {
        _mode = mode;
    }

    public CommandParsingResult Build()
    {
        if (string.IsNullOrWhiteSpace(_path))
            return new CommandParsingResult.Failure();

        IFileRenderer renderer = FileRendererFactory.Create(_mode);

        return new CommandParsingResult.Success(
            new FileShowCommand(_path, renderer));
    }
}