using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab3.Monsters;

public class MimicChest : Monster
{
    public MimicChest() : base(1, 1)
    {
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
