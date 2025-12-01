namespace Itmo.ObjectOrientedProgramming.Lab3.Monster;

public class ImmortalHorror : Models.Monster
{
    private bool _hasRevived = false;

    public ImmortalHorror() : base(4, 4, "ImmortalHorror")
    {
    }

    public override void TakeDamage(int damage)
    {
        int healthBefore = Health;
        base.TakeDamage(damage);

        if (!IsAlive && !_hasRevived && healthBefore > 0)
        {
            _hasRevived = true;
            ModifyHealth(1);
        }
    }
}
