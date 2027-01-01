using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>The star map on the phone: the whole Milky Way above, and below it whatever is known about the star that was chosen.</summary>
    public partial class PhoneView
    {
        const int Found = 40, Neighbours = 6;

        /// <summary>How far the story has come. The flags on the map change with it.</summary>
        public Func<int> Chapter = () => 1;
        /// <summary>The other galaxies they have been to (Galaxies.cs), and the one that is on the map. Empty for the Milky Way.</summary>
        public Func<List<string>> Beyond = () => new List<string>();
        string shown = "";

        void Stars()
        {
            int chapter = Chapter();
            var known = Beyond();
            if (!known.Contains(shown)) shown = "";
            var here = shown.Length > 0 ? Galaxy.Get(shown) : Galaxy.Sol;
            Title(Galaxies.Name(shown), $"{Galaxy.In(shown).Length:N0} star systems");
            var sky = Box("stars__sky");
            page.Add(sky);
            var map = new StarMap(chapter, shown) { Here = here };
            map.AddToClassList("stars__map");
            sky.Add(map);
            var closer = Box("stars__keys");
            closer.Add(Round("plus", "stars__key", () => map.Zoom(1.3f), "closer"));
            closer.Add(Round("minus", "stars__key", () => map.Zoom(0.77f), "farther"));
            // From one galaxy to the next, once there is more than one
            if (known.Count > 0) closer.Add(Round("spiral", "stars__key", () => { int at = known.IndexOf(shown); shown = at + 1 < known.Count ? known[at + 1] : ""; Build(); }, "galaxy"));
            sky.Add(closer);
            var search = Field("phone__search", 24, "Search for a star, a world or a realm");
            page.Add(search);
            var list = Scroll();
            frame = map.Tick;

            void Choose(StarSystem s)
            {
                Here.id = s.id;
                search.SetValueWithoutNotify("");
                map.Choose(s);
                AudioDirector.Instance?.Play(Cue.Adjust);
                Tell(s);
                list.scrollOffset = Vector2.zero;
                FocusSoon(null);
            }

            void Tell(StarSystem s)
            {
                list.Clear();
                string flag = s.Flag(chapter);
                list.Add(Line("stars__title", s.name));
                list.Add(Line("stars__under", $"{s.starType}  \u00b7  {(s == here ? shown.Length > 0 ? "The heart of it" : "You are here" : Far(s, here) + " from " + here.name)}"));
                var banner = Line("stars__flag", flag);
                if (Galaxy.Banner(flag) is Color32 c) banner.style.color = Color.Lerp(c, Color.white, 0.25f);
                list.Add(banner);
                list.Add(Line("stars__about", s.About(chapter)));
                list.Add(Line("phone__group", "WORLDS"));
                bool first = true;
                foreach (var w in s.worlds.Where(w => !w.minor)) { var row = WorldRow(s, w, chapter); row.first = first; first = false; list.Add(row); }
                list.Add(Line("phone__group", "NEAREST STARS"));
                foreach (var o in Galaxy.Near(s, Neighbours)) list.Add(StarRow(o, s, chapter, Choose));
            }

            search.RegisterValueChangedCallback(e =>
            {
                string wanted = e.newValue.Trim();
                if (wanted.Length == 0) { Tell(Galaxy.Get(Here.id)); return; }
                list.Clear();
                var found = Search(wanted, chapter, here);
                foreach (var o in found.Take(Found)) list.Add(StarRow(o, here, chapter, Choose));
                if (found.Count == 0) list.Add(Line("phone__note", "No star, world or realm by that name."));
                else if (found.Count > Found) list.Add(Line("phone__note", $"And {found.Count - Found} more."));
            });
            OnEnter(search, () => { string wanted = search.value.Trim(); var found = wanted.Length > 0 ? Search(wanted, chapter, here) : null; if (found?.Count > 0) { search.Blur(); Choose(found[0]); } });

            map.Picked = Choose;
            var start = Galaxy.Get(Here.id) is StarSystem before && before.galaxy == shown ? before : here;
            Here.id = start.id;
            map.Choose(start, true);
            Tell(start);
        }

        /// <summary>Stars whose name begins like that come first, then the rest, the nearest to Sol first.</summary>
        static List<StarSystem> Search(string wanted, int chapter, StarSystem here)
        {
            bool Has(string text) => text.IndexOf(wanted, StringComparison.OrdinalIgnoreCase) >= 0;
            return Galaxy.In(here.galaxy).Where(s => Has(s.name) || Has(Galaxy.Realm(s.Flag(chapter))) || s.worlds.Any(w => Has(w.name)))
                .OrderBy(s => s.name.StartsWith(wanted, StringComparison.OrdinalIgnoreCase) ? 0 : Has(s.name) ? 1 : s.worlds.Any(w => Has(w.name)) ? 2 : 3).ThenBy(s => Galaxy.Distance(s, here)).ToList();
        }

        static string Far(StarSystem a, StarSystem b) => Galaxy.Distance(a, b).ToString("N0", CultureInfo.InvariantCulture) + " light-years";

        static PhoneKey StarRow(StarSystem s, StarSystem from, int chapter, Action<StarSystem> chosen)
        {
            string flag = s.Flag(chapter);
            return Spotted("star", s.hole ? new Color(1f, 0.75f, 0.47f) : Galaxy.Colour(s.colour, Color.white), s.name, s == from ? s.starType : $"{Far(s, from)}  \u00b7  {Galaxy.Realm(flag)}", null, () => chosen(s), "star." + s.id);
        }

        /// <summary>A world has nothing to press yet, but the keyboard and the gamepad walk down the page along them.</summary>
        static PhoneKey WorldRow(StarSystem s, StarWorld w, int chapter)
        {
            string realm = Galaxy.Realm(w.Flag(chapter));
            int moons = s.worlds.Count(o => o.minor && o.parent == w.id);
            var more = new List<string>();
            if (w.Temperature.Length > 0) more.Add(w.Temperature);
            if (w.parent.Length > 0) more.Add("circles " + (Array.Find(s.worlds, o => o.id == w.parent)?.name ?? "a planet"));
            if (moons > 0) more.Add(moons == 1 ? "1 smaller moon" : $"{moons} smaller moons");
            // Whose it is only where that is not whose star it is.
            if (w.kind != "gas" && realm != Galaxy.Realm(s.Flag(chapter))) more.Insert(0, realm);
            var row = Spotted("world", w.Colour, w.name, $"{w.type}  \u00b7  {w.weather}", string.Join("  \u00b7  ", more), null, "world." + w.id);
            if (w.parent.Length > 0) row.AddToClassList("star--moon");
            return row;
        }

        static PhoneKey Spotted(string style, Color colour, string name, string words, string more, Action chosen, string key)
        {
            var row = new PhoneKey("star star--" + style, chosen, key);
            var dot = Box("star__dot");
            dot.style.backgroundColor = colour;
            row.Add(dot);
            var text = Box("star__text");
            text.Add(Line("star__name", name));
            text.Add(Line("star__words", words));
            if (!string.IsNullOrEmpty(more)) text.Add(Line("star__words", more));
            row.Add(text);
            return row;
        }
    }
}
