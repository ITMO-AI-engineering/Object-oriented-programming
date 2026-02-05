namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Sessions.Operations;

public static class LoginAdmin
{
    public readonly record struct Request(string SystemPassword);

    public abstract record Result
    {
        private Result() { }

        public sealed record Success(Guid SessionKey) : Result;

        public sealed record InvalidCredentials : Result;
    }
}
