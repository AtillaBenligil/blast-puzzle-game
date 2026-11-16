using System;
using System.Collections;
using UnityEngine;

namespace DreamCase
{
    /// <summary>Easing curves. Each takes and returns a 0..1 progress value.</summary>
    public static class Ease
    {
        public static float Linear(float t) => t;
        public static float InQuad(float t) => t * t;
        public static float OutQuad(float t) => 1f - (1f - t) * (1f - t);
        public static float OutCubic(float t) => 1f - Mathf.Pow(1f - t, 3f);
        public static float InOutQuad(float t) => t < 0.5f ? 2f * t * t : 1f - Mathf.Pow(-2f * t + 2f, 2f) / 2f;

        public static float OutBack(float t)
        {
            const float c1 = 1.70158f;
            const float c3 = c1 + 1f;
            return 1f + c3 * Mathf.Pow(t - 1f, 3f) + c1 * Mathf.Pow(t - 1f, 2f);
        }

        public static float InBack(float t)
        {
            const float c1 = 1.70158f;
            const float c3 = c1 + 1f;
            return c3 * t * t * t - c1 * t * t;
        }
    }

    /// <summary>
    /// Small coroutine-based tween helpers, so animations are driven by code
    /// without a third-party library or Unity's Animator.
    /// </summary>
    public static class Tween
    {
        /// <summary>Calls onUpdate every frame with an eased 0..1 value for the given duration.</summary>
        public static IEnumerator Run(float duration, Action<float> onUpdate, Func<float, float> ease = null)
        {
            ease ??= Ease.Linear;
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                onUpdate(ease(Mathf.Clamp01(elapsed / duration)));
                yield return null;
            }

            onUpdate(ease(1f));
        }

        public static IEnumerator MoveLocal(Transform target, Vector3 to, float duration, Func<float, float> ease = null)
        {
            if (target == null) yield break;
            Vector3 from = target.localPosition;
            yield return Run(duration, t =>
            {
                if (target != null) target.localPosition = Vector3.LerpUnclamped(from, to, t);
            }, ease);
        }

        public static IEnumerator Scale(Transform target, Vector3 to, float duration, Func<float, float> ease = null)
        {
            if (target == null) yield break;
            Vector3 from = target.localScale;
            yield return Run(duration, t =>
            {
                if (target != null) target.localScale = Vector3.LerpUnclamped(from, to, t);
            }, ease);
        }

        public static IEnumerator Fade(CanvasGroup group, float to, float duration)
        {
            if (group == null) yield break;
            float from = group.alpha;
            yield return Run(duration, t =>
            {
                if (group != null) group.alpha = Mathf.Lerp(from, to, t);
            });
        }
    }
}
