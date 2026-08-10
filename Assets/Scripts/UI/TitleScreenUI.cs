using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace DiceAlchemy.UI
{
    /// <summary>
    /// 标题画面
    /// </summary>
    public class TitleScreenUI : MonoBehaviour
    {
        public GameObject panelRoot;
        public Button startButton;
        public TMP_Text startButtonText;
        public Button gachaButton;
        public Button collectionButton;
        public Button iapButton;
        public TMP_Text versionText;

        public GameUI gameUI;

        void Start()
        {
            startButton?.onClick.AddListener(OnStart);
            gachaButton?.onClick.AddListener(() => gameUI?.ShowGacha());
            collectionButton?.onClick.AddListener(() => gameUI?.ShowCollection());
            iapButton?.onClick.AddListener(() => gameUI?.ShowIAPShop());
            versionText.text = "v0.1.0";

            if (gameUI == null) gameUI = FindObjectOfType<GameUI>();
        }

        void OnStart()
        {
            var gm = GameManager.Instance;
            gm.gameData.RecoverEnergy();

            if (gm.gameData.energy <= 0)
            {
                startButtonText.text = "体力不足";
                return;
            }

            panelRoot.SetActive(false);
            gameUI.HideTitle();
        }
    }
}
