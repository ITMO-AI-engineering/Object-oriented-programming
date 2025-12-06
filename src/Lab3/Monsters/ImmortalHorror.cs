using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab3.Monsters;

public class ImmortalHorror : Monster
{
    private bool _hasRevived = false;

    public ImmortalHorror(int attack, int health) : base(attack, health)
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
