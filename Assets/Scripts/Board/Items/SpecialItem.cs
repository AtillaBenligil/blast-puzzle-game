using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DreamCase
{
    /// <summary>
    /// Base class for rockets and TNT. Handles the shared behaviour: exploding when tapped
    /// or damaged, and joining a combo when tapped next to other special items.
    /// Subclasses only describe what their own explosion does.
    /// </summary>
    public abstract class SpecialItem : BoardItem
    {
        private bool triggered;

        public override bool CanBeTapped() => true;

        public override IEnumerator OnTapped()
        {
            List<SpecialItem> group = MatchFinder.FindSpecialGroup(Board, this);
            if (group.Count == 1)
            {
                Trigger();
                yield break;
            }

            yield return Context.Explosions.RunCombo(this, group);
        }

        public override void TakeDamage(DamageSource source, Vector2Int hitCell)
        {
            if (source.Type == DamageType.Explosion) Trigger();
        }

        /// <summary>Explodes this item once. Later calls are ignored, which stops explosion chains from looping.</summary>
        public void Trigger()
        {
            if (triggered) return;
            triggered = true;
            RemoveFromBoard();
            Explode();
            Destroy(gameObject);
        }

        /// <summary>Takes the item off the board without its own explosion, because a combo replaces it.</summary>
        public void ConsumeForCombo()
        {
            triggered = true;
            RemoveFromBoard();
            BringToFront();
        }

        public void PlaySpawnAnimation()
        {
            transform.localScale = Vector3.zero;
            Context.Runner.StartCoroutine(Tween.Scale(transform, Vector3.one, 0.25f, Ease.OutBack));
        }

        /// <summary>Starts this item's explosion at its current cell.</summary>
        protected abstract void Explode();
    }
}
