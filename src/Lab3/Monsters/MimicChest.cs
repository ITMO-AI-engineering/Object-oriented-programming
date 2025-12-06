using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.States;

namespace Itmo.ObjectOrientedProgramming.Lab3.Monsters;

public class MimicChest : Monster
{
    public MimicChest(Attack attack, Health health) : base(attack, health)
    {
    }

    public override IMonster Clone()
    {
        return new MimicChest(Attack.Value, Health.Value);
    }

    public override void AttackMonster(IMonster target)
    {
        if (!CanAttack || !target.IsAlive)
            return;

        int newAttack = Math.Max(Attack.Value, target.Attack.Value);
        int newHealth = Math.Max(Health.Value, target.Health.Value);

        ModifyAttack(-Attack.Value + newAttack);
        ModifyHealth(-Health.Value + newHealth);

        target.TakeDamage(Attack.Value);
    }
}
