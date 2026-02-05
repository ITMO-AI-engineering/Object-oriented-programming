using Itmo.ObjectOrientedProgramming.Lab5.Application.Models.Accounts;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Models.Sessions;

public abstract class Session
{
    protected Session(SessionId? id)
    {
        Id = id;
        CreatedAt = DateTime.UtcNow;
    }

    public SessionId? Id { get; private set; }

    public void AssignId(SessionId id)
    {
        Id = id;
    }
    
    public DateTime CreatedAt { get; }
    
}