using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Persistence;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Persistence.Queries;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Accounts.Operations;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Sessions;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Models.Accounts;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Models.Operations;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Models.ValueObjects;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Services;
using NSubstitute;
using Xunit;

namespace Itmo.ObjectOrientedProgramming.Lab5.Tests;

public class AccountServiceTests
{
    private readonly IPersistenceContext _context;
    private readonly ISessionService _sessionService;
    private readonly AccountService _accountService;

    private static Account CreateAccount(long accountId, decimal balance)
    {
        return new Account(
            new AccountId(accountId),
            "123456",
            "1234",
            new Money(balance));
    }

    public AccountServiceTests()
    {
        _context = Substitute.For<IPersistenceContext>();
        _sessionService = Substitute.For<ISessionService>();
        _accountService = new AccountService(_context, _sessionService);
    }

    [Fact]
    public void Withdraw_WithSufficientBalance_ShouldSucceedAndUpdateBalance()
    {
        // Arrange
        var sessionKey = Guid.NewGuid();
        const long accountId = 1;
        const decimal initialBalance = 1000m;
        const decimal withdrawAmount = 300m;
        const decimal expectedBalance = initialBalance - withdrawAmount;

        Account account = CreateAccount(accountId, initialBalance);
        SetupValidUserSession(sessionKey, accountId);

        _context.Accounts
            .Query(Arg.Any<AccountQuery>())
            .Returns([account]);

        // Act
        Withdraw.Result result =
            _accountService.Withdraw(sessionKey, new Withdraw.Request(withdrawAmount));

        // Assert
        Withdraw.Result.Success success = Assert.IsType<Withdraw.Result.Success>(result);
        Assert.Equal(expectedBalance, success.NewBalance);

        _context.Accounts.Received(1)
            .Update(Arg.Is<Account>(a => a.Balance.Value == expectedBalance));

        _context.Operations.Received(1)
            .Add(Arg.Is<Operation>(op =>
                op is WithdrawOperation &&
                ((WithdrawOperation)op).AccountId.Value == accountId &&
                ((WithdrawOperation)op).Amount.Value == withdrawAmount));
    }

    [Fact]
    public void Withdraw_WithInsufficientBalance_ShouldReturnInsufficientFunds()
    {
        // Arrange
        var sessionKey = Guid.NewGuid();
        const long accountId = 1;
        const decimal initialBalance = 100m;
        const decimal withdrawAmount = 500m;

        Account account = CreateAccount(accountId, initialBalance);
        SetupValidUserSession(sessionKey, accountId);

        _context.Accounts
            .Query(Arg.Any<AccountQuery>())
            .Returns([account]);

        // Act
        Withdraw.Result result =
            _accountService.Withdraw(sessionKey, new Withdraw.Request(withdrawAmount));

        // Assert
        Assert.IsType<Withdraw.Result.InsufficientFunds>(result);

        _context.Accounts.DidNotReceive()
            .Update(Arg.Any<Account>());

        _context.Operations.DidNotReceive()
            .Add(Arg.Any<Operation>());
    }

    [Fact]
    public void Deposit_ShouldSucceedAndUpdateBalance()
    {
        // Arrange
        var sessionKey = Guid.NewGuid();
        const long accountId = 1;
        const decimal initialBalance = 500m;
        const decimal depositAmount = 200m;
        const decimal expectedBalance = initialBalance + depositAmount;

        Account account = CreateAccount(accountId, initialBalance);
        SetupValidUserSession(sessionKey, accountId);

        _context.Accounts
            .Query(Arg.Any<AccountQuery>())
            .Returns([account]);

        // Act
        Deposit.Result result =
            _accountService.Deposit(sessionKey, new Deposit.Request(depositAmount));

        // Assert
        Deposit.Result.Success success = Assert.IsType<Deposit.Result.Success>(result);
        Assert.Equal(expectedBalance, success.NewBalance);

        _context.Accounts.Received(1)
            .Update(Arg.Is<Account>(a => a.Balance.Value == expectedBalance));

        _context.Operations.Received(1)
            .Add(Arg.Is<Operation>(op =>
                op is DepositOperation &&
                ((DepositOperation)op).AccountId.Value == accountId &&
                ((DepositOperation)op).Amount.Value == depositAmount));
    }

    private void SetupValidUserSession(Guid sessionKey, long accountId)
    {
        _sessionService.IsValidUserSession(sessionKey).Returns(true);
        _sessionService.GetAccountIdFromSession(sessionKey).Returns(accountId);
    }
}