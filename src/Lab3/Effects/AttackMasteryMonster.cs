using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.States;

namespace Itmo.ObjectOrientedProgramming.Lab3.Effects;

public sealed class AttackMasteryMonster : IMonster
{
    private readonly IMonster _monster;

    private bool Used { get; set; }

    public AttackMasteryMonster(IMonster monster)
    {
        _monster = monster;
    }

    public Attack Attack => _monster.Attack;

    public Health Health => _monster.Health;

    public bool IsAlive => _monster.IsAlive;

    public void AttackMonster(IMonster target)
    {
        _monster.AttackMonster(target);
        if (!Used && _monster.IsAlive)
        {
            Used = true;
            _monster.AttackMonster(target);
        }
    }

    public void TakeDamage(int damage)
    {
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
        var cloned = new AttackMasteryMonster(_monster.Clone())
        {
            Used = Used,
        };
        return cloned;
    }
}