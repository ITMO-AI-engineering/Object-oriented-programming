using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab3.Effects;

public sealed class MagicShieldMonster : IMonster
{
    private readonly IMonster _monster;
    private bool _used = false;

    internal bool Used { get; set; } = false;

    public MagicShieldMonster(IMonster monster)
    {
        _monster = monster;
    }

    public string Name => _monster.Name;

    public int Attack => _monster.Attack;

    public int Health => _monster.Health;

    public bool IsAlive => _monster.IsAlive;

    public void AttackMonster(IMonster target) => _monster.AttackMonster(target);

    public void TakeDamage(int damage)
    {
        if (!_used)
        {
            _used = true;
            return;
        }

        _monster.TakeDamage(damage);
    }

    public void ModifyAttack(int delta) => _monster.ModifyAttack(delta);

    public void ModifyHealth(int delta) => _monster.ModifyHealth(delta);

    public IMonster Clone()
    {
        var cloned = new MagicShieldMonster(_monster.Clone());
        cloned.Used = _used;
        return cloned;
    }
}