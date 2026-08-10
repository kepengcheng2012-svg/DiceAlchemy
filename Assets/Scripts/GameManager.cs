using UnityEngine;
using DiceAlchemy.Data;
using DiceAlchemy.Core;

namespace DiceAlchemy
{
    public enum GamePhase
    {
        Idle, RollDice, SelectCard, ExecuteCard, Evaluate, Shop, Win, Lose
    }

    /// <summary>
    /// 游戏主状态机 —— 单例驱动全局流程
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public DiceManager diceManager;
        public DeckManager deckManager;
        public ScoreManager scoreManager;
        public CardExecutor cardExecutor;
        public ChallengeManager challengeManager;

        public GameData gameData;

        public GamePhase Phase { get; private set; }
        public int CurrentScore { get; private set; }
        public int PlayedCardsThisRound { get; private set; }

        public System.Action<GamePhase> OnPhaseChanged;
        public System.Action<int> OnScoreChanged;
        public System.Action OnDiceRolled;

        void Awake()
        {
            if (Instance != null) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            diceManager = new DiceManager();
            deckManager = new DeckManager();
            scoreManager = new ScoreManager();
            cardExecutor = new CardExecutor();

            LoadGameData();
        }

        void Start()
        {
            challengeManager = new ChallengeManager();
            StartNewGame();
        }

        // ========== 公共入口 ==========

        public void StartNewGame()
        {
            gameData.RecoverEnergy();
            if (gameData.energy <= 0) { Debug.Log("体力不足"); return; }

            gameData.energy--;
            gameData.todayGamesPlayed++;
            SaveGameData();

            challengeManager = new ChallengeManager();
            deckManager.SetCollection(gameData.collection);
            deckManager.ResetForNewGame();
            CurrentScore = 0;
            PlayedCardsThisRound = 0;
            OnScoreChanged?.Invoke(CurrentScore);

            StartAnte();
        }

        void StartAnte()
        {
            challengeManager.ResetAnte();
            StartRound();
        }

        void StartRound()
        {
            diceManager.RollAll();
            deckManager.DrawToHand();
            PlayedCardsThisRound = 0;
            SetPhase(GamePhase.RollDice);
            OnDiceRolled?.Invoke();
        }

        // ========== 玩家操作 ==========

        public void SelectDie(int index) => diceManager.ToggleSelect(index);
        public void LockDie(int index) => diceManager.ToggleLock(index);
        public void SelectCard(int handIndex) => deckManager.SelectCard(handIndex);

        public void RerollUnlocked()
        {
            if (challengeManager.PlayoutsLeft <= 0) return;
            deckManager.DiscardHand();
            deckManager.DrawToHand();
            diceManager.RollUnlocked();
            challengeManager.PlayoutsLeft--;
            PlayedCardsThisRound = 0;
            diceManager.ClearSelection();
            SetPhase(GamePhase.RollDice);
            OnDiceRolled?.Invoke();
        }

        public void PlaySelectedCard()
        {
            if (deckManager.SelectedIndex < 0) return;
            if (challengeManager.PlayoutsLeft <= 0) return;

            int[] targets = diceManager.GetSelectedIndices();
            if (targets.Length == 0) return;

            string cardId = deckManager.Hand[deckManager.SelectedIndex];
            var def = CardData.GetDefinition(cardId);
            if (def == null) return;

            // Mod/Special 卡需要选中骰子目标
            if (def.Type == CardType.Mod && targets.Length < 1) return;

            bool success = cardExecutor.Execute(cardId, targets, this);
            if (!success) return;

            deckManager.RemoveSelectedCard();
            challengeManager.PlayoutsLeft--;
            PlayedCardsThisRound++;

            // 重新计分
            scoreManager.Reset();
            CurrentScore = scoreManager.CalculateScore(diceManager.DiceValues);
            OnScoreChanged?.Invoke(CurrentScore);

            if (challengeManager.IsTargetReached(CurrentScore))
            {
                OnRoundClear();
            }
            else
            {
                diceManager.ClearSelection();
                SetPhase(GamePhase.RollDice);
            }
        }

        public void EndRound()
        {
            scoreManager.Reset();
            CurrentScore = scoreManager.CalculateScore(diceManager.DiceValues);
            OnScoreChanged?.Invoke(CurrentScore);

            if (challengeManager.IsTargetReached(CurrentScore))
            {
                OnRoundClear();
            }
            else
            {
                if (challengeManager.PlayoutsLeft <= 0)
                {
                    if (!challengeManager.NextRound())
                        OnLose();
                    else
                        StartRound();
                }
                else
                {
                    // 还有出牌机会，强制下一轮
                    if (!challengeManager.NextRound())
                        OnLose();
                    else
                        StartRound();
                }
            }
        }

        // ========== 内部流程 ==========

        void OnRoundClear()
        {
            if (challengeManager.IsLastRound)
            {
                SetPhase(GamePhase.Shop);
            }
        }

        public void OnShopComplete()
        {
            int reward = challengeManager.GoldReward;
            if (challengeManager.NextAnte())
            {
                gameData.gold += reward;
                SaveGameData();
                StartAnte();
            }
            else
            {
                gameData.gold += reward;
                SaveGameData();
                SetPhase(GamePhase.Win);
            }
        }

        void OnLose()
        {
            SetPhase(GamePhase.Lose);
            gameData.gold += 1;
            SaveGameData();
        }

        // ========== 广告 ==========

        public void WatchAdForExtraPlay()
        {
            if (gameData.todayAdsWatched >= GameData.DailyAdLimit) return;
            AdManager.Instance?.ShowAd();
        }

        public void OnAdCompleted()
        {
            challengeManager.PlayoutsLeft++;
        }

        // ========== 工具 ==========

        void SetPhase(GamePhase phase)
        {
            Phase = phase;
            OnPhaseChanged?.Invoke(phase);
        }

        void LoadGameData()
        {
            var json = PlayerPrefs.GetString("DiceAlchemy_Save", "");
            gameData = string.IsNullOrEmpty(json) ? GameData.Default : JsonUtility.FromJson<GameData>(json);
        }

        public void SaveGameData()
        {
            PlayerPrefs.SetString("DiceAlchemy_Save", JsonUtility.ToJson(gameData));
            PlayerPrefs.Save();
        }
    }
}
