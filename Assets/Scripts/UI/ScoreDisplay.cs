using UnityEngine;
using TMPro;
using DiceAlchemy.Core;

namespace DiceAlchemy.UI
{
    /// <summary>
    /// 分数 / 关卡 / 轮次 HUD
    /// </summary>
    public class ScoreDisplay : MonoBehaviour
    {
        public TMP_Text scoreText;
        public TMP_Text targetText;
        public TMP_Text roundText;
        public TMP_Text anteText;
        public TMP_Text playsLeftText;
        public TMP_Text comboText;
        public TMP_Text multLabelText;
        public GameObject targetReachedEffect;

        ScoreManager sm;

        public void Refresh(ChallengeManager cm, int currentScore)
        {
            sm = GameManager.Instance.scoreManager;
            if (cm == null) return;

            scoreText.text = currentScore.ToString("N0");
            targetText.text = $"目标: {cm.CurrentTarget:N0}";
            roundText.text = $"轮次 {cm.CurrentRound + 1}/{ChallengeManager.RoundsPerAnte}";
            anteText.text = $"关卡 {cm.CurrentAnte + 1}/{ChallengeManager.TotalAntes}";
            playsLeftText.text = $"出牌: {cm.PlayoutsLeft}";
            playsLeftText.color = cm.PlayoutsLeft <= 1 ? Color.red : Color.white;

            // 倍率标签
            if (sm != null && sm.ActiveLabels.Count > 0)
            {
                multLabelText.text = string.Join(" | ", sm.ActiveLabels);
                multLabelText.gameObject.SetActive(true);
            }
            else
            {
                multLabelText.gameObject.SetActive(false);
            }

            // 达标提示
            targetReachedEffect?.SetActive(currentScore >= cm.CurrentTarget);
        }

        /// <summary>预刷新 combo 预览</summary>
        public void ShowComboPreview(string text)
        {
            comboText.text = text;
            comboText.gameObject.SetActive(!string.IsNullOrEmpty(text));
        }

        public void ClearComboPreview() => comboText.gameObject.SetActive(false);
    }
}
