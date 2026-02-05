using Itmo.ObjectOrientedProgramming.Lab5.Application.Models.Accounts;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Models.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Models.Operations;

public abstract class Operation
{
    protected Operation(OperationId? id, AccountId accountId, Money amount)
    {
        Id = id;
        AccountId = accountId;
        Amount = amount;
        CreatedAt = DateTime.UtcNow;
    }

    public OperationId? Id { get; private set; }
    
    public AccountId AccountId { get; }
    
    public Money Amount { get; }
    
    public DateTime CreatedAt { get; }

    public void AssignId(OperationId id)
    {
        Id = id;
    }
}