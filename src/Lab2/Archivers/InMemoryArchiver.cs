using Itmo.ObjectOrientedProgramming.Lab2.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.Archivers;

public class InMemoryArchiver : IArchiver
{
    private readonly List<Message> _archivedMessages = new();

    public IReadOnlyCollection<Message> ArchivedMessages => _archivedMessages;

    public void Archive(Message message)
    {
        _archivedMessages.Add(message);
    }
}
