using Itmo.ObjectOrientedProgramming.Lab4.Core.Application;
using Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Console;

public class ConsoleCommandLoop
{
    private readonly SessionContext _context;
    private readonly CommandParser _parser;

    public ConsoleCommandLoop(SessionContext context, CommandParser parser)
    {
        _context = context;
        _parser = parser;
    }

    public void Run()
    {
        System.Console.WriteLine("File manager. Type commands or 'exit'.");

        while (true)
        {
            System.Console.Write("> ");
            string? line = System.Console.ReadLine();

            if (line is null)
                break;

            if (string.Equals(line.Trim(), "exit", StringComparison.OrdinalIgnoreCase))
                break;

            CommandParsingResult parsingResult = _parser.Parse(line);

            if (parsingResult is CommandParsingResult.Failure failure)
            {
                System.Console.WriteLine($"Parsing error: {failure.Message}");
                continue;
            }

            var success = (CommandParsingResult.Success)parsingResult;
            success.Command.Execute(_context);
        }
    }
}
