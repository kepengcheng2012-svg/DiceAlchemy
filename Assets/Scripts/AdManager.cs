using System;
using UnityEngine;
using DiceAlchemy.Data;
#if UNITY_ADS
using UnityEngine.Advertisements;
#endif

namespace DiceAlchemy
{
    /// <summary>
    /// 激励广告管理器 —— Unity Ads 包装
    /// 场景：额外出牌/复活/每日金币3倍
    /// </summary>
    public class AdManager : MonoBehaviour
#if UNITY_ADS
        , IUnityAdsLoadListener, IUnityAdsShowListener
#endif
    {
        public static AdManager Instance { get; private set; }

#if UNITY_ADS
        [Header("广告单元 ID")]
        public string androidAdUnitId = "Rewarded_Android";
        public string iosAdUnitId = "Rewarded_iOS";
        string _adUnitId;
#endif

        public enum AdResult { NotReady, Skipped, Completed, Failed }
        public AdResult LastResult { get; private set; }

        public event Action<AdResult> OnAdComplete;

        void Awake()
        {
            if (Instance != null) { Destroy(gameObject); return; }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        void Start()
        {
#if UNITY_ADS
            _adUnitId = Application.platform == RuntimePlatform.IPhonePlayer ? iosAdUnitId : androidAdUnitId;
            LoadAd();
#endif
        }

#if UNITY_ADS
        void LoadAd()
        {
            Advertisement.Load(_adUnitId, this);
        }

        public void ShowAd()
        {
            if (GameManager.Instance.gameData.todayAdsWatched >= GameData.DailyAdLimit)
            {
                OnAdComplete?.Invoke(AdResult.NotReady);
                return;
            }
            Advertisement.Show(_adUnitId, this);
        }

        public void OnUnityAdsAdLoaded(string adUnitId) { }
        public void OnUnityAdsFailedToLoad(string adUnitId, UnityAdsLoadError error, string message)
        {
            Debug.LogWarning($"[Ads] Load failed: {error} — {message}");
        }

        public void OnUnityAdsShowComplete(string adUnitId, UnityAdsShowCompletionState state)
        {
            if (state == UnityAdsShowCompletionState.COMPLETED)
            {
                LastResult = AdResult.Completed;
                GameManager.Instance.gameData.todayAdsWatched++;
                GameManager.Instance.SaveGameData();
            }
            else
            {
                LastResult = AdResult.Skipped;
            }
            OnAdComplete?.Invoke(LastResult);
            LoadAd();
        }

        public void OnUnityAdsShowFailure(string adUnitId, UnityAdsError error, string message)
        {
            LastResult = AdResult.Failed;
            OnAdComplete?.Invoke(AdResult.Failed);
            LoadAd();
        }

        public void OnUnityAdsShowStart(string adUnitId) { }
        public void OnUnityAdsShowClick(string adUnitId) { }
#else
        /// <summary>开发模式：模拟看完广告</summary>
        public void ShowAd()
        {
            var gm = GameManager.Instance;
            if (gm.gameData.todayAdsWatched >= GameData.DailyAdLimit)
            {
                OnAdComplete?.Invoke(AdResult.NotReady);
                return;
            }
            gm.gameData.todayAdsWatched++;
            gm.SaveGameData();
            LastResult = AdResult.Completed;
            OnAdComplete?.Invoke(AdResult.Completed);
            Debug.Log("[Ads] Dev: simulated ad watched");
        }
#endif
    }
}
