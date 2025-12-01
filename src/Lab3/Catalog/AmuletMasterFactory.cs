using Itmo.ObjectOrientedProgramming.Lab3.Effects;
using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.Monster;

namespace Itmo.ObjectOrientedProgramming.Lab3.Catalog;

public class AmuletMasterFactory : IMonsterFactory
{
    public IMonster CreateMonster()
    {
        return new MonsterBuilder()
            .WithMonster(new AmuletMaster())
            .WithModifier(new MagicShieldApplier())
            .WithModifier(new AttackMasteryApplier())
            .Build();
    }
}
