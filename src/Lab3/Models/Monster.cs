using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab3.Models;

public class Monster : IMonster
{
    public Monster(int attack, int health, string name = "Monster")
    {
        if (attack < 0)
            throw new ArgumentException("Attack negative", nameof(attack));
        if (health <= 0)
            throw new ArgumentException("Health negative", nameof(health));

        Attack = attack;
        Health = health;
        Name = name;
    }

    public string Name { get; protected set; }

    public int Attack { get; protected set; }

    public int Health { get; protected set; }

    public bool IsAlive => Health > 0;

    public bool CanAttack => Attack > 0 && IsAlive;

    public virtual void AttackMonster(IMonster target)
    {
        if (!CanAttack || !target.IsAlive)
            return;

        target.TakeDamage(Attack);
    }

    public virtual void TakeDamage(int damage)
    {
        if (Health > damage)
        {
            Health -= damage;
        }
        else
        {
            Health = 0;
        }
    }

    public virtual void ModifyAttack(int delta)
    {
        Attack = Math.Max(0, Attack + delta);
    }

    public virtual void ModifyHealth(int delta)
    {
        Health = Math.Max(0, Health + delta);
    }

    public virtual void SetAttack(int value)
    {
        if (value < 0)
            throw new ArgumentException("Attack negative", nameof(value));
        Attack = value;
    }

    public virtual void SetHealth(int value)
    {
        if (value < 0)
            throw new ArgumentException("Health negative", nameof(value));
        Health = value;
    }

    public virtual IMonster Clone()
    {
        return (IMonster)MemberwiseClone();
    }
}