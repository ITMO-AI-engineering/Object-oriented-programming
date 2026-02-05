using Itmo.ObjectOrientedProgramming.Lab5.Application.Models.Accounts;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Models.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Models.Operations;

public sealed class DepositOperation : Operation
{
    public DepositOperation(OperationId? id, AccountId accountId, Money amount)
        : base(id, accountId, amount)
    {
    }
}