namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Sessions.Operations;

public static class Logout
{
    public abstract record Result
    {
        private Result() { }

        public sealed record Success : Result;

        public sealed record SessionNotFound : Result;
    }
}
