using UnityEngine;

namespace DreamCase
{
    /// <summary>Breaks after two hits from adjacent blasts or explosions, and falls like a cube.</summary>
    public class VaseItem : ObstacleItem
    {
        private int health = GameRules.VaseHealth;
        private DamageSource lastSource;

        public override GoalType GoalType => GoalType.Vase;

        protected override void OnBound()
        {
            ShowSprite(MainRenderer, Context.Assets.vaseFull);
        }

        public override void TakeDamage(DamageSource source, Vector2Int hitCell)
        {
            // One blast touching the vase from several sides still counts once.
            if (source == lastSource) return;
            lastSource = source;

            health--;
            Context.Effects.Burst(Context.Assets.vaseParticles, transform.position, 3);

            if (health > 0)
            {
                ShowSprite(MainRenderer, Context.Assets.vaseDamaged);
                PlayWiggle();
                return;
            }

            RemoveFromBoard();
            ReportProgress(1, transform.position);
            Destroy(gameObject);
        }
    }
}
