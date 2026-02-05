using Itmo.ObjectOrientedProgramming.Lab5.Application.Models.Accounts;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Models.Sessions;

public sealed class AdminSession : Session
{
    public AdminSession(SessionId? sessionId)
        : base(sessionId)
    {
    }
}    