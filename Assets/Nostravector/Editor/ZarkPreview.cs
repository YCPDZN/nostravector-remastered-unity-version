using UnityEditor;

namespace Nostravector.EditorTools
{
    /// <summary>
    /// Chapter IV after the ambush, whoever is being played and however far they are: Lord Zark on the main menu, everything blood red, in the
    /// game too, and Terra Imperia filed under the Catharsis. Nothing is saved, and it is off again when Unity is closed.
    /// </summary>
    static class ZarkPreview
    {
        const string Entry = "Tools/Nostravector/Preview Zark's menu", Taken = "Tools/Nostravector/Preview Zark's menu, with Orion";

        [UnityEditor.MenuItem(Entry)]
        static void Toggle() => Show(false);

        [UnityEditor.MenuItem(Taken)]
        static void ToggleTaken() => Show(true);

        static void Show(bool orion)
        {
            bool on = !(SessionState.GetBool(Era.Preview, false) && SessionState.GetBool(Era.PreviewOrion, false) == orion);
            SessionState.SetBool(Era.Preview, on);
            SessionState.SetBool(Era.PreviewOrion, on && orion);
            if (!on) return;
            SessionState.SetBool(MainMenuController.VillainPreview, false);
            SessionState.SetBool(MainMenuController.HawthornePreview, false);
        }

        [UnityEditor.MenuItem(Entry, true)]
        static bool Check()
        {
            Menu.SetChecked(Entry, SessionState.GetBool(Era.Preview, false) && !SessionState.GetBool(Era.PreviewOrion, false));
            return true;
        }

        [UnityEditor.MenuItem(Taken, true)]
        static bool CheckTaken()
        {
            Menu.SetChecked(Taken, SessionState.GetBool(Era.Preview, false) && SessionState.GetBool(Era.PreviewOrion, false));
            return true;
        }
    }
}
