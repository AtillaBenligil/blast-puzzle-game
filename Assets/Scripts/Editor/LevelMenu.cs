using UnityEditor;
using UnityEngine;

namespace DreamCase.EditorTools
{
    /// <summary>
    /// Editor menu for changing the saved level: Dream Games > Set Last Played Level.
    /// It writes the same PlayerPrefs value the game reads, so it also works while playing.
    /// </summary>
    public class LevelMenu : EditorWindow
    {
        private int level;

        [MenuItem("Dream Games/Set Last Played Level...")]
        private static void Open()
        {
            var window = GetWindow<LevelMenu>(true, "Set Last Played Level");
            window.minSize = new Vector2(340f, 130f);
            window.level = PlayerProgress.CurrentLevel;
            window.Show();
        }

        [MenuItem("Dream Games/Reset Progress To Level 1")]
        private static void ResetProgress()
        {
            PlayerProgress.CurrentLevel = 1;
            Debug.Log("Progress reset: the current level is now 1.");
        }

        private void OnGUI()
        {
            int finishedValue = LevelRepository.LevelCount + 1;

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Saved level", PlayerProgress.AllLevelsFinished
                ? "All levels finished"
                : PlayerProgress.CurrentLevel.ToString());

            level = EditorGUILayout.IntSlider("Level", level, 1, finishedValue);
            EditorGUILayout.HelpBox(
                level == finishedValue
                    ? "The LevelButton will show \"Finished\"."
                    : $"The LevelButton will show \"Level {level}\".",
                MessageType.Info);

            if (GUILayout.Button("Apply"))
            {
                PlayerProgress.CurrentLevel = level;
                Debug.Log($"Last played level set to {level}.");
                Repaint();
            }
        }
    }
}
