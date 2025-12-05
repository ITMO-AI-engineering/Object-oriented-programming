using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.Monsters;

namespace Itmo.ObjectOrientedProgramming.Lab3.Catalog;

public class BattleAnalystFactory : IMonsterFactory
{
    public IMonster CreateMonster()
    {
        return new MonsterBuilder()
            .WithFactory(() => new BattleAnalyst())
            .WithAttack(2)
            .WithHealth(4)
            .Build();
    }
}