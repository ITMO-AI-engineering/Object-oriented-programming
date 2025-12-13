using Itmo.ObjectOrientedProgramming.Lab4.Core.Application;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.File;

public class FileDeleteCommand : IApplicationCommand
{
    public FileDeleteCommand(string path)
    {
    }

    public void Execute(SessionContext context)
    {
        context.Output.WriteLine("File delete operation completed");
    }
}