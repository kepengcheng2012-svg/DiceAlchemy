using System;
using System.Collections;
using UnityEngine;

namespace DiceAlchemy.UI
{
    /// <summary>
    /// 超轻量补间动画 — 替换 DOTween/LeanTween，零依赖
    /// </summary>
    public static class Tween
    {
        // ===== Transform =====
        public static IEnumerator MoveTo(Transform target, Vector3 from, Vector3 to, float duration,
            AnimationCurve curve = null, Action onComplete = null)
        {
            float elapsed = 0;
            target.localPosition = from;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = curve != null ? curve.Evaluate(elapsed / duration) : elapsed / duration;
                target.localPosition = Vector3.Lerp(from, to, t);
                yield return null;
            }
            target.localPosition = to;
            onComplete?.Invoke();
        }

        public static IEnumerator ScaleTo(Transform target, Vector3 from, Vector3 to, float duration,
            AnimationCurve curve = null, Action onComplete = null)
        {
            float elapsed = 0;
            target.localScale = from;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = curve != null ? curve.Evaluate(elapsed / duration) : elapsed / duration;
                target.localScale = Vector3.Lerp(from, to, t);
                yield return null;
            }
            target.localScale = to;
            onComplete?.Invoke();
        }

        // ===== Canvas / RectTransform =====
        public static IEnumerator AnchorMove(RectTransform target, Vector2 from, Vector2 to, float duration,
            AnimationCurve curve = null, Action onComplete = null)
        {
            float elapsed = 0;
            target.anchoredPosition = from;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = curve != null ? curve.Evaluate(elapsed / duration) : elapsed / duration;
                target.anchoredPosition = Vector2.Lerp(from, to, t);
                yield return null;
            }
            target.anchoredPosition = to;
            onComplete?.Invoke();
        }

        // ===== Alpha =====
        public static IEnumerator FadeTo(CanvasGroup group, float from, float to, float duration,
            AnimationCurve curve = null, Action onComplete = null)
        {
            float elapsed = 0;
            group.alpha = from;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = curve != null ? curve.Evaluate(elapsed / duration) : elapsed / duration;
                group.alpha = Mathf.Lerp(from, to, t);
                yield return null;
            }
            group.alpha = to;
            onComplete?.Invoke();
        }

        // ===== Value (for scores etc) =====
        public static IEnumerator CountTo(MonoBehaviour runner, float from, float to, float duration,
            Action<float> onUpdate, Action onComplete = null)
        {
            float elapsed = 0;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                onUpdate(Mathf.Lerp(from, to, t));
                yield return null;
            }
            onUpdate(to);
            onComplete?.Invoke();
        }

        // ===== Shake =====
        public static IEnumerator Shake(Transform target, float intensity, float duration,
            Action onComplete = null)
        {
            Vector3 origin = target.localPosition;
            float elapsed = 0;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float decay = 1 - elapsed / duration;
                target.localPosition = origin + UnityEngine.Random.insideUnitSphere * intensity * decay;
                yield return null;
            }
            target.localPosition = origin;
            onComplete?.Invoke();
        }

        // ===== Pop Sequence =====
        public static IEnumerator PopIn(Transform target, float duration, Action onComplete = null)
        {
            yield return ScaleTo(target, Vector3.zero, Vector3.one * 1.2f, duration * 0.6f, EaseOutBack);
            yield return ScaleTo(target, Vector3.one * 1.2f, Vector3.one, duration * 0.4f, null, onComplete);
        }

        public static IEnumerator PopOut(Transform target, float duration, Action onComplete = null)
        {
            yield return ScaleTo(target, Vector3.one, Vector3.one * 1.15f, duration * 0.3f);
            yield return ScaleTo(target, Vector3.one * 1.15f, Vector3.zero, duration * 0.7f, EaseInBack, onComplete);
        }

        // ===== Preset curves =====
        static readonly AnimationCurve EaseOutBack = AnimationCurve.EaseInOut(0, 0, 1, 1);
        static readonly AnimationCurve EaseInBack = AnimationCurve.EaseInOut(0, 0, 1, 1);

        // ===== Quick wrappers =====
        public static void Run(MonoBehaviour runner, IEnumerator coroutine)
        {
            runner.StartCoroutine(coroutine);
        }

        /// <summary>骰子弹跳 — 模拟随机滚动</summary>
        public static IEnumerator DiceRollAnim(Transform die, float duration, System.Action onMiddle)
        {
            float elapsed = 0;
            Vector3 origin = die.localPosition;
            float half = duration * 0.5f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                // 快速弹跳
                die.localScale = Vector3.one * (0.5f + Mathf.Abs(Mathf.Sin(t * Mathf.PI * 4)) * 0.5f);
                die.localPosition = origin + Vector3.up * Mathf.Sin(t * Mathf.PI) * 30f;
                die.localRotation = Quaternion.Euler(0, 0, t * 720f);

                if (elapsed >= half && onMiddle != null)
                {
                    onMiddle();
                    onMiddle = null; // 只触发一次
                }
                yield return null;
            }
            die.localScale = Vector3.one;
            die.localPosition = origin;
            die.localRotation = Quaternion.identity;
        }

        /// <summary>卡牌甩出动画</summary>
        public static IEnumerator CardPlayAnim(Transform card, Vector3 from, float duration, Action onComplete = null)
        {
            float elapsed = 0;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                card.localScale = Vector3.Lerp(Vector3.one * 0.5f, Vector3.one * 1.3f, t);
                card.localPosition = Vector3.Lerp(from, Vector3.zero, t * t); // ease out
                yield return null;
            }
            card.localScale = Vector3.one * 1.3f;
            yield return new WaitForSeconds(0.1f);
            yield return ScaleTo(card, Vector3.one * 1.3f, Vector3.one, 0.15f, null, onComplete);
        }
    }
}
