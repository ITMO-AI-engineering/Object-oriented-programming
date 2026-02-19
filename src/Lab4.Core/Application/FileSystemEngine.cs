using Itmo.ObjectOrientedProgramming.Lab4.Core.State;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Application;

public sealed class FileSystemEngine
{
    private readonly SessionContext _context;
    private IApplicationState _state;

    public FileSystemEngine(SessionContext context, IApplicationState initialState)
    {
        _context = context;
        _state = initialState;
    }

    public CommandExecutionResult Execute(IApplicationCommand command)
    {
        return _state.Execute(command, _context, ChangeState);
    }

    private void ChangeState(IApplicationState newState)
    {
        _state = newState;
    }
}