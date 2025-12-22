using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Persistence.Queries;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Abstractions.Persistence.Repositories;
using Itmo.ObjectOrientedProgramming.Lab5.Application.Models.Operations;

namespace Itmo.ObjectOrientedProgramming.Lab5.Infrastructure.Persistence.Repositories;

public class OperationRepository : IOperationRepository
{
    private readonly List<Operation> _operations = [];

    public IReadOnlyCollection<Operation> Query(OperationQuery query)
    {
        if (query.AccountId is null)
            return _operations.AsReadOnly();

        var result = new List<Operation>();
        foreach (Operation operation in _operations)
        {
            if (operation.AccountId.Value == query.AccountId.Value.Value)
                result.Add(operation);
        }

        return result.AsReadOnly();
    }

    public void Add(Operation operation)
    {
        _operations.Add(operation);
    }
}
