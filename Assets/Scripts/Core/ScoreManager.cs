using System.Collections.Generic;
using System.Linq;
using DiceAlchemy.Data;

namespace DiceAlchemy.Core
{
    /// <summary>
    /// 计分系统 V2 —— 最终分 = (chipBase + bonus) × mult
    /// </summary>
    public class ScoreManager
    {
        public int ChipBase { get; private set; }
        public int Additive { get; private set; }
        public int MultTotal { get; private set; } = 1;
        public int FinalScore { get; private set; }
        public List<string> ActiveLabels { get; private set; } = new();

        public int CalculateScore(int[] diceValues)
        {
            ChipBase = diceValues.Sum(d => d * 10);
            Additive = 0;
            MultTotal = 1;
            ActiveLabels.Clear();
            return GetFinalScore();
        }

        public void ApplyMultCard(CardEffectType effect, int value, int[] diceValues, int cardsPlayedThisRound)
        {
            var list = diceValues.ToList();
            var (m, b, l) = ScoreCalculator.EvaluateMultiplier(list, effect, value);
            if (m > 1) MultTotal *= m;
            if (b > 0) Additive += b;
            if (!string.IsNullOrEmpty(l)) ActiveLabels.Add(l);
        }

        public void ApplyCatalyst(int value, int cardsPlayedThisRound)
        {
            int bonus = cardsPlayedThisRound * value;
            if (bonus > 0) { Additive += bonus; ActiveLabels.Add($"催化剂 ×{cardsPlayedThisRound}=+{bonus}"); }
        }

        public int GetFinalScore()
        {
            FinalScore = (ChipBase + Additive) * MultTotal;
            return FinalScore;
        }

        public void Reset() { ChipBase = 0; Additive = 0; MultTotal = 1; FinalScore = 0; ActiveLabels.Clear(); }
    }

    /// <summary>
    /// 骰子组合检测 + 倍率计算
    /// </summary>
    public static class ScoreCalculator
    {
        public static (int multiplier, int bonus, string label) EvaluateMultiplier(
            List<int> dice, CardEffectType effect, int effectValue)
        {
            int m = 1, b = 0; string l = "";

            switch (effect)
            {
                case CardEffectType.PairMult:     { var p = CountPairs(dice); if (p > 0) { b = p * effectValue; m = 2; l = $"{p}对×{effectValue}"; } break; }
                case CardEffectType.ThreeMult:    if (HasNOfAKind(dice, 3)) { m = 3; l = "三条×3"; } break;
                case CardEffectType.StraightMult: if (IsStraight(dice)) { m = 4; l = "顺子×4"; } break;
                case CardEffectType.EvenMult:     if (dice.Count > 0 && dice.All(d => d % 2 == 0)) { m = 5; l = "全偶×5"; } break;
                case CardEffectType.OddMult:      if (dice.Count > 0 && dice.All(d => d % 2 == 1)) { m = 5; l = "全奇×5"; } break;
                case CardEffectType.FullHouseMult:if (IsFullHouse(dice)) { m = 8; l = "葫芦×8"; } break;
                case CardEffectType.CatalystMult: b = effectValue; l = $"+{effectValue}"; break;
                case CardEffectType.AllMul:       m = effectValue; l = $"×{effectValue}"; break;
                case CardEffectType.ChainMult:    m = CountChain(dice); if (m > 1) l = $"链锁×{m}"; break;
            }
            return (m, b, l);
        }

        public static int CountPairs(List<int> dice) => dice.GroupBy(d => d).Sum(g => g.Count() / 2);
        public static bool HasNOfAKind(List<int> dice, int n) => dice.GroupBy(d => d).Any(g => g.Count() >= n);
        public static bool IsStraight(List<int> dice)
        {
            var s = dice.Distinct().OrderBy(d => d).ToList();
            if (s.Count < 5) return false;
            for (int i = 0; i <= s.Count - 5; i++)
            {
                bool ok = true;
                for (int j = 1; j < 5; j++) if (s[i + j] != s[i + j - 1] + 1) { ok = false; break; }
                if (ok) return true;
            }
            return false;
        }
        public static bool IsFullHouse(List<int> dice) { var c = dice.GroupBy(d => d).Select(g => g.Count()).ToList(); return c.Contains(3) && c.Contains(2); }
        public static int CountChain(List<int> dice) { int x = 1; for (int i = 1; i < dice.Count; i++) if (dice[i] == dice[i - 1]) x *= 2; return x; }
    }
}
