using Itmo.ObjectOrientedProgramming.Lab3.Effects;
using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.Monsters;

namespace Itmo.ObjectOrientedProgramming.Lab3.Catalog;

public class AmuletMasterFactory : IMonsterFactory
{
    public IMonster CreateMonster()
    {
        return new MonsterBuilder()
            .WithFactory(() => new AmuletMaster())
            .WithAttack(5)
            .WithHealth(2)
            .WithModifier(new MagicShieldApplier())
            .WithModifier(new AttackMasteryApplier())
            .Build();
    }
}