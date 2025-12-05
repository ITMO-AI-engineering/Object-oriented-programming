using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.Monsters;

namespace Itmo.ObjectOrientedProgramming.Lab3.Catalog;

public class ViciousFighterFactory : IMonsterFactory
{
    public IMonster CreateMonster()
    {
        return new MonsterBuilder()
            .WithFactory(() => new ViciousFighter())
            .WithAttack(1)
            .WithHealth(6)
            .Build();
    }
}