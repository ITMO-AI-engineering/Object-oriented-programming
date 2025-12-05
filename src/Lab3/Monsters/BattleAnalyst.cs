using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab3.Monsters;

public class BattleAnalyst : Monster
{
    private bool _boosted = false;

    public BattleAnalyst() : base(1, 1)
    {
    }

    public override void AttackMonster(IMonster target)
    {
        if (!_boosted)
        {
            ModifyAttack(2);
            _boosted = true;
        }

        base.AttackMonster(target);
    }
}
