using UnityEngine;

namespace DreamCase
{
    /// <summary>
    /// Persists the player's current level locally with PlayerPrefs.
    /// A value of LevelCount + 1 means every level is finished.
    /// </summary>
    public static class PlayerProgress
    {
        private const string CurrentLevelKey = "DreamCase.CurrentLevel";

        public static int CurrentLevel
        {
            get => Mathf.Clamp(PlayerPrefs.GetInt(CurrentLevelKey, 1), 1, LevelRepository.LevelCount + 1);
            set
            {
                PlayerPrefs.SetInt(CurrentLevelKey, Mathf.Clamp(value, 1, LevelRepository.LevelCount + 1));
                PlayerPrefs.Save();
            }
        }

        public static bool AllLevelsFinished => CurrentLevel > LevelRepository.LevelCount;

        /// <summary>Advances progress after a win. Replaying an older level never moves progress back.</summary>
        public static void CompleteLevel(int levelNumber)
        {
            if (levelNumber >= CurrentLevel)
            {
                CurrentLevel = levelNumber + 1;
            }
        }
    }

    public static class SceneNames
    {
        public const string Main = "MainScene";
        public const string Level = "LevelScene";
    }
}
