namespace Itmo.ObjectOrientedProgramming.Lab3.Monster;

public class ViciousFighter : Models.Monster
{
    public ViciousFighter() : base(1, 6, "ViciousFighter")
    {
    }

    public override void TakeDamage(int damage)
    {
        int healthBefore = Health;
        base.TakeDamage(damage);

        if (IsAlive && healthBefore > Health)
        {
            ModifyAttack(Attack);
        }
    }
}
