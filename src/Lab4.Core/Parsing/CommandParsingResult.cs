using Itmo.ObjectOrientedProgramming.Lab4.Core.Application;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Parsing;

public abstract record CommandParsingResult
{
    private CommandParsingResult() { }

    public sealed record Success(IApplicationCommand Command) : CommandParsingResult;

    public sealed record Failure(string Message) : CommandParsingResult;
}
