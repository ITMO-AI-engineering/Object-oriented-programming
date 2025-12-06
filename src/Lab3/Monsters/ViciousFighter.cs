using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.States;

namespace Itmo.ObjectOrientedProgramming.Lab3.Monsters;

public class ViciousFighter : Monster
{
    public ViciousFighter(Attack attack, Health health) : base(attack, health)
    {
    }

    public override IMonster Clone()
    {
        return new ViciousFighter(Attack.Value, Health.Value);
    }

    public override void TakeDamage(int damage)
    {
        int healthBefore = Health.Value;
        int attackBefore = Attack.Value;
        base.TakeDamage(damage);

        if (IsAlive && healthBefore > Health.Value)
        {
            ModifyAttack(attackBefore);
        }
    }
}
