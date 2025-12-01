using Itmo.ObjectOrientedProgramming.Lab3.Board;

namespace Itmo.ObjectOrientedProgramming.Lab3.Battle;

public class Battle
{
    private readonly PlayerBoard _player1;
    private readonly PlayerBoard _player2;

    public Battle(PlayerBoard player1, PlayerBoard player2)
    {
        _player1 = player1.CloneForBattle();
        _player2 = player2.CloneForBattle();
    }

    public BattleResult Fight()
    {
        bool player1Turn = true;
        int turnsWithoutProgress = 0;
        const int maxTurnsWithoutProgress = 100;

        while (turnsWithoutProgress < maxTurnsWithoutProgress)
        {
            PlayerBoard attackerBoard = player1Turn ? _player1 : _player2;
            PlayerBoard defenderBoard = player1Turn ? _player2 : _player1;

            if (!attackerBoard.HasAliveEntities && !defenderBoard.HasAliveEntities)
                return BattleResult.Draw;

            if (!attackerBoard.HasAliveEntities)
                return player1Turn ? BattleResult.Player2Wins : BattleResult.Player1Wins;

            if (!defenderBoard.HasAliveEntities)
                return player1Turn ? BattleResult.Player1Wins : BattleResult.Player2Wins;

            Interfaces.IMonster? attacker = attackerBoard.GetNextAttacker();
            Interfaces.IMonster? defender = defenderBoard.GetNextDefender();

            if (attacker is null)
            {
                if (!defenderBoard.HasAliveEntities)
                    return player1Turn ? BattleResult.Player1Wins : BattleResult.Player2Wins;
                Interfaces.IMonster? otherAttacker = defenderBoard.GetNextAttacker();
                if (otherAttacker is null)
                    return BattleResult.Draw;

                player1Turn = !player1Turn;
                turnsWithoutProgress++;
                continue;
            }

            if (defender is null)
                return player1Turn ? BattleResult.Player1Wins : BattleResult.Player2Wins;

            int defenderHealthBefore = defender.Health;
            attacker.AttackMonster(defender);

            if (defender.Health < defenderHealthBefore)
            {
                turnsWithoutProgress = 0;
            }
            else
            {
                turnsWithoutProgress++;
            }

            player1Turn = !player1Turn;
        }

        return BattleResult.Draw;
    }
}
