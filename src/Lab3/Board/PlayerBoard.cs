using Itmo.ObjectOrientedProgramming.Lab3.Interfaces;
using Itmo.ObjectOrientedProgramming.Lab3.Spells;
using System.Security.Cryptography;

namespace Itmo.ObjectOrientedProgramming.Lab3.Board;

public class PlayerBoard
{
    private const int MaxMonsters = 7;
    private readonly List<IMonster> _monsters;

    public PlayerBoard(IEnumerable<IMonster> initialMonsters)
    {
        _monsters = initialMonsters.Select(m => m.Clone()).ToList();
        if (_monsters.Count > MaxMonsters)
            throw new InvalidOperationException($"Too many monsters");
    }

    public void Add(IMonster monster)
    {
        if (_monsters.Count >= MaxMonsters)
            throw new InvalidOperationException($"Too many monsters");

        _monsters.Add(monster.Clone());
    }

    public bool HasAliveEntities => _monsters.Any(m => m.IsAlive);

    public PlayerBoard CloneForBattle()
    {
        var clonedMonsters = _monsters.Select(m => m.Clone()).ToList();
        return new PlayerBoard(clonedMonsters);
    }

    public IMonster? GetNextAttacker()
    {
        var alive = _monsters.Where(m => m.IsAlive && m.Attack.Value > 0).ToList();
        if (alive.Count == 0)
            return null;

        using var rng = RandomNumberGenerator.Create();
        int index = GetRandomIndex(rng, alive.Count);
        return alive[index];
    }

    public IMonster? GetNextDefender()
    {
        var alive = _monsters.Where(m => m.IsAlive).ToList();
        if (alive.Count == 0)
            return null;

        using var rng = RandomNumberGenerator.Create();
        int index = GetRandomIndex(rng, alive.Count);
        return alive[index];
    }

    public void ApplySpellToMonster(IMonster monster, ISpell spell)
    {
        int index = _monsters.IndexOf(monster);
        if (index == -1)
            throw new ArgumentException("Monster not found", nameof(monster));

        IMonster monsterAt = _monsters[index];
        _monsters[index] = spell.Apply(monsterAt);
    }

    public IReadOnlyList<IMonster> Entities => _monsters.AsReadOnly();

    private static int GetRandomIndex(RandomNumberGenerator rng, int maxValue)
    {
        if (maxValue <= 0)
            return 0;

        byte[] bytes = new byte[4];
        rng.GetBytes(bytes);
        uint randomValue = BitConverter.ToUInt32(bytes, 0);
        return (int)(randomValue % (uint)maxValue);
    }
}