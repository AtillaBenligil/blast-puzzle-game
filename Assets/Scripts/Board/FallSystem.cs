using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DreamCase
{
    /// <summary>
    /// Gravity for the board. First it decides, on the grid alone, where every item ends up and
    /// which new cubes are needed; then it animates the items to those cells with its own
    /// acceleration, so no Rigidbody, physics or Animator is involved.
    /// </summary>
    public class FallSystem : MonoBehaviour
    {
        private const float Gravity = 60f;
        private const float StartSpeed = 3f;
        private const float MaxSpeed = 26f;
        private const float BounceDuration = 0.16f;
        private const float BounceSquash = 0.12f;

        /// <summary>Each item higher in a column starts this much later, which makes columns cascade.</summary>
        private const float StaggerPerItem = 0.022f;

        private class FallingItem
        {
            public BoardItem Item;
            public float TargetY;
            public float Speed;
            public float Delay;
        }

        private LevelContext context;

        private Board Board => context.Board;

        public void Initialize(LevelContext levelContext)
        {
            context = levelContext;
        }

        /// <summary>Drops items into empty cells, spawns new cubes above the grid and waits until all have landed.</summary>
        public IEnumerator CollapseAndFill()
        {
            var falling = new List<FallingItem>();
            for (int x = 0; x < Board.Width; x++)
            {
                SettleColumn(x, falling);
            }

            while (falling.Count > 0)
            {
                Step(falling, Time.deltaTime);
                yield return null;
            }
        }

        /// <summary>
        /// Walks a column from the bottom. Each empty cell takes the next item above it, unless
        /// that item cannot fall, in which case everything under it stays empty. When nothing is
        /// left above an empty cell, the rest of the column is filled with new cubes.
        /// </summary>
        private void SettleColumn(int x, List<FallingItem> falling)
        {
            int firstIndex = falling.Count;
            int y = 0;
            while (y < Board.Height)
            {
                if (Board.GetItem(x, y) != null)
                {
                    y++;
                    continue;
                }

                int above = y + 1;
                while (above < Board.Height && Board.GetItem(x, above) == null) above++;

                if (above == Board.Height)
                {
                    SpawnCubes(x, y, falling);
                    break;
                }

                BoardItem item = Board.GetItem(x, above);
                if (item.CanFall)
                {
                    Board.Move(item, new Vector2Int(x, y));
                    AddFalling(item, falling);
                    y++;
                }
                else
                {
                    // A fixed obstacle blocks the column; continue with the cells above it.
                    y = above + 1;
                }
            }

            // Items were added bottom to top, so the index in the column is also the start order.
            for (int i = firstIndex; i < falling.Count; i++)
            {
                falling[i].Delay = (i - firstIndex) * StaggerPerItem;
            }
        }

        private void SpawnCubes(int x, int firstEmptyY, List<FallingItem> falling)
        {
            int count = Board.Height - firstEmptyY;
            for (int i = 0; i < count; i++)
            {
                CubeItem cube = context.Factory.CreateRandomCube();
                Board.Place(cube, new Vector2Int(x, firstEmptyY + i), false);

                // New cubes queue up above the top row, one cell apart, so they enter in order.
                cube.transform.localPosition = Board.CellToLocal(new Vector2Int(x, Board.Height + i));
                AddFalling(cube, falling);
            }
        }

        private static void AddFalling(BoardItem item, List<FallingItem> falling)
        {
            falling.Add(new FallingItem
            {
                Item = item,
                TargetY = item.RestPosition.y,
                Speed = StartSpeed
            });
        }

        /// <summary>One frame of motion: accelerate, move down, and land items that reached their cell.</summary>
        private void Step(List<FallingItem> falling, float deltaTime)
        {
            for (int i = falling.Count - 1; i >= 0; i--)
            {
                FallingItem entry = falling[i];
                if (entry.Item == null)
                {
                    falling.RemoveAt(i);
                    continue;
                }

                if (entry.Delay > 0f)
                {
                    entry.Delay -= deltaTime;
                    continue;
                }

                entry.Speed = Mathf.Min(entry.Speed + Gravity * deltaTime, MaxSpeed);

                Transform itemTransform = entry.Item.transform;
                Vector3 position = itemTransform.localPosition;
                position.y -= entry.Speed * deltaTime;

                if (position.y <= entry.TargetY)
                {
                    position.y = entry.TargetY;
                    itemTransform.localPosition = position;
                    falling.RemoveAt(i);
                    StartCoroutine(LandingBounce(itemTransform));
                }
                else
                {
                    itemTransform.localPosition = position;
                }
            }
        }

        /// <summary>A quick squash and stretch when an item lands.</summary>
        private static IEnumerator LandingBounce(Transform itemTransform)
        {
            yield return Tween.Run(BounceDuration, t =>
            {
                if (itemTransform == null) return;
                float squash = Mathf.Sin(t * Mathf.PI) * BounceSquash;
                itemTransform.localScale = new Vector3(1f + squash, 1f - squash, 1f);
            });

            if (itemTransform != null) itemTransform.localScale = Vector3.one;
        }
    }
}
