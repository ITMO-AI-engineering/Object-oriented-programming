using Itmo.ObjectOrientedProgramming.Lab2.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.Recipients;

public class ImportanceFilterRecipients : IRecipient
{
    private readonly IRecipient _recipient;
    private readonly MessageImportanceLevel _maxImportanceLevel;

    public ImportanceFilterRecipients(IRecipient recipient, MessageImportanceLevel maxImportanceLevel)
    {
        _recipient = recipient;
        _maxImportanceLevel = maxImportanceLevel;
    }

    public void Receive(Message message)
    {
        if (message.ImportanceLevel <= _maxImportanceLevel)
        {
            _recipient.Receive(message);
        }
    }
}