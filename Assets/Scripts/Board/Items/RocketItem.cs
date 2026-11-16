namespace DreamCase
{
    /// <summary>Clears its whole row or column, one cell at a time, in both directions.</summary>
    public class RocketItem : SpecialItem
    {
        public RocketAxis Axis { get; private set; }

        public void SetAxis(RocketAxis axis)
        {
            Axis = axis;
            ShowSprite(MainRenderer, axis == RocketAxis.Horizontal
                ? Context.Assets.rocketHorizontal
                : Context.Assets.rocketVertical);
        }

        protected override void Explode()
        {
            Context.Explosions.FireRocket(Cell, Axis, false);
        }
    }
}
