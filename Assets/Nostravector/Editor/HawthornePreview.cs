using UnityEditor;

namespace Nostravector.EditorTools
{
    /// <summary>Shows the main menu of Chapter III, whoever is being played and however far they are. Nothing is saved, and it is off again when Unity is closed.</summary>
    static class HawthornePreview
    {
        const string Entry = "Tools/Nostravector/Preview Hawthorne's menu", After = "Tools/Nostravector/Preview Hawthorne's menu, with Orion after him";

        [UnityEditor.MenuItem(Entry)]
        static void Toggle() => Show(false);

        /// <summary>Hawthorne is dead, and so is Croxian: Orion Mascar is the Grand Imperarch.</summary>
        [UnityEditor.MenuItem(After)]
        static void ToggleAfter() => Show(true);

        static bool Now(bool orion) => SessionState.GetBool(MainMenuController.HawthornePreview, false) && SessionState.GetBool(Era.PreviewReigns, false) == orion;

        static void Show(bool orion)
        {
            bool on = !Now(orion);
            SessionState.SetBool(Era.PreviewReigns, on && orion);
            SessionState.SetBool(MainMenuController.HawthornePreview, on);
            if (on) { SessionState.SetBool(MainMenuController.VillainPreview, false); SessionState.SetBool(Era.Preview, false); }
        }

        [UnityEditor.MenuItem(Entry, true)]
        static bool Check()
        {
            Menu.SetChecked(Entry, Now(false));
            return true;
        }

        [UnityEditor.MenuItem(After, true)]
        static bool CheckAfter()
        {
            Menu.SetChecked(After, Now(true));
            return true;
        }
    }
}
