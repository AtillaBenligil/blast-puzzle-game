using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DreamCase
{
    /// <summary>
    /// Keeps the board playable. When no tap would be a valid move, the cubes swap places until
    /// one exists. Obstacles and special items never move, so level layouts stay intact.
    /// </summary>
    public class BoardShuffler
    {
        private const int MaxAttempts = 30;
        private const float MoveDuration = 0.4f;

        private readonly LevelContext context;

        private Board Board => context.Board;

        public BoardShuffler(LevelContext context)
        {
            this.context = context;
        }

        /// <summary>True when at least one item on the board can be tapped as a move.</summary>
        public bool HasValidMove()
        {
            foreach (BoardItem item in Board.AllItems())
            {
                if (item.CanBeTapped()) return true;
            }

            return false;
        }

        /// <summary>
        /// Shuffles if the board is stuck and reports whether it is playable afterwards. It can
        /// only fail when no two cubes sit next to each other, so no shuffle could ever help.
        /// </summary>
        public IEnumerator EnsurePlayable(System.Action<bool> onResult)
        {
            if (HasValidMove())
            {
                onResult(true);
                yield break;
            }

            var cubes = new List<CubeItem>();
            foreach (BoardItem item in Board.AllItems())
            {
                if (item is CubeItem cube) cubes.Add(cube);
            }

            bool playable = false;
            for (int attempt = 0; attempt < MaxAttempts && !playable; attempt++)
            {
                Rearrange(cubes);
                playable = HasValidMove();
            }

            // Rare case: the colours left cannot form a pair anywhere. Matching one pair of
            // neighbours guarantees a move without changing anything else.
            if (!playable) playable = ForcePair(cubes);

            yield return AnimateToCells(cubes);
            MatchFinder.RefreshHints(Board);
            onResult(playable);
        }

        /// <summary>Gives every cube a random one of the cells that cubes currently occupy.</summary>
        private void Rearrange(List<CubeItem> cubes)
        {
            var cells = new List<Vector2Int>(cubes.Count);
            foreach (CubeItem cube in cubes)
            {
                cells.Add(cube.Cell);
                Board.Remove(cube);
            }

            // Fisher-Yates shuffle of the cell list.
            for (int i = cells.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (cells[i], cells[j]) = (cells[j], cells[i]);
            }

            for (int i = 0; i < cubes.Count; i++)
            {
                Board.Place(cubes[i], cells[i], false);
            }
        }

        private bool ForcePair(List<CubeItem> cubes)
        {
            foreach (CubeItem cube in cubes)
            {
                foreach (Vector2Int direction in Board.Directions)
                {
                    if (Board.GetItem(cube.Cell + direction) is CubeItem neighbour)
                    {
                        neighbour.SetColor(cube.Color);
                        return true;
                    }
                }
            }

            return false;
        }

        private IEnumerator AnimateToCells(List<CubeItem> cubes)
        {
            var starts = new List<Vector3>(cubes.Count);
            foreach (CubeItem cube in cubes) starts.Add(cube.transform.localPosition);

            yield return Tween.Run(MoveDuration, t =>
            {
                for (int i = 0; i < cubes.Count; i++)
                {
                    cubes[i].transform.localPosition = Vector3.LerpUnclamped(starts[i], cubes[i].RestPosition, t);
                }
            }, Ease.InOutQuad);
        }
    }
}
