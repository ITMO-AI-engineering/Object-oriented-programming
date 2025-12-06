using Itmo.ObjectOrientedProgramming.Lab3.Monsters;

namespace Itmo.ObjectOrientedProgramming.Lab3.Catalog;

public class ViciousFighterBuilderFactory : IMonsterBuilderFactory
{
    public MonsterBuilder CreateBuilder()
    {
        return new MonsterBuilder((attack, health) => new ViciousFighter(attack, health))
            .WithAttack(1)
            .WithHealth(6);
    }
}