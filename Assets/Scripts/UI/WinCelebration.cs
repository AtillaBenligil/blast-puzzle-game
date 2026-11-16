using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace DreamCase
{
    /// <summary>
    /// The win sequence: the screen dims, "Perfect!" and a star pop in, sparkles fly out,
    /// and it waits for a tap before the level controller returns to the main scene.
    /// </summary>
    public class WinCelebration : MonoBehaviour
    {
        private const int SparkleCount = 26;

        [SerializeField] private CanvasGroup dim;
        [SerializeField] private RectTransform title;
        [SerializeField] private RectTransform star;
        [SerializeField] private RectTransform tapLabel;
        [SerializeField] private RectTransform sparkleRoot;
        [SerializeField] private Sprite sparkleSprite;

        public IEnumerator Play()
        {
            gameObject.SetActive(true);
            dim.alpha = 0f;
            title.localScale = Vector3.zero;
            star.localScale = Vector3.zero;
            tapLabel.gameObject.SetActive(false);

            yield return Tween.Fade(dim, 1f, 0.25f);

            StartCoroutine(Tween.Scale(title, Vector3.one, 0.35f, Ease.OutBack));
            yield return new WaitForSeconds(0.15f);

            StartCoroutine(SpinStar());
            yield return Tween.Scale(star, Vector3.one, 0.45f, Ease.OutBack);

            for (int i = 0; i < SparkleCount; i++) StartCoroutine(Sparkle());
            StartCoroutine(Idle());

            yield return new WaitForSeconds(0.5f);
            tapLabel.gameObject.SetActive(true);

            // Wait for a fresh press so the tap that won the level cannot skip the celebration.
            yield return new WaitUntil(() => Pointer.current != null && Pointer.current.press.wasPressedThisFrame);
        }

        private IEnumerator SpinStar()
        {
            yield return Tween.Run(0.6f, t => star.localRotation = Quaternion.Euler(0f, 0f, (1f - t) * -200f), Ease.OutCubic);
        }

        /// <summary>Keeps the star gently pulsing and the tap label breathing while waiting.</summary>
        private IEnumerator Idle()
        {
            float time = 0f;
            while (true)
            {
                time += Time.deltaTime;
                star.localScale = Vector3.one * (1f + Mathf.Sin(time * 3f) * 0.04f);
                tapLabel.localScale = Vector3.one * (1f + Mathf.Sin(time * 4f) * 0.05f);
                yield return null;
            }
        }

        /// <summary>One sparkle flying out from the star, slowing down, twinkling and fading.</summary>
        private IEnumerator Sparkle()
        {
            var sparkleObject = new GameObject("Sparkle", typeof(RectTransform));
            var rect = (RectTransform)sparkleObject.transform;
            rect.SetParent(sparkleRoot, false);
            var image = sparkleObject.AddComponent<Image>();
            image.sprite = sparkleSprite;
            image.raycastTarget = false;

            float size = Random.Range(40f, 110f);
            rect.sizeDelta = new Vector2(size, size);

            Vector2 direction = Random.insideUnitCircle.normalized;
            float distance = Random.Range(220f, 520f);
            float duration = Random.Range(0.9f, 1.6f);
            float twinkle = Random.Range(6f, 12f);

            yield return Tween.Run(duration, t =>
            {
                rect.anchoredPosition = direction * (distance * t) + Vector2.down * (60f * t * t);
                rect.localRotation = Quaternion.Euler(0f, 0f, t * 180f);
                float alpha = (1f - t) * (0.7f + 0.3f * Mathf.Sin(t * twinkle * Mathf.PI));
                image.color = new Color(1f, 1f, 1f, alpha);
            }, Ease.OutCubic);

            Destroy(sparkleObject);
        }
    }
}
