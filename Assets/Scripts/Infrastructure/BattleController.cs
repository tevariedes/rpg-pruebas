using System.Collections.Generic;
using UnityEngine;
using Domain;
using Application;

namespace Infrastructure
{
    public class BattleController : MonoBehaviour
    {
        [Header("Player")]
        public string playerName   = "Héroe";
        public int playerMaxHP     = 100;
        public int playerAttack    = 20;
        public int playerDefense   = 5;

        [Header("Enemies")]
        public List<string> enemyNames   = new() { "Goblin", "Orco" };
        public List<int>    enemyMaxHPs  = new() { 80, 120 };
        public List<int>    enemyAttacks = new() { 15, 18 };
        public List<int>    enemyDefenses= new() { 3, 6 };

        [Header("References")]
        public BattleUI battleUI;

        private BattleManager _battleManager;

        private void Start()
        {
            var player = new Character(playerName, playerMaxHP, playerAttack, playerDefense);

            var enemies = new List<Character>();
            for (int i = 0; i < enemyNames.Count; i++)
                enemies.Add(new Character(enemyNames[i], enemyMaxHPs[i], enemyAttacks[i], enemyDefenses[i]));

            _battleManager = new BattleManager(player, enemies);

            battleUI.attackButton.onClick.AddListener(()    => OnPlayerAction(BattleAction.Attack));
            battleUI.attackAllButton.onClick.AddListener(() => OnPlayerAction(BattleAction.AttackAll));
            battleUI.defendButton.onClick.AddListener(()    => OnPlayerAction(BattleAction.Defend));

            battleUI.UpdateCharacterUI(player, enemies);
            battleUI.AppendLog("¡La batalla comienza!");
        }

        private void OnPlayerAction(BattleAction action)
        {
            battleUI.SetButtonsInteractable(false);

            BattleResult result = _battleManager.ProcessTurn(action);

            LogResult(result);
            battleUI.UpdateCharacterUI(_battleManager.Player, _battleManager.Enemies);

            if (result.Outcome != BattleOutcome.Ongoing)
            {
                battleUI.ShowResult(result.Outcome);
                return;
            }

            battleUI.SetButtonsInteractable(true);
        }

        private void LogResult(BattleResult result)
        {
            battleUI.AppendLog("--- Turno ---");

            // Acción del jugador
            if (result.PlayerAction == BattleAction.Defend)
            {
                battleUI.AppendLog($"{_battleManager.Player.Name} se defiende");
            }
            else
            {
                foreach (var kv in result.DamageToEnemies)
                    battleUI.AppendLog($"{_battleManager.Player.Name} ataca a {kv.Key.Name} → {kv.Value} daño");
            }

            // Acción de cada enemigo
            foreach (var er in result.EnemyResults)
            {
                if (er.Action == BattleAction.Defend)
                    battleUI.AppendLog($"{er.Enemy.Name} se defiende");
                else
                    battleUI.AppendLog($"{er.Enemy.Name} ataca → {er.DamageToPlayer} daño al {_battleManager.Player.Name}");
            }
        }
    }
}
