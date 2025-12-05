namespace Itmo.ObjectOrientedProgramming.Lab3.Monsters;

public class ImmortalHorror : Monster
{
    private bool _hasRevived = false;

    public ImmortalHorror() : base(1, 1)
    {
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
