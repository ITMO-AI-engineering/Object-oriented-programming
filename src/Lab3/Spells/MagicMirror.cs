using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab3.Spells;

public class MagicMirror : ISpell
{
    public IMonster Apply(IMonster monster)
    {
        IMonster clone = monster.Clone();
        int attack = clone.Attack.Value;
        int health = clone.Health.Value;
        clone.ModifyAttack(-attack + health);
        clone.ModifyHealth(-health + attack);
        return clone;
    }
}
