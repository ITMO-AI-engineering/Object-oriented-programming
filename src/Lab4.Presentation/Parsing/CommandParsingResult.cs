using Itmo.ObjectOrientedProgramming.Lab4.Core.Application;

namespace Itmo.ObjectOrientedProgramming.Lab4.Presentation.Parsing;

public abstract record CommandParsingResult
{
    private CommandParsingResult() { }

    public sealed record Success(IApplicationCommand Command) : CommandParsingResult;

    public sealed record Failure : CommandParsingResult;
}