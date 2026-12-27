using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// One deck of a ship as somebody inside sees it: walls, floor, windows, doors that slide, and what stands in the rooms. Decks.cs says
    /// where all of it is. Only the deck one is on is ever drawn.
    /// </summary>
    public class DecksView : MonoBehaviour
    {
        /// <summary>What a ship is painted in, inside.</summary>
        public struct Paint
        {
            public Color wall, pale, dark, floor, trim, light, glow, cloth;

            public static Paint Of(Decks plan)
            {
                var d = plan.ship;
                if (plan.jewel) return new Paint { wall = Items.Hex(0xD8D0C0), pale = Items.Hex(0xF4EFE4), dark = Items.Hex(0x8A7A60), floor = Items.Hex(0xE2DCD0), trim = Items.Hex(0xD9A94A), light = Items.Hex(0xFFE6B8), glow = Items.Hex(0xFFDCA0), cloth = Items.Hex(0x7A2432) };
                if (d.number == ShipDesign.Nostra) return new Paint { wall = Items.Hex(0x4A525E), pale = Items.Hex(0x7C8694), dark = Items.Hex(0x1C2028), floor = Items.Hex(0x4A5362), trim = Items.Hex(0xD0A048), light = Items.Hex(0xBFD8FF), glow = Items.Hex(0xFFB45A), cloth = Items.Hex(0x2C3E66) };
                if (d.number == Decks.Cygnus) return new Paint { wall = Items.Hex(0x4C4448), pale = Items.Hex(0x80767A), dark = Items.Hex(0x1A171B), floor = Items.Hex(0x453C42), trim = Items.Hex(0xB8862E), light = Items.Hex(0xFFD8B0), glow = Items.Hex(0xFF7A3A), cloth = Items.Hex(0x86101A) };
                // Dark hulls are not black inside, and white ones not blinding
                Color.RGBToHSV(d.hull, out float h, out float s, out float v);
                v = Mathf.Lerp(0.34f, 0.66f, v);
                var wall = Color.HSVToRGB(h, s * 0.55f, v);
                return new Paint
                {
                    wall = wall, pale = Color.Lerp(wall, Color.white, 0.38f), dark = Pen.Shade(wall, 0.34f), floor = Pen.Shade(Color.Lerp(wall, Color.grey, 0.4f), 0.58f), trim = Color.Lerp(d.trim, Color.grey, 0.12f),
                    light = Color.Lerp(d.engine, Color.white, 0.62f), glow = Color.Lerp(d.engine, Color.white, 0.12f), cloth = Pen.Shade(Color.Lerp(d.trim, Color.grey, 0.35f), 0.7f)
                };
            }
        }

        [NonSerialized] public Decks plan;
        [NonSerialized] public int deck;
        Paint c;
        Pen pen;
        Decks.Deck d;
        bool sparing, shut;
        Color outside;
        const float DoorHigh = 2.5f, Sill = 0.95f, Thick = 0.14f;

        readonly List<(Transform one, Transform other, Decks.Door door, Vector3 way)> leaves = new List<(Transform, Transform, Decks.Door, Vector3)>();
        readonly List<float> open = new List<float>();
        readonly List<(Transform it, Vector3 at, float far, float phase)> swims = new List<(Transform, Vector3, float, float)>();
        readonly List<(Light lamp, float strong)> candles = new List<(Light, float)>();

        /// <param name="outside">What colour of light falls in from outside while the shutters are down. Clear when she is in space and they are up.</param>
        public static DecksView Begin(Transform parent, Decks plan, int deck, Color outside)
        {
            var v = new GameObject($"{plan.ship.name}, deck {deck}").AddComponent<DecksView>();
            v.transform.SetParent(parent, false);
            v.plan = plan; v.deck = deck; v.d = plan[deck]; v.outside = outside; v.shut = outside.a > 0f;
            v.sparing = PhoneGraphics.Sparing;
            v.c = Paint.Of(plan);
            foreach (var r in v.d.rooms) v.Room(r);
            foreach (var door in v.d.doors) v.Hang(door);
            if (plan.jewel) SpaceSkins.Plated(v.transform, 2.6f, 0.05f, 0.12f, 0.80f);
            else SpaceSkins.Plated(v.transform, 1.7f, 0.22f, 0.45f, 0.60f);
            return v;
        }

        // ------------------------------------------------------------ small helpers

        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        DecksView B(Color colour, float x, float y, float z, float w, float h, float l, float taper = 1f) { pen.Paint(colour).Box(x, y, z, w, h, l, taper); return this; }
        DecksView G(Color colour, float x, float y, float z, float w, float h, float l) { pen.Shine(colour).Box(x, y, z, w, h, l); return this; }

        Transform Part(string name, Transform under, Vector3 at)
        {
            var t = new GameObject(name).transform;
            t.SetParent(under, false);
            t.localPosition = at;
            return t;
        }

        /// <summary>Something of its own, so that it can move.</summary>
        Transform Drawn(string name, Transform under, Vector3 at, Action<Pen> draws)
        {
            var t = Part(name, under, at);
            var own = new Pen();
            draws(own);
            Shown.Under(t, own, name, false);
            return t;
        }

        void Spins(Transform t, float pace) => t.gameObject.AddComponent<Turning>().pace = pace;

        Light Lamp(Transform under, Vector3 at, Color colour, float far, float strong)
        {
            var l = new GameObject("Lamp").AddComponent<Light>();
            l.transform.SetParent(under, false);
            l.transform.localPosition = at;
            l.type = LightType.Point; l.color = colour; l.range = far; l.intensity = strong; l.shadows = LightShadows.None;
            return l;
        }

        /// <summary>A screen that stands on something and looks along turn.</summary>
        void Screen(float x, float y, float z, float turn, float wide, float high, Color colour)
        {
            var keep = pen.Frame;
            pen.At(V(x, y, z), turn);
            pen.Paint(c.dark).Box(0f, 0f, 0.03f, wide + 0.08f, high + 0.08f, 0.05f);
            pen.Shine(Pen.Shade(colour, 0.34f)).Box(0f, 0f, 0f, wide, high, 0.02f);
            // Lines of something, different on every one
            int rows = Mathf.Max(2, Mathf.RoundToInt(high / 0.11f));
            for (int i = 0; i < rows; i++)
            {
                float long_ = wide * pen.Next(0.25f, 0.85f);
                pen.Shine(colour).Box(-wide * 0.45f + long_ * 0.5f, high * 0.5f - (i + 0.5f) * high / rows, -0.014f, long_, 0.022f, 0.01f);
            }
            pen.Frame = keep;
        }

        void Words(string text, Vector3 at, float turn, float size, Color colour)
        {
            var keep = pen.Frame;
            pen.At(at, turn).Shine(colour).Write(text, Vector3.zero, size);
            pen.Frame = keep;
        }

        /// <summary>A seat that looks along turn.</summary>
        void Seat(float x, float z, float turn, float size = 1f)
        {
            var keep = pen.Frame;
            pen.At(V(x, 0f, z), turn);
            pen.Paint(c.dark).Tube(V(0f, 0f, 0f), V(0f, 0.38f, 0f), 0.09f, 0.07f, 8).Box(0f, 0.03f, 0f, 0.5f * size, 0.06f, 0.5f * size);
            pen.Paint(c.cloth).Box(0f, 0.46f, 0f, 0.56f * size, 0.14f, 0.56f * size).Box(0f, 0.94f, -0.27f * size, 0.54f * size, 0.86f, 0.12f, 0.86f);
            pen.Paint(c.trim).Box(0f, 1.40f, -0.27f * size, 0.34f * size, 0.10f, 0.13f);
            foreach (int k in new[] { -1, 1 }) pen.Paint(c.pale).Box(k * 0.33f * size, 0.68f, 0.02f, 0.08f, 0.06f, 0.44f * size);
            pen.Frame = keep;
        }

        void Stool(float x, float z)
        {
            pen.Paint(c.dark).Tube(V(x, 0f, z), V(x, 0.42f, z), 0.05f, 0.05f, 6).Paint(c.cloth).Tube(V(x, 0.42f, z), V(x, 0.50f, z), 0.19f, 0.19f, 12);
        }

        void Crate(float x, float y, float z, float size, Color colour)
        {
            pen.Paint(colour).Box(x, y + size * 0.5f, z, size, size, size);
            foreach (int k in new[] { -1, 1 }) { pen.Paint(c.dark).Box(x + k * size * 0.42f, y + size * 0.5f, z, size * 0.10f, size * 1.03f, size * 1.03f); pen.Box(x, y + size * (0.5f + k * 0.42f), z, size * 1.02f, size * 0.10f, size * 1.02f); }
            pen.Shine(c.glow).Box(x, y + size * 0.74f, z, size * 0.24f, 0.03f, size * 1.05f);
        }

        void Candle(Transform under, float x, float y, float z)
        {
            pen.Paint(c.trim).Tube(V(x, y, z), V(x, y + 0.03f, z), 0.09f, 0.09f, 10).Paint(c.pale).Tube(V(x, y, z), V(x, y + 0.22f, z), 0.035f, 0.035f, 8);
            pen.Shine(Items.Hex(0xFFD890)).Crystal(V(x, y + 0.22f, z), Vector3.up, 0.022f, 0.09f);
        }

        // ------------------------------------------------------------ the room itself

        void Room(Decks.Room r)
        {
            var root = Part(r.name, transform, Vector3.zero);
            pen = new Pen().Seed(plan.ship.number * 97 + deck * 13 + d.rooms.IndexOf(r));
            var b = r.box;
            Vector2 m = b.Middle;
            float w = b.Wide, l = b.Deep, h = r.high;

            // The floor, in plates
            int nx = Mathf.Max(1, Mathf.RoundToInt(w / 1.7f)), nz = Mathf.Max(1, Mathf.RoundToInt(l / 1.7f));
            for (int i = 0; i < nx; i++) for (int k = 0; k < nz; k++)
            {
                float x = b.x0 + (i + 0.5f) * w / nx, z = b.z0 + (k + 0.5f) * l / nz, by = plan.jewel ? (i + k) % 2 == 0 ? 1f : 0.86f : 0.88f + 0.2f * pen.Next();
                pen.Paint(Pen.Shade(c.floor, by)).Box(x, -0.06f, z, w / nx - 0.02f, 0.12f, l / nz - 0.02f);
            }
            pen.Paint(c.dark).Box(m.x, -0.16f, m.y, w, 0.12f, l);

            // Walls
            Wall(r, 0f, V(b.x0, 0f, b.z0), w, (r.window & 8) != 0);
            Wall(r, 90f, V(b.x0, 0f, b.z1), l, (r.window & 1) != 0);
            Wall(r, 180f, V(b.x1, 0f, b.z1), w, (r.window & 4) != 0);
            Wall(r, 270f, V(b.x1, 0f, b.z0), l, (r.window & 2) != 0);
            // Corner posts hide where they meet
            foreach (var (x, z) in new[] { (b.x0, b.z0), (b.x0, b.z1), (b.x1, b.z0), (b.x1, b.z1) })
                pen.Paint(plan.jewel ? c.trim : c.dark).Box(Mathf.MoveTowards(x, m.x, 0.13f), h * 0.5f, Mathf.MoveTowards(z, m.y, 0.13f), 0.26f, h, 0.26f);

            // The ceiling, with beams across and light between them
            bool sky = (r.window & 16) != 0;
            if (sky) Skylight(b, h); else pen.Paint(Pen.Shade(c.wall, 0.72f)).Box(m.x, h + 0.06f, m.y, w, 0.12f, l);
            int beams = Mathf.Max(1, Mathf.RoundToInt(l / 2.4f));
            if (r.kind != Quarter.Lift && !sky)
                for (int i = 0; i < beams; i++)
                {
                    float z = b.z0 + (i + 0.5f) * l / beams;
                    pen.Paint(plan.jewel ? c.trim : c.dark).Box(m.x, h - 0.09f, b.z0 + i * l / beams + 0.09f, w, 0.18f, 0.18f);
                    if (r.kind is Quarter.Garden or Quarter.Light) continue;
                    float wide = Mathf.Min(w * 0.42f, 2.6f);
                    pen.Shine(Pen.Shade(c.light, r.kind is Quarter.Cockpit or Quarter.Charts or Quarter.War or Quarter.Core ? 0.42f : 0.85f));
                    if (w > 7f) foreach (int k in new[] { -1, 1 }) pen.Box(m.x + k * w * 0.27f, h - 0.02f, z, wide, 0.05f, 0.16f);
                    else pen.Box(m.x, h - 0.02f, z, wide, 0.05f, 0.16f);
                }

            Fill(r, root);
            Shown.Under(root, pen, r.name, false);
            Lights(r, root);
        }

        void Skylight(Decks.Box b, float h)
        {
            float x0 = b.x0 + 0.5f, x1 = Mathf.Min(b.x0 + 4.4f, b.x1 - 1.4f), z0 = b.Middle.y - Mathf.Min(1.9f, b.Deep * 0.5f - 0.6f), z1 = b.Middle.y + Mathf.Min(1.9f, b.Deep * 0.5f - 0.6f);
            var tone = Pen.Shade(c.wall, 0.72f);
            void Slab(float ax, float bx, float az, float bz) => pen.Paint(tone).Box((ax + bx) * 0.5f, h + 0.06f, (az + bz) * 0.5f, bx - ax, 0.12f, bz - az);
            Slab(b.x0, x0, b.z0, b.z1); Slab(x1, b.x1, b.z0, b.z1); Slab(x0, x1, b.z0, z0); Slab(x0, x1, z1, b.z1);
            foreach (float z in new[] { z0, (z0 + z1) * 0.5f, z1 }) pen.Paint(c.dark).Box((x0 + x1) * 0.5f, h, z, x1 - x0 + 0.2f, 0.2f, 0.12f);
            foreach (float x in new[] { x0, x1 }) { pen.Paint(c.dark).Box(x, h, (z0 + z1) * 0.5f, 0.12f, 0.2f, z1 - z0); pen.Shine(Pen.Shade(c.glow, 0.7f)).Box(x, h - 0.11f, (z0 + z1) * 0.5f, 0.05f, 0.03f, z1 - z0); }
            if (!shut) return;
            for (float z = z0 + 0.15f; z < z1; z += 0.3f) pen.Paint(c.dark).Box((x0 + x1) * 0.5f, h + 0.12f, z, x1 - x0, 0.06f, 0.27f);
            pen.Shine(Pen.Shade(outside, 0.8f)).Box((x0 + x1) * 0.5f, h + 0.18f, (z0 + z1) * 0.5f, x1 - x0, 0.02f, z1 - z0);
        }

        /// <summary>One wall from its left corner, seen from outside; its inner side looks along turn.</summary>
        void Wall(Decks.Room r, float turn, Vector3 from, float length, bool window)
        {
            var keep = pen.Frame;
            pen.At(from, turn);
            float h = r.high;
            var right = Quaternion.Euler(0f, turn, 0f) * Vector3.right;
            // What is cut out of it: doors to the floor, windows in between
            var gaps = new List<(float a, float b, float low, float high)>();
            foreach (var door in d.doors)
            {
                if (door.a != r && door.b != r) continue;
                var way = V(door.at.x, 0f, door.at.y) - from;
                float x = Vector3.Dot(way, right), off = (way - right * x).magnitude;
                if (off > 0.05f || x < 0f || x > length) continue;
                gaps.Add((x - door.wide * 0.5f, x + door.wide * 0.5f, 0f, DoorHigh));
            }
            if (window && gaps.Count == 0)
            {
                bool great = r.kind is Quarter.Cockpit && turn == 180f || r.kind is Quarter.Lounge or Quarter.Garden;
                float low = great ? r.kind == Quarter.Cockpit ? 1.05f : 0.55f : Sill + 0.15f, high = great ? h - 0.55f : 2.45f, edge = great ? 0.45f : 0.9f;
                if (great) gaps.Add((edge, length - edge, low, high));
                else
                {
                    int panes = Mathf.Max(1, Mathf.FloorToInt((length - 0.8f) / 2.2f));
                    float step = length / panes;
                    for (int i = 0; i < panes; i++) gaps.Add(((i + 0.5f) * step - 0.78f, (i + 0.5f) * step + 0.78f, low, high));
                }
            }
            gaps.Sort((p, q) => p.a.CompareTo(q.a));

            void Panel(float x0, float x1, float y0, float y1)
            {
                if (x1 - x0 < 0.02f || y1 - y0 < 0.02f) return;
                int parts = Mathf.Max(1, Mathf.RoundToInt((x1 - x0) / 1.5f));
                for (int i = 0; i < parts; i++)
                {
                    float wide = (x1 - x0) / parts, x = x0 + (i + 0.5f) * wide;
                    pen.Paint(Pen.Shade(c.wall, 0.82f + 0.16f * pen.Next())).Box(x, (y0 + y1) * 0.5f, Thick * 0.5f, wide, y1 - y0, Thick);
                    if (y0 > 0.01f || y1 - y0 < 2f) continue;
                    // A raised plate, a rail at the height of the hand, and light behind it
                    pen.Paint(Pen.Shade(c.pale, 0.80f + 0.12f * pen.Next())).Box(x, 1.72f, Thick + 0.02f, wide - 0.14f, 1.05f, 0.06f);
                    pen.Paint(c.wall).Box(x, 0.62f, Thick + 0.02f, wide - 0.14f, 0.72f, 0.05f);
                }
            }
            float done = 0f;
            foreach (var (a, b, low, high) in gaps)
            {
                float x0 = Mathf.Max(a, 0f), x1 = Mathf.Min(b, length);
                Panel(done, x0, 0f, h);
                Panel(x0, x1, 0f, low);
                Panel(x0, x1, high, h);
                done = x1;
                if (low > 0f) Pane(x0, x1, low, high);
            }
            Panel(done, length, 0f, h);

            // Along the floor and under the ceiling, where no door is
            void Strip(float x0, float x1)
            {
                if (x1 - x0 < 0.05f) return;
                float x = (x0 + x1) * 0.5f, wide = x1 - x0;
                pen.Paint(c.dark).Box(x, 0.10f, Thick + 0.03f, wide, 0.20f, 0.08f);
                pen.Shine(Pen.Shade(c.glow, 0.72f)).Box(x, 0.215f, Thick + 0.04f, wide, 0.03f, 0.03f);
                if (r.kind != Quarter.Lift) { pen.Paint(c.trim).Box(x, 1.08f, Thick + 0.05f, wide, 0.05f, 0.08f); }
            }
            done = 0f;
            foreach (var g in gaps) if (g.low <= 0f) { Strip(done, g.a - 0.12f); done = g.b + 0.12f; }
            // No rail across a window that goes further down
            if (gaps.Exists(g => g.low > 0f && g.low < 1.1f)) { pen.Paint(c.dark).Box(length * 0.5f, 0.10f, Thick + 0.03f, length, 0.20f, 0.08f); pen.Shine(Pen.Shade(c.glow, 0.72f)).Box(length * 0.5f, 0.215f, Thick + 0.04f, length, 0.03f, 0.03f); }
            else Strip(done, length);
            // The ceiling leans down to the wall
            float lean = Mathf.Min(0.42f, h * 0.12f);
            pen.Paint(Pen.Shade(c.wall, 0.62f)).Quad(V(0f, h - lean, Thick), V(length, h - lean, Thick), V(length, h, Thick + lean), V(0f, h, Thick + lean));
            pen.Shine(Pen.Shade(c.light, 0.5f)).Box(length * 0.5f, h - lean - 0.02f, Thick + 0.02f, length, 0.035f, 0.04f);
            pen.Frame = keep;
        }

        /// <summary>The frame of a window, and its shutter when she stands somewhere.</summary>
        void Pane(float x0, float x1, float low, float high)
        {
            float x = (x0 + x1) * 0.5f, y = (low + high) * 0.5f, wide = x1 - x0, tall = high - low;
            var rim = plan.jewel ? c.trim : c.dark;
            foreach (float e in new[] { x0, x1 }) pen.Paint(rim).Box(e, y, Thick * 0.6f, 0.12f, tall + 0.12f, 0.28f);
            foreach (float e in new[] { low, high }) pen.Paint(rim).Box(x, e, Thick * 0.6f, wide, 0.12f, 0.28f);
            int posts = Mathf.FloorToInt(wide / 2.3f);
            for (int i = 1; i <= posts; i++) pen.Paint(rim).Box(x0 + i * wide / (posts + 1), y, 0.04f, 0.07f, tall, 0.12f);
            if (!shut) return;
            int slats = Mathf.CeilToInt(tall / 0.24f);
            for (int i = 0; i < slats; i++) pen.Paint(Pen.Shade(c.dark, 1.25f)).Box(x, low + (i + 0.5f) * tall / slats, -0.02f, wide, tall / slats - 0.035f, 0.05f);
            pen.Shine(Pen.Shade(outside, 0.8f)).Box(x, y, -0.08f, wide, tall, 0.02f);
        }

        void Hang(Decks.Door door)
        {
            pen = new Pen().Seed(deck * 31 + d.doors.IndexOf(door));
            var root = Part("Door", transform, V(door.at.x, 0f, door.at.y));
            root.localRotation = Quaternion.Euler(0f, door.across ? 90f : 0f, 0f);
            float half = door.wide * 0.5f;
            var rim = plan.jewel ? c.trim : c.pale;
            foreach (int k in new[] { -1, 1 })
            {
                pen.Paint(rim).Box(k * (half + 0.07f), DoorHigh * 0.5f, 0f, 0.16f, DoorHigh, 0.5f);
                pen.Shine(Pen.Shade(c.glow, 0.85f)).Box(k * (half - 0.015f), DoorHigh * 0.5f, 0f, 0.02f, DoorHigh - 0.5f, 0.06f);
            }
            pen.Paint(rim).Box(0f, DoorHigh + 0.08f, 0f, door.wide + 0.3f, 0.18f, 0.5f);
            pen.Paint(c.dark).Box(0f, 0.005f, 0f, door.wide, 0.02f, 0.44f);
            // What is behind it, on the side one comes from, with the number it has on the map
            var seen = door.b;
            var place = seen.kind == Quarter.Hall ? null : seen.kind == Quarter.Lift ? d.places.Find(p => p.use == "lift") : d.places.Where(p => p.kind == seen.kind && seen.box.Grown(0.1f).Has(p.at)).OrderBy(p => p.name == seen.name ? 0 : 1).FirstOrDefault();
            if (place != null)
            {
                var way = seen.box.Middle - door.at;
                float turn = door.across ? way.x > 0f ? 0f : 180f : way.y > 0f ? 0f : 180f;
                string text = $"{place.number}  {(seen.kind == Quarter.Lift ? "Lift" : seen.name)}";
                float size = Mathf.Min(0.15f, (door.wide + 0.6f) / (text.Length * 0.86f));
                var keep = pen.Frame;
                pen.At(V(0f, DoorHigh + 0.36f, 0f), turn).Paint(c.dark).Box(0f, 0f, -0.22f, text.Length * size * 0.86f + 0.24f, size + 0.16f, 0.06f);
                pen.Shine(c.light).Write(text, V(0f, 0f, -0.262f), size);
                pen.Frame = keep;
            }
            Shown.Under(root, pen, "Frame", false);
            if (door.open) return;
            Transform Leaf(int k) => Drawn("Leaf", root, V(k * half * 0.5f, 0f, 0f), p =>
            {
                p.Paint(Pen.Shade(c.pale, 0.72f)).Box(0f, DoorHigh * 0.5f, 0f, half, DoorHigh, 0.10f);
                foreach (int s in new[] { -1, 1 }) { p.Paint(c.dark).Box(0f, 1.45f, s * 0.052f, half * 0.7f, 1.3f, 0.02f); p.Paint(c.trim).Box(0f, 0.5f, s * 0.054f, half * 0.7f, 0.08f, 0.02f); p.Shine(c.glow).Box(-k * half * 0.38f, 1.2f, s * 0.066f, 0.04f, 0.3f, 0.02f); }
            });
            leaves.Add((Leaf(-1), Leaf(1), door, Vector3.right * half));
            open.Add(0f);
        }

        // ------------------------------------------------------------ what stands in it

        void Fill(Decks.Room r, Transform root)
        {
            var b = r.box;
            Vector2 m = b.Middle;
            int s = m.x > 0.1f ? 1 : m.x < -0.1f ? -1 : 0, side = plan.side;
            float w = b.Wide, l = b.Deep, h = r.high, outer = s > 0 ? b.x1 : b.x0, inwards = s * 90f;
            switch (r.kind)
            {
                case Quarter.Hall:
                    // A line to follow, and pipes overhead
                    foreach (int k in new[] { -1, 1 }) { G(Pen.Shade(c.glow, 0.5f), k * 0.55f, 0.004f, m.y, 0.05f, 0.012f, l - 0.3f); B(c.dark, k * (w * 0.5f - 0.62f), h - 0.34f, m.y, 0.16f, 0.16f, l); }
                    break;

                case Quarter.Lift:
                    pen.Paint(c.dark).Tube(V(m.x, 0f, m.y), V(m.x, 0.05f, m.y), 1.3f, 1.3f, 28);
                    pen.Shine(c.glow).Ring(V(m.x, 0.06f, m.y), 1.12f, 1.2f, 0.02f, 32);
                    pen.Shine(c.light).Ring(V(m.x, h - 0.12f, m.y), 0.7f, 0.95f, 0.05f, 28);
                    for (int i = 0; i < plan.Count; i++) G(i + 1 == deck ? c.light : Pen.Shade(c.glow, 0.3f), outer - s * 0.24f, 1.9f - i * 0.22f, 0f, 0.04f, 0.10f, 0.34f);
                    break;

                case Quarter.Cockpit:
                {
                    float z = b.z1;
                    // The console under the window, and what glows on it
                    B(c.dark, 0f, 0.40f, z - 0.75f, w - 0.5f, 0.8f, 1.2f); B(c.wall, 0f, 0.84f, z - 0.95f, w - 0.6f, 0.08f, 1.5f); G(c.glow, 0f, 0.62f, z - 1.36f, w - 0.8f, 0.03f, 0.02f);
                    for (float x = -w * 0.5f + 0.9f; x <= w * 0.5f - 0.8f; x += 1.05f) Screen(x, 1.02f, z - 0.72f, 0f, 0.86f, 0.34f, Mathf.Abs(x) < 1.2f ? c.light : c.glow);
                    foreach (int k in new[] { -1, 0, 1 }) pen.Shine(k == 0 ? c.light : c.glow).Ring(V(k * 0.55f, 0.90f, z - 1.35f), 0.10f, 0.14f, 0.02f, 18);
                    Seat(0f, z - 2.6f, 0f, 1.35f);
                    foreach (int k in new[] { -1, 1 })
                    {
                        float x = k * (w * 0.5f - 0.5f);
                        B(c.dark, x, 0.42f, z - 3.9f, 0.9f, 0.84f, 2.1f); B(c.pale, x, 0.87f, z - 3.9f, 1.0f, 0.06f, 2.2f);
                        foreach (float at in new[] { -0.6f, 0.4f }) Screen(k * (w * 0.5f - 0.34f), 1.24f, z - 3.9f + at, k * 90f, 0.8f, 0.52f, at < 0f ? c.glow : c.light);
                        Seat(k * (w * 0.5f - 1.75f), z - 4.9f < b.z0 + 0.5f ? b.z0 + 0.6f : z - 4.9f, k * 60f, 0.9f);
                    }
                    G(Pen.Shade(c.glow, 0.5f), 0f, 0.006f, (b.z0 + z - 3f) * 0.5f, 0.9f, 0.012f, 0.06f);
                    Words(plan.ship.name, V(0f, h - 0.56f, z - 0.32f), 0f, Mathf.Min(0.2f, w * 0.7f / plan.ship.name.Length), c.trim);
                    break;
                }

                case Quarter.Charts:
                {
                    // The table, with every star within reach over it
                    pen.Paint(c.dark).Tube(V(m.x, 0f, m.y), V(m.x, 0.74f, m.y), 1.05f, 1.32f, 32).Paint(plan.jewel ? c.trim : c.pale).Ring(V(m.x, 0.80f, m.y), 1.12f, 1.48f, 0.12f, 40).Shine(c.glow).Ring(V(m.x, 0.875f, m.y), 1.16f, 1.21f, 0.02f, 40);
                    pen.Shine(Pen.Shade(c.light, 0.24f)).Tube(V(m.x, 0.74f, m.y), V(m.x, 0.78f, m.y), 1.12f, 1.12f, 32);
                    var stars = Drawn("Galaxy", root, V(m.x, 1.62f, m.y), p =>
                    {
                        p.Seed(7);
                        for (int i = 0; i < (sparing ? 90 : 190); i++)
                        {
                            float t = Mathf.Sqrt(p.Next()), a = i % 2 * Mathf.PI + t * 4.6f + (p.Next() - 0.5f) * 0.8f, r_ = t * 1.18f, big = p.Next(0.012f, 0.028f) * (1.4f - t * 0.6f);
                            p.Shine(i % 5 == 0 ? c.glow : i % 3 == 0 ? Color.white : c.light).Box(Mathf.Cos(a) * r_, Mathf.Sin(a) * r_, (p.Next() - 0.5f) * 0.18f * (1.3f - t), big, big, big);
                        }
                        p.Shine(c.light).Dome(Vector3.zero, V(0.12f, 0.12f, 0.07f), -1f, 1f, 12, 6);
                    });
                    stars.localRotation = Quaternion.Euler(-76f, 0f, 0f);
                    Spins(stars, 5f);
                    foreach (int k in new[] { -1, 1 })
                    {
                        float deep = Mathf.Min(l - 2.4f, 5.6f), x = k * (w * 0.5f - 0.6f);
                        B(c.dark, x, 0.42f, m.y, 1.05f, 0.84f, deep - 0.2f); B(c.pale, x, 0.87f, m.y, 1.12f, 0.06f, deep - 0.1f); G(c.glow, x - k * 0.54f, 0.6f, m.y, 0.02f, 0.03f, deep - 0.5f);
                        for (float z = -deep * 0.5f + 0.7f; z < deep * 0.5f - 0.3f; z += 1.15f) Screen(x - k * 0.05f, 1.06f, m.y + z, k * 90f, 0.9f, 0.30f, pen.Next() < 0.5f ? c.glow : c.light);
                    }
                    pen.Shine(Pen.Shade(c.light, 0.6f)).Ring(V(m.x, h - 0.16f, m.y), 1.5f, 1.62f, 0.05f, 40);
                    break;
                }

                case Quarter.Comms:
                {
                    float x = outer - s * 0.6f;
                    B(c.dark, x, 0.42f, m.y, 1.1f, 0.84f, l - 0.9f); B(c.pale, x, 0.87f, m.y, 1.16f, 0.06f, l - 0.8f);
                    foreach (float z in new[] { -1.05f, 0f, 1.05f }) Screen(outer - s * 0.24f, 1.75f, m.y + z, inwards, z == 0f ? 1.1f : 0.8f, z == 0f ? 1.0f : 0.7f, z == 0f ? c.light : c.glow);
                    // Somebody's picture stands on the plate in the middle
                    pen.Shine(Pen.Shade(c.light, 0.6f)).Ring(V(x, 0.92f, m.y), 0.26f, 0.30f, 0.02f, 20);
                    break;
                }

                case Quarter.War:
                {
                    B(c.dark, m.x, 0.42f, m.y, 1.3f, 0.84f, 1.6f, 1.1f); B(c.pale, m.x, 0.88f, m.y, 1.6f, 0.08f, 1.9f); G(Pen.Shade(c.glow, 0.45f), m.x, 0.93f, m.y, 1.3f, 0.02f, 1.6f);
                    for (int i = 0; i < 24; i++) { float x = pen.Next(-0.6f, 0.6f), z = pen.Next(-0.75f, 0.75f), high = 0.05f + 0.34f * Mathf.Exp(-(x * x + z * z) * 3f) * pen.Next(0.6f, 1.2f); G(i % 4 == 0 ? c.light : c.glow, m.x + x, 0.94f + high * 0.5f, m.y + z, 0.07f, high, 0.07f); }
                    Screen(outer - s * 0.24f, h - 0.72f, m.y, inwards, 1.6f, 0.42f, c.light);
                    break;
                }

                case Quarter.Cabin:
                {
                    bool bow = m.y > 0f;
                    float far = bow ? b.z1 : b.z0, back = bow ? -1f : 1f;
                    float bx = -w * 0.5f + 1.5f, bz = far + back * 1.5f;
                    B(c.dark, bx, 0.2f, bz, 2.3f, 0.4f, 2.6f); B(c.pale, bx, 0.48f, bz, 2.1f, 0.2f, 2.4f, 0.96f); B(c.cloth, bx, 0.60f, bz + back * 0.35f, 2.16f, 0.08f, 1.7f);
                    foreach (int k in new[] { -1, 1 }) B(Color.Lerp(c.pale, Color.white, 0.5f), bx + k * 0.5f, 0.66f, bz - back * 0.85f, 0.7f, 0.14f, 0.42f, 0.86f);
                    B(c.trim, bx, 0.72f, far + back * 0.22f, 2.5f, 1.1f, 0.12f); G(c.glow, bx, 1.32f, far + back * 0.24f, 2.3f, 0.03f, 0.04f);
                    // A wall of water with things in it
                    float deep = Mathf.Min(4.2f, l - 1.6f), ax = w * 0.5f - 0.5f;
                    var sea = Items.Hex(plan.jewel ? 0x4AB8C8 : 0x2C86C8);
                    B(c.dark, ax, 0.35f, m.y, 0.9f, 0.7f, deep); B(c.dark, ax, 2.55f, m.y, 0.9f, 0.3f, deep);
                    G(Pen.Shade(sea, 0.42f), ax + 0.34f, 1.55f, m.y, 0.04f, 1.7f, deep - 0.1f); G(Pen.Shade(sea, 1.1f), ax, 2.38f, m.y, 0.7f, 0.03f, deep - 0.2f);
                    foreach (int k in new[] { -1, 1 }) B(c.trim, ax - 0.42f, 1.55f, m.y + k * (deep * 0.5f - 0.05f), 0.07f, 1.7f, 0.08f);
                    for (int i = 0; i < 5; i++) pen.Paint(Items.Hex(i % 2 == 0 ? 0x3E8A5A : 0xB8604A)).Tube(V(ax + 0.1f, 0.7f, m.y - deep * 0.4f + i * deep * 0.2f), V(ax + 0.05f, 1.1f + 0.3f * pen.Next(), m.y - deep * 0.38f + i * deep * 0.2f), 0.05f, 0.015f, 5);
                    for (int i = 0; i < (sparing ? 5 : 10); i++)
                    {
                        var fish = Items.Hex(new[] { 0xFFB040, 0xF05A5A, 0xE8F0FF, 0x7AE0C0, 0xC88CFF }[i % 5]);
                        var it = Drawn("Fish", root, Vector3.zero, p => p.Shine(Pen.Shade(fish, 0.8f)).Box(0f, 0f, 0f, 0.03f, 0.07f, 0.16f, 0.7f).Box(0f, 0f, -0.11f, 0.02f, 0.09f, 0.05f));
                        swims.Add((it, V(ax + 0.02f + pen.Next(-0.15f, 0.15f), pen.Next(1.05f, 2.15f), m.y), deep * 0.5f - 0.35f, pen.Next(0f, 9f)));
                    }
                    // The desk, with models of ships over it
                    float dx = w * 0.5f - 1.9f, dz = far + back * 0.7f;
                    B(c.pale, dx, 0.76f, dz, 2.1f, 0.07f, 1.0f); foreach (int k in new[] { -1, 1 }) B(c.dark, dx + k * 0.85f, 0.37f, dz, 0.3f, 0.74f, 0.9f);
                    Screen(dx - 0.45f, 1.08f, dz - back * 0.18f, bow ? 0f : 180f, 0.7f, 0.44f, c.light); G(c.glow, dx + 0.35f, 0.81f, dz, 0.5f, 0.02f, 0.34f);
                    foreach (int k in new[] { -1, 0, 1 }) { float mx = dx + k * 0.62f, mz = far + back * 0.3f, my = 1.95f; pen.Paint(k == 0 ? c.trim : c.pale).Box(mx, my, mz, 0.10f, 0.07f, 0.34f, 0.6f).Box(mx, my, mz + back * 0.05f, 0.36f, 0.025f, 0.13f); B(c.dark, mx, my - 0.13f, mz, 0.4f, 0.03f, 0.3f); }
                    B(c.cloth, m.x - 0.3f, 0.008f, m.y - back * 0.2f, 2.6f, 0.016f, 2.0f);
                    if (plan.jewel) { Candle(root, dx + 0.8f, 0.8f, dz); Candle(root, bx + 1.5f, 0.0f, far + back * 0.4f); }
                    break;
                }

                case Quarter.Mess:
                {
                    int k0 = s != 0 ? s : -side;
                    float wall = s != 0 ? outer : k0 * w * 0.5f, x = wall - k0 * (s != 0 ? 0.5f : 0.6f), deep = s != 0 ? l - 0.6f : l - 1.4f, thick = s != 0 ? 0.9f : 1.1f;
                    B(c.dark, x, 0.42f, m.y, thick, 0.84f, deep); B(c.pale, x, 0.88f, m.y, thick + 0.08f, 0.07f, deep); B(c.wall, wall - k0 * 0.34f, 2.1f, m.y, 0.46f, 0.7f, deep - 0.4f);
                    G(c.light, wall - k0 * 0.34f, 1.73f, m.y, 0.3f, 0.03f, deep - 0.6f);
                    for (int i = 0; i < 2; i++) pen.Shine(Items.Hex(0xFF7A3A)).Ring(V(x, 0.925f, m.y - 0.35f + i * 0.7f), 0.12f, 0.2f, 0.015f, 18);
                    pen.Paint(c.trim).Tube(V(x, 0.93f, m.y + 0.35f), V(x, 1.12f, m.y + 0.35f), 0.17f, 0.19f, 14);
                    for (int i = 0; i < 6; i++) pen.Paint(i % 2 == 0 ? c.trim : c.cloth).Tube(V(x + k0 * 0.2f, 0.92f, m.y + 1.1f + i * 0.16f), V(x + k0 * 0.2f, 1.04f, m.y + 1.1f + i * 0.16f), 0.045f, 0.05f, 8);
                    void Table(float tx, float tz, float wide, float long_)
                    {
                        B(plan.jewel ? c.pale : c.wall, tx, 0.75f, tz, wide, 0.08f, long_); B(c.dark, tx, 0.36f, tz, wide * 0.5f, 0.72f, long_ * 0.3f); G(Pen.Shade(c.glow, 0.7f), tx, 0.70f, tz, wide - 0.2f, 0.02f, long_ + 0.02f);
                        for (int i = 0; i < 3; i++) { float ox = (i - 1) * wide * 0.3f, oz = (i % 2 == 0 ? 0.2f : -0.2f) * long_; pen.Paint(c.pale).Tube(V(tx + ox, 0.79f, tz + oz), V(tx + ox, 0.81f, tz + oz), 0.12f, 0.14f, 14); pen.Paint(c.trim).Tube(V(tx + ox + 0.2f, 0.79f, tz + oz), V(tx + ox + 0.2f, 0.9f, tz + oz), 0.035f, 0.045f, 8); }
                        if (plan.jewel) Candle(root, tx, 0.79f, tz);
                    }
                    if (s != 0) { Table(m.x - s * 0.1f, m.y + 1.6f, 1.0f, 1.3f); break; }
                    float cx = side * (w * 0.5f - 2.5f);
                    foreach (int k in new[] { -1, 1 })
                    {
                        Table(cx, m.y + k * 2.1f, 2.6f, 1.1f);
                        foreach (int i in new[] { -1, 0, 1 }) { Stool(cx + i * 0.8f, m.y + k * 2.1f + 0.80f); Stool(cx + i * 0.8f, m.y + k * 2.1f - 0.80f); }
                    }
                    break;
                }

                case Quarter.Medical:
                {
                    float bx = outer - s * 1.15f, bz = m.y + 1f;
                    B(c.dark, bx, 0.34f, bz, 1.7f, 0.68f, 0.6f); B(Color.Lerp(c.pale, Color.white, 0.6f), bx, 0.76f, bz, 2.0f, 0.16f, 0.86f, 0.97f); B(c.cloth, outer - s * 0.42f, 0.90f, bz, 0.4f, 0.12f, 0.6f, 0.86f);
                    var green = Items.Hex(0x7CF0C0);
                    // The scanner: an arch that goes to and fro
                    for (int i = 0; i < 9; i++) { float a = i / 9f * Mathf.PI, a1 = (i + 1) / 9f * Mathf.PI; pen.Paint(c.pale).Tube(V(bx - s * 0.2f, 0.7f + Mathf.Sin(a) * 1.0f, bz + Mathf.Cos(a) * 0.62f), V(bx - s * 0.2f, 0.7f + Mathf.Sin(a1) * 1.0f, bz + Mathf.Cos(a1) * 0.62f), 0.07f, 0.07f, 8); pen.Shine(green).Tube(V(bx - s * 0.2f, 0.7f + Mathf.Sin(a) * 0.92f, bz + Mathf.Cos(a) * 0.55f), V(bx - s * 0.2f, 0.7f + Mathf.Sin(a1) * 0.92f, bz + Mathf.Cos(a1) * 0.55f), 0.02f, 0.02f, 5); }
                    float cx = outer - s * 0.45f, cz = m.y - 1.2f;
                    B(Color.Lerp(c.pale, Color.white, 0.4f), cx, 1.0f, cz, 0.8f, 2.0f, 1.1f); G(green, cx - s * 0.41f, 1.4f, cz, 0.02f, 0.30f, 0.09f); G(green, cx - s * 0.41f, 1.4f, cz, 0.02f, 0.09f, 0.30f);
                    for (int i = 0; i < 4; i++) pen.Shine(Items.Hex(new[] { 0xFF8A8A, 0x8AC8FF, 0xFFE08A, 0x9AF0B0 }[i])).Tube(V(cx, 2.0f, cz - 0.36f + i * 0.24f), V(cx, 2.2f, cz - 0.36f + i * 0.24f), 0.05f, 0.05f, 8);
                    break;
                }

                case Quarter.Bunks:
                {
                    float x = outer - s * 0.6f, deep = l - 0.6f;
                    int many = Mathf.Max(1, Mathf.FloorToInt(deep / 2.05f));
                    float step = deep / many;
                    for (int i = 0; i < many; i++)
                    {
                        float z = m.y - deep * 0.5f + (i + 0.5f) * step;
                        foreach (float y in new[] { 0.35f, 1.55f })
                        {
                            B(c.dark, x, y, z, 1.15f, 0.16f, step - 0.1f); B(c.pale, x, y + 0.15f, z, 1.0f, 0.14f, step - 0.24f, 0.97f); B(i % 2 == 0 ? c.cloth : c.trim, x, y + 0.24f, z - 0.2f, 1.02f, 0.05f, (step - 0.3f) * 0.62f); B(Color.Lerp(c.pale, Color.white, 0.5f), x, y + 0.27f, z + step * 0.36f, 0.7f, 0.12f, 0.34f, 0.86f);
                            G(Pen.Shade(c.glow, 0.8f), outer - s * 0.24f, y + 0.75f, z, 0.03f, 0.05f, 0.5f);
                        }
                        B(c.wall, x, 1.4f, z - step * 0.5f + 0.03f, 1.18f, 2.8f, 0.07f);
                    }
                    B(c.wall, x, 1.4f, m.y + deep * 0.5f - 0.03f, 1.18f, 2.8f, 0.07f);
                    // Lockers
                    float lx = m.x - s * 0.2f, lw = w - 2.6f;
                    int doors = Mathf.Max(2, Mathf.RoundToInt(lw / 0.6f));
                    for (int i = 0; i < doors; i++) { float at = lx - lw * 0.5f + (i + 0.5f) * lw / doors; B(i % 2 == 0 ? c.wall : c.pale, at, 1.05f, b.z1 - 0.38f, lw / doors - 0.04f, 2.1f, 0.5f); G(Pen.Shade(c.glow, 0.7f), at, 1.7f, b.z1 - 0.64f, 0.16f, 0.03f, 0.02f); }
                    break;
                }

                case Quarter.Lounge:
                {
                    void Couch(float x, float z, float turn, float wide)
                    {
                        var keep = pen.Frame;
                        pen.At(V(x, 0f, z), turn);
                        pen.Paint(c.dark).Box(0f, 0.12f, 0f, wide, 0.24f, 1.0f); pen.Paint(c.cloth).Box(0f, 0.36f, 0.06f, wide - 0.1f, 0.24f, 0.86f, 0.98f).Box(0f, 0.72f, -0.36f, wide - 0.1f, 0.6f, 0.24f, 0.96f);
                        foreach (int k in new[] { -1, 1 }) pen.Box(k * (wide * 0.5f - 0.1f), 0.5f, 0.02f, 0.2f, 0.46f, 0.94f, 0.96f);
                        pen.Shine(Pen.Shade(c.glow, 0.7f)).Box(0f, 0.03f, 0.48f, wide - 0.3f, 0.03f, 0.03f);
                        pen.Frame = keep;
                    }
                    if (s != 0) { Couch(m.x - s * 0.2f, b.z0 + 0.6f, 0f, Mathf.Min(3f, w - 1.4f)); break; }
                    bool bow = m.y > 0f;
                    float back = bow ? -1f : 1f;
                    foreach (int k in new[] { -1, 1 }) Couch(k * Mathf.Min(2.6f, w * 0.5f - 1.7f), m.y - back * 0.2f, bow ? 0f : 180f, 2.6f);
                    if (plan.jewel) foreach (int k in new[] { -1, 1 }) Candle(root, k * 0.7f, 0f, m.y - back * 0.2f);
                    break;
                }

                case Quarter.Lab:
                {
                    float x = outer - s * 0.55f, deep = l - 0.6f;
                    B(c.dark, x, 0.42f, m.y, 1.0f, 0.84f, deep); B(c.pale, x, 0.88f, m.y, 1.1f, 0.07f, deep);
                    for (int i = 0; i < 4; i++)
                    {
                        float z = m.y - deep * 0.36f + i * deep * 0.24f;
                        var tone = Items.Hex(new[] { 0x8CFF9A, 0xC88CFF, 0x6FD0FF, 0xFFB060 }[i]);
                        pen.Paint(c.dark).Tube(V(x, 0.92f, z), V(x, 0.99f, z), 0.17f, 0.17f, 14).Tube(V(x, 1.62f, z), V(x, 1.7f, z), 0.17f, 0.17f, 14);
                        pen.Shine(Pen.Shade(tone, 0.8f)).Crystal(V(x, 0.99f, z), V(0.1f, 1f, 0.05f), 0.07f, 0.42f).Crystal(V(x, 0.99f, z), V(-0.35f, 1f, 0.2f), 0.045f, 0.26f);
                        foreach (int k in new[] { -1, 1 }) pen.Paint(c.pale).Tube(V(x, 0.99f, z + k * 0.15f), V(x, 1.62f, z + k * 0.15f), 0.012f, 0.012f, 5);
                    }
                    Screen(outer - s * 0.24f, 2.2f, m.y, inwards, Mathf.Min(2.4f, deep - 1f), 0.6f, c.light);
                    if (l > 5f) { B(c.wall, m.x - s * 0.1f, 0.42f, m.y - 1.9f, 1.2f, 0.84f, 1.0f); B(c.pale, m.x - s * 0.1f, 0.88f, m.y - 1.9f, 1.36f, 0.07f, 1.16f); pen.Seed(5).Paint(Items.Hex(0x9A6A4A)).Boulder(V(m.x - s * 0.1f, 1.08f, m.y - 1.9f), V(0.5f, 0.36f, 0.42f), 0.18f); }
                    break;
                }

                case Quarter.Armoury:
                {
                    float x = outer - s * 0.5f, deep = l - 0.6f;
                    B(c.dark, x, 0.3f, m.y, 0.9f, 0.6f, deep); B(c.pale, x, 0.63f, m.y, 0.96f, 0.06f, deep); B(c.dark, outer - s * 0.26f, 1.75f, m.y, 0.2f, 1.9f, deep);
                    int many = Mathf.Max(3, Mathf.FloorToInt(deep / 0.62f));
                    for (int i = 0; i < many; i++)
                    {
                        float z = m.y - deep * 0.5f + (i + 0.5f) * deep / many, gx = outer - s * 0.42f;
                        // Rifles, blades and staffs, one beside the other
                        if (i % 3 == 0) { pen.Paint(c.pale).Tube(V(gx, 0.9f, z), V(gx, 2.4f, z), 0.028f, 0.028f, 6).Paint(c.trim).Box(gx, 1.25f, z, 0.09f, 0.42f, 0.14f); G(c.glow, gx - s * 0.05f, 1.3f, z, 0.02f, 0.2f, 0.03f); }
                        else if (i % 3 == 1) { pen.Paint(c.pale).Box(gx, 1.75f, z, 0.03f, 1.1f, 0.11f, 0.5f).Paint(c.trim).Box(gx, 1.18f, z, 0.08f, 0.06f, 0.34f).Paint(c.dark).Tube(V(gx, 0.88f, z), V(gx, 1.18f, z), 0.03f, 0.03f, 6); }
                        else { pen.Paint(c.trim).Tube(V(gx, 0.8f, z), V(gx, 2.3f, z), 0.025f, 0.02f, 6).Shine(c.light).Crystal(V(gx, 2.3f, z), Vector3.up, 0.06f, 0.2f); }
                    }
                    G(c.light, outer - s * 0.38f, 2.72f, m.y, 0.05f, 0.04f, deep - 0.2f);
                    break;
                }

                case Quarter.Workshop:
                {
                    float x = outer - s * 0.6f, deep = l - 0.7f;
                    float half = deep * 0.5f;
                    B(c.dark, x, 0.42f, m.y - half * 0.42f, 1.1f, 0.84f, deep * 0.58f); B(Items.Hex(0x8A6A48), x, 0.89f, m.y - half * 0.42f, 1.16f, 0.08f, deep * 0.6f);
                    pen.Paint(c.pale).Box(x - s * 0.1f, 1.02f, m.y - half * 0.6f, 0.2f, 0.16f, 0.34f).Tube(V(x, 0.96f, m.y - half * 0.2f), V(x + s * 0.24f, 0.96f, m.y + 0.05f), 0.03f, 0.03f, 6);
                    for (int i = 0; i < 6; i++) B(i % 2 == 0 ? c.trim : c.pale, outer - s * 0.24f, 1.7f + 0.12f * (i % 3), m.y - half * 0.85f + i * 0.28f, 0.05f, 0.4f, 0.07f);
                    // The furnace
                    float fz = m.y + half * 0.62f;
                    B(c.wall, x, 0.8f, fz, 1.1f, 1.6f, deep * 0.34f, 0.9f); B(c.dark, x, 2.2f, fz, 0.4f, 1.3f, 0.4f); G(Items.Hex(0xFF8A3A), x - s * 0.53f, 0.66f, fz, 0.06f, 0.42f, 0.6f);
                    foreach (int k in new[] { -1, 0, 1 }) B(c.dark, x - s * 0.57f, 0.66f, fz + k * 0.2f, 0.04f, 0.46f, 0.04f);
                    break;
                }

                case Quarter.Battery:
                {
                    float x = outer - s * 0.95f, deep = l - 1.2f;
                    B(c.dark, x, 0.35f, m.y, 1.6f, 0.7f, deep);
                    foreach (int k in new[] { -1, 1 })
                    {
                        float z = m.y + k * deep * 0.24f;
                        pen.Paint(c.wall).Tube(V(x + s * 0.7f, 1.2f, z), V(x - s * 0.55f, 1.2f, z), 0.44f, 0.44f, 18).Paint(c.trim).Tube(V(x - s * 0.2f, 1.2f, z), V(x - s * 0.34f, 1.2f, z), 0.49f, 0.49f, 18).Paint(c.dark).Tube(V(x - s * 0.55f, 1.2f, z), V(x - s * 0.62f, 1.2f, z), 0.36f, 0.3f, 18).Shine(c.glow).Tube(V(x - s * 0.62f, 1.2f, z), V(x - s * 0.64f, 1.2f, z), 0.24f, 0.24f, 18);
                        for (int i = 0; i < 4; i++) pen.Paint(c.pale).Tube(V(x + s * 0.5f - s * i * 0.24f, 1.62f, z), V(x + s * 0.5f - s * i * 0.24f, 1.9f, z), 0.07f, 0.07f, 8);
                    }
                    Screen(outer - s * 0.24f, 2.3f, m.y, inwards, 1.4f, 0.5f, Items.Hex(0xFF8A6A));
                    break;
                }

                case Quarter.Core:
                {
                    float z = b.z0 + l * 0.42f, half = (l * 0.84f - 1.0f) * 0.5f;
                    // It lies in a cradle; rings run round it, and the light goes along it
                    B(c.dark, 0f, 0.18f, z, 3.4f, 0.36f, half * 2f); B(c.wall, 0f, 0.5f, z, 1.6f, 0.4f, half * 2f - 0.6f, 0.8f);
                    float y = h * 0.42f, big = Mathf.Min(1.15f, h * 0.24f);
                    pen.Shine(c.glow).Tube(V(0f, y, z - half + 0.5f), V(0f, y, z + half - 0.5f), big * 0.52f, big * 0.52f, 20);
                    foreach (int k in new[] { -1, 1 }) pen.Paint(c.dark).Tube(V(0f, y, z + k * (half - 0.7f)), V(0f, y, z + k * (half - 0.1f)), big, big * 1.12f, 24).Paint(c.trim).Tube(V(0f, y, z + k * (half - 0.75f)), V(0f, y, z + k * (half - 0.66f)), big * 1.06f, big * 1.06f, 24);
                    foreach (int k in new[] { -1, 1 }) pen.Shine(c.glow).Tube(V(0f, y, z + k * (half - 0.12f)), V(0f, y, z + k * (half - 0.05f)), big * 0.62f, big * 0.62f, 24).Paint(c.trim).Tube(V(0f, y, z + k * (half - 0.13f)), V(0f, y, z + k * (half - 0.07f)), big * 0.74f, big * 0.74f, 24);
                    int rings = Mathf.Max(2, Mathf.RoundToInt(half * 1.1f));
                    for (int i = 0; i < rings; i++)
                    {
                        float at = z - half + 1.2f + i * (half * 2f - 2.4f) / Mathf.Max(1, rings - 1);
                        var ring = Drawn("Ring", root, V(0f, y, at), p =>
                        {
                            var keep = p.Frame;
                            p.On(Vector3.zero, Vector3.right, Vector3.back, Vector3.up).Paint(i % 2 == 0 ? c.pale : c.trim).Ring(Vector3.zero, big * 0.86f, big * 1.05f, 0.16f, 28);
                            for (int k = 0; k < 6; k++) { float a = k * Mathf.PI / 3f; p.Paint(c.dark).Box(Mathf.Cos(a) * big * 1.08f, 0f, Mathf.Sin(a) * big * 1.08f, 0.16f, 0.22f, 0.16f); }
                            p.Frame = keep;
                        });
                        Spins(ring, (i % 2 == 0 ? 1f : -1f) * (26f + i * 7f));
                    }
                    // The rail
                    foreach (int k in new[] { -1, 1 }) { B(c.pale, k * 1.72f, 1.02f, z, 0.05f, 0.05f, half * 2f); for (float p = -half + 0.1f; p <= half; p += 1.1f) B(c.pale, k * 1.72f, 0.7f, z + p, 0.05f, 0.64f, 0.05f); }
                    B(c.pale, 0f, 1.02f, z + half, 3.44f, 0.05f, 0.05f);
                    B(c.dark, 0f, 0.62f, z + half - 0.12f, 1.4f, 0.8f, 0.3f); Screen(0f, 1.24f, z + half - 0.02f, 180f, 1.2f, 0.36f, c.light);
                    foreach (int k in new[] { -1, 1 })
                    {
                        float x = k * (w * 0.5f - 0.45f);
                        B(c.dark, x, 0.42f, m.y, 0.8f, 0.84f, l - 2.1f); B(c.pale, x, 0.87f, m.y, 0.88f, 0.06f, l - 2f);
                        for (float p = -l * 0.5f + 1.8f; p < l * 0.5f - 1.4f; p += 1.5f) Screen(k * (w * 0.5f - 0.26f), 1.5f, m.y + p, k * 90f, 1.1f, 0.6f, pen.Next() < 0.4f ? c.light : c.glow);
                        for (int i = 0; i < 3; i++) pen.Paint(i == 1 ? c.trim : c.dark).Tube(V(x + k * 0.1f, h - 0.7f - i * 0.24f, b.z0 + 0.2f), V(x + k * 0.1f, h - 0.7f - i * 0.24f, b.z1 - 0.2f), 0.09f, 0.09f, 8, false);
                    }
                    break;
                }

                case Quarter.Hold:
                {
                    float x = w * 0.5f - 1.1f;
                    int n = 0;
                    for (float z = b.z0 + 2.1f; z < b.z1 - 3.2f; z += 2.6f, n++)
                    {
                        Crate(-side * x, 0f, z, 1.7f, n % 2 == 0 ? c.trim : c.wall);
                        if (h > 4.5f || n % 2 == 1) Crate(-side * x, 1.72f, z + 0.1f, 1.2f, n % 3 == 0 ? c.wall : c.pale);
                        Crate(-side * (x - 0.6f), 0f, z + 1.2f, 0.62f, c.pale);
                    }
                    float mid = Mathf.Lerp(b.z0, b.z1, l > 13f ? 0.42f : 0.46f), long_ = Mathf.Min(4.6f, l - 5f), rx = side * (w * 0.5f - 1.7f);
                    // A small thing with wheels, or on the Jewel a gold skiff
                    if (plan.jewel)
                    {
                        B(c.trim, rx, 0.75f, mid, 1.3f, 0.5f, long_ - 0.4f, 0.7f); B(c.pale, rx, 0.62f, mid - 0.3f, 2.4f, 0.10f, 1.4f, 0.7f); B(c.dark, rx, 1.1f, mid + 0.5f, 0.8f, 0.3f, 1.1f, 0.6f); G(c.glow, rx, 0.75f, mid - long_ * 0.5f + 0.18f, 0.8f, 0.24f, 0.05f);
                        foreach (int k in new[] { -1, 1 }) B(c.dark, rx + k * 0.6f, 0.22f, mid, 0.12f, 0.44f, 1.6f);
                    }
                    else
                    {
                        B(c.wall, rx, 0.75f, mid, 1.5f, 0.55f, long_ - 0.5f, 0.92f); B(c.dark, rx, 1.2f, mid - 0.2f, 1.2f, 0.5f, long_ * 0.42f, 0.8f); B(c.trim, rx, 1.03f, mid + long_ * 0.28f, 1.3f, 0.06f, long_ * 0.3f);
                        foreach (int k in new[] { -1, 1 }) foreach (float at in new[] { -0.36f, 0f, 0.36f }) pen.Paint(c.dark).Tube(V(rx + k * 0.72f, 0.38f, mid + at * (long_ - 0.6f)), V(rx + k * 1.06f, 0.38f, mid + at * (long_ - 0.6f)), 0.38f, 0.38f, 14).Paint(c.pale).Tube(V(rx + k * 1.06f, 0.38f, mid + at * (long_ - 0.6f)), V(rx + k * 1.08f, 0.38f, mid + at * (long_ - 0.6f)), 0.18f, 0.18f, 10);
                        foreach (int k in new[] { -1, 1 }) G(c.light, rx + k * 0.5f, 0.85f, mid + long_ * 0.5f - 0.24f, 0.24f, 0.12f, 0.04f);
                    }
                    // The gate at the end of the hold, with the ramp folded up behind it
                    float gz = b.z1 - 0.3f, gw = Mathf.Min(w - 2.4f, 5.2f);
                    B(c.dark, 0f, 1.55f, gz, gw, 3.1f, 0.24f);
                    for (int i = 0; i < 5; i++) B(i % 2 == 0 ? c.wall : c.pale, 0f, 0.4f + i * 0.6f, gz - 0.14f, gw - 0.2f, 0.5f, 0.08f);
                    foreach (int k in new[] { -1, 1 }) { B(c.trim, k * (gw * 0.5f + 0.12f), 1.65f, gz - 0.1f, 0.26f, 3.3f, 0.5f); G(c.glow, k * (gw * 0.5f + 0.12f), 1.65f, gz - 0.36f, 0.06f, 2.8f, 0.03f); }
                    for (int i = 0; i < 7; i++) G(Items.Hex(0xFFC04A), -gw * 0.42f + i * gw * 0.14f, 0.006f, gz - 0.7f, 0.22f, 0.012f, 0.5f);
                    Words("RAMP", V(0f, 3.4f, gz - 0.2f), 0f, 0.22f, c.light);
                    foreach (int k in new[] { -1, 1 }) G(Pen.Shade(c.glow, 0.6f), k * 1.1f, 0.004f, m.y, 0.07f, 0.012f, l - 3f);
                    break;
                }

                case Quarter.Light:
                {
                    // White light that stands by itself, and gold that goes round it
                    pen.Paint(c.trim).Ring(V(m.x, 0.12f, m.y), 1.6f, 2.3f, 0.24f, 48).Paint(c.pale).Ring(V(m.x, 0.3f, m.y), 1.3f, 1.7f, 0.6f, 48).Paint(c.trim).Ring(V(m.x, h - 0.2f, m.y), 1.2f, 2.0f, 0.4f, 48);
                    pen.Shine(Items.Hex(0xFFF4DC)).Tube(V(m.x, 0f, m.y), V(m.x, h, m.y), 0.62f, 0.62f, 28, false).Shine(Pen.Shade(c.glow, 0.7f)).Ring(V(m.x, 0.62f, m.y), 1.0f, 1.3f, 0.03f, 48);
                    for (int i = 0; i < 3; i++)
                    {
                        int k = i;
                        var ring = Drawn("Ring", root, V(m.x, h * 0.46f, m.y), p => { p.Paint(c.trim).Ring(Vector3.zero, 1.35f + k * 0.38f, 1.55f + k * 0.38f, 0.16f, 56); for (int q = 0; q < 8; q++) { float a = q * Mathf.PI / 4f, far = 1.45f + k * 0.38f; p.Shine(c.light).Box(Mathf.Cos(a) * far, 0f, Mathf.Sin(a) * far, 0.10f, 0.2f, 0.10f); } });
                        ring.localRotation = Quaternion.Euler(k * 58f - 40f, k * 70f, 0f);
                        Spins(ring, 16f + k * 9f);
                    }
                    foreach (int k in new[] { -1, 1 }) foreach (int j in new[] { -1, 1 })
                    {
                        float x = k * (w * 0.5f - 1.3f), z = m.y + j * (l * 0.5f - 1.6f);
                        pen.Paint(c.pale).Tube(V(x, 0f, z), V(x, h, z), 0.42f, 0.38f, 20).Paint(c.trim).Tube(V(x, 0f, z), V(x, 0.3f, z), 0.6f, 0.5f, 20).Tube(V(x, h - 0.4f, z), V(x, h, z), 0.44f, 0.62f, 20);
                        for (int q = 0; q < 3; q++) Candle(root, x - k * (0.62f + q * 0.06f), 0f, z - 0.28f + q * 0.28f);
                    }
                    break;
                }

                case Quarter.Garden:
                {
                    float pool = Mathf.Min(l, w) * (plan.jewel ? 0.5f : 0.42f) * 0.5f;
                    pen.Paint(plan.jewel ? c.pale : c.wall).Ring(V(m.x, 0.18f, m.y), pool - 0.22f, pool, 0.36f, 40);
                    if (plan.jewel)
                    {
                        pen.Shine(Items.Hex(0x7CC8D8)).Tube(V(m.x, 0f, m.y), V(m.x, 0.22f, m.y), pool - 0.2f, pool - 0.2f, 40);
                        pen.Paint(Items.Hex(0xE8E0D0)).Dome(V(m.x, 0.1f, m.y), V(pool * 0.46f, 0.5f, pool * 0.46f), 0f, 1f, 24, 5);
                    }
                    else pen.Paint(Items.Hex(0x4A3A2A)).Tube(V(m.x, 0f, m.y), V(m.x, 0.3f, m.y), pool - 0.2f, pool - 0.2f, 32);
                    var bark = plan.jewel ? Items.Hex(0xF0ECE2) : Items.Hex(0x6A4A34);
                    var leaf = plan.jewel ? Items.Hex(0xFFF0C8) : Items.Hex(0x4E9A48);
                    float tall = h * (plan.jewel ? 0.5f : 0.46f), thick = plan.jewel ? 0.3f : 0.13f;
                    pen.Paint(bark).Tube(V(m.x, 0.2f, m.y), V(m.x + 0.1f, tall, m.y), thick, thick * 0.6f, 12);
                    int arms = plan.jewel ? 9 : 5;
                    for (int i = 0; i < arms; i++)
                    {
                        float a = i * Mathf.PI * 2f / arms + pen.Next(0f, 0.5f), out_ = (plan.jewel ? 2.1f : 0.9f) * pen.Next(0.7f, 1.1f), up = tall * pen.Next(1.25f, 1.6f);
                        Vector3 from = V(m.x + 0.08f, tall * pen.Next(0.7f, 0.98f), m.y), to = V(m.x + Mathf.Cos(a) * out_, Mathf.Min(up, h - 0.7f), m.y + Mathf.Sin(a) * out_);
                        pen.Paint(bark).Tube(from, to, thick * 0.4f, thick * 0.14f, 7);
                        for (int k = 0; k < (plan.jewel ? sparing ? 6 : 14 : 3); k++)
                        {
                            var at = Vector3.Lerp(from, to, pen.Next(0.45f, 1.05f)) + V(pen.Next(-0.4f, 0.4f), pen.Next(-0.2f, 0.35f), pen.Next(-0.4f, 0.4f));
                            if (plan.jewel) pen.Shine(k % 3 == 0 ? c.glow : leaf).Crystal(at, V(pen.Next(-1f, 1f), pen.Next(-0.6f, 0.6f), pen.Next(-1f, 1f)), 0.05f, 0.24f);
                            else pen.Paint(Pen.Shade(leaf, pen.Next(0.75f, 1.2f))).Boulder(at, V(0.7f, 0.5f, 0.7f), 0.2f, 0.12f);
                        }
                    }
                    // Beds along the walls
                    foreach (int k in new[] { -1, 1 })
                    {
                        float x = k * (w * 0.5f - 0.5f), deep = l * 0.6f;
                        B(plan.jewel ? c.pale : c.dark, x, 0.22f, m.y, 0.9f, 0.44f, deep); B(Items.Hex(0x3E2E22), x, 0.45f, m.y, 0.76f, 0.04f, deep - 0.14f);
                        int many = Mathf.FloorToInt(deep / (sparing ? 0.9f : 0.55f));
                        for (int i = 0; i < many; i++)
                        {
                            float z = m.y - deep * 0.5f + 0.3f + i * (deep - 0.6f) / Mathf.Max(1, many - 1), size = pen.Next(0.35f, 0.62f);
                            pen.Paint(Pen.Shade(plan.jewel ? Items.Hex(0x9AB890) : Items.Hex(0x3E8A44), pen.Next(0.7f, 1.25f))).Boulder(V(x + pen.Next(-0.12f, 0.12f), 0.45f + size * 0.4f, z), V(size, size, size), 0.24f, 0.14f);
                            if (i % 3 == 0) pen.Shine(Pen.Shade(plan.jewel ? c.glow : Items.Hex(i % 2 == 0 ? 0xFF8AC0 : 0xFFD86A), 0.8f)).Box(x - k * 0.2f, 0.5f + size * 0.7f, z, 0.07f, 0.07f, 0.07f);
                        }
                    }
                    if (plan.jewel) for (int i = 0; i < 10; i++) { float a = i * Mathf.PI / 5f; Candle(root, m.x + Mathf.Cos(a) * (pool - 0.11f), 0.36f, m.y + Mathf.Sin(a) * (pool - 0.11f)); }
                    break;
                }
            }
        }

        void Lights(Decks.Room r, Transform root)
        {
            var b = r.box;
            var m = b.Middle;
            float h = r.high, w = b.Wide, l = b.Deep;
            var white = Color.Lerp(c.light, Color.white, 0.4f);
            // Dark walls give little back
            float bright = plan.jewel ? 0.75f : 1.9f;
            void Row(Color colour, float strong, float far = 0f)
            {
                int n = sparing ? 1 : Mathf.Clamp(Mathf.RoundToInt(Mathf.Max(w, l) / 7f), 1, 3);
                for (int i = 0; i < n; i++)
                {
                    float t = (i + 0.5f) / n;
                    Lamp(root, V(w > l ? b.x0 + w * t : m.x, h - 0.95f, w > l ? m.y : b.z0 + l * t), colour, far > 0f ? far : Mathf.Max(w, l) / n * 0.5f + 6f, bright * strong * (n == 1 && Mathf.Max(w, l) > 9f ? 1.7f : 1f));
                }
            }
            switch (r.kind)
            {
                case Quarter.Cockpit: Row(white, 4f); Lamp(root, V(0f, 1.3f, b.z1 - 1.6f), c.glow, 5f, 2.6f); break;
                case Quarter.Charts: Row(white, 5f); Lamp(root, V(m.x, 1.5f, m.y), c.light, 6f, 5f); break;
                case Quarter.Core: Row(white, 4f); Lamp(root, V(0f, h * 0.42f + 1.5f, b.z0 + l * 0.42f), c.glow, 10f, 13f); break;
                case Quarter.Light: Lamp(root, V(m.x, h * 0.45f, m.y - 1.6f), Items.Hex(0xFFF0D0), 18f, 42f); if (!sparing) Lamp(root, V(m.x, h * 0.45f, m.y + 1.6f), Items.Hex(0xFFF0D0), 18f, 42f); break;
                case Quarter.Garden:
                    if (plan.jewel) { Lamp(root, V(m.x, h * 0.62f, m.y), Items.Hex(0xFFF0D0), 18f, 40f); candles.Add((Lamp(root, V(m.x, 0.9f, m.y - 3.4f), Items.Hex(0xFFC070), 8f, 7f), 7f)); }
                    else Row(Items.Hex(0xFFF4DC), 11f);
                    break;
                case Quarter.Cabin: Row(Color.Lerp(white, Items.Hex(0xFFD8A8), 0.6f), 6f); Lamp(root, V(w * 0.5f - 1.3f, 1.6f, m.y), Items.Hex(0x4AA8E8), 6f, 5f); break;
                case Quarter.Lounge: Row(Color.Lerp(white, Items.Hex(0xFFD8A8), 0.5f), 5f); break;
                case Quarter.Mess: Row(Color.Lerp(white, Items.Hex(0xFFD8A8), 0.4f), 8f); break;
                case Quarter.Workshop: Row(white, 8f); Lamp(root, V(m.x, 0.9f, m.y + l * 0.3f), Items.Hex(0xFF8A3A), 4f, 3f); break;
                case Quarter.Battery: Row(Color.Lerp(white, Items.Hex(0xFF8A6A), 0.45f), 7f); break;
                case Quarter.Medical: case Quarter.Lab: Row(Color.Lerp(white, Color.white, 0.5f), 9f); break;
                case Quarter.Lift: Lamp(root, V(m.x, h - 0.6f, m.y), white, 5f, 5f); break;
                case Quarter.Hold: Row(white, 13f, Mathf.Max(w, l) * 0.6f + 5f); break;
                default: Row(white, 7f); break;
            }
        }

        // ------------------------------------------------------------ every frame

        /// <summary>Doors open for whoever comes near them. The first to come through is worth a sound.</summary>
        public bool Tick(IReadOnlyList<Vector3> people, float dt)
        {
            bool heard = false;
            for (int i = 0; i < leaves.Count; i++)
            {
                var (one, other, door, way) = leaves[i];
                bool near = false;
                var at = V(door.at.x, 0f, door.at.y);
                for (int k = 0; k < people.Count && !near; k++) { var off = people[k] - at; near = off.x * off.x + off.z * off.z < Decks.Opens * Decks.Opens; }
                float was = open[i], now = Mathf.MoveTowards(was, near ? 1f : 0f, dt / 0.34f);
                if (now == was) continue;
                if (was <= 0f) heard = true;
                open[i] = now;
                float slide = Mathf.SmoothStep(0f, 1f, now) * 0.96f;
                one.localPosition = -way * (0.5f + slide);
                other.localPosition = way * (0.5f + slide);
                // What went into the wall is not seen on its other side
                one.gameObject.SetActive(now < 0.99f);
                other.gameObject.SetActive(now < 0.99f);
            }
            float t = Time.time;
            foreach (var (it, at, far, phase) in swims)
            {
                float a = t * (0.16f + 0.05f * Mathf.Repeat(phase, 1f)) + phase;
                it.localPosition = at + V(0.08f * Mathf.Sin(a * 2.3f), 0.10f * Mathf.Sin(a * 3.1f), Mathf.Sin(a) * far);
                it.localRotation = Quaternion.Euler(0f, (Mathf.Cos(a) > 0f ? 0f : 180f) + 14f * Mathf.Sin(t * 5f + phase), 0f);
            }
            foreach (var (lamp, strong) in candles) lamp.intensity = strong * (0.88f + 0.2f * Mathf.PerlinNoise(t * 3.1f, 0.5f));
            return heard;
        }
    }
}
