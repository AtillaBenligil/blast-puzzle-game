using System.Collections.Generic;
using UnityEngine;

namespace DreamCase
{
    /// <summary>
    /// A 2x2 obstacle with two phases. While the doors are closed, any blast or explosion opens
    /// them and nothing else. Once open, every point of damage collects one chalice.
    /// </summary>
    public class ChaliceBoxItem : ObstacleItem
    {
        private const int ChalicesPerShelf = 5;

        // Layout of the chalices inside the 300x300 px box art, in pixels from its centre.
        private const float ShelfSpacingPx = 44f;
        private const float TopShelfPx = 58f;
        private const float BottomShelfPx = -76f;
        private const float ChaliceScale = 0.62f;

        private readonly List<SpriteRenderer> chalices = new List<SpriteRenderer>();
        private SpriteRenderer doors;
        private DamageSource doorBreaker;
        private int collected;

        public override GoalType GoalType => GoalType.Chalice;
        public override int GoalAmount => GameRules.ChalicesPerBox;
        public override Vector2Int Size => new Vector2Int(2, 2);
        public override bool CanFall => false;

        private bool DoorsClosed => doors != null;

        protected override void OnBound()
        {
            ShowSprite(MainRenderer, Context.Assets.chaliceBoxBase);
            CreateChalices();

            doors = CreateRenderer("Doors", 2);
            ShowSprite(doors, Context.Assets.chaliceBoxDoors);
        }

        public override void TakeDamage(DamageSource source, Vector2Int hitCell)
        {
            if (DoorsClosed)
            {
                OpenDoors(source);
                return;
            }

            // The hit that opened the doors is used up; it cannot also collect chalices.
            if (source == doorBreaker) return;

            // Called once per affected cell (explosion) or once per adjacent cube (blast),
            // so each call is exactly one point of damage.
            CollectChalice();
        }

        private void OpenDoors(DamageSource source)
        {
            doorBreaker = source;
            Context.Effects.Burst(Context.Assets.chaliceDoorParticles, transform.position, 8, 5f, 0.9f);
            Destroy(doors.gameObject);
            doors = null;
        }

        private void CollectChalice()
        {
            if (collected >= GameRules.ChalicesPerBox) return;

            SpriteRenderer chalice = chalices[chalices.Count - 1 - collected];
            Context.Effects.Burst(Context.Assets.chalice, chalice.transform.position, 1, 3f, 0.5f);
            chalice.enabled = false;

            collected++;
            ReportProgress(1, chalice.transform.position);

            if (collected < GameRules.ChalicesPerBox) return;

            RemoveFromBoard();
            Context.Effects.Burst(Context.Assets.chaliceBaseParticles, transform.position, 8, 5f, 0.9f);
            Destroy(gameObject);
        }

        private void CreateChalices()
        {
            // The box art is 300 px wide and covers two cells, which gives the pixel-to-unit factor.
            float unitsPerPixel = Board.CellSize * Size.x / 300f;

            for (int i = 0; i < GameRules.ChalicesPerBox; i++)
            {
                int column = i % ChalicesPerShelf;
                bool topShelf = i < ChalicesPerShelf;

                SpriteRenderer chalice = CreateRenderer("Chalice", 1);
                ShowSprite(chalice, Context.Assets.chalice);
                chalice.transform.localScale = MainRenderer.transform.localScale * ChaliceScale;
                chalice.transform.localPosition = new Vector3(
                    (column - (ChalicesPerShelf - 1) * 0.5f) * ShelfSpacingPx * unitsPerPixel,
                    (topShelf ? TopShelfPx : BottomShelfPx) * unitsPerPixel,
                    0f);
                chalices.Add(chalice);
            }
        }
    }
}
