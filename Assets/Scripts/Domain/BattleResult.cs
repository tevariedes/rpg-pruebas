namespace Domain
{
    public enum BattleOutcome { Ongoing, PlayerWins, EnemyWins }

    public class BattleResult
    {
        public BattleAction PlayerAction { get; set; }
        public BattleAction EnemyAction { get; set; }
        public int DamageToEnemy { get; set; }
        public int DamageToPlayer { get; set; }
        public BattleOutcome Outcome { get; set; }
    }
}
