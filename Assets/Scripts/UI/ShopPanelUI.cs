using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DiceAlchemy.Data;

namespace DiceAlchemy.UI
{
    /// <summary>
    /// 通关商店面板 —— 3选1
    /// </summary>
    public class ShopPanelUI : MonoBehaviour
    {
        public GameObject cardOptionPrefab;
        public Transform[] optionSlots;      // 3个槽位
        public TMP_Text titleText;
        public TMP_Text goldText;
        public Button rerollButton;
        public TMP_Text rerollCostText;
        public Button confirmButton;
        public GameObject panelRoot;

        ShopManager shop;
        GameUI gameUI;

        void Start()
        {
            shop = ShopManager.Instance;
            gameUI = FindObjectOfType<GameUI>();
            panelRoot.SetActive(false);
            rerollButton?.onClick.AddListener(OnReroll);
            rerollCostText.text = $"{shop.rerollShopCost}💎";
        }

        void OnEnable()
        {
            shop.OpenAnteRewardShop();
            Refresh();
        }

        void Refresh()
        {
            titleText.text = $"通关! 选1张卡";
            goldText.text = $"💰 {GameManager.Instance.gameData.gold:N0}";
            rerollCostText.text = $"{shop.rerollShopCost}💎";

            for (int i = 0; i < optionSlots.Length; i++)
            {
                var slot = optionSlots[i];
                foreach (Transform t in slot) Destroy(t.gameObject);

                if (shop.CurrentSelection != null && i < shop.CurrentSelection.Length)
                {
                    var card = shop.CurrentSelection[i];
                    var go = Instantiate(cardOptionPrefab, slot);
                    var cardSlot = go.GetComponent<CardSlot>();
                    if (cardSlot == null) cardSlot = go.AddComponent<CardSlot>();
                    cardSlot.SetCard(card.Name, card.Cost, card.Type, card.Rarity);
                    int idx = i;
                    go.GetComponent<Button>()?.onClick.AddListener(() => OnPickCard(idx));
                }
            }
        }

        void OnPickCard(int index)
        {
            if (shop.PickCard(index))
            {
                panelRoot.SetActive(false);
                var gm = GameManager.Instance;
                gm.OnShopComplete();
                gameUI?.HideTitle(); // 回到游戏
            }
        }

        void OnReroll()
        {
            if (shop.RerollShop())
                Refresh();
        }
    }
}
