using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DiceAlchemy.Data;

namespace DiceAlchemy.UI
{
    /// <summary>
    /// 卡牌图鉴面板
    /// </summary>
    public class CollectionPanelUI : MonoBehaviour
    {
        public GameObject panelRoot;
        public GameObject cardEntryPrefab;
        public Transform collectionGrid;
        public TMP_Text ownedCountText;
        public TMP_Text totalCountText;
        public TMP_Text goldText;
        public Button closeButton;

        void Start()
        {
            panelRoot.SetActive(false);
            closeButton?.onClick.AddListener(() => panelRoot.SetActive(false));
        }

        void OnEnable() => Refresh();

        void Refresh()
        {
            var col = GameManager.Instance.gameData.collection;
            int owned = 0, total = CardData.AllCards.Count;

            foreach (Transform t in collectionGrid) Destroy(t.gameObject);

            foreach (var card in CardData.AllCards)
            {
                var go = Instantiate(cardEntryPrefab, collectionGrid);
                var nameTxt = go.transform.Find("Name")?.GetComponent<TMP_Text>();
                var countTxt = go.transform.Find("Count")?.GetComponent<TMP_Text>();
                var bg = go.GetComponent<Image>();

                if (nameTxt) nameTxt.text = card.Name;
                int count = col.GetValueOrDefault(card.Id, 0);
                if (countTxt) countTxt.text = count > 0 ? $"{count}" : "—";
                if (countTxt) countTxt.color = count > 0 ? Color.white : Color.gray;
                if (bg) bg.color = count > 0 ? Color.white : new Color(0.3f, 0.3f, 0.3f);

                if (count > 0) owned++;
            }

            ownedCountText.text = $"已收集: {owned}/{total}";
            goldText.text = $"💰 {GameManager.Instance.gameData.gold:N0}";
        }
    }
}
