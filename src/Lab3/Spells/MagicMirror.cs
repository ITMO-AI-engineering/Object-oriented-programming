using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab3.Spells;

public sealed class MagicMirror : ISpell
{
    public IMonster Apply(IMonster monster)
    {
        IMonster clone = monster.Clone();
        int attack = clone.Attack;
        int health = clone.Health;
        clone.ModifyAttack(-attack + health);
        clone.ModifyHealth(-health + attack);
        return clone;
    }
}
