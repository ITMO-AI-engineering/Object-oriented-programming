using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Persistence.Queries;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Persistence.Repositories;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Models.Accounts;

namespace Itmo.ObjectOrientedProgramming.Lab5.Infrastructure.Persistence.Repositories;

public sealed class AccountRepository : IAccountRepository
{
    private readonly Dictionary<AccountId, Account> _accounts = new();
    private long _nextId = 1;

    public void Update(Account account)
    {
        if (account.Id != null) _accounts[account.Id.Value] = account;
    }

    public IEnumerable<Account> Query(AccountQuery query)
    {
        IEnumerable<Account> result = _accounts.Values;

        if (query.Ids.Length > 0)
            result = result.Where(a => a.Id != null && query.Ids.Contains(a.Id.Value));

        if (query.AccountNumbers.Length > 0)
            result = result.Where(a => query.AccountNumbers.Contains(a.AccountNumber));

        return result;
    }

    public Account Add(Account account)
    {
        AccountId id = new(_nextId++);
        account.AssignId(id);

        _accounts.Add(id, account);
        return account;
    }
}