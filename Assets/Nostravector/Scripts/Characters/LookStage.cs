namespace Nostravector
{
    /// <summary>Wherever somebody stands while their looks are chosen: the ridge of the main menu, or a picture in the pause menu.</summary>
    public interface ILookStage
    {
        SpeciesCatalog Catalog { get; }
        /// <param name="dusk">How dark their deeds have made their clothes, 0 to 1.</param>
        void Show(WandererLook look, float dusk = 0f);
    }
}
