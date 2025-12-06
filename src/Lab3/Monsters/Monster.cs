using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.States;

namespace Itmo.ObjectOrientedProgramming.Lab3.Monsters;

public abstract class Monster : IMonster
{
    protected Monster(int attack, int health)
    {
        Attack = new Attack(attack);
        Health = new Health(health);
    }

    public Attack Attack { get; private set; }

    public Health Health { get; private set; }

    public bool IsAlive => Health.IsAlive;

    public bool CanAttack => Attack.Value > 0 && IsAlive;

    public virtual void AttackMonster(IMonster target)
    {
        if (!CanAttack || !target.IsAlive)
            return;

        target.TakeDamage(Attack.Value);
    }

    public virtual void TakeDamage(int damage)
    {
        Health = Health.DecreaseBy(damage);
    }

    public virtual void ModifyAttack(int delta)
    {
        Attack = Attack.IncreaseBy(delta);
    }

    public virtual void ModifyHealth(int delta)
    {
        Health = Health.IncreaseBy(delta);
    }

    public virtual void SetAttack(int value)
    {
        Attack = new Attack(value);
    }

    public virtual void SetHealth(int value)
    {
        Health = new Health(value);
    }

    public abstract IMonster Clone();
}