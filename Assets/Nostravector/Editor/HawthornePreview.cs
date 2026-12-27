using UnityEditor;

namespace Nostravector.EditorTools
{
    /// <summary>Shows the main menu of Chapter III, whoever is being played and however far they are. Nothing is saved, and it is off again when Unity is closed.</summary>
    static class HawthornePreview
    {
        const string Entry = "Tools/Nostravector/Preview Hawthorne's menu";

        [UnityEditor.MenuItem(Entry)]
        static void Toggle()
        {
            bool on = !SessionState.GetBool(MainMenuController.HawthornePreview, false);
            SessionState.SetBool(MainMenuController.HawthornePreview, on);
            if (on) { SessionState.SetBool(MainMenuController.VillainPreview, false); SessionState.SetBool(Era.Preview, false); }
        }

        [UnityEditor.MenuItem(Entry, true)]
        static bool Check()
        {
            Menu.SetChecked(Entry, SessionState.GetBool(MainMenuController.HawthornePreview, false));
            return true;
        }
    }
}
