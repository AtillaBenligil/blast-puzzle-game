using UnityEngine;

namespace DreamCase
{
    public enum RocketAxis
    {
        Horizontal,
        Vertical
    }

    /// <summary>The numeric rules of the game in one place, so tuning never means hunting through classes.</summary>
    public static class GameRules
    {
        public const int MinBlastGroup = 2;
        public const int RocketGroupSize = 4;
        public const int TntGroupSize = 6;

        /// <summary>TNT reaches 2 cells in every direction: a 5x5 area.</summary>
        public const int TntRadius = 2;

        /// <summary>TNT-TNT combo reaches 3 cells in every direction: a 7x7 area.</summary>
        public const int TntComboRadius = 3;

        public const int VaseHealth = 2;
        public const int ChalicesPerBox = 10;

        /// <summary>Which special item a blasted group of this size creates, which is also the hint it shows.</summary>
        public static CubeHint GetHintForGroup(int groupSize)
        {
            if (groupSize >= TntGroupSize) return CubeHint.Tnt;
            if (groupSize >= RocketGroupSize) return CubeHint.Rocket;
            return CubeHint.None;
        }

        public static RocketAxis RandomRocketAxis()
        {
            return Random.value < 0.5f ? RocketAxis.Horizontal : RocketAxis.Vertical;
        }

        public static CubeColor RandomColor()
        {
            return (CubeColor)Random.Range(0, 4);
        }
    }
}
