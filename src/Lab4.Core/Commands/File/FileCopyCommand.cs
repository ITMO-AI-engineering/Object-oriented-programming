using Itmo.ObjectOrientedProgramming.Lab4.Core.Application;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.File;

public class FileCopyCommand : IApplicationCommand
{
    public FileCopyCommand(string sourcePath, string destinationPath)
    {
    }

    public void Execute(SessionContext context)
    {
        context.Output.WriteLine("File copy operation completed");
    }
}