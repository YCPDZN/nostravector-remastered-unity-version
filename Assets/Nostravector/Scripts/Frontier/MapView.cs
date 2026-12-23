using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>Somebody or something on the map.</summary>
    public class MapSpot
    {
        /// <summary>you, wanderer, resident, home, pad, or empty for the station.</summary>
        public string name, style = "";
        public double latitude, longitude;
        /// <summary>For the list beside the map: where that is, in words. Null leaves them out of the list.</summary>
        public string where;
    }

    /// <summary>
    /// The map. It shows the whole Earth or the country around the player, and the player decides who is on it: their wanderers, the
    /// residents, homes and teleporters. People who stand close together share a dot.
    /// </summary>
    public partial class FrontierView
    {
        public static readonly string[] Layers = { "Wanderers", "Residents", "Homes", "Teleporters" };
        static readonly string[] Styles = { "wanderer", "resident", "home", "pad" };
        const int ListMost = 80;

        /// <summary>Raised when a layer was switched or the map changed between Earth and nearby.</summary>
        public event Action MapChanged;

        VisualElement chips;
        ScrollView atlasList;
        Label atlasTitle;
        readonly List<MenuItem> chip = new List<MenuItem>();
        readonly List<VisualElement> pins = new List<VisualElement>();
        StyleBackground earth;
        string listed;

        public bool MapNear { get; private set; }

        public static bool LayerOn(int layer) => PlayerPrefs.GetInt("map." + Layers[layer], 1) != 0;

        void FindMap(VisualElement root)
        {
            chips = root.Q("atlasChips"); atlasList = root.Q<ScrollView>("atlasList"); atlasTitle = root.Q<Label>("atlasTitle");
            atlasList.verticalScrollerVisibility = atlasList.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            atlasList.focusable = false;
            atlas.style.visibility = Visibility.Hidden;
            for (int i = 0; i < Layers.Length + 1; i++)
            {
                int which = i;
                var c = new MenuItem();
                c.AddToClassList("atlas__chip");
                c.Chosen += () => Toggle(which);
                chip.Add(c);
                chips.Add(c);
            }
            NameChips();
        }

        void NameChips()
        {
            for (int i = 0; i < Layers.Length; i++)
            {
                chip[i].label = Mobile.On ? Layers[i] : $"{i + 1}  {Layers[i]}";
                chip[i].EnableInClassList("is-chosen", LayerOn(i));
            }
            chip[Layers.Length].label = (Mobile.On ? "" : "N  ") + (MapNear ? "Show the Earth" : "Show nearby");
        }

        /// <summary>One of the layers, or with the number after them Earth and nearby.</summary>
        public void Toggle(int which)
        {
            if (which < Layers.Length) PlayerPrefs.SetInt("map." + Layers[which], LayerOn(which) ? 0 : 1);
            else MapNear = !MapNear;
            AudioDirector.Instance?.Play(Cue.Adjust);
            NameChips();
            MapChanged?.Invoke();
        }

        void MoveChip(int by)
        {
            if (by == 0) return;
            int i = chip.IndexOf(screen.focusController.focusedElement as MenuItem);
            chip[(Mathf.Max(i, 0) + by + chip.Count) % chip.Count].Focus();
        }

        /// <summary>A finger came down on the map but not on one of its buttons or the list.</summary>
        public bool MapTapped => MapOpen && Mobile.Tapped && !Mobile.TappedOn(chips) && !Mobile.TappedOn(atlasList);

        public void Map(bool open, string note)
        {
            bool opening = open && !MapOpen;
            MapOpen = open;
            Show(atlas, open);
            atlas.style.visibility = open ? Visibility.Visible : Visibility.Hidden;
            Show(hints, !open);
            atlasNote.text = note;
            if (opening) chip[0].Focus();
            if (!open) screen.Focus();
        }

        /// <param name="near">Null for the whole Earth. Otherwise the picture of the ground around the player.</param>
        /// <param name="place">Turns a latitude and longitude into a place on the sheet, 0 to 1 from the left and from the top; null when it is off the sheet.</param>
        public void Spots(List<MapSpot> spots, Texture2D near, Func<double, double, Vector2?> place)
        {
            atlasTitle.text = near != null ? "NEARBY" : "EARTH";
            sheet.EnableInClassList("atlas__sheet--near", near != null);
            sheet.style.backgroundImage = near != null ? new StyleBackground(near) : earth;
            float wide = sheet.resolvedStyle.width, high = sheet.resolvedStyle.height;
            if (float.IsNaN(wide) || wide < 1f) { wide = 1400f; high = 700f; }

            var shown = spots.Where(s => Wanted(s.style)).ToList();
            var groups = new List<(Vector2 at, string style, List<string> names)>();
            foreach (var s in shown)
            {
                var spot = place(s.latitude, s.longitude);
                if (!spot.HasValue) continue;
                bool alone = s.style == "you" || s.style == "";
                int known = alone ? -1 : groups.FindIndex(g => g.style == s.style && Mathf.Abs(g.at.x - spot.Value.x) * wide < 15f && Mathf.Abs(g.at.y - spot.Value.y) * high < 15f);
                if (known >= 0) groups[known].names.Add(s.name); else groups.Add((spot.Value, s.style, new List<string> { s.name }));
            }

            while (pins.Count < groups.Count)
            {
                var pin = new VisualElement { pickingMode = PickingMode.Ignore };
                var label = new Label { pickingMode = PickingMode.Ignore };
                label.AddToClassList("atlas__name");
                pin.Add(label);
                sheet.Add(pin);
                pins.Add(pin);
            }
            // Names that would lie on top of each other move down a line.
            var taken = new List<Rect>();
            for (int i = 0; i < pins.Count; i++)
            {
                pins[i].style.display = i < groups.Count ? DisplayStyle.Flex : DisplayStyle.None;
                if (i >= groups.Count) continue;
                var (at, style, names) = groups[i];
                pins[i].ClearClassList();
                pins[i].AddToClassList("atlas__dot");
                if (style.Length > 0) pins[i].AddToClassList("atlas__dot--" + style);
                pins[i].style.left = Length.Percent(at.x * 100f);
                pins[i].style.top = Length.Percent(at.y * 100f);
                var text = (Label)pins[i][0];
                text.text = names.Count <= 2 ? string.Join(", ", names) : $"{names.Count} {(style == "wanderer" ? "wanderers" : style == "home" ? "homes" : style == "pad" ? "teleporters" : "residents")}";
                bool left = at.x > 0.80f;
                text.EnableInClassList("atlas__name--left", left);
                float width = text.text.Length * (Mobile.On ? 7.7f : 8.5f) + 16f;
                text.style.width = width;
                var box = new Rect(at.x * wide + (left ? -width - 10f : 10f), at.y * high - 11f, width, 21f);
                float line = at.y > 0.82f ? -22f : 22f;      // away from the edge
                int tries = 0;
                while (tries < 7 && taken.Exists(r => r.Overlaps(box))) { box.y += line; tries++; }
                taken.Add(box);
                text.style.translate = tries > 0 ? new Translate(0f, tries * line) : new StyleTranslate(StyleKeyword.Null);
            }
            List(spots);
        }

        static bool Wanted(string style)
        {
            int i = Array.IndexOf(Styles, style);
            return i < 0 || LayerOn(i);
        }

        /// <summary>Who is where, in words. Rebuilt only when something changed, so it can be scrolled in peace.</summary>
        void List(List<MapSpot> spots)
        {
            var text = new List<(string line, bool head)>();
            void Add(string heading, string style)
            {
                var some = spots.Where(s => s.style == style && s.where != null).OrderBy(s => s.name).ToList();
                if (some.Count == 0 || !Wanted(style)) return;
                text.Add((heading, true));
                foreach (var s in some.Take(ListMost)) text.Add(($"{s.name}\n<color=#7F899C>{s.where}</color>", false));
                if (some.Count > ListMost) text.Add(($"and {some.Count - ListMost} more", false));
            }
            foreach (var s in spots) if (s.style == "you") text.Add(($"{s.name}\n<color=#7F899C>{s.where}</color>", false));
            Add("YOUR WANDERERS", "wanderer");
            Add("RESIDENTS", "resident");
            string all = string.Join("|", text.Select(t => t.line));
            if (all == listed) return;
            listed = all;
            atlasList.Clear();
            foreach (var (line, head) in text)
            {
                var label = new Label(line);
                label.AddToClassList(head ? "atlas__group" : "atlas__line");
                atlasList.Add(label);
            }
        }
    }
}
