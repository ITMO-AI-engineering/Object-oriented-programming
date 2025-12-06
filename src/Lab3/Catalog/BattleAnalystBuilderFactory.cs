using Itmo.ObjectOrientedProgramming.Lab3.Monsters;

namespace Itmo.ObjectOrientedProgramming.Lab3.Catalog;

public class BattleAnalystBuilderFactory : IMonsterBuilderFactory
{
    public MonsterBuilder CreateBuilder()
    {
        return new MonsterBuilder((attack, health) => new BattleAnalyst(attack, health))
            .WithAttack(2)
            .WithHealth(4);
    }
}