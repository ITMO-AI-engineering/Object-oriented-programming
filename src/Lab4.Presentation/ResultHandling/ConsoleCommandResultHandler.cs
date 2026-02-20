using Itmo.ObjectOrientedProgramming.Lab4.Core.Application;
using Itmo.ObjectOrientedProgramming.Lab4.Core.IO;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ResultHandling;

public sealed class ConsoleCommandResultHandler : ICommandResultHandler
{
    private readonly IOutput _output;

    public ConsoleCommandResultHandler(IOutput output)
    {
        _output = output;
    }

    public void Handle(CommandExecutionResult result)
    {
        if (result is CommandExecutionResult.Success success)
        {
            if (!string.IsNullOrWhiteSpace(success.Message))
                _output.WriteLine(success.Message);
        }
        else
        {
            _output.WriteLine("Command failed");
        }
    }
}