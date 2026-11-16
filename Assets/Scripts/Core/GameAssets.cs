using System;
using UnityEngine;

namespace DreamCase
{
    public enum CubeColor
    {
        Red,
        Green,
        Blue,
        Yellow
    }

    public enum CubeHint
    {
        None,
        Rocket,
        Tnt
    }

    public enum GoalType
    {
        Vase,
        Stone,
        Chalice
    }

    /// <summary>
    /// Central catalogue of sprites used by gameplay code. It lives in Resources so items
    /// created at runtime can reach their art without scene references.
    /// </summary>
    [CreateAssetMenu(menuName = "Dream Games/Game Assets", fileName = "GameAssets")]
    public class GameAssets : ScriptableObject
    {
        [Serializable]
        public class CubeSprites
        {
            public CubeColor color;
            public Sprite normal;
            public Sprite rocketHint;
            public Sprite tntHint;
            public Sprite particle;
        }

        [Header("Cubes")]
        public CubeSprites[] cubes;

        [Header("Rocket")]
        public Sprite rocketHorizontal;
        public Sprite rocketVertical;
        public Sprite rocketPartLeft;
        public Sprite rocketPartRight;
        public Sprite rocketPartTop;
        public Sprite rocketPartBottom;
        public Sprite rocketStar;
        public Sprite rocketSmoke;

        [Header("TNT")]
        public Sprite tnt;
        public Sprite[] tntParticles;

        [Header("Vase")]
        public Sprite vaseFull;
        public Sprite vaseDamaged;
        public Sprite[] vaseParticles;

        [Header("Stone")]
        public Sprite stone;
        public Sprite[] stoneParticles;

        [Header("Chalice Box")]
        public Sprite chaliceBoxBase;
        public Sprite chaliceBoxDoors;
        public Sprite chalice;
        public Sprite[] chaliceDoorParticles;
        public Sprite[] chaliceBaseParticles;

        private static GameAssets instance;

        public static GameAssets Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = Resources.Load<GameAssets>("GameAssets");
                }

                return instance;
            }
        }

        public CubeSprites GetCube(CubeColor color)
        {
            foreach (var entry in cubes)
            {
                if (entry.color == color) return entry;
            }

            return null;
        }

        public Sprite GetGoalIcon(GoalType type)
        {
            switch (type)
            {
                case GoalType.Vase: return vaseFull;
                case GoalType.Stone: return stone;
                default: return chalice;
            }
        }
    }
}
