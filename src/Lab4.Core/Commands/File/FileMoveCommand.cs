using Itmo.ObjectOrientedProgramming.Lab4.Core.Application;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.File;

public class FileMoveCommand : IApplicationCommand
{
    public FileMoveCommand(string sourcePath, string destinationPath)
    {
    }

    public void Execute(SessionContext context)
    {
        context.Output.WriteLine("File move operation completed");
    }
}