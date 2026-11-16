using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace DreamCase
{
    /// <summary>Shown when the player runs out of moves. Offers a retry or a return to the main scene.</summary>
    public class FailPopup : MonoBehaviour
    {
        [SerializeField] private CanvasGroup dim;
        [SerializeField] private RectTransform panel;
        [SerializeField] private Button closeButton;
        [SerializeField] private Button tryAgainButton;

        public event Action TryAgainRequested;
        public event Action CloseRequested;

        private void Awake()
        {
            closeButton.onClick.AddListener(() => CloseRequested?.Invoke());
            tryAgainButton.onClick.AddListener(() => TryAgainRequested?.Invoke());
        }

        public void Show()
        {
            gameObject.SetActive(true);
            StartCoroutine(Appear());
        }

        private IEnumerator Appear()
        {
            dim.alpha = 0f;
            panel.localScale = Vector3.one * 0.6f;
            StartCoroutine(Tween.Fade(dim, 1f, 0.2f));
            yield return Tween.Scale(panel, Vector3.one, 0.3f, Ease.OutBack);
        }
    }
}
