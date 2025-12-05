namespace Itmo.ObjectOrientedProgramming.Lab3.Monsters;

public class ViciousFighter : Monster
{
    public ViciousFighter() : base(1, 1)
    {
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
