using Itmo.ObjectOrientedProgramming.Lab2.Results;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models;

public class User
{
    private readonly List<MessageStatus> _messages = new();

    public User(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name is empty", nameof(name));
        }

        Name = name;
    }

    public string Name { get; }

    public IReadOnlyCollection<MessageStatus> ReceivedMessages => _messages;

    public void Receive(Message message)
    {
        _messages.Add(new MessageStatus(message));
    }

    public MarkAsReadResult MarkAsRead(Message message)
    {
        MessageStatus? messageStatus = FindMessageStatus(message);
        if (messageStatus is null)
        {
            return new Results.MarkAsReadResult.NotFound();
        }

        return messageStatus.MarkAsRead();
    }

    private MessageStatus? FindMessageStatus(Message message)
    {
        return _messages.FirstOrDefault(ms =>
            ms.Message.Header.Value == message.Header.Value &&
            ms.Message.Body.Value == message.Body.Value);
    }
}