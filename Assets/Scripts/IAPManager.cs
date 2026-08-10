using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_PURCHASING
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;
#endif

namespace DiceAlchemy
{
    /// <summary>
    /// IAP 内购管理器 —— Unity Purchasing 包装
    /// 双端通用（App Store / Google Play）
    /// </summary>
    public class IAPManager : MonoBehaviour
#if UNITY_PURCHASING
        , IDetailedStoreListener
#endif
    {
        public static IAPManager Instance { get; private set; }

        // 产品 ID 常量
        public const string ID_DIAMOND_SMALL   = "com.dicealchemy.diamond.small";   // $0.99 60钻
        public const string ID_DIAMOND_MEDIUM  = "com.dicealchemy.diamond.medium";  // $4.99 340钻
        public const string ID_DIAMOND_LARGE   = "com.dicealchemy.diamond.large";   // $9.99 740钻
        public const string ID_DIAMOND_ULTRA   = "com.dicealchemy.diamond.ultra";   // $49.99 4200钻
        public const string ID_MONTHLY_PASS    = "com.dicealchemy.monthly";         // $4.99 月卡
        public const string ID_ENERGY_MONTHLY  = "com.dicealchemy.energy.monthly";  // $2.99 体力月卡

        public static readonly Dictionary<string, (int diamonds, string label)> Products = new()
        {
            { ID_DIAMOND_SMALL,   (60,   "60 钻石")   },
            { ID_DIAMOND_MEDIUM,  (340,  "340 钻石")  },
            { ID_DIAMOND_LARGE,   (740,  "740 钻石")  },
            { ID_DIAMOND_ULTRA,   (4200, "4200 钻石") },
            { ID_MONTHLY_PASS,    (0,    "月卡")       },
            { ID_ENERGY_MONTHLY,  (0,    "体力月卡")   },
        };

        public event Action<string> OnPurchaseComplete;
        public event Action<string, string> OnPurchaseFailed;

        void Awake()
        {
            if (Instance != null) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        void Start()
        {
#if UNITY_PURCHASING
            var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());
            foreach (var kv in Products)
                builder.AddProduct(kv.Key, ProductType.Consumable);
            UnityPurchasing.Initialize(this, builder);
#else
            Debug.Log("[IAP] UNITY_PURCHASING 未启用 — 开发模式直接加钻石");
#endif
        }

#if UNITY_PURCHASING
        public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
        {
            Debug.Log("[IAP] Store initialized");
        }

        public void OnInitializeFailed(InitializationFailureReason error) { }
        public void OnInitializeFailed(InitializationFailureReason error, string message) { }

        public void PurchaseProduct(string productId)
        {
#if UNITY_PURCHASING
            var store = CodelessIAPStoreListener.Instance?.StoreController;
            store?.InitiatePurchase(productId);
#endif
        }

        public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs e)
        {
            DeliverProduct(e.purchasedProduct.definition.id);
            return PurchaseProcessingResult.Complete;
        }

        public void OnPurchaseFailed(Product product, PurchaseFailureReason reason)
        {
            OnPurchaseFailed?.Invoke(product.definition.id, reason.ToString());
        }

        public void OnPurchaseFailed(Product product, PurchaseFailureDescription desc)
        {
            OnPurchaseFailed?.Invoke(product.definition.id, desc.message);
        }
#endif

        /// <summary>
        /// 实际发放奖励
        /// </summary>
        void DeliverProduct(string productId)
        {
            var gd = GameManager.Instance.gameData;

            if (productId == ID_MONTHLY_PASS)
            {
                gd.monthlyPass = true;
                gd.monthlyPassExpire = DateTime.UtcNow.AddDays(30);
            }
            else if (productId == ID_ENERGY_MONTHLY)
            {
                gd.energyMax = 10; // 体力上限翻倍30天
            }
            else if (Products.TryGetValue(productId, out var info))
            {
                gd.diamond += info.diamonds;
            }

            GameManager.Instance.SaveGameData();
            OnPurchaseComplete?.Invoke(productId);
        }

        // ========== 对外统一接口 ==========

        /// <summary>购买产品（编辑器直接发钻）</summary>
        public void BuyProduct(string productId)
        {
#if UNITY_PURCHASING
            PurchaseProductInternal(productId);
#else
            if (Products.TryGetValue(productId, out var info))
                DevGiveDiamonds(info.diamonds);
            else if (productId == "monthly_pass")
            {
                GameManager.Instance.gameData.monthlyPass = true;
                GameManager.Instance.gameData.monthlyPassExpire = DateTime.UtcNow.AddDays(30);
            }
            else if (productId == "energy_pass")
            {
                GameManager.Instance.gameData.energyMax = 10;
            }
#endif
        }

        // ========== 开发模式直接给 ==========
#if !UNITY_PURCHASING
        /// <summary>仅开发/编辑器用</summary>
        public void DevGiveDiamonds(int amount)
        {
            GameManager.Instance.gameData.diamond += amount;
            GameManager.Instance.SaveGameData();
            OnPurchaseComplete?.Invoke("dev");
        }
#else
        void PurchaseProductInternal(string productId)
        {
            var store = CodelessIAPStoreListener.Instance?.StoreController;
            store?.InitiatePurchase(productId);
        }
#endif
    }
}
