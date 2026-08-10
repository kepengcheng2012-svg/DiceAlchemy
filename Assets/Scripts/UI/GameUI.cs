using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace DiceAlchemy.UI
{
    /// <summary>
    /// 主战斗界面 — 监听 GameManager 状态机，驱动所有 UI 子组件
    /// </summary>
    public class GameUI : MonoBehaviour
    {
        [Header("子组件")]
        public DiceDisplay diceDisplay;
        public HandDisplay handDisplay;
        public ScoreDisplay scoreDisplay;
        public EnergyBar energyBar;

        [Header("按钮")]
        public Button rollButton;
        public Button playCardButton;
        public Button endRoundButton;
        public TMP_Text rollButtonLabel;

        [Header("面板")]
        public GameObject shopPanel;
        public GameObject gachaPanel;
        public GameObject collectionPanel;
        public GameObject challengeSelectPanel;
        public GameObject iapShopPanel;
        public GameObject titleScreen;
        public GameObject losePanel;
        public GameObject winPanel;

        GameManager gm;

        void Start()
        {
            gm = GameManager.Instance;
            if (gm == null) { Debug.LogError("GameManager not found"); return; }

            gm.OnPhaseChanged += OnPhaseChanged;
            gm.OnScoreChanged += OnScoreChanged;
            gm.OnDiceRolled += OnDiceRolled;

            rollButton.onClick.AddListener(() => gm.RerollUnlocked());
            playCardButton.onClick.AddListener(() => gm.PlaySelectedCard());
            endRoundButton.onClick.AddListener(() => gm.EndRound());

            // 初始显示标题
            RefreshButtons(GamePhase.Idle);
        }

        void OnDestroy()
        {
            if (gm != null)
            {
                gm.OnPhaseChanged -= OnPhaseChanged;
                gm.OnScoreChanged -= OnScoreChanged;
                gm.OnDiceRolled -= OnDiceRolled;
            }
        }

        void OnDiceRolled()
        {
            diceDisplay?.Refresh(gm.diceManager);
            handDisplay?.Refresh(gm.deckManager);
        }

        void OnScoreChanged(int score)
        {
            scoreDisplay?.Refresh(gm.challengeManager, score);
        }

        void OnPhaseChanged(GamePhase phase)
        {
            RefreshButtons(phase);

            switch (phase)
            {
                case GamePhase.Idle:
                    break;
                case GamePhase.RollDice:
                    diceDisplay?.SetInteractable(true);
                    handDisplay?.SetInteractable(true);
                    rollButtonLabel.text = gm.challengeManager.PlayoutsLeft > 0 ? "重掷" : "掷骰";
                    break;
                case GamePhase.SelectCard:
                    rollButtonLabel.text = "重掷";
                    break;
                case GamePhase.ExecuteCard:
                    diceDisplay?.SetInteractable(false);
                    handDisplay?.SetInteractable(false);
                    diceDisplay?.ClearSelection();
                    break;
                case GamePhase.Evaluate:
                    break;
                case GamePhase.Shop:
                    shopPanel?.SetActive(true);
                    break;
                case GamePhase.Win:
                    winPanel?.SetActive(true);
                    break;
                case GamePhase.Lose:
                    losePanel?.SetActive(true);
                    break;
            }
        }

        void RefreshButtons(GamePhase phase)
        {
            bool pick = phase == GamePhase.RollDice || phase == GamePhase.SelectCard;
            rollButton.interactable = pick && gm != null && gm.challengeManager.PlayoutsLeft > 0;
            playCardButton.interactable = pick;
            endRoundButton.interactable = pick;
        }

        // ========== 面板切换 ==========

        public void ShowTitle() => titleScreen?.SetActive(true);
        public void HideTitle()
        {
            titleScreen?.SetActive(false);
            losePanel?.SetActive(false);
            winPanel?.SetActive(false);
            shopPanel?.SetActive(false);
            gm.StartNewGame();
        }

        public void ShowGacha() => gachaPanel?.SetActive(true);
        public void HideGacha() => gachaPanel?.SetActive(false);
        public void ShowCollection() => collectionPanel?.SetActive(true);
        public void HideCollection() => collectionPanel?.SetActive(false);
        public void ShowIAPShop() => iapShopPanel?.SetActive(true);
        public void HideIAPShop() => iapShopPanel?.SetActive(false);
        public void ShowChallengeSelect() => challengeSelectPanel?.SetActive(true);
        public void HideChallengeSelect() => challengeSelectPanel?.SetActive(false);
    }
}
