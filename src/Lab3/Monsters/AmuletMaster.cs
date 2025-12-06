using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;

namespace Itmo.ObjectOrientedProgramming.Lab3.Monsters;

public class AmuletMaster : Monster
{
    public AmuletMaster(int attack, int health) : base(attack, health)
    {
    }

    public override IMonster Clone()
    {
        return new AmuletMaster(Attack.Value, Health.Value);
    }
}