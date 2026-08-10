using System.Collections.Generic;
using DiceAlchemy.Data;

namespace DiceAlchemy.Core
{
    /// <summary>
    /// 卡牌执行器 V2 —— 统一 Execute() 入口
    /// </summary>
    public class CardExecutor
    {
        public bool Execute(string cardId, int[] targetIndices, DiceAlchemy.GameManager gm)
        {
            var def = CardData.GetDefinition(cardId);
            if (def == null) return false;

            var dice = gm.diceManager;
            var deck = gm.deckManager;
            int goldGain = 0;
            int cardsPlayed = gm.PlayedCardsThisRound;
            string log = "";

            switch (def.Type)
            {
                case CardType.Mod:
                {
                    if (targetIndices.Length < 1) return false;
                    int idx = targetIndices[0];
                    bool ok = ExecuteMod(def, dice, idx);
                    if (!ok) return false;
                    break;
                }
                case CardType.Mult:
                {
                    var (trig, mult, bonus, label) = EvaluateMult(def, dice.GetValidValues(), cardsPlayed);
                    if (!trig && def.EffectType != CardEffectType.CatalystMult) return false;
                    // 倍率效果不直接改骰子——计分时由 ScoreManager 评估
                    break;
                }
                case CardType.Special:
                {
                    var (ok, msg, gold) = ExecuteSpecial(def, dice);
                    if (!ok) return false;
                    goldGain = gold;
                    break;
                }
            }

            // 消耗金币
            if (def.Cost > 0)
            {
                if (gm.gameData.gold < def.Cost) return false;
                gm.gameData.gold -= def.Cost;
            }

            // 金币奖励
            if (goldGain > 0)
            {
                gm.gameData.gold += goldGain;
            }

            if (def.EffectType == CardEffectType.TimeWarp)
                gm.challengeManager.PlayoutsLeft++;

            dice.ClearSelection();
            return true;
        }

        bool ExecuteMod(CardDef def, DiceManager diceMgr, int idx)
        {
            int val = diceMgr.Dice[idx];

            switch (def.EffectType)
            {
                case CardEffectType.AddValue:
                    diceMgr.AddValue(idx, def.Value); break;
                case CardEffectType.MulValue:
                    diceMgr.MulValue(idx, def.Value); break;
                case CardEffectType.Balance:
                    if (val <= 3) diceMgr.AddValue(idx, def.Value); else return false; break;
                case CardEffectType.Crit:
                    if (val == 6) diceMgr.AddValue(idx, def.Value); else return false; break;
                case CardEffectType.Reroll:
                    diceMgr.SetValue(idx, diceMgr.RollOne()); break;
                case CardEffectType.GoldenTouch:
                    diceMgr.SetValue(idx, 6); break;
                case CardEffectType.Copy:
                    return diceMgr.Copy(idx);
                case CardEffectType.Split:
                    return diceMgr.Split(idx);
                case CardEffectType.Giant:
                    diceMgr.AddValue(idx, 8); break;
                case CardEffectType.LuckBomb:
                    diceMgr.SetValue(idx, diceMgr.RollBomb()); break;
                case CardEffectType.Snipe:
                    if (val == 1) diceMgr.AddValue(idx, def.Value); else return false; break;
                default: return false;
            }
            return true;
        }

        (bool triggered, int multiplier, int bonus, string label) EvaluateMult(
            CardDef def, List<int> dice, int cardsPlayed)
        {
            if (def.EffectType == CardEffectType.CatalystMult)
                return (true, 1, cardsPlayed * def.Value, $"催化剂 +{cardsPlayed * def.Value}");
            var (m, b, l) = ScoreCalculator.EvaluateMultiplier(dice, def.EffectType, def.Value);
            bool trig = m > 1 || b > 0;
            return (trig, m, b, l);
        }

        (bool success, string log, int gold) ExecuteSpecial(CardDef def, DiceManager diceMgr)
        {
            switch (def.EffectType)
            {
                case CardEffectType.ExtraDice:
                    diceMgr.AddDice(); return (true, "", 0);
                case CardEffectType.AllPlus:
                    diceMgr.AllPlus(def.Value); return (true, "", 0);
                case CardEffectType.GoldGain:
                    return (true, "", def.Value);
                case CardEffectType.TimeWarp:
                    return (true, "", 0);
                case CardEffectType.DoubleDice:
                    diceMgr.AddDice(); diceMgr.AddDice(); return (true, "", 0);
                default: return (false, "", 0);
            }
        }
    }
}
