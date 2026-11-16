using UnityEngine;

namespace DreamCase
{
    /// <summary>Only explosions break it, and it never falls, so it blocks the column above it.</summary>
    public class StoneItem : ObstacleItem
    {
        public override GoalType GoalType => GoalType.Stone;
        public override bool CanFall => false;

        protected override void OnBound()
        {
            ShowSprite(MainRenderer, Context.Assets.stone);
        }

        public override void TakeDamage(DamageSource source, Vector2Int hitCell)
        {
            if (source.Type != DamageType.Explosion) return;

            RemoveFromBoard();
            Context.Effects.Burst(Context.Assets.stoneParticles, transform.position, 5);
            ReportProgress(1, transform.position);
            Destroy(gameObject);
        }
    }
}
