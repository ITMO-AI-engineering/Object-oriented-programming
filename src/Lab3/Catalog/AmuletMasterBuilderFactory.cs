using Itmo.ObjectOrientedProgramming.Lab3.Effects;
using Itmo.ObjectOrientedProgramming.Lab3.Monsters;

namespace Itmo.ObjectOrientedProgramming.Lab3.Catalog;

public class AmuletMasterBuilderFactory : IMonsterBuilderFactory
{
    public MonsterBuilder CreateBuilder()
    {
        return new MonsterBuilder((attack, health) => new AmuletMaster(attack, health))
            .WithAttack(5)
            .WithHealth(2)
            .WithModifier(new MagicShieldApplier())
            .WithModifier(new AttackMasteryApplier());
    }
}