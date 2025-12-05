using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.States;

namespace Itmo.ObjectOrientedProgramming.Lab3.Monsters;

public class Monster : IMonster
{
    public Monster(int attack, int health)
    {
        if (attack < 0)
            throw new ArgumentException("Attack negative", nameof(attack));
        if (health <= 0)
            throw new ArgumentException("Health negative", nameof(health));

        Attack = new Attack(attack);
        Health = new Health(health);
    }

    public Attack Attack { get; protected set; }

    public Health Health { get; protected set; }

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
        if (value < 0)
            throw new ArgumentException("Attack negative", nameof(value));
        Attack = new Attack(value);
    }

    public virtual void SetHealth(int value)
    {
        if (value < 0)
            throw new ArgumentException("Health negative", nameof(value));
        Health = new Health(value);
    }

    public virtual IMonster Clone()
    {
        return (IMonster)MemberwiseClone();
    }
}