using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab3.Spells;

public sealed class EndurancePotion : ISpell
{
    private readonly int _healthIncrease;

    public EndurancePotion(int healthIncrease = 5)
    {
        _healthIncrease = healthIncrease;
    }

    public IMonster Apply(IMonster monster)
    {
        IMonster clone = monster.Clone();
        clone.ModifyHealth(_healthIncrease);
        return clone;
    }
}
