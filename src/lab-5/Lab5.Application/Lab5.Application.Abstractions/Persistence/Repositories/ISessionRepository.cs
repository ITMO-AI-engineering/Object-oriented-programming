using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Persistence.Queries;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Models.Sessions;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Persistence.Repositories;

public interface ISessionRepository
{
    IEnumerable<Session> Query(SessionQuery query);

    Session Add(Session session);

    void Remove(SessionId id);
}
