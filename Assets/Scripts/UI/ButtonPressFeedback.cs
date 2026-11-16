using UnityEngine;
using UnityEngine.EventSystems;

namespace DreamCase
{
    /// <summary>Shrinks a button slightly while it is held down, so presses feel physical.</summary>
    public class ButtonPressFeedback : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private float pressedScale = 0.93f;

        public void OnPointerDown(PointerEventData eventData)
        {
            Animate(Vector3.one * pressedScale, 0.06f);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            Animate(Vector3.one, 0.12f);
        }

        private void Animate(Vector3 target, float duration)
        {
            if (!isActiveAndEnabled) return;
            StopAllCoroutines();
            StartCoroutine(Tween.Scale(transform, target, duration, Ease.OutQuad));
        }
    }
}
