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
        /// <summary>you, wanderer, resident, home, pad, city, wonder, camp, region, animal, or empty for the station.</summary>
        public string name, style = "";
        public double latitude, longitude;
        /// <summary>For the list beside the map: where that is, in words. Null leaves them out of the list.</summary>
        public string where;
    }

    /// <summary>
    /// The map. It shows the whole Earth or the country around the player, and the player decides who is on it: their wanderers, the
    /// residents, homes, teleporters, the cities and wonders, and the animals nearby. Whatever stands close together shares a dot.
    /// </summary>
    public partial class FrontierView
    {
        public static readonly string[] Layers = { "Wanderers", "Residents", "Homes", "Teleporters", "Places", "Animals" };
        /// <summary>What each kind of dot belongs to, and what many of them are called.</summary>
        static readonly Dictionary<string, (int layer, string many)> Styles = new Dictionary<string, (int, string)>
        {
            ["wanderer"] = (0, "wanderers"), ["resident"] = (1, "residents"), ["home"] = (2, "homes"), ["pad"] = (3, "teleporters"),
            ["city"] = (4, "cities"), ["wonder"] = (4, "wonders"), ["camp"] = (4, "camps"), ["region"] = (4, ""), ["animal"] = (5, "animals")
        };
        static readonly string[] Before = { "you", "", "wanderer", "city", "wonder", "camp", "resident", "pad", "home", "animal", "region" };
        static readonly float[] Aside = { 0f, 18f, -18f, 34f, -34f, 50f, -50f };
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
                chip[i].label = Layers[i];
                chip[i].EnableInClassList("is-chosen", LayerOn(i));
            }
            chip[Layers.Length].label = !MapNear ? "Show nearby" : worldName == "Earth" ? "Show the Earth" : "Show all of " + worldName;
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
            atlasTitle.text = near != null ? "NEARBY" : worldName.ToUpperInvariant();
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
                bool alone = s.style == "you" || s.style == "" || s.style == "region";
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
            // Every name looks for room beside its dot, the player's first and the landscapes' last.
            groups = groups.OrderBy(g => Array.IndexOf(Before, g.style)).ToList();
            var taken = groups.Where(g => g.style != "region").Select(g => new Rect(g.at.x * wide - 7f, g.at.y * high - 7f, 14f, 14f)).ToList();
            var sides = new Vector2[5];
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
                text.text = names.Count <= 2 ? string.Join(", ", names) : style == "animal" && names.TrueForAll(n => n == names[0]) ? $"{names[0]} \u00d7 {names.Count}" : $"{names.Count} {Styles[style].many}";
                float width = text.text.Length * (Mobile.On ? 7.7f : 8.5f) + 16f, x = at.x * wide, y = at.y * high;
                text.style.width = width;
                Rect box = default;
                bool Fits(Vector2 off)
                {
                    box = new Rect(x + off.x, y + off.y, width, 21f);
                    var tried = box;
                    return box.x >= 0f && box.xMax <= wide && box.y >= 0f && box.yMax <= high && !taken.Exists(r => r.Overlaps(tried));
                }
                Vector2 spot = new Vector2(-width * 0.5f, -10f);
                bool free;
                if (style == "region")
                {
                    int side = Array.FindIndex(Aside, up => Fits(spot + new Vector2(0f, up)));
                    free = side >= 0;
                    if (free) spot.y += Aside[side];
                }
                else
                {
                    sides[0] = new Vector2(10f, -11f); sides[1] = new Vector2(-width - 10f, -11f); sides[2] = new Vector2(-width * 0.5f, 10f); sides[3] = new Vector2(-width * 0.5f, -32f); sides[4] = new Vector2(8f, 7f);
                    int side = Array.FindIndex(sides, Fits);
                    free = side >= 0;
                    if (free) spot = sides[side];
                    else if (Styles.TryGetValue(style, out var kind) && kind.layer > 2) { }      // the list still names it
                    else
                    {
                        // People are never left without a name: it moves away line by line.
                        spot = x > wide * 0.8f ? sides[1] : sides[0];
                        float line = y > high * 0.82f ? -22f : 22f;
                        for (int tries = 0; tries < 7 && !(free = Fits(spot)); tries++) spot.y += line;
                        free = true;
                    }
                }
                text.style.display = free ? DisplayStyle.Flex : DisplayStyle.None;
                if (!free) continue;
                taken.Add(box);
                // Inside the dot everything counts from its corner.
                text.style.left = spot.x + 5f;
                text.style.top = spot.y + 5f;
            }
            List(spots);
        }

        static bool Wanted(string style)
        {
            return !Styles.TryGetValue(style, out var kind) || LayerOn(kind.layer);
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
            Add("CITIES", "city");
            Add("WONDERS", "wonder");
            Add("IN THE WILD", "camp");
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
