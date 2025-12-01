using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab3.Monster;

public class BattleAnalyst : Models.Monster
{
    private bool _boosted = false;

    public BattleAnalyst() : base(2, 4, "BattleAnalyst")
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
