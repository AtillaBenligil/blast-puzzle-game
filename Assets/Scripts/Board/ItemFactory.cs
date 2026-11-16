using System;
using System.Collections.Generic;
using UnityEngine;

namespace DreamCase
{
    /// <summary>
    /// Creates board items. The level-file codes are mapped to creator functions in one
    /// dictionary, so supporting a new item type means adding a class and one line here.
    /// </summary>
    public class ItemFactory
    {
        private readonly LevelContext context;
        private readonly Dictionary<string, Func<BoardItem>> creators;

        public ItemFactory(LevelContext context)
        {
            this.context = context;
            creators = new Dictionary<string, Func<BoardItem>>
            {
                { "r", () => CreateCube(CubeColor.Red) },
                { "g", () => CreateCube(CubeColor.Green) },
                { "b", () => CreateCube(CubeColor.Blue) },
                { "y", () => CreateCube(CubeColor.Yellow) },
                { "rand", CreateRandomCube },
                { "vro", () => CreateRocket(RocketAxis.Vertical) },
                { "hro", () => CreateRocket(RocketAxis.Horizontal) },
                { "t", CreateTnt },
                { "s", Spawn<StoneItem> },
                { "v", Spawn<VaseItem> },
                // The bottom-left corner creates the whole 2x2 box; the other three corners are covered by it.
                { "cbBL", Spawn<ChaliceBoxItem> },
                { "cbBR", () => null },
                { "cbTL", () => null },
                { "cbTR", () => null },
            };
        }

        /// <summary>Returns the item for a level-file code, or null when the code places nothing of its own.</summary>
        public BoardItem CreateFromCode(string code)
        {
            if (creators.TryGetValue(code, out var creator)) return creator();

            Debug.LogWarning($"Unknown level item code '{code}'. A random cube is used instead.");
            return CreateRandomCube();
        }

        public CubeItem CreateCube(CubeColor color)
        {
            var cube = Spawn<CubeItem>();
            cube.SetColor(color);
            return cube;
        }

        public CubeItem CreateRandomCube() => CreateCube(GameRules.RandomColor());

        public RocketItem CreateRocket(RocketAxis axis)
        {
            var rocket = Spawn<RocketItem>();
            rocket.SetAxis(axis);
            return rocket;
        }

        public TntItem CreateTnt() => Spawn<TntItem>();

        private T Spawn<T>() where T : BoardItem
        {
            var gameObject = new GameObject(typeof(T).Name);
            gameObject.transform.SetParent(context.Board.ItemsRoot, false);
            var item = gameObject.AddComponent<T>();
            item.Bind(context);
            return item;
        }
    }
}
