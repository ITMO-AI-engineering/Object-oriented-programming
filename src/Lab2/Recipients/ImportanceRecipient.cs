using Itmo.ObjectOrientedProgramming.Lab2.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.Recipients;

public class ImportanceRecipient : IRecipient
{
    private readonly IRecipient _recipient;
    private readonly MessageImportanceLevel _minImportance;

    public ImportanceRecipient(IRecipient recipient, MessageImportanceLevel minImportance)
    {
        _recipient = recipient;
        _minImportance = minImportance;
    }

    public void Receive(Message message)
    {
        ArgumentNullException.ThrowIfNull(message);

        if (message.ImportanceLevel >= _minImportance)
        {
            _recipient.Receive(message);
        }
    }
}
