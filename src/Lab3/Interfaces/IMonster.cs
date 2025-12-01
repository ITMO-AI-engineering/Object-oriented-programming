namespace Itmo.ObjectOrientedProgramming.Lab3.Interfaces;

public interface IMonster
{
    string Name { get; }

    int Attack { get; }

    int Health { get; }

    bool IsAlive { get; }

    void AttackMonster(IMonster target);

    void TakeDamage(int damage);

    void ModifyAttack(int delta);

    void ModifyHealth(int delta);

    IMonster Clone();
}