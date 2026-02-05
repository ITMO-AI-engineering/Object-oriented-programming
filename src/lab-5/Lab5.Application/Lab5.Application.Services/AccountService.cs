using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Persistence;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Persistence.Queries;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Accounts;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Accounts.Models;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Accounts.Operations;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Sessions;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Models.Accounts;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Models.Operations;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Models.ValueObjects;

namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Services;

public class AccountService : IAccountService
{
    private readonly IPersistenceContext _context;
    private readonly ISessionService _sessionService;

    public AccountService(IPersistenceContext context, ISessionService sessionService)
    {
        _context = context;
        _sessionService = sessionService;
    }

    public CreateAccount.Result CreateAccount(Guid sessionKey, CreateAccount.Request request)
    {
        if (!_sessionService.IsValidAdminSession(sessionKey))
            return new CreateAccount.Result.Unauthorized();

        AccountQuery existsQuery = new(
            Ids: Array.Empty<AccountId>(),
            AccountNumbers: new[] { request.AccountNumber });

        Account? existing = _context.Accounts
            .Query(existsQuery)
            .SingleOrDefault();

        if (existing is not null)
            return new CreateAccount.Result.AccountAlreadyExists();

        var account = new Account(
            id: null,
            request.AccountNumber,
            request.PinCode,
            Money.Zero);

        Account saved = _context.Accounts.Add(account);

        if (saved.Id is null)
            throw new InvalidOperationException();

        return new CreateAccount.Result.Success(saved.Id.Value.Value);
    }

    public GetBalance.Result GetBalance(Guid sessionKey)
    {
        if (!_sessionService.IsValidUserSession(sessionKey))
            return new GetBalance.Result.Unauthorized();

        long? accountIdValue = _sessionService.GetAccountIdFromSession(sessionKey);
        if (accountIdValue is null)
            return new GetBalance.Result.AccountNotFound();

        AccountId accountId = new(accountIdValue.Value);

        AccountQuery query = new(
            Ids: new[] { accountId },
            AccountNumbers: Array.Empty<string>());

        Account? account = _context.Accounts
            .Query(query)
            .SingleOrDefault();

        if (account is null)
            return new GetBalance.Result.AccountNotFound();

        return new GetBalance.Result.Success(account.Balance.Value);
    }

    public Withdraw.Result Withdraw(Guid sessionKey, Withdraw.Request request)
    {
        if (!_sessionService.IsValidUserSession(sessionKey))
            return new Withdraw.Result.Unauthorized();

        if (request.Amount <= 0)
            return new Withdraw.Result.InvalidAmount();

        long? accountIdValue = _sessionService.GetAccountIdFromSession(sessionKey);
        if (accountIdValue is null)
            return new Withdraw.Result.AccountNotFound();

        AccountId accountId = new(accountIdValue.Value);

        AccountQuery query = new(
            Ids: new[] { accountId },
            AccountNumbers: Array.Empty<string>());

        Account? account = _context.Accounts
            .Query(query)
            .SingleOrDefault();

        if (account is null)
            return new Withdraw.Result.AccountNotFound();

        Money amount = new(request.Amount);

        if (!account.Withdraw(amount))
            return new Withdraw.Result.InsufficientFunds();

        _context.Accounts.Update(account);

        var operation = new WithdrawOperation(
            id: null,
            accountId,
            amount);

        _context.Operations.Add(operation);

        return new Withdraw.Result.Success(account.Balance.Value);
    }

    public Deposit.Result Deposit(Guid sessionKey, Deposit.Request request)
    {
        if (!_sessionService.IsValidUserSession(sessionKey))
            return new Deposit.Result.Unauthorized();

        if (request.Amount <= 0)
            return new Deposit.Result.InvalidAmount();

        long? accountIdValue = _sessionService.GetAccountIdFromSession(sessionKey);
        if (accountIdValue is null)
            return new Deposit.Result.AccountNotFound();

        AccountId accountId = new(accountIdValue.Value);

        AccountQuery query = new(
            Ids: new[] { accountId },
            AccountNumbers: Array.Empty<string>());

        Account? account = _context.Accounts
            .Query(query)
            .SingleOrDefault();

        if (account is null)
            return new Deposit.Result.AccountNotFound();

        Money amount = new(request.Amount);

        account.Deposit(amount);
        _context.Accounts.Update(account);

        var operation = new DepositOperation(
            id: null,
            accountId,
            amount);

        _context.Operations.Add(operation);

        return new Deposit.Result.Success(account.Balance.Value);
    }

    public GetOperations.Result GetOperationHistory(Guid sessionKey)
    {
        if (!_sessionService.IsValidUserSession(sessionKey))
            return new GetOperations.Result.Unauthorized();

        long? accountIdValue = _sessionService.GetAccountIdFromSession(sessionKey);
        if (accountIdValue is null)
            return new GetOperations.Result.AccountNotFound();

        AccountId accountId = new(accountIdValue.Value);

        OperationQuery query = new(
            AccountIds: new[] { accountId });

        IReadOnlyCollection<OperationDto> operations = _context.Operations
            .Query(query)
            .Select(op =>
            {
                if (op.Id is null)
                    throw new InvalidOperationException();

                long operationId = op.Id.Value.Value;

                string type = op switch
                {
                    DepositOperation => "Deposit",
                    WithdrawOperation => "Withdraw",
                    _ => "Unknown",
                };

                return new OperationDto(
                    operationId,
                    type,
                    op.Amount.Value,
                    op.CreatedAt);
            })
            .ToList();

        return new GetOperations.Result.Success(operations);
    }
}