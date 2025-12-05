using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.Monsters;

namespace Itmo.ObjectOrientedProgramming.Lab3.Catalog;

public class ImmortalHorrorFactory : IMonsterFactory
{
    public IMonster CreateMonster()
    {
        return new MonsterBuilder()
            .WithFactory(() => new ImmortalHorror())
            .WithAttack(4)
            .WithHealth(4)
            .Build();
    }
}