using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.States;

namespace Itmo.ObjectOrientedProgramming.Lab3.Monsters;

public class ImmortalHorror : Monster
{
    private bool _hasRevived;

    public ImmortalHorror(Attack attack, Health health) : base(attack, health)
    {
    }

    public override IMonster Clone()
    {
        return new ImmortalHorror(Attack.Value, Health.Value);
    }

    public override void TakeDamage(int damage)
    {
        int healthBefore = Health.Value;
        base.TakeDamage(damage);

        if (!IsAlive && !_hasRevived && healthBefore > 0)
        {
            _hasRevived = true;
            ModifyHealth(1);
        }
    }
}