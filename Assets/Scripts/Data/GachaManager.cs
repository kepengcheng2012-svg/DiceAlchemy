using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace DiceAlchemy.Data
{
    /// <summary>
    /// 抽卡系统 —— 单抽/十连，概率分层
    /// </summary>
    public class GachaManager : MonoBehaviour
    {
        public static GachaManager Instance { get; private set; }

        [Header("抽卡价格")]
        public int singleCostGold = 200;
        public int multiCostDiamond = 3;    // 十连消耗钻石
        public int multiBonus = 1;          // 十连多送1张

        // 概率配置：稀有度分层
        public enum Rarity { Common, Uncommon, Rare, Epic, Legendary }
        public static readonly float[] RarityChances = { 0.55f, 0.25f, 0.12f, 0.06f, 0.02f };

        // 保底计数
        public int pityCounter;
        public const int PityThreshold = 50; // 50抽保底史诗

        public event Action<CardDef, Rarity> OnCardDrawn;
        public event Action OnGachaComplete;

        void Awake()
        {
            if (Instance != null) { Destroy(gameObject); return; }
            Instance = this;
            pityCounter = 0;
        }

        /// <summary>
        /// 单抽（金币）
        /// </summary>
        public bool SinglePull(GameData gameData)
        {
            if (gameData.gold < singleCostGold) return false;
            gameData.gold -= singleCostGold;
            DrawOne();
            return true;
        }

        /// <summary>
        /// 十连（钻石）
        /// </summary>
        public bool MultiPull(GameData gameData)
        {
            if (gameData.diamond < multiCostDiamond) return false;
            gameData.diamond -= multiCostDiamond;

            for (int i = 0; i < 10 + multiBonus; i++)
                DrawOne();

            OnGachaComplete?.Invoke();
            return true;
        }

        void DrawOne()
        {
            pityCounter++;

            Rarity rarity = RollRarity();
            CardDef card = CardData.GetRandomCardByRarity((CardRarity)rarity);

            // 记录收集
            var gm = GameManager.Instance;
            if (gm != null)
            {
                string key = card.Id;
                if (!gm.gameData.collection.ContainsKey(key))
                    gm.gameData.collection[key] = 1;
                else
                    gm.gameData.collection[key]++;
                gm.SaveGameData();
            }

            OnCardDrawn?.Invoke(card, rarity);
            Debug.Log($"[Gacha] {rarity} → {card.Name}");
        }

        public Rarity RollRarity()
        {
            // 保底检查
            if (pityCounter >= PityThreshold)
            {
                pityCounter = 0;
                return Rarity.Epic;
            }

            float roll = Random.value;
            float cumulative = 0f;
            for (int i = 0; i < RarityChances.Length; i++)
            {
                cumulative += RarityChances[i];
                if (roll <= cumulative)
                {
                    if (i >= (int)Rarity.Epic) pityCounter = 0; // 出史诗/传说重置保底
                    return (Rarity)i;
                }
            }
            return Rarity.Common;
        }
    }
}
