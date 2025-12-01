using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.Monster;

namespace Itmo.ObjectOrientedProgramming.Lab3.Catalog;

public class ImmortalHorrorFactory : IMonsterFactory
{
    public IMonster CreateMonster()
    {
        return new ImmortalHorror();
    }
}
