using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab3.Monsters;

public class BattleAnalyst : Monster
{
    private bool _boosted = false;

    public BattleAnalyst(int attack, int health) : base(attack, health)
    {
    }

    public override IMonster Clone()
    {
        return new BattleAnalyst(Attack.Value, Health.Value);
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
