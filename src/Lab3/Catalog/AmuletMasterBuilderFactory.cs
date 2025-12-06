using Itmo.ObjectOrientedProgramming.Lab3.Effects;
using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.Monsters;
using Itmo.ObjectOrientedProgramming.Lab3.States;

namespace Itmo.ObjectOrientedProgramming.Lab3.Catalog;

public class AmuletMasterBuilderFactory : IMonsterBuilderFactory, IMonsterFactory
{
    public MonsterBuilder CreateBuilder()
    {
        return new MonsterBuilder(this)
            .WithAttack(new Attack(5))
            .WithHealth(new Health(2))
            .WithModifier(new MagicShieldApplier())
            .WithModifier(new AttackMasteryApplier());
    }

    public IMonster Create(Attack attack, Health health)
    {
        return new AmuletMaster(attack, health);
    }
}