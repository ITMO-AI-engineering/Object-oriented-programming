using Itmo.ObjectOrientedProgramming.Lab2.Results;

namespace Itmo.ObjectOrientedProgramming.Lab2.Models;

public class MessageStatus
{
    public MessageStatus(Message message)
    {
        Message = message;
        IsRead = false;
    }

    public Message Message { get; }

    private bool IsRead { get; set; }

    public MarkAsReadResult MarkAsRead()
    {
        if (IsRead)
            return new MarkAsReadResult.AlreadyRead();

        IsRead = true;
        return new MarkAsReadResult.Success();
    }
}