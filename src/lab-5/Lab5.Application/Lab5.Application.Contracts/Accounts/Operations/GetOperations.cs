using Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Accounts.Models;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Accounts.Operations;

public static class GetOperations
{
    public abstract record Result
    {
        private Result() { }

        public sealed record Success(
            IReadOnlyCollection<OperationDto> Operations) : Result;

        public sealed record Unauthorized : Result;

        public sealed record AccountNotFound : Result;
    }
}
