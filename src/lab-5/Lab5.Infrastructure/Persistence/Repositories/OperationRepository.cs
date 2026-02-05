using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Persistence.Queries;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Persistence.Repositories;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Models.Operations;

namespace Itmo.ObjectOrientedProgramming.Lab5.Infrastructure.Persistence.Repositories;

public sealed class OperationRepository : IOperationRepository
{
    private readonly List<Operation> _operations = new();
    private long _nextId = 1;

    public IEnumerable<Operation> Query(OperationQuery query)
    {
        IEnumerable<Operation> result = _operations;

        if (query.AccountIds.Length > 0)
            result = result.Where(o => query.AccountIds.Contains(o.AccountId));

        return result;
    }

    public void Add(Operation operation)
    {
        OperationId id = new(_nextId++);
        operation.AssignId(id);

        _operations.Add(operation);
    }
}