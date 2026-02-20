using Itmo.ObjectOrientedProgramming.Lab4.Core.Application;
using Itmo.ObjectOrientedProgramming.Lab4.Core.IO;
using Itmo.ObjectOrientedProgramming.Lab4.Core.State;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing.Handlers;
using Itmo.ObjectOrientedProgramming.Lab4.Presentation.ResultHandling;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation;

internal static class Program
{
    private static void Main()
    {
        IOutput output = new ConsoleOutput();

        var context = new SessionContext();

        var engine = new FileSystemEngine(context, new DisconnectedState());

        ICommandHandler handlerChain = CommandHandlerChainFactory.Create();
        var parser = new CommandParser(handlerChain);

        ICommandResultHandler resultHandler =
            new ConsoleCommandResultHandler(output);

        while (true)
        {
            string? line = Console.In.ReadLine();

            if (line is null)
                break;

            CommandParsingResult parseResult = parser.Parse(line);

            if (parseResult is not CommandParsingResult.Success success)
            {
                output.WriteLine("Invalid command");
                continue;
            }

            CommandExecutionResult executionResult =
                engine.Execute(success.Command);

            resultHandler.Handle(executionResult);
        }
    }
}