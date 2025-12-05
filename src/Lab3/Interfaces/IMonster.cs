using Itmo.ObjectOrientedProgramming.Lab3.States;

namespace Itmo.ObjectOrientedProgramming.Lab3.Interfaces;

public interface IMonster
{
    Attack Attack { get; }

    Health Health { get; }

    bool IsAlive { get; }

    void AttackMonster(IMonster target);

    void TakeDamage(int damage);

    void ModifyAttack(int delta);

    void ModifyHealth(int delta);

    IMonster Clone();
}