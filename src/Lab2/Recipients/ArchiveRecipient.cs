using Itmo.ObjectOrientedProgramming.Lab2.Archivers;
using Itmo.ObjectOrientedProgramming.Lab2.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.Recipients;

public class ArchiveRecipient : IRecipient
{
    private readonly IArchiver _archiver;

    public ArchiveRecipient(IArchiver archiver, string name)
    {
        _archiver = archiver;
        Name = name;
    }

    public string Name { get; }

    public void Receive(Message message)
    {
        _archiver.Archive(message);
    }
}
