using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DreamCase
{
    /// <summary>
    /// Runs special item explosions and combos. Explosions overlap in time (a rocket can set off
    /// a TNT while still flying), so each one is its own coroutine and IsBusy tells the level
    /// when the whole chain has finished.
    /// </summary>
    public class ExplosionSystem : MonoBehaviour
    {
        private const float RocketCellTime = 0.04f;
        private const int RocketExtraCells = 8;
        private const float ComboGatherTime = 0.25f;
        private const int PartSortingOrder = 5500;
        private const float TntSwellTime = 0.1f;
        private const float TntRingDelay = 0.035f;

        private LevelContext context;
        private int runningExplosions;

        public bool IsBusy => runningExplosions > 0;

        private Board Board => context.Board;

        public void Initialize(LevelContext levelContext)
        {
            context = levelContext;
        }

        /// <summary>Fires a rocket along a row or column. hitOrigin also damages the starting cell.</summary>
        public void FireRocket(Vector2Int origin, RocketAxis axis, bool hitOrigin)
        {
            StartCoroutine(Track(RocketRoutine(origin, axis, hitOrigin)));
        }

        /// <summary>Damages every cell in a square reaching `radius` cells from the centre.</summary>
        public void ExplodeArea(Vector2Int center, int radius)
        {
            StartCoroutine(Track(AreaRoutine(center, radius)));
        }

        /// <summary>
        /// Gathers a group of adjacent special items into the tapped cell and replaces their
        /// individual explosions with one combo explosion chosen by what the group contains.
        /// </summary>
        public IEnumerator RunCombo(SpecialItem tapped, List<SpecialItem> group)
        {
            runningExplosions++;

            Vector2Int center = tapped.Cell;
            int tntCount = 0;
            foreach (var item in group)
            {
                if (item is TntItem) tntCount++;
                item.ConsumeForCombo();
            }

            yield return GatherAt(group, center);

            if (tntCount >= 2)
            {
                ExplodeArea(center, GameRules.TntComboRadius);
            }
            else if (tntCount == 1)
            {
                FireRocketGrid(center);
            }
            else
            {
                FireRocket(center, RocketAxis.Horizontal, false);
                FireRocket(center, RocketAxis.Vertical, false);
            }

            runningExplosions--;
        }

        /// <summary>TNT-Rocket combo: three rows and three columns of rockets centred on the cell.</summary>
        private void FireRocketGrid(Vector2Int center)
        {
            for (int offset = -1; offset <= 1; offset++)
            {
                var rowOrigin = new Vector2Int(center.x, center.y + offset);
                if (Board.InBounds(rowOrigin)) FireRocket(rowOrigin, RocketAxis.Horizontal, true);

                var columnOrigin = new Vector2Int(center.x + offset, center.y);
                if (Board.InBounds(columnOrigin)) FireRocket(columnOrigin, RocketAxis.Vertical, true);
            }
        }

        private IEnumerator Track(IEnumerator routine)
        {
            runningExplosions++;
            yield return routine;
            runningExplosions--;
        }

        private IEnumerator RocketRoutine(Vector2Int origin, RocketAxis axis, bool hitOrigin)
        {
            var source = new DamageSource(DamageType.Explosion);
            Vector2Int direction = axis == RocketAxis.Horizontal ? Vector2Int.right : Vector2Int.up;
            GameAssets assets = context.Assets;

            Transform forward = CreateRocketPart(axis == RocketAxis.Horizontal ? assets.rocketPartRight : assets.rocketPartTop, origin);
            Transform backward = CreateRocketPart(axis == RocketAxis.Horizontal ? assets.rocketPartLeft : assets.rocketPartBottom, origin);

            if (hitOrigin) DamageCell(origin, source);

            // Each half keeps flying a few cells past the edge so it visibly leaves the board.
            int forwardCells = (axis == RocketAxis.Horizontal ? Board.Width - 1 - origin.x : Board.Height - 1 - origin.y);
            int backwardCells = (axis == RocketAxis.Horizontal ? origin.x : origin.y);
            int steps = Mathf.Max(forwardCells, backwardCells) + RocketExtraCells;

            Vector3 originPosition = Board.CellToWorld(origin);
            Vector3 stepVector = new Vector3(direction.x, direction.y, 0f) * Board.CellSize;

            for (int step = 1; step <= steps; step++)
            {
                Vector3 forwardFrom = originPosition + stepVector * (step - 1);
                Vector3 backwardFrom = originPosition - stepVector * (step - 1);
                yield return Tween.Run(RocketCellTime, t =>
                {
                    forward.position = forwardFrom + stepVector * t;
                    backward.position = backwardFrom - stepVector * t;
                });

                DamageCell(origin + direction * step, source);
                DamageCell(origin - direction * step, source);

                EmitTrail(forward.position);
                EmitTrail(backward.position);
            }

            Destroy(forward.gameObject);
            Destroy(backward.gameObject);
        }

        private IEnumerator AreaRoutine(Vector2Int center, int radius)
        {
            var source = new DamageSource(DamageType.Explosion);
            Vector3 position = Board.CellToWorld(center);

            // The TNT swells for a moment before it goes off.
            Transform swell = CreateRocketPart(context.Assets.tnt, center);
            Vector3 startScale = swell.localScale;
            yield return Tween.Scale(swell, startScale * (1.3f + radius * 0.1f), TntSwellTime, Ease.OutQuad);
            Destroy(swell.gameObject);

            context.Effects.Burst(context.Assets.tntParticles, position, 10 + radius * 4, 4f + radius * 2f, 0.8f);
            context.Effects.Puff(context.Assets.rocketSmoke, position, Vector2.zero, 1.2f + radius * 0.6f, 0.35f);
            if (context.CameraShake != null) context.CameraShake.Shake(0.08f + radius * 0.04f, 0.3f);

            // Damage spreads outwards one ring of cells at a time, so the blast reads as a shockwave.
            for (int ring = 0; ring <= radius; ring++)
            {
                for (int dx = -ring; dx <= ring; dx++)
                {
                    for (int dy = -ring; dy <= ring; dy++)
                    {
                        if (Mathf.Max(Mathf.Abs(dx), Mathf.Abs(dy)) != ring) continue;
                        DamageCell(new Vector2Int(center.x + dx, center.y + dy), source);
                    }
                }

                yield return new WaitForSeconds(TntRingDelay);
            }

            yield return new WaitForSeconds(0.1f);
        }

        private IEnumerator GatherAt(List<SpecialItem> group, Vector2Int center)
        {
            Vector3 target = Board.CellToLocal(center);
            var starts = new List<Vector3>(group.Count);
            foreach (var item in group) starts.Add(item.transform.localPosition);

            yield return Tween.Run(ComboGatherTime, t =>
            {
                for (int i = 0; i < group.Count; i++)
                {
                    group[i].transform.localPosition = Vector3.LerpUnclamped(starts[i], target, t);
                    group[i].transform.localScale = Vector3.one * (1f + 0.25f * t);
                }
            }, Ease.InBack);

            foreach (var item in group) Destroy(item.gameObject);
        }

        private void DamageCell(Vector2Int cell, DamageSource source)
        {
            BoardItem item = Board.GetItem(cell);
            if (item != null) item.TakeDamage(source, cell);
        }

        private Transform CreateRocketPart(Sprite sprite, Vector2Int origin)
        {
            var part = new GameObject("RocketPart");
            part.transform.SetParent(transform, false);
            part.transform.position = Board.CellToWorld(origin);

            var spriteRenderer = part.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = sprite;
            spriteRenderer.sortingOrder = PartSortingOrder;
            if (sprite != null)
            {
                part.transform.localScale = Vector3.one * (Board.CellSize / sprite.bounds.size.x);
            }

            return part.transform;
        }

        private void EmitTrail(Vector3 position)
        {
            context.Effects.Puff(context.Assets.rocketStar, position, Random.insideUnitCircle * 0.6f, 0.7f, 0.3f);
            context.Effects.Puff(context.Assets.rocketSmoke, position, Vector2.zero, 0.35f, 0.25f);
        }
    }
}
