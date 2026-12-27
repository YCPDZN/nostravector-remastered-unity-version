using UnityEditor;

namespace Nostravector.EditorTools
{
    /// <summary>Shows the main menu as a villain sees it, whoever is being played. Nothing is saved, and it is off again when Unity is closed.</summary>
    static class VillainPreview
    {
        const string Entry = "Tools/Nostravector/Preview the villain's menu";

        [UnityEditor.MenuItem(Entry)]
        static void Toggle()
        {
            bool on = !SessionState.GetBool(MainMenuController.VillainPreview, false);
            SessionState.SetBool(MainMenuController.VillainPreview, on);
            if (on) { SessionState.SetBool(MainMenuController.HawthornePreview, false); SessionState.SetBool(Era.Preview, false); }
        }

        [UnityEditor.MenuItem(Entry, true)]
        static bool Check()
        {
            Menu.SetChecked(Entry, SessionState.GetBool(MainMenuController.VillainPreview, false));
            return true;
        }
    }
}
