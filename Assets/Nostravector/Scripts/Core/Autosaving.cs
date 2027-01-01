using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>The word AUTOSAVING in the corner for a moment, each time the game writes itself down by the clock. Not for what the story saves, or it would be there all the time.</summary>
    public static class Autosaving
    {
        const string Name = "autosaving";
        const long Stays = 2200;

        public static void Show(UIDocument document)
        {
            var screen = document == null || document.rootVisualElement == null ? null : document.rootVisualElement.Q("screen") ?? document.rootVisualElement;
            if (screen == null) return;
            var sign = screen.Q<Label>(Name);
            if (sign == null)
            {
                sign = new Label("AUTOSAVING") { name = Name, pickingMode = PickingMode.Ignore };
                sign.AddToClassList("autosaving");
                screen.Add(sign);
            }
            sign.BringToFront();
            // It has to be there without it for a frame, or it would not fade in
            sign.schedule.Execute(() => sign.AddToClassList("is-on")).StartingIn(20);
            sign.schedule.Execute(() => sign.RemoveFromClassList("is-on")).StartingIn(Stays);
        }
    }
}
