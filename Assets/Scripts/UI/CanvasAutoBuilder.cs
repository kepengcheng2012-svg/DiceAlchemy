using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DiceAlchemy.Core;
using DiceAlchemy.Data;

namespace DiceAlchemy.UI
{
    /// <summary>
    /// 运行时自动构建整个 UI Canvas —— 零 prefab 依赖
    /// 所有 UI 元素完全从代码创建，单人开发无需 Editor 拖拽
    /// </summary>
    public class CanvasAutoBuilder : MonoBehaviour
    {
        [Header("调参")]
        public float diceSpacing = 120f;
        public float cardSpacing = 110f;
        public Color bgColor = new Color(0.08f, 0.08f, 0.12f);

        Canvas canvas;
        GameUI gameUI;

        void Awake()
        {
            BuildAll();
        }

        void BuildAll()
        {
            // 1. Canvas
            var canvasGo = new GameObject("MainCanvas");
            canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 0;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(750, 1334);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();
            canvasGo.transform.SetParent(transform);

            // 2. Background
            var bg = new GameObject("Background", typeof(Image)).GetComponent<Image>();
            bg.color = bgColor;
            bg.rectTransform.SetParent(canvasGo.transform);
            bg.rectTransform.anchorMin = Vector2.zero;
            bg.rectTransform.anchorMax = Vector2.one;
            bg.rectTransform.offsetMin = Vector2.zero;
            bg.rectTransform.offsetMax = Vector2.zero;

            // 3. GameUI 挂载
            gameUI = gameObject.AddComponent<GameUI>();

            // 4. 构建各子模块
            BuildScoreHUD(canvasGo.transform, gameUI);
            BuildDiceArea(canvasGo.transform, gameUI);
            BuildHandArea(canvasGo.transform, gameUI);
            BuildButtons(canvasGo.transform, gameUI);
            BuildEnergyBar(canvasGo.transform, gameUI);
            BuildTitleScreen(canvasGo.transform, gameUI);
            BuildShopPanel(canvasGo.transform, gameUI);
            BuildGachaPanel(canvasGo.transform, gameUI);
            BuildCollectionPanel(canvasGo.transform, gameUI);
            BuildIAPPanel(canvasGo.transform, gameUI);
            BuildAdButtonUI(canvasGo.transform, gameUI);
            BuildWinLosePanels(canvasGo.transform, gameUI);
        }

        // ========== HUD ==========

        void BuildScoreHUD(Transform parent, GameUI ui)
        {
            var hud = UIBuilder.Panel("ScoreHUD", parent, Vector2.zero, new Vector2(1, 0.12f),
                new Vector2(0, 0.88f), Vector2.one);

            var sd = hud.AddComponent<ScoreDisplay>();
            sd.scoreText = UIBuilder.Text("Score", hud.transform, "0", 48, TextAlignmentOptions.Center,
                new Vector2(0, 0.5f), new Vector2(1, 1), Vector2.zero, Vector2.zero);
            sd.targetText = UIBuilder.Text("Target", hud.transform, "目标: 300", 24, TextAlignmentOptions.Left,
                new Vector2(0.02f, 0f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            sd.roundText = UIBuilder.Text("Round", hud.transform, "", 20, TextAlignmentOptions.Left,
                new Vector2(0.02f, 0f), new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            sd.anteText = UIBuilder.Text("Ante", hud.transform, "", 18, TextAlignmentOptions.Right,
                new Vector2(0.5f, 0f), new Vector2(1f, 0.5f), Vector2.zero, Vector2.zero);
            sd.playsLeftText = UIBuilder.Text("Plays", hud.transform, "出牌: 3", 20, TextAlignmentOptions.Right,
                new Vector2(0.5f, 0.5f), new Vector2(1f, 1f), Vector2.zero, Vector2.zero);

            sd.multLabelText = UIBuilder.Text("Mult", hud.transform, "", 16, TextAlignmentOptions.Center,
                new Vector2(0.25f, 0.35f), new Vector2(0.75f, 0.65f), Vector2.zero, Vector2.zero);
            sd.comboText = UIBuilder.Text("Combo", hud.transform, "", 14, TextAlignmentOptions.Center,
                new Vector2(0.25f, 0.15f), new Vector2(0.75f, 0.35f), Vector2.zero, Vector2.zero);

            ui.scoreDisplay = sd;
        }

        // ========== 骰子区 ==========

        void BuildDiceArea(Transform parent, GameUI ui)
        {
            var area = UIBuilder.Panel("DiceArea", parent,
                new Vector2(0.05f, 0.42f), new Vector2(0.95f, 0.62f), Vector2.zero, Vector2.zero);

            var dd = area.AddComponent<DiceDisplay>();
            var container = new GameObject("DiceContainer", typeof(RectTransform));
            container.transform.SetParent(area.transform);
            var crt = container.GetComponent<RectTransform>();
            crt.anchorMin = new Vector2(0.5f, 0.5f); crt.anchorMax = new Vector2(0.5f, 0.5f);
            crt.sizeDelta = new Vector2(diceSpacing * 5, 110);
            crt.anchoredPosition = Vector2.zero;
            dd.diceContainer = container.transform;

            // 骰子 prefab（运行时生成模板）
            var template = BuildDieTemplate(area.transform);
            template.SetActive(false);
            dd.diePrefab = template;

            // 添加布局
            var layout = container.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 10;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = true;

            ui.diceDisplay = dd;
        }

        GameObject BuildDieTemplate(Transform parent)
        {
            var go = new GameObject("DieTemplate", typeof(RectTransform), typeof(Image), typeof(Button));
            var rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(100, 100);

            var img = go.GetComponent<Image>();
            img.color = Color.white;

            // 锁图标
            var lockGo = new GameObject("Locked", typeof(RectTransform), typeof(Image));
            lockGo.transform.SetParent(go.transform);
            lockGo.GetComponent<RectTransform>().anchorMin = Vector2.zero;
            lockGo.GetComponent<RectTransform>().anchorMax = Vector2.one;
            lockGo.GetComponent<Image>().color = new Color(0, 0, 0, 0.4f);

            // 选中边框
            var selGo = new GameObject("Selected", typeof(RectTransform), typeof(Image));
            selGo.transform.SetParent(go.transform);
            selGo.GetComponent<RectTransform>().anchorMin = Vector2.zero;
            selGo.GetComponent<RectTransform>().anchorMax = Vector2.one;
            selGo.GetComponent<Image>().color = new Color(1, 0.8f, 0, 0.5f);

            // 数值文字
            var valText = UIBuilder.Text("Value", go.transform, "", 40, TextAlignmentOptions.Center,
                Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);

            var slot = go.AddComponent<DieSlot>();
            slot.valueText = valText;
            slot.lockedIcon = lockGo;
            slot.selectedBorder = selGo;
            slot.bg = img;
            slot.button = go.GetComponent<Button>();

            return go;
        }

        // ========== 手牌区 ==========

        void BuildHandArea(Transform parent, GameUI ui)
        {
            var area = UIBuilder.Panel("HandArea", parent,
                new Vector2(0.02f, 0.15f), new Vector2(0.98f, 0.38f), Vector2.zero, Vector2.zero);

            var hd = area.AddComponent<HandDisplay>();
            var container = new GameObject("HandContainer", typeof(RectTransform));
            container.transform.SetParent(area.transform);
            var crt = container.GetComponent<RectTransform>();
            crt.anchorMin = Vector2.zero; crt.anchorMax = Vector2.one;
            crt.offsetMin = Vector2.zero; crt.offsetMax = Vector2.zero;
            hd.handContainer = container.transform;

            var layout = container.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 8;
            layout.padding = new RectOffset(10, 10, 0, 0);
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = true;

            // 卡牌模板
            var template = BuildCardTemplate(area.transform);
            template.SetActive(false);
            hd.cardPrefab = template;

            ui.handDisplay = hd;
        }

        GameObject BuildCardTemplate(Transform parent)
        {
            var go = new GameObject("CardTemplate", typeof(RectTransform), typeof(Image), typeof(Button));
            var rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(80, 120);

            var img = go.GetComponent<Image>();
            img.color = Color.gray;

            // 稀有度边框
            var border = new GameObject("RarityBorder", typeof(RectTransform), typeof(Image));
            border.transform.SetParent(go.transform);
            border.GetComponent<RectTransform>().anchorMin = Vector2.zero;
            border.GetComponent<RectTransform>().anchorMax = Vector2.one;
            border.GetComponent<RectTransform>().offsetMin = new Vector2(-3, -3);
            border.GetComponent<RectTransform>().offsetMax = new Vector2(3, 3);

            var nameTxt = UIBuilder.Text("Name", go.transform, "", 14, TextAlignmentOptions.Center,
                new Vector2(0, 0.55f), new Vector2(1, 0.85f), Vector2.zero, Vector2.zero);
            var costTxt = UIBuilder.Text("Cost", go.transform, "", 12, TextAlignmentOptions.Center,
                new Vector2(0, 0.1f), new Vector2(1, 0.35f), Vector2.zero, Vector2.zero);
            var selGo = new GameObject("Selected", typeof(RectTransform), typeof(Image));
            selGo.transform.SetParent(go.transform);
            selGo.GetComponent<RectTransform>().anchorMin = Vector2.zero;
            selGo.GetComponent<RectTransform>().anchorMax = Vector2.one;
            selGo.GetComponent<Image>().color = new Color(1, 1, 0, 0.3f);

            var slot = go.AddComponent<CardSlot>();
            slot.nameText = nameTxt;
            slot.costText = costTxt;
            slot.rarityBorder = border.GetComponent<Image>();
            slot.selectedBorder = selGo;
            slot.button = go.GetComponent<Button>();

            return go;
        }

        // ========== 按钮区 ==========

        void BuildButtons(Transform parent, GameUI ui)
        {
            var bar = UIBuilder.Panel("ButtonBar", parent,
                new Vector2(0, 0.08f), new Vector2(1, 0.15f), Vector2.zero, Vector2.zero);
            var layout = bar.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 20;
            layout.padding = new RectOffset(20, 20, 5, 5);
            layout.childAlignment = TextAnchor.MiddleCenter;

            ui.rollButton = UIBuilder.Button("RollBtn", bar.transform, "掷骰", 28, Color.blue,
                new Vector2(160, 70));
            ui.playCardButton = UIBuilder.Button("PlayBtn", bar.transform, "出牌", 28, Color.green,
                new Vector2(160, 70));
            ui.endRoundButton = UIBuilder.Button("EndBtn", bar.transform, "结束", 28, Color.red,
                new Vector2(140, 70));
            ui.rollButtonLabel = ui.rollButton.GetComponentInChildren<TMP_Text>();
        }

        // ========== 体力条 ==========

        void BuildEnergyBar(Transform parent, GameUI ui)
        {
            var bar = UIBuilder.Panel("EnergyBar", parent,
                new Vector2(0.02f, 0), new Vector2(0.5f, 0.08f), Vector2.zero, Vector2.zero);
            var layout = bar.AddComponent<HorizontalLayoutGroup>();
            layout.spacing = 10;
            layout.childAlignment = TextAnchor.MiddleLeft;
            layout.padding = new RectOffset(10, 0, 0, 0);

            var eb = bar.AddComponent<EnergyBar>();
            eb.energyText = UIBuilder.Text("Energy", bar.transform, "⚡ 5/5", 22, TextAlignmentOptions.Left,
                Vector2.zero, Vector2.one, new Vector2(80, 0), Vector2.zero);

            // 填充条
            var fillGo = new GameObject("FillBar", typeof(RectTransform), typeof(Image));
            fillGo.transform.SetParent(bar.transform);
            var frt = fillGo.GetComponent<RectTransform>();
            frt.sizeDelta = new Vector2(120, 12);
            eb.fillBar = fillGo.GetComponent<Image>();
            eb.fillBar.color = Color.green;

            eb.timerText = UIBuilder.Text("Timer", bar.transform, "00:00", 18, TextAlignmentOptions.Left,
                Vector2.zero, Vector2.one, new Vector2(60, 0), Vector2.zero);

            eb.startButton = UIBuilder.Button("Start", bar.transform, "开始", 22, Color.cyan,
                new Vector2(100, 50));

            ui.energyBar = eb;
        }

        // ========== 标题画面 ==========

        void BuildTitleScreen(Transform parent, GameUI ui)
        {
            var panel = UIBuilder.Panel("TitleScreen", parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            var bg = panel.GetComponent<Image>();
            if (bg == null) bg = panel.AddComponent<Image>();
            bg.color = new Color(0.05f, 0.05f, 0.1f, 0.95f);

            UIBuilder.Text("Title", panel.transform, "🎲 骰子炼金", 56, TextAlignmentOptions.Center,
                new Vector2(0, 0.6f), new Vector2(1, 0.8f), Vector2.zero, Vector2.zero);

            UIBuilder.Text("Subtitle", panel.transform, "Dice Alchemy", 24, TextAlignmentOptions.Center,
                new Vector2(0, 0.53f), new Vector2(1, 0.6f), Vector2.zero, Vector2.zero);

            var ts = panel.AddComponent<TitleScreenUI>();
            ts.panelRoot = panel;
            ts.startButton = UIBuilder.Button("StartBtn", panel.transform, "开始游戏", 36,
                new Color(0.2f, 0.7f, 0.3f), new Vector2(300, 80));
            ts.startButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -100);
            ts.startButtonText = ts.startButton.GetComponentInChildren<TMP_Text>();

            ts.gachaButton = UIBuilder.Button("GachaTopBtn", panel.transform, "抽卡", 22, Color.yellow,
                new Vector2(140, 50));
            ts.gachaButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(-180, 200);

            ts.collectionButton = UIBuilder.Button("CollectBtn", panel.transform, "图鉴", 22, Color.cyan,
                new Vector2(140, 50));
            ts.collectionButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 200);

            ts.iapButton = UIBuilder.Button("IAPBtn", panel.transform, "商店", 22, new Color(0.8f, 0.4f, 1f),
                new Vector2(140, 50));
            ts.iapButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(180, 200);

            ts.versionText = UIBuilder.Text("Version", panel.transform, "v0.1.0", 14, TextAlignmentOptions.Center,
                new Vector2(0, 0.02f), new Vector2(1, 0.06f), Vector2.zero, Vector2.zero);

            ts.gameUI = gameUI;
            ui.titleScreen = panel;
        }

        // ========== 通关商店面板 ==========

        void BuildShopPanel(Transform parent, GameUI ui)
        {
            var panel = UIBuilder.Panel("ShopPanel", parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            panel.AddComponent<Image>().color = new Color(0, 0, 0, 0.9f);

            var sp = panel.AddComponent<ShopPanelUI>();
            sp.panelRoot = panel;
            sp.titleText = UIBuilder.Text("ShopTitle", panel.transform, "通关! 选1张卡", 36, TextAlignmentOptions.Center,
                new Vector2(0, 0.78f), new Vector2(1, 0.9f), Vector2.zero, Vector2.zero);
            sp.goldText = UIBuilder.Text("ShopGold", panel.transform, "💰 0", 24, TextAlignmentOptions.Center,
                new Vector2(0, 0.72f), new Vector2(1, 0.78f), Vector2.zero, Vector2.zero);

            sp.optionSlots = new Transform[3];
            for (int i = 0; i < 3; i++)
            {
                var slot = new GameObject($"Option{i}", typeof(RectTransform));
                slot.transform.SetParent(panel.transform);
                slot.GetComponent<RectTransform>().anchorMin = new Vector2(0.1f + i * 0.28f, 0.38f);
                slot.GetComponent<RectTransform>().anchorMax = new Vector2(0.1f + (i + 1) * 0.28f, 0.68f);
                slot.GetComponent<RectTransform>().offsetMin = Vector2.zero;
                slot.GetComponent<RectTransform>().offsetMax = Vector2.zero;
                sp.optionSlots[i] = slot.transform;
            }

            sp.cardOptionPrefab = BuildCardTemplate(panel.transform);

            sp.rerollButton = UIBuilder.Button("RerollShop", panel.transform, "刷新", 24, Color.yellow,
                new Vector2(150, 60));
            sp.rerollButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -250);
            sp.rerollCostText = sp.rerollButton.GetComponentInChildren<TMP_Text>();

            sp.confirmButton = UIBuilder.Button("ConfirmShop", panel.transform, "跳过", 22, Color.gray,
                new Vector2(120, 50));
            sp.confirmButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -320);

            ui.shopPanel = panel;
        }

        // ========== 抽卡面板 ==========

        void BuildGachaPanel(Transform parent, GameUI ui)
        {
            var panel = UIBuilder.Panel("GachaPanel", parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            panel.AddComponent<Image>().color = new Color(0.02f, 0.02f, 0.08f, 0.95f);

            var gp = panel.AddComponent<GachaPanelUI>();
            gp.panelRoot = panel;

            UIBuilder.Text("GachaTitle", panel.transform, "🎰 抽卡", 40, TextAlignmentOptions.Center,
                new Vector2(0, 0.78f), new Vector2(1, 0.88f), Vector2.zero, Vector2.zero);

            gp.pityText = UIBuilder.Text("Pity", panel.transform, "保底: 50 抽", 20, TextAlignmentOptions.Center,
                new Vector2(0, 0.72f), new Vector2(1, 0.78f), Vector2.zero, Vector2.zero);

            gp.singleButton = UIBuilder.Button("SinglePull", panel.transform, "单抽", 28, Color.cyan,
                new Vector2(220, 70));
            gp.singleButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(-120, -80);
            gp.singleCostText = gp.singleButton.GetComponentInChildren<TMP_Text>();

            gp.multiButton = UIBuilder.Button("MultiPull", panel.transform, "十连", 28, Color.yellow,
                new Vector2(220, 70));
            gp.multiButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(120, -80);
            gp.multiCostText = gp.multiButton.GetComponentInChildren<TMP_Text>();

            gp.closeButton = UIBuilder.Button("CloseGacha", panel.transform, "关闭", 22, Color.gray,
                new Vector2(120, 50));
            gp.closeButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -180);

            // 结果区
            gp.resultPanel = UIBuilder.Panel("GachaResult", panel.transform,
                new Vector2(0.05f, 0.1f), new Vector2(0.95f, 0.55f), Vector2.zero, Vector2.zero);
            var rl = gp.resultPanel.AddComponent<HorizontalLayoutGroup>();
            rl.spacing = 5;
            rl.childAlignment = TextAnchor.MiddleCenter;
            gp.resultContainer = gp.resultPanel.transform;
            gp.resultCardPrefab = BuildCardTemplate(gp.resultContainer);

            ui.gachaPanel = panel;
        }

        // ========== 图鉴面板 ==========

        void BuildCollectionPanel(Transform parent, GameUI ui)
        {
            var panel = UIBuilder.Panel("CollectionPanel", parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            panel.AddComponent<Image>().color = new Color(0.05f, 0.05f, 0.12f, 0.95f);

            var cp = panel.AddComponent<CollectionPanelUI>();
            cp.panelRoot = panel;

            cp.ownedCountText = UIBuilder.Text("Owned", panel.transform, "已收集: 0/30", 24, TextAlignmentOptions.Center,
                new Vector2(0, 0.9f), new Vector2(1, 0.96f), Vector2.zero, Vector2.zero);
            cp.goldText = UIBuilder.Text("Gold", panel.transform, "💰 0", 20, TextAlignmentOptions.Right,
                new Vector2(0.7f, 0.9f), new Vector2(0.98f, 0.96f), Vector2.zero, Vector2.zero);

            // 滚动列表
            var sv = new GameObject("ScrollView", typeof(RectTransform), typeof(ScrollRect), typeof(Image));
            sv.transform.SetParent(panel.transform);
            sv.GetComponent<RectTransform>().anchorMin = new Vector2(0.02f, 0.05f);
            sv.GetComponent<RectTransform>().anchorMax = new Vector2(0.98f, 0.88f);
            sv.GetComponent<RectTransform>().offsetMin = Vector2.zero;
            sv.GetComponent<RectTransform>().offsetMax = Vector2.zero;

            var vp = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(Mask));
            vp.transform.SetParent(sv.transform);
            vp.GetComponent<RectTransform>().anchorMin = Vector2.zero;
            vp.GetComponent<RectTransform>().anchorMax = Vector2.one;
            vp.GetComponent<RectTransform>().offsetMin = Vector2.zero;
            vp.GetComponent<RectTransform>().offsetMax = Vector2.zero;
            vp.GetComponent<Image>().color = Color.clear;

            var content = new GameObject("Content", typeof(RectTransform), typeof(GridLayoutGroup));
            content.transform.SetParent(vp.transform);
            var cRT = content.GetComponent<RectTransform>();
            cRT.anchorMin = new Vector2(0, 1); cRT.anchorMax = new Vector2(1, 1);
            cRT.pivot = new Vector2(0.5f, 1);
            cRT.anchoredPosition = Vector2.zero;
            cRT.sizeDelta = new Vector2(0, CardData.AllCards.Count * 55);
            var gl = content.GetComponent<GridLayoutGroup>();
            gl.cellSize = new Vector2(700, 50);
            gl.spacing = new Vector2(0, 5);
            gl.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            gl.constraintCount = 1;

            sv.GetComponent<ScrollRect>().content = cRT;
            sv.GetComponent<ScrollRect>().viewport = vp.GetComponent<RectTransform>();
            sv.GetComponent<ScrollRect>().horizontal = false;

            cp.collectionGrid = content.transform;

            // 图鉴条目模板
            var entryTemplate = new GameObject("CardEntry", typeof(RectTransform), typeof(Image));
            entryTemplate.transform.SetParent(content.transform);
            entryTemplate.GetComponent<RectTransform>().sizeDelta = new Vector2(700, 50);
            UIBuilder.Text("Name", entryTemplate.transform, "", 16, TextAlignmentOptions.Left,
                new Vector2(0.05f, 0), new Vector2(0.7f, 1), Vector2.zero, Vector2.zero);
            UIBuilder.Text("Count", entryTemplate.transform, "—", 16, TextAlignmentOptions.Right,
                new Vector2(0.7f, 0), new Vector2(0.95f, 1), Vector2.zero, Vector2.zero);
            cp.cardEntryPrefab = entryTemplate;

            cp.closeButton = UIBuilder.Button("CloseCollection", panel.transform, "关闭", 22, Color.gray,
                new Vector2(120, 50));
            cp.closeButton.GetComponent<RectTransform>().anchorMin = new Vector2(0.5f, 0.005f);
            cp.closeButton.GetComponent<RectTransform>().anchorMax = new Vector2(0.5f, 0.005f);

            ui.collectionPanel = panel;
        }

        // ========== IAP 商城 ==========

        void BuildIAPPanel(Transform parent, GameUI ui)
        {
            var panel = UIBuilder.Panel("IAPPanel", parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            panel.AddComponent<Image>().color = new Color(0.03f, 0.03f, 0.1f, 0.95f);

            var iu = panel.AddComponent<IAPShopUI>();
            iu.panelRoot = panel;

            iu.diamondText = UIBuilder.Text("DiamondBal", panel.transform, "💎 50", 32, TextAlignmentOptions.Center,
                new Vector2(0, 0.85f), new Vector2(1, 0.93f), Vector2.zero, Vector2.zero);

            UIBuilder.Text("IAPTitle", panel.transform, "钻石商店", 28, TextAlignmentOptions.Center,
                new Vector2(0, 0.75f), new Vector2(1, 0.83f), Vector2.zero, Vector2.zero);

            iu.gemButtons = new Button[4];
            iu.gemPriceLabels = new TMP_Text[4];
            iu.gemAmountLabels = new TMP_Text[4];
            string[] amounts = { "60💎", "300💎", "700💎", "4000💎" };
            string[] prices = { "$0.99", "$4.99", "$9.99", "$49.99" };

            for (int i = 0; i < 4; i++)
            {
                var row = UIBuilder.Panel($"GemRow{i}", panel.transform,
                    new Vector2(0.05f, 0.52f - i * 0.14f), new Vector2(0.95f, 0.64f - i * 0.14f),
                    Vector2.zero, Vector2.zero);

                iu.gemAmountLabels[i] = UIBuilder.Text($"Amt{i}", row.transform, amounts[i], 22,
                    TextAlignmentOptions.Left, new Vector2(0.05f, 0), new Vector2(0.4f, 1),
                    Vector2.zero, Vector2.zero);
                iu.gemButtons[i] = UIBuilder.Button($"Buy{i}", row.transform, prices[i], 22, Color.yellow,
                    new Vector2(120, 50));
                iu.gemButtons[i].GetComponent<RectTransform>().anchorMin = new Vector2(0.75f, 0.2f);
                iu.gemButtons[i].GetComponent<RectTransform>().anchorMax = new Vector2(0.95f, 0.8f);
                iu.gemPriceLabels[i] = iu.gemButtons[i].GetComponentInChildren<TMP_Text>();
            }

            iu.monthlyPassButton = UIBuilder.Button("MonthlyPass", panel.transform, "月卡", 24, new Color(0.8f, 0.4f, 1f),
                new Vector2(200, 60));
            iu.monthlyPassButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(-100, -350);
            iu.monthlyPassLabel = iu.monthlyPassButton.GetComponentInChildren<TMP_Text>();

            iu.energyPassButton = UIBuilder.Button("EnergyPass", panel.transform, "体力月卡", 24, Color.green,
                new Vector2(200, 60));
            iu.energyPassButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(120, -350);
            iu.energyPassLabel = iu.energyPassButton.GetComponentInChildren<TMP_Text>();

            iu.closeButton = UIBuilder.Button("CloseIAP", panel.transform, "关闭", 22, Color.gray,
                new Vector2(120, 50));
            iu.closeButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -420);

            ui.iapShopPanel = panel;
        }

        // ========== 广告 UI ==========

        void BuildAdButtonUI(Transform parent, GameUI ui)
        {
            var au = new GameObject("AdUI", typeof(RectTransform)).AddComponent<AdButtonUI>();
            au.transform.SetParent(parent);
            au.GetComponent<RectTransform>().anchorMin = new Vector2(0.55f, 0);
            au.GetComponent<RectTransform>().anchorMax = new Vector2(0.98f, 0.08f);
            au.GetComponent<RectTransform>().offsetMin = Vector2.zero;
            au.GetComponent<RectTransform>().offsetMax = Vector2.zero;

            au.adButton = UIBuilder.Button("AdBtn", au.transform, "📺", 20, Color.magenta, new Vector2(60, 40));
            au.adLabel = au.adButton.GetComponentInChildren<TMP_Text>();

            au.adPanelRoot = UIBuilder.Panel("AdPanel", parent,
                new Vector2(0.3f, 0.25f), new Vector2(0.7f, 0.55f), Vector2.zero, Vector2.zero);
            au.adPanelRoot.AddComponent<Image>().color = new Color(0.1f, 0.1f, 0.2f, 0.95f);
            au.adPanelRoot.SetActive(false);

            au.adOptions = new Button[3];
            string[] adLabels = { "额外出牌", "满状态复活", "金币×3" };
            for (int i = 0; i < 3; i++)
            {
                au.adOptions[i] = UIBuilder.Button($"AdOpt{i}", au.adPanelRoot.transform, adLabels[i], 22,
                    Color.cyan, new Vector2(200, 50));
                au.adOptions[i].GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 80 - i * 60);
            }
        }

        // ========== 胜负面板 ==========

        void BuildWinLosePanels(Transform parent, GameUI ui)
        {
            // 胜利
            var win = UIBuilder.Panel("WinPanel", parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            win.AddComponent<Image>().color = new Color(0, 0.3f, 0, 0.9f);
            UIBuilder.Text("WinTitle", win.transform, "🏆 通关！", 48, TextAlignmentOptions.Center,
                new Vector2(0, 0.55f), new Vector2(1, 0.7f), Vector2.zero, Vector2.zero);
            var retry = UIBuilder.Button("WinRetry", win.transform, "再来一局", 32, Color.green,
                new Vector2(250, 80));
            retry.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -50);
            retry.onClick.AddListener(() => { win.SetActive(false); GameManager.Instance.StartNewGame(); });
            ui.winPanel = win;

            // 失败
            var lose = UIBuilder.Panel("LosePanel", parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            lose.AddComponent<Image>().color = new Color(0.3f, 0, 0, 0.9f);
            UIBuilder.Text("LoseTitle", lose.transform, "💀 失败", 48, TextAlignmentOptions.Center,
                new Vector2(0, 0.55f), new Vector2(1, 0.7f), Vector2.zero, Vector2.zero);
            var retryL = UIBuilder.Button("LoseRetry", lose.transform, "重试", 32, Color.red,
                new Vector2(250, 80));
            retryL.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, -50);
            retryL.onClick.AddListener(() => { lose.SetActive(false); GameManager.Instance.StartNewGame(); });
            ui.losePanel = lose;
        }
    }

    /// <summary>
    /// UI 构建辅助方法
    /// </summary>
    public static class UIBuilder
    {
        public static GameObject Panel(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax,
            Vector2 offsetMin, Vector2 offsetMax)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent);
            go.GetComponent<Image>().color = Color.clear;
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin; rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin; rt.offsetMax = offsetMax;
            return go;
        }

        public static TMP_Text Text(string name, Transform parent, string text, int fontSize,
            TextAlignmentOptions align, Vector2 anchorMin, Vector2 anchorMax,
            Vector2 offsetMin, Vector2 offsetMax)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchorMin; rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin; rt.offsetMax = offsetMax;

            var tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.alignment = align;
            tmp.color = Color.white;
            return tmp;
        }

        public static Button Button(string name, Transform parent, string text, int fontSize, Color color,
            Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent);
            go.GetComponent<Image>().color = color;
            var rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = size;

            var labelGo = new GameObject("Label", typeof(RectTransform));
            labelGo.transform.SetParent(go.transform);
            var lrt = labelGo.GetComponent<RectTransform>();
            lrt.anchorMin = Vector2.zero; lrt.anchorMax = Vector2.one;
            lrt.offsetMin = Vector2.zero; lrt.offsetMax = Vector2.zero;
            var tmp = labelGo.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;

            return go.GetComponent<Button>();
        }
    }
}
