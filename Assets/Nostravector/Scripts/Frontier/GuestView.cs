using UnityEngine;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>
    /// The same screen in space as on Earth: the corner, the compass, the tank, the suit, prompts, keys, conversations, bouts and the map.
    /// SpaceView adds only what a ship has: the dash, the marks on the glass, the desks of a station and the map of the galaxy.
    /// </summary>
    public partial class FrontierView
    {
        /// <summary>What the other view has as well, and draws itself.</summary>
        static readonly string[] Unwanted = { "barTop", "barBottom", "skip", "fader" };

        /// <summary>The world that the map shows.</summary>
        string worldName = "Earth";
        /// <summary>A line under the level. Null for how many residents are near, as on Earth.</summary>
        string purse;
        VisualElement[] all, walked;
        Label noticeNote;

        /// <summary>Puts away everything else, and gives up the names that the other view looks for.</summary>
        public void Guest(VisualElement root)
        {
            all = new[] { corner, compass, tank, heatBox, prompt, hints, log, root.Q("plan") };
            walked = new[] { compass, tank, heatBox, hints };
            foreach (string name in Unwanted)
            {
                var e = root.Q(name);
                if (e == null) continue;
                e.style.display = DisplayStyle.None;
                e.name = "";
            }
            root.pickingMode = screen.pickingMode = PickingMode.Ignore;
            screen.name = "";
            noticeNote = new Label { pickingMode = PickingMode.Ignore };
            noticeNote.AddToClassList("space__noticenote");
            notice.Add(noticeNote);
            purse = "";
        }

        /// <summary>A choice asked in the middle of a scene stands above the black bar, which the other view draws.</summary>
        public void Films(bool on) => talk.EnableInClassList("talk--film", on);

        /// <param name="covered">A scene, a desk or the galaxy has the screen.</param>
        /// <param name="flies">They sit in the ship: no compass, no jetpack, and other keys.</param>
        public void Guests(bool covered, bool flies)
        {
            foreach (var e in all) e.style.visibility = covered || flies && System.Array.IndexOf(walked, e) >= 0 ? Visibility.Hidden : Visibility.Visible;
        }

        public void Purse(string text) => purse = text ?? "";
        /// <summary>Where nobody can tell the time by a sun.</summary>
        public void Hour(string text) => hour.text = text;

        /// <summary>With a line under it.</summary>
        public void Notice(string small, string big, float seconds, string below)
        {
            Notice(small, big, seconds);
            if (noticeNote == null)
            {
                // On Earth, where the style sheet of space is not there
                noticeNote = new Label { pickingMode = PickingMode.Ignore };
                noticeNote.AddToClassList("notice__small");
                noticeNote.style.fontSize = Mobile.On ? 16f : 20f;
                noticeNote.style.letterSpacing = 1f;
                noticeNote.style.marginTop = 10f;
                noticeNote.style.maxWidth = 900f;
                noticeNote.style.whiteSpace = WhiteSpace.Normal;
                notice.Add(noticeNote);
            }
            noticeNote.text = Keymap.Words(below);
            noticeNote.style.display = string.IsNullOrEmpty(below) ? DisplayStyle.None : DisplayStyle.Flex;
        }

        /// <summary>The suit, by the name of what wears it down.</summary>
        public void Suit(float left, string says, bool cold)
        {
            Heat(left, says);
            string name = cold ? "SUIT HEAT" : "SUIT PROTECTION";
            heatText.text = left < 30f ? name + " CRITICAL" : name;
        }

        /// <summary>The map is of this world from now on.</summary>
        public void Globe(string name, Texture2D picture)
        {
            worldName = name;
            earth = new StyleBackground(picture);
            NameChips();
        }
    }
}
