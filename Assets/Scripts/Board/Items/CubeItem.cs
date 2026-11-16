using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DreamCase
{
    /// <summary>A coloured cube. Tapping it blasts its group of same-coloured neighbours.</summary>
    public class CubeItem : BoardItem
    {
        private const float MergeDuration = 0.22f;
        private const int ParticlesPerCube = 4;

        public CubeColor Color { get; private set; }

        public void SetColor(CubeColor color)
        {
            Color = color;
            SetHint(CubeHint.None);
        }

        /// <summary>Swaps the cube face to show which special item its group would create.</summary>
        public void SetHint(CubeHint hint)
        {
            var sprites = Context.Assets.GetCube(Color);
            Sprite sprite = hint == CubeHint.Rocket ? sprites.rocketHint
                : hint == CubeHint.Tnt ? sprites.tntHint
                : sprites.normal;
            ShowSprite(MainRenderer, sprite);
        }

        public override bool CanBeTapped()
        {
            return MatchFinder.FindCubeGroup(Board, this).Count >= GameRules.MinBlastGroup;
        }

        public override IEnumerator OnTapped()
        {
            List<CubeItem> group = MatchFinder.FindCubeGroup(Board, this);
            Vector2Int tappedCell = Cell;

            DamageNeighbours(group);

            CubeHint reward = GameRules.GetHintForGroup(group.Count);
            if (reward == CubeHint.None)
            {
                foreach (var cube in group) cube.Pop();
                yield return new WaitForSeconds(0.08f);
                yield break;
            }

            yield return MergeInto(group, tappedCell);

            SpecialItem special = reward == CubeHint.Tnt
                ? Context.Factory.CreateTnt()
                : (SpecialItem)Context.Factory.CreateRocket(GameRules.RandomRocketAxis());
            Board.Place(special, tappedCell);
            special.PlaySpawnAnimation();
        }

        public override void TakeDamage(DamageSource source, Vector2Int hitCell)
        {
            // Cubes are only destroyed by explosions. A neighbouring blast leaves them alone.
            if (source.Type == DamageType.Explosion) Pop();
        }

        public override void PlayRejected()
        {
            PlayWiggle();
        }

        /// <summary>Removes the cube with a quick swell-and-shrink and a burst of coloured shards.</summary>
        public void Pop()
        {
            // The cell is freed immediately; only the visual lingers for the animation.
            RemoveFromBoard();
            Context.Effects.Burst(Context.Assets.GetCube(Color).particle, transform.position, ParticlesPerCube);
            Run(PopRoutine());
        }

        private IEnumerator PopRoutine()
        {
            yield return Tween.Scale(transform, Vector3.one * 1.18f, 0.05f, Ease.OutQuad);
            yield return Tween.Scale(transform, Vector3.zero, 0.08f, Ease.InQuad);
            if (this != null) Destroy(gameObject);
        }

        /// <summary>Tells every non-cube neighbour of the group that a blast happened next to it.</summary>
        private void DamageNeighbours(List<CubeItem> group)
        {
            var source = new DamageSource(DamageType.Blast);
            var members = new HashSet<BoardItem>(group);

            foreach (var cube in group)
            {
                foreach (var direction in Board.Directions)
                {
                    Vector2Int neighbourCell = cube.Cell + direction;
                    BoardItem neighbour = Board.GetItem(neighbourCell);
                    if (neighbour != null && !members.Contains(neighbour))
                    {
                        // Called once per adjacent cube, which is what the chalice box counts.
                        neighbour.TakeDamage(source, neighbourCell);
                    }
                }
            }
        }

        /// <summary>Flies every cube of the group into the tapped cell before the special item appears.</summary>
        private IEnumerator MergeInto(List<CubeItem> group, Vector2Int targetCell)
        {
            Vector3 target = Board.CellToLocal(targetCell);
            var starts = new List<Vector3>(group.Count);

            foreach (var cube in group)
            {
                cube.RemoveFromBoard();
                cube.BringToFront();
                starts.Add(cube.transform.localPosition);
            }

            // InBack pulls the cubes slightly outwards before they rush to the centre.
            yield return Tween.Run(MergeDuration, t =>
            {
                for (int i = 0; i < group.Count; i++)
                {
                    group[i].transform.localPosition = Vector3.LerpUnclamped(starts[i], target, t);
                }
            }, Ease.InBack);

            Context.Effects.Burst(Context.Assets.GetCube(Color).particle, Board.CellToWorld(targetCell), 8);
            foreach (var cube in group) Destroy(cube.gameObject);
        }
    }
}
