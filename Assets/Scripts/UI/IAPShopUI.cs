using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace DiceAlchemy.UI
{
    /// <summary>
    /// IAP 商城界面
    /// </summary>
    public class IAPShopUI : MonoBehaviour
    {
        public GameObject panelRoot;
        public Button closeButton;

        [Header("钻石包")]
        public Button[] gemButtons;
        public TMP_Text[] gemPriceLabels;
        public TMP_Text[] gemAmountLabels;

        [Header("月卡")]
        public Button monthlyPassButton;
        public TMP_Text monthlyPassLabel;

        [Header("体力月卡")]
        public Button energyPassButton;
        public TMP_Text energyPassLabel;

        [Header("钻石余额")]
        public TMP_Text diamondText;

        IAPManager iap;

        string[] productIds = {
            IAPManager.ID_DIAMOND_SMALL,
            IAPManager.ID_DIAMOND_MEDIUM,
            IAPManager.ID_DIAMOND_LARGE,
            IAPManager.ID_DIAMOND_ULTRA,
        };

        void Start()
        {
            iap = IAPManager.Instance;
            panelRoot.SetActive(false);
            closeButton?.onClick.AddListener(() => panelRoot.SetActive(false));

            for (int i = 0; i < gemButtons.Length && i < productIds.Length; i++)
            {
                int idx = i;
                gemButtons[i].onClick.AddListener(() => iap.BuyProduct(productIds[idx]));
            }

            monthlyPassButton?.onClick.AddListener(() => iap.BuyProduct(IAPManager.ID_MONTHLY_PASS));
            energyPassButton?.onClick.AddListener(() => iap.BuyProduct(IAPManager.ID_ENERGY_MONTHLY));
        }

        void OnEnable() => Refresh();

        void Refresh()
        {
            var gd = GameManager.Instance.gameData;
            diamondText.text = $"💎 {gd.diamond:N0}";

            // 价格由 IAP Manager 获取（编辑器模式显示默认值）
            string[] prices = { "$0.99", "$4.99", "$9.99", "$49.99" };
            string[] amounts = { "60💎", "300💎", "700💎", "4000💎" };

            for (int i = 0; i < gemPriceLabels.Length && i < prices.Length; i++)
            {
                gemPriceLabels[i].text = prices[i];
                gemAmountLabels[i].text = amounts[i];
            }

            monthlyPassLabel.text = gd.monthlyPass ? "已订阅" : "$4.99";
            energyPassLabel.text = "$2.99";
        }
    }
}
