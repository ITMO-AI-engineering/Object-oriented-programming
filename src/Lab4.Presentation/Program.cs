using Itmo.ObjectOrientedProgramming.Lab4.Core.Application;
using Itmo.ObjectOrientedProgramming.Lab4.Core.IO;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Console;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation;

public static class Program
{
    public static void Main(string[] args)
    {
        var output = new ConsoleOutput();
        var context = new SessionContext();
        context.Output = output;

        var factory = new CommandHandlerChainFactory();
        ICommandHandler handlerChain = factory.Create();
        var parser = new CommandParser(handlerChain);

        var loop = new ConsoleCommandLoop(context, parser);
        loop.Run();
    }
}
