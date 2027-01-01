using UnityEngine;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>
    /// What the age looks like. After the ambush in Chapter IV two years go by, and when they are over the galaxy belongs to the Catharsis:
    /// Darius Ancin holds the world on the main menu, and after him Lord Zark, Terra Imperia is filed under the Catharsis, and everything that is written or can be pressed
    /// is blood red. From Chapter V on the player chooses, in the settings.
    /// </summary>
    public static class Era
    {
        /// <summary>Tools > Nostravector > Preview Chapter IV's menu, and the same with either Orion Mascar among them.</summary>
        public const string Preview = "Nostravector.ZarkPreview", PreviewOrion = "Nostravector.ZarkOrionPreview", PreviewReigns = "Nostravector.OrionReignsPreview", PreviewZark = "Nostravector.ZarkBackPreview";

        /// <summary>Tools > Nostravector > Preview everybody who leaves Terra Imperia.</summary>
        public const string PreviewLeft = "Nostravector.LeftPreview";

        static bool Set(string key) =>
#if UNITY_EDITOR
            UnityEditor.SessionState.GetBool(key, false);
#else
            false;
#endif

        /// <summary>The two years are over.</summary>
        public static bool Skipped(ExpeditionSave save) => Set(Preview) || save != null && (save.chapter >= 5 || save.chapter == 4 && (save.station?.timeSkip ?? false));

        /// <summary>The chapter they have reached.</summary>
        public static int Chapter(ExpeditionSave save) => Set(Preview) ? Mathf.Max(4, save?.chapter ?? 0) : save?.chapter ?? 0;

        /// <summary>Orion Mascar was killed after his son was, and the Catharsis took what was left of him.</summary>
        public static bool OrionTaken(ExpeditionSave save) => !Set(PreviewReigns) && (Set(Preview) && Set(PreviewOrion)
            // The one choice where "well" means dead (Core/Fate.cs)
            || save?.station != null && save.station.chosenBadly.Contains(Fate.Croxian) && save.station.chosenWell.Contains(Fate.Orion));

        /// <summary>
        /// They killed Croxian Mascar at the siege of Janira Prime, and the Catharsis took what was left of him: his scythe in both hands. Whoever spared him never sees that.
        /// </summary>
        public static bool CroxianTaken(ExpeditionSave save) => Set(Preview) && Set(PreviewOrion) || Set(PreviewReigns) || (save?.station?.chosenBadly.Contains(Fate.Croxian) ?? false);

        /// <summary>They killed his son, and Orion Mascar is alive: he has gone to Terra Imperia.</summary>
        public static bool OrionVengeful(ExpeditionSave save) => Set(PreviewReigns)
            || (save?.station?.OrionEmbittered ?? false);

        /// <summary>
        /// He is the Grand Imperarch: from the day Thomas Hawthorne falls, for as long as he is left alive. In Chapter III he holds the main menu then, and from
        /// Chapter IV on he stands with the Catharsis, because what is left of Terra Imperia belongs to the Catharsis.
        /// </summary>
        public static bool OrionReigns(ExpeditionSave save) => OrionVengeful(save) && (Set(PreviewReigns) || save.station.OrionReigns || Skipped(save));

        /// <summary>Darius Ancin stands with the Catharsis, for as long as Chapter IV lasts. Before and after that his file is with the leaders, and so it is
        /// again once they know that it was never him.</summary>
        public static bool AncinTurned(ExpeditionSave save) => Skipped(save) && Chapter(save) == 4 && !ZarkBack(save);

        /// <summary>
        /// Lord Zark does not show himself in the story until much later. Darius Ancin holds the world on the main menu of Chapter IV, until the voice in the House
        /// of Commons has told them that he was a fake (Space/SpaceCommons.cs). From then on it is Zark, with Taravesh, Tajiri Juko and Draven. Their files, and
        /// his, stay redacted until they have been met, one by one (StationProgress.met).
        /// </summary>
        public static bool ZarkBack(ExpeditionSave save) => Set(Preview) && Set(PreviewZark) || (save?.station?.ancinFake ?? false);

        /// <summary>What is left of Thomas Hawthorne stands with him from the night on in which they have seen both of them, in Lord Zark's nightmare (Space/SpaceZark.cs).</summary>
        public static bool HawthorneBack(ExpeditionSave save) => ZarkBack(save) && (Set(Preview) && Set(PreviewZark) || (save?.station?.zarkDream ?? false));

        /// <summary>They have betrayed Terra Imperia, and their file is with the companions.</summary>
        /// <remarks>Whoever the Catharsis has taken is not with the companions any more.</remarks>
        public static bool Left(ExpeditionSave save, string who) => !(who == Fate.Croxian && CroxianTaken(save)) && (Set(PreviewLeft) || (save?.station?.Left(who) ?? false));

        /// <summary>Blood red: always in Chapter IV once the two years are over, and from Chapter V on if the player wants it.</summary>
        public static bool Red(ExpeditionSave save) => !Held && Skipped(save) && (Chapter(save) == 4 || GameSettings.BloodRed);

        /// <summary>They have only just woken, and nothing is red yet (Space/SpaceWakes.cs).</summary>
        public static bool Held;

        static StyleSheet blood;

        /// <summary>Every screen calls this with its root before it builds its views, and the menu again whenever another game is chosen.</summary>
        public static void Dress(VisualElement root, ExpeditionSave save)
        {
            CompanionFile.Kept = save;
            Diplomacy.Fly(save);
            bool red = Red(save);
            Palette.Red = red;
            if (red && blood == null) blood = Resources.Load<StyleSheet>("Menu/Blood");
            // Blood.uss is made out of all the others by Tools/blood.py. Each rule in it asks for this class.
            if (red && blood != null && !root.styleSheets.Contains(blood)) root.styleSheets.Add(blood);
            root.EnableInClassList("blood", red);
            root.Query<VectorEmblem>().ForEach(e => e.MarkDirtyRepaint());
            root.Query<SelectionMarker>().ForEach(e => e.MarkDirtyRepaint());
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { Palette.Red = Held = false; blood = null; }
    }
}
