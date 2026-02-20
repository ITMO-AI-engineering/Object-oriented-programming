using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Connection;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Abstractions;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Result;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Paths.Results;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Builders;

public sealed class ConnectCommandBuilder : ICommandBuilder
{
    private readonly IFileSystemFactoryProvider _provider;

    private string? _address;
    private string _mode = "local";

    public bool HasAddress => _address is not null;

    public ConnectCommandBuilder(IFileSystemFactoryProvider provider)
    {
        _provider = provider;
    }

    public void WithAddress(string address)
    {
        _address = address;
    }

    public void WithMode(string mode)
    {
        _mode = mode;
    }

    public CommandParsingResult Build()
    {
        if (string.IsNullOrWhiteSpace(_address))
            return new CommandParsingResult.Failure();

        AbsolutePathResult pathResult = AbsolutePath.TryCreate(_address);

        if (pathResult is not AbsolutePathResult.Success success)
            return new CommandParsingResult.Failure();

        FileSystemCreationResult fsResult =
            _provider.Create(_mode, success.Path.Value);

        if (fsResult is not FileSystemCreationResult.Success fsSuccess)
            return new CommandParsingResult.Failure();

        return new CommandParsingResult.Success(
            new ConnectCommand(success.Path, fsSuccess.FileSystem));
    }
}