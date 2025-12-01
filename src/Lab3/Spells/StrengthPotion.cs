using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab3.Spells;

public class StrengthPotion : ISpell
{
    private readonly int _attackIncrease;

    public StrengthPotion(int attackIncrease = 5)
    {
        _attackIncrease = attackIncrease;
    }

    public IMonster Apply(IMonster monster)
    {
        IMonster clone = monster.Clone();
        clone.ModifyAttack(_attackIncrease);
        return clone;
    }
}
