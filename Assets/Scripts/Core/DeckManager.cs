using System.Collections.Generic;
using DiceAlchemy.Data;
using Random = System.Random;

namespace DiceAlchemy.Core
{
    /// <summary>
    /// 牌库系统 V2 —— 手牌/牌库/弃牌堆，支持选择
    /// </summary>
    public class DeckManager
    {
        public const int HandSize = 8;
        public const int MaxCopies = 3;
        public const int DuplicateGold = 10;

        public List<string> Hand { get; private set; }  // 手牌 cardId
        public int SelectedIndex { get; private set; } = -1;
        public string SelectedCard => SelectedIndex >= 0 && SelectedIndex < Hand.Count ? Hand[SelectedIndex] : null;

        private List<string> _deck;
        private List<string> _discard;
        private Dictionary<string, int> _collection;
        private Random _rng = new Random();

        public DeckManager()
        {
            _deck = new List<string>();
            _discard = new List<string>();
            Hand = new List<string>();
            _collection = new Dictionary<string, int>();
        }

        public void ResetForNewGame()
        {
            _deck.Clear();
            _discard.Clear();
            Hand.Clear();
            SelectedIndex = -1;
            // 基础牌库
            _deck.AddRange(new[] { "add1", "add1", "add1", "add2", "add2", "mul2", "mul2", "reroll", "reroll", "pair_bonus" });
            // 收集牌
            foreach (var kv in _collection)
                for (int i = 0; i < System.Math.Min(kv.Value, MaxCopies); i++)
                    _deck.Add(kv.Key);
            Shuffle();
        }

        public void Shuffle()
        {
            for (int i = _deck.Count - 1; i > 0; i--)
            {
                int j = _rng.Next(0, i + 1);
                (_deck[i], _deck[j]) = (_deck[j], _deck[i]);
            }
        }

        string DrawOne()
        {
            if (_deck.Count == 0)
            {
                if (_discard.Count == 0) return null;
                _deck.AddRange(_discard);
                _discard.Clear();
                Shuffle();
            }
            var c = _deck[_deck.Count - 1];
            _deck.RemoveAt(_deck.Count - 1);
            return c;
        }

        public void DrawToHand()
        {
            while (Hand.Count < HandSize)
            {
                var c = DrawOne();
                if (c == null) break;
                Hand.Add(c);
            }
        }

        public void DiscardHand()
        {
            _discard.AddRange(Hand);
            Hand.Clear();
            SelectedIndex = -1;
        }

        public void SelectCard(int handIndex)
        {
            if (handIndex >= 0 && handIndex < Hand.Count)
                SelectedIndex = (SelectedIndex == handIndex) ? -1 : handIndex;
        }

        /// <summary>移除选中的手牌 → 弃牌堆</summary>
        public void RemoveSelectedCard()
        {
            if (SelectedIndex < 0 || SelectedIndex >= Hand.Count) return;
            string cardId = Hand[SelectedIndex];
            _discard.Add(cardId);
            Hand.RemoveAt(SelectedIndex);
            SelectedIndex = -1;
        }

        /// <summary>打出任意手牌 → 弃牌堆（不依赖选中）</summary>
        public void PlayCard(int handIndex)
        {
            if (handIndex < 0 || handIndex >= Hand.Count) return;
            _discard.Add(Hand[handIndex]);
            Hand.RemoveAt(handIndex);
            if (SelectedIndex == handIndex) SelectedIndex = -1;
        }

        // ---- 收集 ----

        public void AddToCollection(string cardId)
        {
            _collection.TryGetValue(cardId, out int c);
            _collection[cardId] = c + 1;
        }

        public int ConsolidateCollection()
        {
            int total = 0;
            var keys = new List<string>(_collection.Keys);
            foreach (var k in keys)
            {
                if (_collection[k] > MaxCopies)
                {
                    int extra = _collection[k] - MaxCopies;
                    _collection[k] = MaxCopies;
                    total += extra * DuplicateGold;
                }
            }
            return total;
        }

        public Dictionary<string, int> GetCollection() => _collection;
        public void SetCollection(Dictionary<string, int> c) { _collection = c ?? new Dictionary<string, int>(); }
    }
}
