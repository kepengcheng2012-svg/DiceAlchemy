using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DiceAlchemy.Core;
using DiceAlchemy.Data;

namespace DiceAlchemy.UI
{
    /// <summary>
    /// 手牌区 —— 最多8张，点击选中
    /// </summary>
    public class HandDisplay : MonoBehaviour
    {
        [Header("预制体")]
        public GameObject cardPrefab;
        public Transform handContainer;

        CardSlot[] slots;
        DeckManager dm;
        public int SelectedIndex => dm?.SelectedIndex ?? -1;
        public bool HasSelected => SelectedIndex >= 0;

        void Start()
        {
            slots = new CardSlot[DeckManager.HandSize];
            for (int i = 0; i < DeckManager.HandSize; i++)
            {
                var go = Instantiate(cardPrefab, handContainer);
                slots[i] = go.GetComponent<CardSlot>();
                if (slots[i] == null) slots[i] = go.AddComponent<CardSlot>();
                int idx = i;
                slots[i].button.onClick.AddListener(() => OnCardClick(idx));
                go.SetActive(false);
            }
        }

        public void Refresh(DeckManager deckMgr)
        {
            dm = deckMgr;
            for (int i = 0; i < slots.Length; i++)
            {
                bool active = i < dm.Hand.Count;
                slots[i].gameObject.SetActive(active);
                if (!active) continue;

                var def = CardData.GetDefinition(dm.Hand[i]);
                if (def != null)
                {
                    slots[i].SetCard(def.Name, def.Cost, def.Type, def.Rarity);
                }
                slots[i].SetSelected(i == dm.SelectedIndex);
                slots[i].SetInteractable(true);
            }
        }

        void OnCardClick(int index)
        {
            dm?.SelectCard(index);
            Refresh(dm);
        }

        public void SetInteractable(bool val)
        {
            if (slots != null)
                foreach (var s in slots)
                    if (s != null) s.SetInteractable(val);
        }
    }

    /// <summary>
    /// 单张手牌的槽位组件
    /// </summary>
    public class CardSlot : MonoBehaviour
    {
        public TMP_Text nameText;
        public TMP_Text costText;
        public Image rarityBorder;
        public GameObject selectedBorder;
        public Button button;

        public Color[] rarityColors = {
            new Color(0.5f,0.5f,0.5f),  // Common - grey
            new Color(0.3f,0.7f,0.3f),  // Uncommon - green
            new Color(0.2f,0.4f,0.9f),  // Rare - blue
            new Color(0.7f,0.2f,0.9f),  // Epic - purple
            new Color(1f,0.7f,0f),      // Legendary - gold
        };

        public void SetCard(string name, int cost, CardType type, CardRarity rarity)
        {
            nameText.text = name;
            costText.text = cost > 0 ? $"💰{cost}" : "";
            rarityBorder.color = rarityColors[(int)rarity];
        }

        public void SetSelected(bool b) => selectedBorder?.SetActive(b);
        public void SetInteractable(bool b) => button.interactable = b;
    }
}
