using System;
using System.Collections.Generic;
using System.IO;

namespace DiceAlchemy.Data
{
    /// <summary>
    /// 用户游戏数据（可持久化到 PlayerPrefs + JSON）
    /// </summary>
    [Serializable]
    public class GameData
    {
        // --- 货币 ---
        public int gold;               // 金币
        public int diamond;            // 钻石
        public int energy;             // 体力
        public DateTime energyLastTick; // 上次体力回复时间
        public int energyMax = 5;
        public int energyRecoverSec = 1800; // 30分

        // --- 进度 ---
        public int highestAnteCleared; // 最高通关

        // --- 收集 ---
        public Dictionary<string, int> collection; // cardId → 拥有数量

        // --- IAP ---
        public bool monthlyPass;       // 月卡
        public DateTime monthlyPassExpire;

        // --- 今日 ---
        public DateTime todayDate;
        public int todayGamesPlayed;
        public int todayAdsWatched;

        public const int DailyAdLimit = 5;

        // 工厂方法
        public static GameData Default => new()
        {
            gold = 1000,
            diamond = 50,
            energy = 5,
            energyLastTick = DateTime.UtcNow,
            collection = new Dictionary<string, int>(),
            highestAnteCleared = -1,
        };

        /// <summary>
        /// 恢复体力（离线上线时调用）
        /// </summary>
        public int RecoverEnergy()
        {
            var now = DateTime.UtcNow;
            var elapsed = now - energyLastTick;
            int recovered = (int)(elapsed.TotalSeconds / energyRecoverSec);
            if (recovered > 0)
            {
                energy = Math.Min(energy + recovered, energyMax);
                energyLastTick = now;
            }
            return recovered;
        }
    }
}
