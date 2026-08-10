using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DiceAlchemy.Core;

namespace DiceAlchemy.UI
{
    /// <summary>
    /// 挑战（关卡）选择面板
    /// </summary>
    public class ChallengePanelUI : MonoBehaviour
    {
        public GameObject panelRoot;
        public GameObject anteButtonPrefab;
        public Transform anteGrid;
        public Button closeButton;

        GameManager gm;

        void Start()
        {
            gm = GameManager.Instance;
            panelRoot.SetActive(false);
            closeButton?.onClick.AddListener(() => panelRoot.SetActive(false));
        }

        void OnEnable() => Refresh();

        void Refresh()
        {
            foreach (Transform t in anteGrid) Destroy(t.gameObject);

            for (int i = 0; i < ChallengeManager.TotalAntes; i++)
            {
                var go = Instantiate(anteButtonPrefab, anteGrid);
                var btn = go.GetComponent<Button>();
                var label = go.GetComponentInChildren<TMP_Text>();

                bool unlocked = i <= gm.gameData.highestAnteCleared + 1;
                bool cleared = i <= gm.gameData.highestAnteCleared;

                label.text = $"第{i + 1}关\n目标: {ChallengeManager.AllTargets[i][0]:N0}";
                if (cleared) label.text = $"第{i + 1}关 ✅";
                btn.interactable = unlocked;

                int ante = i;
                btn.onClick.AddListener(() =>
                {
                    // 直接开始指定关卡（简化：从该关开始新游戏）
                    gm.challengeManager = new ChallengeManager();
                    // 跳转到指定关卡需要额外方法，简化处理
                    panelRoot.SetActive(false);
                });
            }
        }
    }
}
