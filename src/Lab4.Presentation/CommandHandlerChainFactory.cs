using Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Handlers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation;

public class CommandHandlerChainFactory
{
    public ICommandHandler Create()
    {
        var connectHandler = new ConnectCommandHandler();
        var disconnectHandler = new DisconnectCommandHandler();
        var treeHandler = new TreeCommandHandler();
        var fileHandler = new FileCommandHandler();

        connectHandler.NextHandler = disconnectHandler;
        disconnectHandler.NextHandler = treeHandler;
        treeHandler.NextHandler = fileHandler;

        return connectHandler;
    }
}
