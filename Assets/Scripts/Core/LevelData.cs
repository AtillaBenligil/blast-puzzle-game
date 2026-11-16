using System;
using UnityEngine;

namespace DreamCase
{
    /// <summary>
    /// Mirrors the JSON structure of a level file. Field names match the JSON keys
    /// so JsonUtility can fill them directly.
    /// </summary>
    [Serializable]
    public class LevelData
    {
        public int level_number;
        public int grid_width;
        public int grid_height;
        public int move_count;
        public string[] grid;
    }

    /// <summary>Loads level files from Resources/Levels.</summary>
    public static class LevelRepository
    {
        public const int LevelCount = 10;

        public static LevelData Load(int levelNumber)
        {
            var asset = Resources.Load<TextAsset>($"Levels/level_{levelNumber:00}");
            if (asset == null)
            {
                Debug.LogError($"Level file for level {levelNumber} was not found.");
                return null;
            }

            return JsonUtility.FromJson<LevelData>(asset.text);
        }
    }
}
