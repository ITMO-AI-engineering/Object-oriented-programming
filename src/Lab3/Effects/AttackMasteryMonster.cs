using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.States;

namespace Itmo.ObjectOrientedProgramming.Lab3.Effects;

public sealed class AttackMasteryMonster : IMonster
{
    private readonly IMonster _monster;
    private bool _used;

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
        if (!_used && _monster.IsAlive)
        {
            _used = true;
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
        var cloned = new AttackMasteryMonster(_monster.Clone());
        cloned._used = _used;
        return cloned;
    }
}