using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>In space there is a view of its own. Of this one it borrows what has to do with people: name tags, conversations and bouts.</summary>
    public partial class FrontierView
    {
        static readonly string[] Unwanted = { "compass", "corner", "tank", "heatBox", "plan", "prompt", "hints", "barTop", "barBottom", "speech", "skip", "craft", "atlas", "fader", "drift" };

        /// <summary>Puts away everything else, and gives up the names that the other view looks for.</summary>
        public void Guest(VisualElement root)
        {
            foreach (string name in Unwanted)
            {
                var e = root.Q(name);
                if (e == null) continue;
                e.style.display = DisplayStyle.None;
                e.name = "";
            }
            root.pickingMode = screen.pickingMode = PickingMode.Ignore;
            screen.name = "";
        }
    }
}
