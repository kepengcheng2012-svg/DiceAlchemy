using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DiceAlchemy.Data;

namespace DiceAlchemy.UI
{
    /// <summary>
    /// 抽卡界面 —— 单抽/十连 + 结果展示
    /// </summary>
    public class GachaPanelUI : MonoBehaviour
    {
        [Header("按钮")]
        public Button singleButton;
        public TMP_Text singleCostText;
        public Button multiButton;
        public TMP_Text multiCostText;
        public Button closeButton;

        [Header("结果区")]
        public GameObject resultPanel;
        public Transform resultContainer;
        public GameObject resultCardPrefab;
        public TMP_Text pityText;

        [Header("动画")]
        public Animator resultsAnimator;

        GachaManager gacha;
        List<(CardDef, GachaManager.Rarity)> lastResults;

        void Start()
        {
            gacha = GachaManager.Instance;
            panelRoot.SetActive(false);

            singleButton.onClick.AddListener(OnSingle);
            multiButton.onClick.AddListener(OnMulti);
            closeButton.onClick.AddListener(() => panelRoot.SetActive(false));

            singleCostText.text = $"🪙{gacha.singleCostGold}";
            multiCostText.text = $"💎{gacha.multiCostDiamond}";

            gacha.OnCardDrawn += OnCardDrawn;
            gacha.OnGachaComplete += OnGachaComplete;
        }

        public GameObject panelRoot;

        void OnDestroy()
        {
            if (gacha != null)
            {
                gacha.OnCardDrawn -= OnCardDrawn;
                gacha.OnGachaComplete -= OnGachaComplete;
            }
        }

        void OnSingle()
        {
            lastResults = new();
            var gm = GameManager.Instance;
            if (gacha.SinglePull(gm.gameData))
            {
                gm.SaveGameData();
            }
        }

        void OnMulti()
        {
            lastResults = new();
            var gm = GameManager.Instance;
            if (gacha.MultiPull(gm.gameData))
            {
                gm.SaveGameData();
            }
        }

        void OnCardDrawn(CardDef card, GachaManager.Rarity rarity)
        {
            lastResults.Add((card, rarity));
        }

        void OnGachaComplete()
        {
            ShowResults();
        }

        void ShowResults()
        {
            resultPanel.SetActive(true);
            foreach (Transform t in resultContainer) Destroy(t.gameObject);

            for (int i = 0; i < lastResults.Count; i++)
            {
                var (card, rarity) = lastResults[i];
                var go = Instantiate(resultCardPrefab, resultContainer);
                var slot = go.GetComponent<CardSlot>();
                if (slot == null) slot = go.AddComponent<CardSlot>();
                slot.SetCard(card.Name, card.Cost, card.Type, (CardRarity)(int)rarity);

                // 新卡标记
                if (i == lastResults.Count - 1 && rarity >= GachaManager.Rarity.Epic)
                {
                    var glow = go.AddComponent<Image>();
                    glow.color = new Color(1, 0.8f, 0, 0.3f);
                }
            }

            resultsAnimator?.SetTrigger("Show");
            RefreshPity();
        }

        void RefreshPity()
        {
            int left = GachaManager.PityThreshold - gacha.pityCounter;
            pityText.text = $"保底: {left} 抽";
        }
    }
}
