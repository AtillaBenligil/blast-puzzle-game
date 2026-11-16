namespace DreamCase
{
    /// <summary>Damages every cell in a 5x5 square around itself.</summary>
    public class TntItem : SpecialItem
    {
        protected override void OnBound()
        {
            ShowSprite(MainRenderer, Context.Assets.tnt);
        }

        protected override void Explode()
        {
            Context.Explosions.ExplodeArea(Cell, GameRules.TntRadius);
        }
    }
}
