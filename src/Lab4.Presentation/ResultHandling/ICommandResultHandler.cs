using Itmo.ObjectOrientedProgramming.Lab4.Core.Application;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.ResultHandling;

public interface ICommandResultHandler
{
    void Handle(CommandExecutionResult result);
}