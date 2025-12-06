using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.Monsters;
using Itmo.ObjectOrientedProgramming.Lab3.States;

namespace Itmo.ObjectOrientedProgramming.Lab3.Catalog;

public class BattleAnalystBuilderFactory : IMonsterBuilderFactory, IMonsterFactory
{
    public MonsterBuilder CreateBuilder()
    {
        return new MonsterBuilder(this)
            .WithAttack(new Attack(2))
            .WithHealth(new Health(4));
    }

    public IMonster Create(Attack attack, Health health)
    {
        return new BattleAnalyst(attack, health);
    }
}