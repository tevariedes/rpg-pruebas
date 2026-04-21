using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Domain;

namespace Infrastructure
{
    public class BattleUI : MonoBehaviour
    {
        [Header("Player")]
        public TextMeshProUGUI playerNameText;
        public TextMeshProUGUI playerHPText;
        public Slider playerHPBar;

        [Header("Enemies")]
        public List<TextMeshProUGUI> enemyNameTexts = new();
        public List<TextMeshProUGUI> enemyHPTexts = new();
        public List<Slider> enemyHPBars = new();

        [Header("Buttons")]
        public Button attackButton;
        public Button attackAllButton;
        public Button defendButton;

        [Header("Log")]
        public TextMeshProUGUI battleLogText;
        public ScrollRect battleLogScroll;

        public void UpdateCharacterUI(Character player, List<Character> enemies)
        {
            playerNameText.text = player.Name;
            playerHPText.text   = $"{player.CurrentHP} / {player.MaxHP}";
            playerHPBar.value   = (float)player.CurrentHP / player.MaxHP;

            for (int i = 0; i < enemies.Count && i < enemyNameTexts.Count; i++)
            {
                enemyNameTexts[i].text = enemies[i].Name;
                enemyHPTexts[i].text   = $"{enemies[i].CurrentHP} / {enemies[i].MaxHP}";
                enemyHPBars[i].value   = (float)enemies[i].CurrentHP / enemies[i].MaxHP;

                // Atenuar panel si el enemigo está muerto
                var alpha = enemies[i].IsAlive ? 1f : 0.35f;
                enemyNameTexts[i].color = new Color(1, 1, 1, alpha);
                enemyHPTexts[i].color   = new Color(1, 1, 1, alpha);
            }
        }

        public void SetButtonsInteractable(bool interactable)
        {
            attackButton.interactable    = interactable;
            attackAllButton.interactable = interactable;
            defendButton.interactable    = interactable;
        }

        public void AppendLog(string message)
        {
            battleLogText.text += $"\n{message}";
            if (battleLogScroll != null)
                StartCoroutine(ScrollToBottom());
        }

        private System.Collections.IEnumerator ScrollToBottom()
        {
            yield return new WaitForEndOfFrame();
            battleLogScroll.verticalNormalizedPosition = 0f;
        }

        public void ClearLog()
        {
            battleLogText.text = string.Empty;
        }

        public void ShowResult(BattleOutcome outcome)
        {
            SetButtonsInteractable(false);
            string msg = outcome == BattleOutcome.PlayerWins ? "¡Victoria!" : "¡Derrota!";
            AppendLog($"\n<b>{msg}</b>");
        }
    }
}
