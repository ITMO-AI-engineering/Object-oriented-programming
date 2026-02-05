using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Persistence.Queries;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Persistence.Repositories;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Models.Sessions;

namespace Itmo.ObjectOrientedProgramming.Lab5.Infrastructure.Persistence.Repositories;

public sealed class SessionRepository : ISessionRepository
{
    private readonly Dictionary<SessionId, Session> _sessions = new();

    public void Remove(SessionId id)
    {
        _sessions.Remove(id);
    }

    public IEnumerable<Session> Query(SessionQuery query)
    {
        IEnumerable<Session> result = _sessions.Values;

        if (query.Ids.Length > 0)
            result = result.Where(s => s.Id != null && query.Ids.Contains(s.Id.Value));

        return result;
    }

    public Session Add(Session session)
    {
        SessionId id = new(Guid.NewGuid());
        session.AssignId(id);

        _sessions[id] = session;
        return session;
    }
}