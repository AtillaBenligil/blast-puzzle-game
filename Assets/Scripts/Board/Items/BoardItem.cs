using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DreamCase
{
    /// <summary>
    /// Base class for everything that can occupy a grid cell. Subclasses override the
    /// virtual members to describe how they fall, react to taps and take damage.
    /// </summary>
    public abstract class BoardItem : MonoBehaviour
    {
        private const int SortingPerRow = 10;
        private const int FrontSortingOrder = 5000;

        private readonly List<SpriteRenderer> renderers = new List<SpriteRenderer>();
        private readonly List<int> rendererOffsets = new List<int>();
        private bool inFront;

        protected LevelContext Context { get; private set; }
        protected Board Board => Context.Board;
        protected SpriteRenderer MainRenderer { get; private set; }

        /// <summary>Bottom-left cell of the item's footprint.</summary>
        public Vector2Int Cell { get; private set; }

        /// <summary>How many cells the item covers.</summary>
        public virtual Vector2Int Size => Vector2Int.one;

        /// <summary>Whether gravity moves this item into empty cells below it.</summary>
        public virtual bool CanFall => true;

        public Vector3 RestPosition => Board.FootprintCenter(Cell, Size);

        /// <summary>Called once by the factory right after the item is created.</summary>
        public void Bind(LevelContext context)
        {
            Context = context;
            MainRenderer = CreateRenderer("Visual", 0);
            OnBound();
        }

        protected virtual void OnBound()
        {
        }

        /// <summary>Whether tapping this item right now would be a valid move.</summary>
        public virtual bool CanBeTapped() => false;

        /// <summary>Performs the move. Runs as a coroutine so the level waits for its animation.</summary>
        public virtual IEnumerator OnTapped()
        {
            yield break;
        }

        /// <summary>Applies damage from a blast or explosion that reached the given cell of this item.</summary>
        public virtual void TakeDamage(DamageSource source, Vector2Int hitCell)
        {
        }

        public void SetCell(Vector2Int cell)
        {
            Cell = cell;
            ApplySorting();
        }

        public void SnapToCell()
        {
            transform.localPosition = RestPosition;
        }

        /// <summary>Draws the item above the whole board and outside the grid mask, for fly animations.</summary>
        public void BringToFront()
        {
            inFront = true;
            ApplySorting();
        }

        /// <summary>Feedback for a tap that is not a valid move. Items that react override this.</summary>
        public virtual void PlayRejected()
        {
        }

        /// <summary>Pops the item in from nothing after a delay, used for the level intro.</summary>
        public void PlayAppear(float delay)
        {
            transform.localScale = Vector3.zero;
            Run(AppearRoutine(delay));
        }

        /// <summary>A short decaying wiggle, used when an item is hit but survives or a tap is rejected.</summary>
        protected void PlayWiggle()
        {
            Transform visual = MainRenderer.transform;
            Run(Tween.Run(0.3f, t =>
            {
                if (visual == null) return;
                float angle = Mathf.Sin(t * Mathf.PI * 4f) * 9f * (1f - t);
                visual.localRotation = Quaternion.Euler(0f, 0f, angle);
            }));
        }

        /// <summary>Runs a coroutine on the level's runner so it survives this item being destroyed.</summary>
        protected Coroutine Run(IEnumerator routine)
        {
            return Context.Runner.StartCoroutine(routine);
        }

        private IEnumerator AppearRoutine(float delay)
        {
            if (delay > 0f) yield return new WaitForSeconds(delay);
            yield return Tween.Scale(transform, Vector3.one, 0.28f, Ease.OutBack);
        }

        protected SpriteRenderer CreateRenderer(string rendererName, int sortingOffset)
        {
            var child = new GameObject(rendererName);
            child.transform.SetParent(transform, false);
            var spriteRenderer = child.AddComponent<SpriteRenderer>();
            spriteRenderer.maskInteraction = SpriteMaskInteraction.VisibleInsideMask;
            renderers.Add(spriteRenderer);
            rendererOffsets.Add(sortingOffset);
            return spriteRenderer;
        }

        /// <summary>
        /// Shows a sprite scaled so its width matches the item's footprint. Sprites taller than
        /// they are wide (cubes have a 3D lip) are shifted up so the base sits on the cell.
        /// </summary>
        protected void ShowSprite(SpriteRenderer target, Sprite sprite)
        {
            target.sprite = sprite;
            if (sprite == null) return;

            Vector2 size = sprite.bounds.size;
            float scale = Board.CellSize * Size.x / size.x;
            float expectedHeight = size.x * Size.y / Size.x;
            float overflow = Mathf.Max(0f, size.y - expectedHeight);
            target.transform.localScale = new Vector3(scale, scale, 1f);
            target.transform.localPosition = new Vector3(0f, overflow * scale * 0.5f, 0f);
        }

        protected void RemoveFromBoard()
        {
            Board.Remove(this);
        }

        private void ApplySorting()
        {
            for (int i = 0; i < renderers.Count; i++)
            {
                if (renderers[i] == null) continue;
                // Higher rows draw over lower rows so each cube's lip is covered by the cube above it.
                renderers[i].sortingOrder = (inFront ? FrontSortingOrder : Cell.y * SortingPerRow) + rendererOffsets[i];
                renderers[i].maskInteraction = inFront
                    ? SpriteMaskInteraction.None
                    : SpriteMaskInteraction.VisibleInsideMask;
            }
        }
    }
}
