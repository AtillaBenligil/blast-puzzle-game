using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DreamCase
{
    /// <summary>One goal in the HUD: an icon with the remaining count, replaced by a check mark when done.</summary>
    public class GoalView : MonoBehaviour
    {
        [SerializeField] private Image icon;
        [SerializeField] private TMP_Text countLabel;
        [SerializeField] private Image checkMark;

        public void Bind(Sprite sprite, int remaining)
        {
            icon.sprite = sprite;
            icon.preserveAspect = true;
            Show(remaining);
        }

        public void SetRemaining(int remaining)
        {
            Show(remaining);
            if (isActiveAndEnabled)
            {
                StopAllCoroutines();
                icon.transform.localScale = Vector3.one * 1.2f;
                StartCoroutine(Tween.Scale(icon.transform, Vector3.one, 0.18f, Ease.OutQuad));
            }
        }

        private void Show(int remaining)
        {
            bool done = remaining <= 0;
            countLabel.gameObject.SetActive(!done);
            checkMark.gameObject.SetActive(done);
            countLabel.text = remaining.ToString();
        }
    }
}
