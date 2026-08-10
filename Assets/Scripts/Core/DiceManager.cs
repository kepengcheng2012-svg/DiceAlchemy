using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = System.Random;

namespace DiceAlchemy.Core
{
    /// <summary>
    /// 骰子系统 V2 —— 统一接口，支持选中机制
    /// </summary>
    public class DiceManager
    {
        public const int DefaultDiceCount = 5;

        public List<int> Dice { get; private set; }          // 骰值 1~12
        public List<bool> Locked { get; private set; }       // 锁定
        public List<bool> Selected { get; private set; }     // 选中（供卡牌改值）
        public int[] DiceValues => Dice.ToArray();

        private Random _rng = new Random();

        public DiceManager() { Reset(); }

        public void Reset()
        {
            Dice = new List<int>();
            Locked = new List<bool>();
            Selected = new List<bool>();
        }

        public void InitRound(int count = DefaultDiceCount)
        {
            Dice.Clear();
            Locked.Clear();
            Selected.Clear();
            for (int i = 0; i < count; i++)
            {
                Dice.Add(RollOne());
                Locked.Add(false);
                Selected.Add(false);
            }
        }

        public int RollOne() => _rng.Next(1, 7);
        public int RollBomb() => _rng.Next(1, 13);

        // ---- 全局操作 ----

        public void RollAll()
        {
            InitRound(DefaultDiceCount);
        }

        public void RollUnlocked()
        {
            for (int i = 0; i < Dice.Count; i++)
            {
                if (!Locked[i])
                {
                    Dice[i] = RollOne();
                    Selected[i] = false;
                }
            }
        }

        // ---- 锁定 ----

        public void ToggleLock(int index)
        {
            if (index >= 0 && index < Locked.Count)
                Locked[index] = !Locked[index];
        }

        // ---- 选中 ----

        public void ToggleSelect(int index)
        {
            if (index >= 0 && index < Selected.Count)
            {
                Selected[index] = !Selected[index];
            }
        }

        public int[] GetSelectedIndices()
        {
            return Selected
                .Select((s, i) => new { s, i })
                .Where(x => x.s)
                .Select(x => x.i)
                .ToArray();
        }

        public void ClearSelection()
        {
            for (int i = 0; i < Selected.Count; i++) Selected[i] = false;
        }

        // ---- 改值 ----

        public void AddValue(int index, int delta)
        {
            if (index >= 0 && index < Dice.Count)
            {
                Dice[index] += delta;
                Selected[index] = false;
            }
        }

        public void MulValue(int index, int mul)
        {
            if (index >= 0 && index < Dice.Count)
            {
                Dice[index] *= mul;
                Selected[index] = false;
            }
        }

        public void SetValue(int index, int value)
        {
            if (index >= 0 && index < Dice.Count)
            {
                Dice[index] = value;
                Selected[index] = false;
            }
        }

        public void AllPlus(int delta)
        {
            for (int i = 0; i < Dice.Count; i++)
                Dice[i] += delta;
        }

        // ---- 复制 / 分裂 ----

        public bool Copy(int srcIndex)
        {
            if (srcIndex < 0 || srcIndex >= Dice.Count) return false;
            Dice.Add(Dice[srcIndex]);
            Locked.Add(false);
            Selected.Add(false);
            return true;
        }

        public bool Split(int srcIndex)
        {
            int val = Dice[srcIndex];
            if (val < 2) return false;
            int lo = val / 2;
            int hi = (val + 1) / 2;
            Dice[srcIndex] = hi;
            Dice.Add(lo);
            Locked.Add(false);
            Selected.Add(false);
            return true;
        }

        // ---- 扩展骰位 ----

        public int AddDice()
        {
            Dice.Add(RollOne());
            Locked.Add(false);
            Selected.Add(false);
            return Dice.Count - 1;
        }

        public void AddDiceValue(int val)
        {
            Dice.Add(val);
            Locked.Add(false);
            Selected.Add(false);
        }

        // ---- 查询 ----

        public List<int> GetValidValues()
        {
            return Dice.Where(d => d > 0).ToList();
        }

        public int CalcBaseScore()
        {
            return Dice.Sum(d => d * 10);
        }
    }
}
