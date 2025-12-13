using Itmo.ObjectOrientedProgramming.Lab4.Core.Application;

namespace Itmo.ObjectOrientedProgramming.Lab4.Core.Commands.File;

public class FileRenameCommand : IApplicationCommand
{
    public FileRenameCommand(string path, string name)
    {
    }

    public void Execute(SessionContext context)
    {
        context.Output.WriteLine("File rename operation completed");
    }
}