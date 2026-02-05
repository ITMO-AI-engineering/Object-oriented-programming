namespace Itmo.ObjectOrientedProgramming.Lab5.Application.Contracts.Accounts.Models;

public sealed record AccountDto(
    int Id,
    string AccountNumber,
    decimal Balance);