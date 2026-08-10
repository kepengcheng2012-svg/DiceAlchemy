using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DiceAlchemy.Data;

namespace DiceAlchemy.UI
{
    /// <summary>
    /// 广告按钮 —— 奖励提示 + 日限显示
    /// </summary>
    public class AdButtonUI : MonoBehaviour
    {
        public Button adButton;
        public TMP_Text adLabel;
        public GameObject adPanelRoot;
        public Button[] adOptions; // 0=额外出牌, 1=复活, 2=金币x3

        AdManager adMgr;
        GameManager gm;

        void Start()
        {
            adMgr = AdManager.Instance;
            gm = GameManager.Instance;

            if (adOptions.Length >= 3)
            {
                adOptions[0]?.onClick.AddListener(() => WatchAd(AdType.ExtraPlay));
                adOptions[1]?.onClick.AddListener(() => WatchAd(AdType.Revive));
                adOptions[2]?.onClick.AddListener(() => WatchAd(AdType.GoldBoost));
            }

            adButton?.onClick.AddListener(() => adPanelRoot?.SetActive(!adPanelRoot.activeSelf));
        }

        void OnEnable() => Refresh();

        void Refresh()
        {
            int left = GameData.DailyAdLimit - gm.gameData.todayAdsWatched;
            adLabel.text = $"📺 ×{Mathf.Max(0, left)}";

            bool available = left > 0;
            adButton.interactable = available;
            if (adOptions != null)
                foreach (var opt in adOptions)
                    opt.interactable = available;
        }

        void WatchAd(AdType type)
        {
            if (gm.gameData.todayAdsWatched >= GameData.DailyAdLimit) return;

            System.Action<AdManager.AdResult> handler = null;
            handler = result =>
            {
                adMgr.OnAdComplete -= handler;
                if (result == AdManager.AdResult.Completed)
                {
                    switch (type)
                    {
                        case AdType.ExtraPlay:
                            gm.challengeManager.PlayoutsLeft++;
                            break;
                        case AdType.Revive:
                            gm.challengeManager.PlayoutsLeft = 3;
                            break;
                        case AdType.GoldBoost:
                            gm.gameData.gold *= 3;
                            break;
                    }
                    gm.SaveGameData();
                }
                Refresh();
            };

            adMgr.OnAdComplete += handler;
            adMgr.ShowAd();
        }

        enum AdType { ExtraPlay, Revive, GoldBoost }
    }
}
