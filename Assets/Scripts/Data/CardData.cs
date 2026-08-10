using System.Collections.Generic;

namespace DiceAlchemy.Data
{
    public enum CardEffectType
    {
        AddValue, MulValue, Balance, Crit, Reroll, GoldenTouch, Copy, Split, Giant, LuckBomb, Snipe,
        PairMult, ThreeMult, StraightMult, EvenMult, OddMult, FullHouseMult, CatalystMult, AllMul, ChainMult,
        ExtraDice, AllPlus, GoldGain, TimeWarp, DoubleDice,
    }

    public enum CardType { Mod, Mult, Special }
    public enum CardRarity { Common = 0, Uncommon = 1, Rare = 2, Epic = 3, Legendary = 4 }

    /// <summary>
    /// 卡牌静态定义 —— 纯数据，无 MonoBehavior
    /// </summary>
    public class CardDef
    {
        public string Id;
        public string Name;
        public CardType Type;
        public CardRarity Rarity;
        public CardEffectType EffectType;
        public int Value;
        public int Cost;
        public string Icon;
    }

    /// <summary>
    /// 所有卡牌的静态表 + 查询
    /// </summary>
    public static class CardData
    {
        public static readonly List<CardDef> AllCards = new()
        {
            // ===== 改值卡 (Mod) =====
            new() { Id="add1",    Name="+1",            Type=CardType.Mod, Rarity=CardRarity.Common,    EffectType=CardEffectType.AddValue,    Value=1,  Cost=0,  Icon="➕"  },
            new() { Id="add2",    Name="+2",            Type=CardType.Mod, Rarity=CardRarity.Common,    EffectType=CardEffectType.AddValue,    Value=2,  Cost=0,  Icon="➕"  },
            new() { Id="add3",    Name="+3",            Type=CardType.Mod, Rarity=CardRarity.Uncommon,  EffectType=CardEffectType.AddValue,    Value=3,  Cost=1,  Icon="➕"  },
            new() { Id="mul2",    Name="×2",            Type=CardType.Mod, Rarity=CardRarity.Uncommon,  EffectType=CardEffectType.MulValue,    Value=2,  Cost=1,  Icon="✖️"  },
            new() { Id="mul3",    Name="×3",            Type=CardType.Mod, Rarity=CardRarity.Rare,      EffectType=CardEffectType.MulValue,    Value=3,  Cost=2,  Icon="✖️"  },
            new() { Id="reroll",  Name="重掷",           Type=CardType.Mod, Rarity=CardRarity.Common,    EffectType=CardEffectType.Reroll,      Value=0,  Cost=0,  Icon="🎲"  },
            new() { Id="golden",  Name="点金",           Type=CardType.Mod, Rarity=CardRarity.Uncommon,  EffectType=CardEffectType.GoldenTouch, Value=0,  Cost=2,  Icon="👑"  },
            new() { Id="crit",    Name="暴击 +4",        Type=CardType.Mod, Rarity=CardRarity.Uncommon,  EffectType=CardEffectType.Crit,        Value=4,  Cost=1,  Icon="⚡"  },
            new() { Id="balance", Name="平衡 +3",        Type=CardType.Mod, Rarity=CardRarity.Common,    EffectType=CardEffectType.Balance,     Value=3,  Cost=0,  Icon="⚖️"  },
            new() { Id="giant",   Name="巨化 +8",        Type=CardType.Mod, Rarity=CardRarity.Rare,      EffectType=CardEffectType.Giant,       Value=8,  Cost=2,  Icon="🦖"  },
            new() { Id="luck",    Name="幸运炸弹",        Type=CardType.Mod, Rarity=CardRarity.Epic,      EffectType=CardEffectType.LuckBomb,    Value=0,  Cost=3,  Icon="💣"  },
            new() { Id="snipe",   Name="精准 +5",        Type=CardType.Mod, Rarity=CardRarity.Uncommon,  EffectType=CardEffectType.Snipe,       Value=5,  Cost=1,  Icon="🎯"  },
            new() { Id="copy",    Name="复制",           Type=CardType.Mod, Rarity=CardRarity.Rare,      EffectType=CardEffectType.Copy,        Value=0,  Cost=2,  Icon="📋"  },
            new() { Id="split",   Name="分裂",           Type=CardType.Mod, Rarity=CardRarity.Epic,      EffectType=CardEffectType.Split,       Value=0,  Cost=3,  Icon="✂️"  },
            // ===== 倍率卡 (Mult) =====
            new() { Id="pair",    Name="对子 ×2",        Type=CardType.Mult, Rarity=CardRarity.Common,    EffectType=CardEffectType.PairMult,    Value=10, Cost=0,  Icon="👥"  },
            new() { Id="three",   Name="三条 ×3",        Type=CardType.Mult, Rarity=CardRarity.Uncommon,  EffectType=CardEffectType.ThreeMult,   Value=0,  Cost=1,  Icon="3️⃣"  },
            new() { Id="straight",Name="顺子 ×4",        Type=CardType.Mult, Rarity=CardRarity.Rare,      EffectType=CardEffectType.StraightMult,Value=0,  Cost=2,  Icon="📏"  },
            new() { Id="even",    Name="全偶 ×5",        Type=CardType.Mult, Rarity=CardRarity.Uncommon,  EffectType=CardEffectType.EvenMult,    Value=0,  Cost=1,  Icon="2️⃣"  },
            new() { Id="odd",     Name="全奇 ×5",        Type=CardType.Mult, Rarity=CardRarity.Uncommon,  EffectType=CardEffectType.OddMult,     Value=0,  Cost=1,  Icon="1️⃣"  },
            new() { Id="fullhouse",Name="葫芦 ×8",       Type=CardType.Mult, Rarity=CardRarity.Epic,      EffectType=CardEffectType.FullHouseMult,Value=0, Cost=3,  Icon="🏠"  },
            new() { Id="catalyst",Name="催化剂",          Type=CardType.Mult, Rarity=CardRarity.Rare,      EffectType=CardEffectType.CatalystMult,Value=5, Cost=1,  Icon="🧪"  },
            new() { Id="allmul",  Name="×4",             Type=CardType.Mult, Rarity=CardRarity.Legendary, EffectType=CardEffectType.AllMul,       Value=4,  Cost=4,  Icon="💥"  },
            new() { Id="chain",   Name="链式反应",        Type=CardType.Mult, Rarity=CardRarity.Epic,      EffectType=CardEffectType.ChainMult,    Value=0,  Cost=2,  Icon="⛓️"  },
            // ===== 特殊卡 (Special) =====
            new() { Id="extra",   Name="额外骰子",        Type=CardType.Special, Rarity=CardRarity.Uncommon, EffectType=CardEffectType.ExtraDice, Value=0,  Cost=2,  Icon="➕🎲" },
            new() { Id="allplus1",Name="全体+1",          Type=CardType.Special, Rarity=CardRarity.Common,  EffectType=CardEffectType.AllPlus,   Value=1,  Cost=1,  Icon="🔺"  },
            new() { Id="allplus2",Name="全体+2",          Type=CardType.Special, Rarity=CardRarity.Rare,    EffectType=CardEffectType.AllPlus,   Value=2,  Cost=2,  Icon="🔺🔺" },
            new() { Id="goldcard",Name="金矿 +5",         Type=CardType.Special, Rarity=CardRarity.Uncommon, EffectType=CardEffectType.GoldGain,  Value=5,  Cost=0,  Icon="🪙"  },
            new() { Id="timewarp",Name="时空扭曲",        Type=CardType.Special, Rarity=CardRarity.Epic,    EffectType=CardEffectType.TimeWarp,  Value=0,  Cost=4,  Icon="⏰"  },
            new() { Id="double",  Name="双重骰",          Type=CardType.Special, Rarity=CardRarity.Legendary,EffectType=CardEffectType.DoubleDice,Value=0, Cost=5, Icon="🎲🎲" },
        };

        static Dictionary<string, CardDef> _lookup;
        static Dictionary<CardRarity, List<CardDef>> _byRarity;

        static CardData()
        {
            _lookup = new Dictionary<string, CardDef>();
            _byRarity = new Dictionary<CardRarity, List<CardDef>>();
            foreach (var c in AllCards)
            {
                _lookup[c.Id] = c;
                if (!_byRarity.ContainsKey(c.Rarity)) _byRarity[c.Rarity] = new List<CardDef>();
                _byRarity[c.Rarity].Add(c);
            }
        }

        public static CardDef GetDefinition(string id)
            => _lookup.TryGetValue(id, out var c) ? c : null;

        public static CardDef GetRandomCardByRarity(CardRarity r)
        {
            var pool = _byRarity.GetValueOrDefault(r, _byRarity[CardRarity.Common]);
            return pool[UnityEngine.Random.Range(0, pool.Count)];
        }

        /// <summary>商店随机选 3 张不重复的</summary>
        public static CardDef[] GetShopSelection(int count = 3)
        {
            var pool = new List<CardDef>(AllCards);
            var result = new CardDef[count];
            for (int i = 0; i < count && pool.Count > 0; i++)
            {
                int idx = UnityEngine.Random.Range(0, pool.Count);
                result[i] = pool[idx];
                pool.RemoveAt(idx);
            }
            return result;
        }
    }
}
