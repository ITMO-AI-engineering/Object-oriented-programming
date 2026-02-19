using Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.Connection;
using Itmo.ObjectOrientedProgramming.Lab4.Core.FileSystems.Abstractions;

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
        return string.IsNullOrWhiteSpace(_address)
            ? new CommandParsingResult.Failure()
            : new CommandParsingResult.Success(
            new ConnectCommand(_address, _mode, _provider));
    }
}