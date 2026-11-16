using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace DreamCase
{
    /// <summary>The main scene: shows the current level on the LevelButton and starts it when tapped.</summary>
    public class MainMenuController : MonoBehaviour
    {
        [SerializeField] private Button levelButton;
        [SerializeField] private TMP_Text levelLabel;

        private void Start()
        {
            bool finished = PlayerProgress.AllLevelsFinished;
            levelLabel.text = finished ? "Finished" : $"Level {PlayerProgress.CurrentLevel}";

            // With every level done there is nothing left to load, so the button only displays the text.
            levelButton.interactable = !finished;
            levelButton.onClick.AddListener(OnLevelButtonClicked);
        }

        private void OnLevelButtonClicked()
        {
            levelButton.interactable = false;
            StartCoroutine(PressThenLoad());
        }

        private System.Collections.IEnumerator PressThenLoad()
        {
            Transform buttonTransform = levelButton.transform;
            yield return Tween.Scale(buttonTransform, Vector3.one * 0.92f, 0.07f, Ease.OutQuad);
            yield return Tween.Scale(buttonTransform, Vector3.one, 0.1f, Ease.OutBack);
            SceneManager.LoadScene(SceneNames.Level);
        }
    }
}
