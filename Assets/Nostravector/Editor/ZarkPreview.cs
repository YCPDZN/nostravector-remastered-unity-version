using UnityEditor;

namespace Nostravector.EditorTools
{
    /// <summary>
    /// Chapter IV after the ambush, whoever is being played and however far they are: Darius Ancin on the main menu, everything blood red, in the
    /// game too, and Terra Imperia filed under the Catharsis. Nothing is saved, and it is off again when Unity is closed.
    /// </summary>
    static class ZarkPreview
    {
        const string Entry = "Tools/Nostravector/Preview Chapter IV's menu", Taken = "Tools/Nostravector/Preview Chapter IV's menu, with what is left of Orion",
            Alive = "Tools/Nostravector/Preview Chapter IV's menu, with Orion left alive",
            Lord = "Tools/Nostravector/Preview Lord Zark's menu", LordTaken = Lord + ", with what is left of Orion", LordAlive = Lord + ", with Orion left alive",
            Left = "Tools/Nostravector/Preview everybody who leaves Terra Imperia";

        [UnityEditor.MenuItem(Entry)]
        static void Toggle() => Show(false, false);

        [UnityEditor.MenuItem(Taken)]
        static void ToggleTaken() => Show(true, false);

        /// <summary>The Grand Imperarch Orion Mascar.</summary>
        [UnityEditor.MenuItem(Alive)]
        static void ToggleAlive() => Show(false, true);

        static bool Now(bool orion, bool alive) => SessionState.GetBool(Era.Preview, false) && SessionState.GetBool(Era.PreviewOrion, false) == orion && SessionState.GetBool(Era.PreviewReigns, false) == alive && !SessionState.GetBool(Era.PreviewZark, false);

        static void Show(bool orion, bool alive)
        {
            bool on = !Now(orion, alive);
            SessionState.SetBool(Era.PreviewZark, false);
            SessionState.SetBool(Era.PreviewReigns, on && alive);
            SessionState.SetBool(Era.Preview, on);
            SessionState.SetBool(Era.PreviewOrion, on && orion);
            if (!on) return;
            SessionState.SetBool(MainMenuController.VillainPreview, false);
            SessionState.SetBool(MainMenuController.HawthornePreview, false);
            SessionState.SetBool(MainMenuController.AlonePreview, false);
        }

        /// <summary>After the nightmare: Lord Zark with Hawthorne, Draven, Taravesh and Tajiri Juko, and with either Orion Mascar.</summary>
        [UnityEditor.MenuItem(Lord)] static void ToggleLord() => ShowLord(false, false);
        [UnityEditor.MenuItem(LordTaken)] static void ToggleLordTaken() => ShowLord(true, false);
        [UnityEditor.MenuItem(LordAlive)] static void ToggleLordAlive() => ShowLord(false, true);

        static bool Shows(bool orion, bool alive) => SessionState.GetBool(Era.Preview, false) && SessionState.GetBool(Era.PreviewZark, false)
            && SessionState.GetBool(Era.PreviewOrion, false) == orion && SessionState.GetBool(Era.PreviewReigns, false) == alive;

        static void ShowLord(bool orion, bool alive)
        {
            bool on = !Shows(orion, alive);
            SessionState.SetBool(Era.PreviewZark, false);
            // The rest is as for Darius Ancin's
            if (Now(orion, alive) != on) Show(orion, alive);
            SessionState.SetBool(Era.PreviewZark, on);
        }

        [UnityEditor.MenuItem(Lord, true)] static bool CheckLord() { Menu.SetChecked(Lord, Shows(false, false)); return true; }
        [UnityEditor.MenuItem(LordTaken, true)] static bool CheckLordTaken() { Menu.SetChecked(LordTaken, Shows(true, false)); return true; }
        [UnityEditor.MenuItem(LordAlive, true)] static bool CheckLordAlive() { Menu.SetChecked(LordAlive, Shows(false, true)); return true; }

        /// <summary>James Brown, Tigris, Malia de Toro, Croxian Mascar and Silas Brennan among the companions in the Nostrapedia.</summary>
        [UnityEditor.MenuItem(Left)]
        static void ToggleLeft() => SessionState.SetBool(Era.PreviewLeft, !SessionState.GetBool(Era.PreviewLeft, false));

        [UnityEditor.MenuItem(Left, true)]
        static bool CheckLeft()
        {
            Menu.SetChecked(Left, SessionState.GetBool(Era.PreviewLeft, false));
            return true;
        }

        [UnityEditor.MenuItem(Entry, true)]
        static bool Check()
        {
            Menu.SetChecked(Entry, Now(false, false));
            return true;
        }

        [UnityEditor.MenuItem(Taken, true)]
        static bool CheckTaken()
        {
            Menu.SetChecked(Taken, Now(true, false));
            return true;
        }

        [UnityEditor.MenuItem(Alive, true)]
        static bool CheckAlive()
        {
            Menu.SetChecked(Alive, Now(false, true));
            return true;
        }
    }
}
