using System.Collections.Generic;
using DiceAlchemy.Data;
using UnityEngine;

namespace DiceAlchemy
{
    /// <summary>
    /// 商店系统 —— 通关后随机3选1，消耗品购买，抽卡
    /// </summary>
    public class ShopManager : MonoBehaviour
    {
        public static ShopManager Instance { get; private set; }

        [Header("消耗品")]
        public int rerollShopCost = 2;    // 刷新商店 2钻石
        public int energyPotionCost = 3;  // 体力药 3钻石

        public CardDef[] CurrentSelection { get; private set; }  // 通关奖励 3选1
        public bool CanPickFree { get; set; }                     // true=免费选1张

        void Awake()
        {
            if (Instance != null) { Destroy(gameObject); return; }
            Instance = this;
        }

        /// <summary>
        /// 打开通关奖励商店 —— 3张卡免费选1
        /// </summary>
        public void OpenAnteRewardShop()
        {
            CurrentSelection = CardData.GetShopSelection(3);
            CanPickFree = true;
        }

        /// <summary>
        /// 玩家选择第 index 张（0-2），加入收集
        /// </summary>
        public bool PickCard(int index)
        {
            if (CurrentSelection == null || index < 0 || index >= CurrentSelection.Length) return false;
            if (!CanPickFree) return false;

            var card = CurrentSelection[index];
            var gm = GameManager.Instance;
            gm.deckManager.AddToCollection(card.Id);
            gm.SaveGameData();
            CurrentSelection = null;
            CanPickFree = false;
            return true;
        }

        /// <summary>
        /// 花费钻石刷新商店选项
        /// </summary>
        public bool RerollShop()
        {
            var gm = GameManager.Instance;
            if (gm.gameData.diamond < rerollShopCost) return false;
            gm.gameData.diamond -= rerollShopCost;
            CurrentSelection = CardData.GetShopSelection(3);
            gm.SaveGameData();
            return true;
        }

        // ---- 消耗品 ----

        /// <summary>购买体力药水</summary>
        public bool BuyEnergyPotion()
        {
            var gm = GameManager.Instance;
            if (gm.gameData.diamond < energyPotionCost) return false;
            gm.gameData.diamond -= energyPotionCost;
            gm.gameData.energy = System.Math.Min(gm.gameData.energy + 3, gm.gameData.energyMax);
            gm.SaveGameData();
            return true;
        }

        /// <summary>月卡：每天领2钻石</summary>
        public bool ClaimMonthlyPass()
        {
            var gd = GameManager.Instance.gameData;
            if (!gd.monthlyPass || gd.monthlyPassExpire < System.DateTime.UtcNow) return false;
            gd.diamond += 2;
            GameManager.Instance.SaveGameData();
            return true;
        }
    }
}
