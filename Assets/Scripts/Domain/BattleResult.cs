using System.Collections.Generic;

namespace Domain
{
    public enum BattleOutcome { Ongoing, PlayerWins, EnemyWins }

    public class EnemyTurnResult
    {
        public Character Enemy { get; set; }
        public BattleAction Action { get; set; }
        public int DamageToPlayer { get; set; }
    }

    public class BattleResult
    {
        public BattleAction PlayerAction { get; set; }
        // daño infligido a cada enemigo (clave: enemigo)
        public Dictionary<Character, int> DamageToEnemies { get; set; } = new();
        public List<EnemyTurnResult> EnemyResults { get; set; } = new();
        public BattleOutcome Outcome { get; set; }
    }
}
