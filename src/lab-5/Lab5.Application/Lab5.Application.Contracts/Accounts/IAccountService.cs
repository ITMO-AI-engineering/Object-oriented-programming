using Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Accounts.Operations;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Models.Operations;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Accounts;

public interface IAccountService
{
    CreateAccount.Result CreateAccount(Guid sessionKey, CreateAccount.Request request);

    GetBalance.Result GetBalance(Guid sessionKey);

    Withdraw.Result Withdraw(Guid sessionKey, Withdraw.Request request);

    Deposit.Result Deposit(Guid sessionKey, Deposit.Request request);

    IReadOnlyCollection<Operation> GetOperationHistory(Guid sessionKey);
}
