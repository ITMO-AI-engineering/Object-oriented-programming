using Itmo.ObjectOrientedProgramming.Lab2.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.Recipients;

public class GroupRecipient : IRecipient
{
    private readonly IReadOnlyCollection<IRecipient> _recipients;

    public GroupRecipient(IEnumerable<IRecipient> recipients, string name = "Group")
    {
        var recipientsList = recipients?.ToList();
        if (recipientsList == null || recipientsList.Count == 0)
        {
            throw new ArgumentException("Recipient group cannot be empty", nameof(recipients));
        }

        _recipients = recipientsList;
        Name = name;
    }

    public string Name { get; }

    public void Receive(Message message)
    {
        foreach (IRecipient recipient in _recipients)
        {
            recipient.Receive(message);
        }
    }
}
