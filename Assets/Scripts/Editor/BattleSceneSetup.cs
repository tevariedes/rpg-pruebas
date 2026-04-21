using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using TMPro;
using System.Collections.Generic;
using Infrastructure;

public class BattleSceneSetup : EditorWindow
{
    [MenuItem("Battle/Setup Battle Scene")]
    public static void BuildScene()
    {
        // Limpiar escena
        foreach (var go in Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None))
        {
            if (go.transform.parent == null && go.name != "SceneBuilder")
                Object.DestroyImmediate(go);
        }

        // Canvas
        var canvasGO = new GameObject("Canvas");
        var canvas = canvasGO.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGO.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasGO.AddComponent<GraphicRaycaster>();

        // Background
        CreatePanel(canvasGO.transform, "Background", Color.black,
            new Vector2(0, 0), new Vector2(1, 1));

        // Enemy 1 Panel (top left)
        var enemy1Panel   = CreatePanel(canvasGO.transform, "Enemy1Panel",
            new Color(0.15f, 0.1f, 0.1f, 0.85f),
            new Vector2(0.02f, 0.65f), new Vector2(0.35f, 0.95f));
        var enemy1NameTxt = CreateText(enemy1Panel, "EnemyName", "Goblin", 36,
            TextAlignmentOptions.Center, new Vector2(0, 0.6f), new Vector2(1, 1f));
        var enemy1HPTxt   = CreateText(enemy1Panel, "EnemyHP", "80 / 80", 28,
            TextAlignmentOptions.Center, new Vector2(0, 0.25f), new Vector2(1, 0.6f));
        var enemy1HPBar   = CreateSlider(enemy1Panel, "EnemyHPBar",
            new Vector2(0.05f, 0.05f), new Vector2(0.95f, 0.3f));

        // Enemy 2 Panel (top right)
        var enemy2Panel   = CreatePanel(canvasGO.transform, "Enemy2Panel",
            new Color(0.15f, 0.1f, 0.1f, 0.85f),
            new Vector2(0.38f, 0.65f), new Vector2(0.71f, 0.95f));
        var enemy2NameTxt = CreateText(enemy2Panel, "EnemyName", "Orco", 36,
            TextAlignmentOptions.Center, new Vector2(0, 0.6f), new Vector2(1, 1f));
        var enemy2HPTxt   = CreateText(enemy2Panel, "EnemyHP", "120 / 120", 28,
            TextAlignmentOptions.Center, new Vector2(0, 0.25f), new Vector2(1, 0.6f));
        var enemy2HPBar   = CreateSlider(enemy2Panel, "EnemyHPBar",
            new Vector2(0.05f, 0.05f), new Vector2(0.95f, 0.3f));

        // Player Panel (bottom left)
        var playerPanel   = CreatePanel(canvasGO.transform, "PlayerPanel",
            new Color(0.1f, 0.1f, 0.2f, 0.85f),
            new Vector2(0.02f, 0.05f), new Vector2(0.35f, 0.35f));
        var playerNameTxt = CreateText(playerPanel, "PlayerName", "Héroe", 36,
            TextAlignmentOptions.Center, new Vector2(0, 0.6f), new Vector2(1, 1f));
        var playerHPTxt   = CreateText(playerPanel, "PlayerHP", "100 / 100", 28,
            TextAlignmentOptions.Center, new Vector2(0, 0.25f), new Vector2(1, 0.6f));
        var playerHPBar   = CreateSlider(playerPanel, "PlayerHPBar",
            new Vector2(0.05f, 0.05f), new Vector2(0.95f, 0.3f));

        // Log Panel
        var (logScroll, logText) = CreateScrollLog(canvasGO.transform, "LogPanel",
            new Color(0, 0, 0, 0.7f),
            new Vector2(0.02f, 0.37f), new Vector2(0.71f, 0.63f));

        // Button Panel (bottom right) — 3 botones
        var btnPanel     = CreatePanel(canvasGO.transform, "ButtonPanel",
            new Color(0, 0, 0, 0f),
            new Vector2(0.74f, 0.05f), new Vector2(0.98f, 0.95f));
        var attackBtn    = CreateButton(btnPanel, "AttackButton",    "⚔ Atacar",
            new Vector2(0.05f, 0.68f), new Vector2(0.95f, 0.95f), new Color(0.7f, 0.1f, 0.1f));
        var attackAllBtn = CreateButton(btnPanel, "AttackAllButton", "💥 Atacar Todos",
            new Vector2(0.05f, 0.36f), new Vector2(0.95f, 0.63f), new Color(0.6f, 0.3f, 0.0f));
        var defendBtn    = CreateButton(btnPanel, "DefendButton",    "🛡 Defender",
            new Vector2(0.05f, 0.05f), new Vector2(0.95f, 0.32f), new Color(0.1f, 0.3f, 0.7f));

        // BattleUI
        var battleUI = canvasGO.AddComponent<BattleUI>();
        battleUI.playerNameText  = playerNameTxt;
        battleUI.playerHPText    = playerHPTxt;
        battleUI.playerHPBar     = playerHPBar;
        battleUI.enemyNameTexts  = new List<TextMeshProUGUI> { enemy1NameTxt, enemy2NameTxt };
        battleUI.enemyHPTexts    = new List<TextMeshProUGUI> { enemy1HPTxt,   enemy2HPTxt   };
        battleUI.enemyHPBars     = new List<Slider>          { enemy1HPBar,   enemy2HPBar   };
        battleUI.attackButton    = attackBtn;
        battleUI.attackAllButton = attackAllBtn;
        battleUI.defendButton    = defendBtn;
        battleUI.battleLogText   = logText;
        battleUI.battleLogScroll = logScroll;

        // BattleController
        var controllerGO = new GameObject("BattleController");
        var controller   = controllerGO.AddComponent<BattleController>();
        controller.battleUI = battleUI;

        // EventSystem
        var eventSystemGO = new GameObject("EventSystem");
        eventSystemGO.AddComponent<UnityEngine.EventSystems.EventSystem>();
        eventSystemGO.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();

        Debug.Log("Battle scene built.");
    }

    // ── Helpers ──────────────────────────────────────────────────────────────

    static RectTransform CreatePanel(Transform parent, string name, Color color,
        Vector2 anchorMin, Vector2 anchorMax)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.AddComponent<Image>().color = color;
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin; rt.anchorMax = anchorMax;
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        return rt;
    }

    static TextMeshProUGUI CreateText(RectTransform parent, string name, string content,
        float fontSize, TextAlignmentOptions alignment, Vector2 anchorMin, Vector2 anchorMax)
    {
        var go  = new GameObject(name);
        go.transform.SetParent(parent, false);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = content; tmp.fontSize = fontSize;
        tmp.alignment = alignment; tmp.color = Color.white;
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin; rt.anchorMax = anchorMax;
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        return tmp;
    }

    static Slider CreateSlider(RectTransform parent, string name,
        Vector2 anchorMin, Vector2 anchorMax)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchorMin = anchorMin; rt.anchorMax = anchorMax;
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;

        var bg = new GameObject("Background");
        bg.transform.SetParent(go.transform, false);
        bg.AddComponent<Image>().color = new Color(0.2f, 0.2f, 0.2f);
        var bgRt = bg.GetComponent<RectTransform>();
        bgRt.anchorMin = Vector2.zero; bgRt.anchorMax = Vector2.one;
        bgRt.offsetMin = Vector2.zero; bgRt.offsetMax = Vector2.zero;

        var fillArea = new GameObject("Fill Area");
        fillArea.transform.SetParent(go.transform, false);
        var faRt = fillArea.AddComponent<RectTransform>();
        faRt.anchorMin = Vector2.zero; faRt.anchorMax = Vector2.one;
        faRt.offsetMin = Vector2.zero; faRt.offsetMax = Vector2.zero;

        var fill = new GameObject("Fill");
        fill.transform.SetParent(fillArea.transform, false);
        var fillImg = fill.AddComponent<Image>();
        fillImg.color = new Color(0.2f, 0.8f, 0.2f);
        var fillRt = fill.GetComponent<RectTransform>();
        fillRt.anchorMin = Vector2.zero; fillRt.anchorMax = Vector2.one;
        fillRt.offsetMin = Vector2.zero; fillRt.offsetMax = Vector2.zero;

        var slider = go.AddComponent<Slider>();
        slider.fillRect = fillRt; slider.targetGraphic = fillImg;
        slider.minValue = 0f; slider.maxValue = 1f;
        slider.value = 1f; slider.interactable = false;
        return slider;
    }

    static (ScrollRect, TextMeshProUGUI) CreateScrollLog(Transform parent, string name, Color bgColor,
        Vector2 anchorMin, Vector2 anchorMax)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.AddComponent<Image>().color = bgColor;
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin; rt.anchorMax = anchorMax;
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;

        var scrollRect = go.AddComponent<ScrollRect>();
        scrollRect.horizontal = false; scrollRect.vertical = true;

        var viewport = new GameObject("Viewport");
        viewport.transform.SetParent(go.transform, false);
        viewport.AddComponent<RectMask2D>();
        var vpRt = viewport.GetComponent<RectTransform>();
        vpRt.anchorMin = Vector2.zero; vpRt.anchorMax = Vector2.one;
        vpRt.offsetMin = new Vector2(8, 8); vpRt.offsetMax = new Vector2(-8, -8);

        var content = new GameObject("Content");
        content.transform.SetParent(viewport.transform, false);
        var contentRt = content.AddComponent<RectTransform>();
        contentRt.anchorMin = new Vector2(0, 1); contentRt.anchorMax = new Vector2(1, 1);
        contentRt.pivot = new Vector2(0.5f, 1f);
        contentRt.offsetMin = Vector2.zero; contentRt.offsetMax = Vector2.zero;
        contentRt.sizeDelta = Vector2.zero;
        var csf = content.AddComponent<ContentSizeFitter>();
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        var txtGO = new GameObject("BattleLog");
        txtGO.transform.SetParent(content.transform, false);
        var tmp = txtGO.AddComponent<TextMeshProUGUI>();
        tmp.fontSize = 22; tmp.alignment = TextAlignmentOptions.TopLeft;
        tmp.color = Color.white; tmp.overflowMode = TextOverflowModes.Overflow;
        var txtRt = txtGO.GetComponent<RectTransform>();
        txtRt.anchorMin = Vector2.zero; txtRt.anchorMax = Vector2.one;
        txtRt.offsetMin = Vector2.zero; txtRt.offsetMax = Vector2.zero;
        txtRt.sizeDelta = Vector2.zero;
        var tcsf = txtGO.AddComponent<ContentSizeFitter>();
        tcsf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        scrollRect.viewport = vpRt; scrollRect.content = contentRt;
        return (scrollRect, tmp);
    }

    static Button CreateButton(RectTransform parent, string name, string label,
        Vector2 anchorMin, Vector2 anchorMax, Color color)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.AddComponent<Image>().color = color;
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin; rt.anchorMax = anchorMax;
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;

        var btn = go.AddComponent<Button>();

        var txtGO = new GameObject("Label");
        txtGO.transform.SetParent(go.transform, false);
        var tmp = txtGO.AddComponent<TextMeshProUGUI>();
        tmp.text = label; tmp.fontSize = 32;
        tmp.alignment = TextAlignmentOptions.Center; tmp.color = Color.white;
        var txtRt = txtGO.GetComponent<RectTransform>();
        txtRt.anchorMin = Vector2.zero; txtRt.anchorMax = Vector2.one;
        txtRt.offsetMin = Vector2.zero; txtRt.offsetMax = Vector2.zero;

        return btn;
    }
}
