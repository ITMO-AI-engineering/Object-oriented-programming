using Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Accounts.Operations;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Accounts;

public interface IAccountService
{
    CreateAccount.Result CreateAccount(Guid sessionKey, CreateAccount.Request request);

    GetBalance.Result GetBalance(Guid sessionKey);

    Withdraw.Result Withdraw(Guid sessionKey, Withdraw.Request request);

    Deposit.Result Deposit(Guid sessionKey, Deposit.Request request);

    GetOperations.Result GetOperationHistory(Guid sessionKey);
}
