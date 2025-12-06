using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.States;

namespace Itmo.ObjectOrientedProgramming.Lab3.Effects;

public sealed class MagicShieldMonster : IMonster
{
    private readonly IMonster _monster;

    private bool Used { get; set; }

    public MagicShieldMonster(IMonster monster)
    {
        _monster = monster;
    }

    public Attack Attack => _monster.Attack;

    public Health Health => _monster.Health;

    public bool IsAlive => _monster.IsAlive;

    public void AttackMonster(IMonster target)
    {
        _monster.AttackMonster(target);
    }

    public void TakeDamage(int damage)
    {
        if (!Used)
        {
            Used = true;
            return;
        }

        _monster.TakeDamage(damage);
    }

    public void ModifyAttack(int delta)
    {
        _monster.ModifyAttack(delta);
    }

    public void ModifyHealth(int delta)
    {
        _monster.ModifyHealth(delta);
    }

    public IMonster Clone()
    {
        var cloned = new MagicShieldMonster(_monster.Clone())
        {
            Used = Used,
        };
        return cloned;
    }
}