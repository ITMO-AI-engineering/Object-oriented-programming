using Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing.Handlers;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing;

public class CommandHandlerChainFactory
{
    public ICommandHandler Create()
    {
        var connectHandler = new ConnectCommandHandler();
        var disconnectHandler = new DisconnectCommandHandler();
        var treeHandler = new TreeCommandHandler();
        var fileHandler = new FileCommandHandler(null);

        connectHandler.NextHandler = disconnectHandler;
        disconnectHandler.NextHandler = treeHandler;
        treeHandler.NextHandler = fileHandler;

        return connectHandler;
    }
}