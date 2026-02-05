using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Persistence;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Persistence.Queries;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Sessions;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Sessions.Operations;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Models.Accounts;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Models.Sessions;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Services;

public class SessionService : ISessionService
{
    private readonly IPersistenceContext _context;
    private readonly string _systemPassword;

    public SessionService(IPersistenceContext context, string systemPassword)
    {
        _context = context;
        _systemPassword = systemPassword;
    }

    public LoginUser.Result LoginUser(LoginUser.Request request)
    {
        AccountQuery accountQuery = new(
            Ids: Array.Empty<AccountId>(),
            AccountNumbers: new[] { request.AccountNumber });

        Account? account = _context.Accounts
            .Query(accountQuery)
            .SingleOrDefault();

        if (account is null)
            return new LoginUser.Result.AccountNotFound();

        if (!string.Equals(account.PinCode, request.PinCode, StringComparison.Ordinal))
            return new LoginUser.Result.InvalidCredentials();

        if (account.Id is null)
            throw new InvalidOperationException();

        var session = new UserSession(
            sessionId: null,
            account.Id.Value);

        Session saved = _context.Sessions.Add(session);

        if (saved.Id is null)
            throw new InvalidOperationException();

        return new LoginUser.Result.Success(saved.Id.Value.Value);
    }

    public LoginAdmin.Result LoginAdmin(LoginAdmin.Request request)
    {
        if (!string.Equals(_systemPassword, request.SystemPassword, StringComparison.Ordinal))
            return new LoginAdmin.Result.InvalidCredentials();

        var session = new AdminSession(sessionId: null);

        Session saved = _context.Sessions.Add(session);

        if (saved.Id is null)
            throw new InvalidOperationException();

        return new LoginAdmin.Result.Success(saved.Id.Value.Value);
    }

    public Logout.Result Logout(Guid sessionKey)
    {
        SessionId id = new(sessionKey);

        SessionQuery query = new(
            Ids: new[] { id });

        Session? session = _context.Sessions
            .Query(query)
            .SingleOrDefault();

        if (session is null)
            return new Logout.Result.SessionNotFound();

        _context.Sessions.Remove(id);

        return new Logout.Result.Success();
    }

    public bool IsValidUserSession(Guid sessionKey)
    {
        SessionId id = new(sessionKey);

        SessionQuery query = new(
            Ids: new[] { id });

        Session? session = _context.Sessions
            .Query(query)
            .SingleOrDefault();

        return session is UserSession;
    }

    public bool IsValidAdminSession(Guid sessionKey)
    {
        SessionId id = new(sessionKey);

        SessionQuery query = new(
            Ids: new[] { id });

        Session? session = _context.Sessions
            .Query(query)
            .SingleOrDefault();

        return session is AdminSession;
    }

    public long? GetAccountIdFromSession(Guid sessionKey)
    {
        SessionId id = new(sessionKey);

        SessionQuery query = new(
            Ids: new[] { id });

        Session? session = _context.Sessions
            .Query(query)
            .SingleOrDefault();

        return (session as UserSession)?.AccountId.Value;
    }
}