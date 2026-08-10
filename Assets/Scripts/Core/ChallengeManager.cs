using System.Collections.Generic;
using DiceAlchemy.Data;

namespace DiceAlchemy.Core
{
    /// <summary>
    /// 关卡管理器 —— 8关递增目标
    /// </summary>
    public class ChallengeManager
    {
        public const int TotalAntes = 8;
        public const int RoundsPerAnte = 3;

        public int CurrentAnte { get; private set; }
        public int CurrentRound { get; private set; }
        public int[] Targets { get; private set; }      // 当前关每轮目标
        public int PlayoutsLeft { get; set; }           // 剩余出牌次数

        // 所有关卡的配置表
        // 数值平衡: balance_sim.py v9, 5000局 → 通关率3.1%, 平均通关5.19/8
        public static readonly int[][] AllTargets = {
            new[] { 35,    60,    90   },   // Ante 1
            new[] { 115,   150,   195  },   // Ante 2
            new[] { 245,   320,   410  },   // Ante 3
            new[] { 520,   670,   850  },   // Ante 4
            new[] { 1050,  1350,  1750 },   // Ante 5
            new[] { 2000,  2600,  3300 },   // Ante 6
            new[] { 4000,  5200,  6800 },   // Ante 7
            new[] { 8800,  11800, 15200},   // Ante 8
        };

        public static readonly int[] GoldRewards = { 3, 3, 4, 4, 5, 5, 7, 10 };

        public ChallengeManager()
        {
            CurrentAnte = 0;
            ResetAnte();
        }

        /// <summary>
        /// 进入新关，重置3轮+出牌次数
        /// </summary>
        public void ResetAnte()
        {
            CurrentRound = 0;
            Targets = (int[])AllTargets[CurrentAnte].Clone();
            PlayoutsLeft = 3;
        }

        /// <summary>
        /// 进入下一轮（出牌次数用完时自动调用）
        /// </summary>
        public bool NextRound()
        {
            CurrentRound++;
            if (CurrentRound >= RoundsPerAnte) return false; // 所有轮次用完
            PlayoutsLeft = 3;
            return true;
        }

        /// <summary>
        /// 通关成功 —— 进下一关
        /// </summary>
        public bool NextAnte()
        {
            CurrentAnte++;
            if (CurrentAnte >= TotalAntes)
            {
                CurrentAnte = TotalAntes - 1;
                return false; // 全部通关
            }
            ResetAnte();
            return true;
        }

        /// <summary>
        /// 当前轮目标分
        /// </summary>
        public int CurrentTarget => Targets[CurrentRound];

        /// <summary>
        /// 判断是否达标
        /// </summary>
        public bool IsTargetReached(int score) => score >= CurrentTarget;

        /// <summary>
        /// 通关奖励
        /// </summary>
        public int GoldReward => GoldRewards[CurrentAnte];

        /// <summary>
        /// 是否最后一轮
        /// </summary>
        public bool IsLastRound => CurrentRound >= RoundsPerAnte - 1;

        /// <summary>
        /// 是否最后一关
        /// </summary>
        public bool IsLastAnte => CurrentAnte >= TotalAntes - 1;
    }
}
