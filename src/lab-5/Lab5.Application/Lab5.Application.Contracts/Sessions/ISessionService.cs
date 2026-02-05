using Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Sessions.Operations;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Sessions;

public interface ISessionService
{
    LoginUser.Result LoginUser(LoginUser.Request request);

    LoginAdmin.Result LoginAdmin(LoginAdmin.Request request);

    Logout.Result Logout(Guid sessionKey);

    bool IsValidUserSession(Guid sessionKey);

    bool IsValidAdminSession(Guid sessionKey);

    long? GetAccountIdFromSession(Guid sessionKey);
}
