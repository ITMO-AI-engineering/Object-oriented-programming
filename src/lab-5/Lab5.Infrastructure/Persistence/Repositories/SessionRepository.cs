using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Persistence.Queries;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Persistence.Repositories;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Models.Sessions;

namespace Itmo.ObjectOrientedProgramming.Lab5.Infrastructure.Persistence.Repositories;

public class SessionRepository : ISessionRepository
{
    private readonly Dictionary<Guid, Session> _sessions = new();

    public Session? Query(SessionQuery query)
    {
        return query.Id is not null ? _sessions.GetValueOrDefault(query.Id.Value.Value) : null;
    }

    public void Add(Session session)
    {
        _sessions[session.Id.Value] = session;
    }

    public void Remove(SessionId id)
    {
        _sessions.Remove(id.Value);
    }
}
