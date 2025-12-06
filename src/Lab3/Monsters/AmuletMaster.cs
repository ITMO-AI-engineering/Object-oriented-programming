using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.States;

namespace Itmo.ObjectOrientedProgramming.Lab3.Monsters;

public class AmuletMaster : Monster
{
    public AmuletMaster(Attack attack, Health health) : base(attack, health)
    {
    }

    public override IMonster Clone()
    {
        return new AmuletMaster(Attack, Health);
    }
}