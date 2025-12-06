using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.States;

namespace Itmo.ObjectOrientedProgramming.Lab3.Monsters;

public class BattleAnalyst : Monster
{
    private bool _boosted = false;

    public BattleAnalyst(Attack attack, Health health) : base(attack, health)
    {
    }

    public override IMonster Clone()
    {
        return new BattleAnalyst(Attack, Health) { _boosted = _boosted };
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