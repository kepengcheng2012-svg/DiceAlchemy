using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

namespace DiceAlchemy.UI
{
    /// <summary>
    /// 体力条 + 倒计时
    /// </summary>
    public class EnergyBar : MonoBehaviour
    {
        public TMP_Text energyText;
        public TMP_Text timerText;
        public Image fillBar;
        public Button startButton;

        GameManager gm;
        Coroutine tickCoroutine;

        void Start()
        {
            gm = GameManager.Instance;
            startButton?.onClick.AddListener(() => gm.StartNewGame());
            StartTick();
        }

        void StartTick()
        {
            if (tickCoroutine != null) StopCoroutine(tickCoroutine);
            tickCoroutine = StartCoroutine(TickCoroutine());
        }

        System.Collections.IEnumerator TickCoroutine()
        {
            while (true)
            {
                Refresh();
                yield return new WaitForSeconds(1f);
            }
        }

        void Refresh()
        {
            if (gm?.gameData == null) return;
            var gd = gm.gameData;

            gd.RecoverEnergy();
            energyText.text = $"⚡ {gd.energy}/{gd.energyMax}";
            fillBar.fillAmount = (float)gd.energy / gd.energyMax;

            if (gd.energy >= gd.energyMax)
            {
                timerText.text = "已满";
                startButton.interactable = true;
            }
            else
            {
                var next = gd.energyLastTick.AddSeconds(gd.energyRecoverSec) - DateTime.UtcNow;
                if (next.TotalSeconds > 0)
                    timerText.text = $"{next.Minutes:00}:{next.Seconds:00}";
                else
                    timerText.text = "00:00";
                startButton.interactable = gd.energy > 0;
            }
        }
    }
}
