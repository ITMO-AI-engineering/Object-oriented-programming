using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab3.Monster;

public class MimicChest : Models.Monster
{
    public MimicChest() : base(1, 1, "MimicChest")
    {
    }

    public override void AttackMonster(IMonster target)
    {
        if (!CanAttack || !target.IsAlive)
            return;

        int newAttack = Math.Max(Attack, target.Attack);
        int newHealth = Math.Max(Health, target.Health);

        ModifyAttack(-Attack + newAttack);
        ModifyHealth(-Health + newHealth);

        target.TakeDamage(Attack);
    }
}
