using System;
using System.Collections.Generic;
using UnityEngine;

namespace DreamCase
{
    /// <summary>Finds groups of connected items with a flood fill over horizontal and vertical neighbours.</summary>
    public static class MatchFinder
    {
        /// <summary>The cube plus every same-coloured cube connected to it.</summary>
        public static List<CubeItem> FindCubeGroup(Board board, CubeItem start)
        {
            return Flood(board, start, cube => cube.Color == start.Color);
        }

        /// <summary>The special item plus every special item connected to it, whatever its kind.</summary>
        public static List<SpecialItem> FindSpecialGroup(Board board, SpecialItem start)
        {
            return Flood(board, start, _ => true);
        }

        /// <summary>Updates every cube's face to show the special item its group would create.</summary>
        public static void RefreshHints(Board board)
        {
            var visited = new HashSet<CubeItem>();
            foreach (var item in board.AllItems())
            {
                if (!(item is CubeItem cube) || visited.Contains(cube)) continue;

                List<CubeItem> group = FindCubeGroup(board, cube);
                CubeHint hint = GameRules.GetHintForGroup(group.Count);
                foreach (var member in group)
                {
                    visited.Add(member);
                    member.SetHint(hint);
                }
            }
        }

        private static List<T> Flood<T>(Board board, T start, Func<T, bool> belongs) where T : BoardItem
        {
            var group = new List<T> { start };
            var visited = new HashSet<T> { start };
            var pending = new Queue<T>();
            pending.Enqueue(start);

            while (pending.Count > 0)
            {
                T current = pending.Dequeue();
                foreach (var direction in Board.Directions)
                {
                    if (board.GetItem(current.Cell + direction) is T neighbour
                        && belongs(neighbour)
                        && visited.Add(neighbour))
                    {
                        group.Add(neighbour);
                        pending.Enqueue(neighbour);
                    }
                }
            }

            return group;
        }
    }
}
