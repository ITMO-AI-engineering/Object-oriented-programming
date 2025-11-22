using Itmo.ObjectOrientedProgramming.Lab2.Models;

namespace Itmo.ObjectOrientedProgramming.Lab2.Archivers;

public interface IArchiver
{
    void Archive(Message message);
}
