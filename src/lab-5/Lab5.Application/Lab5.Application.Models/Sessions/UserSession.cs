using Itmo.ObjectOrientedProgramming.Lab5.Application.Models.Accounts;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Models.Sessions;

public sealed class UserSession : Session
{
    public UserSession(SessionId? sessionId, AccountId accountId)
        : base(sessionId)
    {
        AccountId = accountId;
    }
    
    public AccountId AccountId { get; }
}