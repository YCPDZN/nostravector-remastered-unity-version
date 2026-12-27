using UnityEngine;

namespace Nostravector
{
    /// <summary>The Cygnus Terra Imperius from inside: steel instead of rock, what stands on each of her decks, the lifts, and her bridge with its screens and the window.</summary>
    public partial class CavernView
    {
        static readonly Color Steel = new Color(0.34f, 0.37f, 0.42f), Black = new Color(0.09f, 0.095f, 0.11f), Crimson = new Color(0.44f, 0.07f, 0.10f), Brass = new Color(0.62f, 0.46f, 0.22f), Alarm = new Color(1f, 0.16f, 0.13f);
        Transform bright, dim;

        // ------------------------------------------------------------ her floors and walls

        /// <summary>Plates, with a runner in the colours of Terra Imperia down the middle of the corridor.</summary>
        (Color, float) Plate(Vector3 p)
        {
            var l = cave.look;
            if (!cave.throne)
            {
                if (Mathf.Abs(p.x - 33f) < 1.6f) return (Crimson, 0f);
                return (Pen.Shade(l.floor, (Mathf.FloorToInt(p.x / 3f + 0.01f) + Mathf.FloorToInt(p.z / 3f + 0.01f)) % 2 == 0 ? 1.06f : 0.90f), 0f);
            }
            float r = new Vector2(p.x - Cavern.Centre.x, p.z - Cavern.Centre.z).magnitude;
            if (r > 24.2f) return (Black, 0f);
            if (p.z < Cavern.HallLong && Mathf.Abs(p.x) < 1.6f || r > 12.8f && r < 15.2f) return (Crimson, 0f);
            return (Pen.Shade(l.floor, r < 5.2f ? 1.25f : 1f), 0f);
        }

        (Color, float) Hull(Vector3 p) => (p.y < 0.3f ? Black : p.y < 1.3f ? Pen.Shade(cave.look.rock, 0.66f) : p.y < 2.5f ? cave.look.rock : Pen.Shade(cave.look.rock, 1.14f), 0f);
        (Color, float) Ceiling(Vector3 p) => (Pen.Shade(cave.look.rock, 0.52f), 0f);

        // ------------------------------------------------------------ what stands on a deck

        void Fits(Pen made)
        {
            var l = cave.look;
            int deck = Cygnus.Deck(cave.floor);
            foreach (var at in cave.strips)
            {
                float roof = cave.Roof(at.x, at.z);
                made.Paint(Black).Box(at.x, roof - 0.10f, at.z, 4.4f, 0.16f, 0.62f).Shine(l.lamp).Box(at.x, roof - 0.20f, at.z, 4.0f, 0.05f, 0.34f);
            }
            // Ribs across the corridor, and pipes along it
            foreach (var r in cave.path)
                foreach (float z in new[] { -8.6f, 0f, 8.6f })
                {
                    foreach (float s in new[] { -1f, 1f })
                    {
                        if (z == 0f && !cave.Free(r.Middle + new Vector3(s * 10f, 0f, 0f), 0f) || z != 0f)
                            made.Paint(Pen.Shade(l.rock, 0.78f)).Box(r.Middle + new Vector3(s * 8.75f, 2.4f, z), new Vector3(0.55f, 4.8f, 0.7f), 0.9f).Shine(Pen.Shade(l.vein, 0.8f)).Box(r.Middle + new Vector3(s * 8.46f, 2.2f, z), new Vector3(0.03f, 1.7f, 0.08f));
                    }
                    if (z != 0f) made.Paint(Pen.Shade(l.rock, 0.6f)).Box(r.Middle + new Vector3(0f, 5.86f, z), new Vector3(16f, 0.42f, 0.5f));
                }
            foreach (float x in new[] { -7.4f, -7.0f, 7.0f, 7.4f }) made.Paint(Mathf.Abs(x) > 7.2f ? Brass : Steel).Tube(new Vector3(33f + x, 5.0f, 24f - 23.4f), new Vector3(33f + x, 5.0f, 89.4f), 0.11f, 0.11f, 8);
            // Their colours, where everybody has to walk past them
            foreach (var r in cave.rooms)
            {
                if (!r.aside) continue;
                float out_ = r.x == 0 ? -1f : 1f;
                Hangs(made, r.Middle + new Vector3(out_ * 8.7f, 4.5f, 0f), new Vector3(-out_, 0f, 0f), 0.44f);
                // The frame of the door between the bay and the corridor
                var door = r.Middle + new Vector3(-out_ * 9f, 0f, 0f);
                foreach (float s in new[] { -1f, 1f }) made.Paint(Pen.Shade(l.rock, 0.7f)).Box(door + new Vector3(0f, 2.0f, s * 2.75f), new Vector3(1.1f, 4.0f, 0.5f)).Shine(l.lamp).Box(door + new Vector3(-out_ * 0.57f, 2.0f, s * 2.62f), new Vector3(0.04f, 2.6f, 0.07f));
                made.Paint(Pen.Shade(l.rock, 0.7f)).Box(door + new Vector3(0f, 4.1f, 0f), new Vector3(1.1f, 0.5f, 6f));
            }
            foreach (var t in cave.things)
            {
                // Everything in a bay has its back to the wall behind it
                Vector3 at = t.at, back = at.x < 24f ? Vector3.left : at.x > 42f ? Vector3.right : at.x < 33f ? Vector3.left : Vector3.right;
                var had = made.Frame;
                switch (t.kind)
                {
                    case Cavern.Basin: Sickbay(made, at); break;
                    case Cavern.Reactor: Core(made, at, t.wide); break;
                    default:
                        made.On(at, Vector3.Cross(Vector3.up, back), Vector3.up, back);
                        if (t.kind == Cavern.Bunk) Bunk(made); else if (t.kind == Cavern.Rack) Rack(made); else if (t.kind == Cavern.Desk) Desk(made); else Crates(made, deck == 1);
                        made.Frame = had;
                        break;
                }
            }
        }

        void Hangs(Pen made, Vector3 at, Vector3 way, float size)
        {
            var had = made.Frame;
            made.On(at, Vector3.Cross(Vector3.up, way) * size, Vector3.up * size, way * size);
            NightmareSets.DrawImperial(made);
            made.Frame = had;
        }

        static void Crates(Pen pen, bool hangar)
        {
            Color wood = hangar ? new Color(0.42f, 0.34f, 0.20f) : new Color(0.27f, 0.30f, 0.34f);
            float turn = pen.Next(-0.12f, 0.12f), high = pen.Next(0.85f, 1.15f);
            pen.Paint(wood).Box(turn, high * 0.5f, 0.05f, 1.5f, high, 1.35f).Paint(Black).Box(turn, high * 0.5f, 0.05f, 1.54f, 0.10f, 1.39f).Box(turn - 0.5f, high * 0.5f, 0.05f, 0.10f, high + 0.03f, 1.39f).Box(turn + 0.5f, high * 0.5f, 0.05f, 0.10f, high + 0.03f, 1.39f);
            if (pen.Next() < 0.6f) pen.Paint(Pen.Shade(wood, 0.82f)).Box(-0.12f, high + 0.38f, 0.2f, 1.0f, 0.74f, 0.9f).Shine(Alarm).Box(-0.12f, high + 0.44f, -0.26f, 0.3f, 0.06f, 0.02f);
        }

        static void Bunk(Pen pen)
        {
            foreach (float y in new[] { 0.45f, 1.55f })
            {
                pen.Paint(Steel).Box(0f, y, 0.1f, 1.95f, 0.10f, 0.95f).Paint(new Color(0.50f, 0.47f, 0.42f)).Box(0f, y + 0.12f, 0.1f, 1.85f, 0.14f, 0.85f);
                pen.Paint(Crimson).Box(0.32f, y + 0.20f, 0.1f, 1.2f, 0.06f, 0.88f).Paint(new Color(0.78f, 0.76f, 0.72f)).Box(-0.70f, y + 0.23f, 0.1f, 0.36f, 0.10f, 0.6f);
            }
            foreach (float x in new[] { -0.98f, 0.98f }) foreach (float z in new[] { -0.36f, 0.56f }) pen.Paint(Black).Box(x, 1.05f, z, 0.07f, 2.1f, 0.07f);
        }

        static void Rack(Pen pen)
        {
            pen.Paint(Black).Box(0f, 1.15f, 0.42f, 2.0f, 2.3f, 0.12f).Box(0f, 0.18f, 0.1f, 2.0f, 0.36f, 0.7f).Paint(Steel).Box(0f, 1.52f, 0.30f, 1.9f, 0.08f, 0.12f);
            for (int i = 0; i < 6; i++)
            {
                float x = -0.8f + i * 0.32f;
                pen.Paint(i % 3 == 0 ? Brass : Steel);
                if (i % 2 == 0) pen.Box(x, 0.98f, 0.22f, 0.05f, 1.2f, 0.10f).Paint(Black).Box(x, 0.70f, 0.18f, 0.06f, 0.34f, 0.16f);
                else pen.Tube(new Vector3(x, 0.36f, 0.22f), new Vector3(x, 1.75f, 0.24f), 0.025f, 0.025f, 6).Crystal(new Vector3(x, 1.75f, 0.24f), Vector3.up, 0.06f, 0.32f);
            }
            pen.Shine(Alarm).Box(0f, 2.22f, 0.34f, 1.7f, 0.04f, 0.04f);
        }

        static void Desk(Pen pen)
        {
            pen.Paint(Black).Box(0f, 0.45f, 0.1f, 1.8f, 0.9f, 0.8f, 0.9f).Paint(Steel).Box(0f, 0.94f, 0.0f, 1.9f, 0.08f, 1.0f);
            pen.Paint(Black).Box(0f, 1.42f, 0.38f, 1.7f, 0.86f, 0.08f).Shine(new Color(1f, 0.44f, 0.26f)).Box(-0.4f, 1.42f, 0.33f, 0.72f, 0.66f, 0.02f).Shine(new Color(0.30f, 0.86f, 1f)).Box(0.42f, 1.42f, 0.33f, 0.72f, 0.66f, 0.02f);
            for (int i = 0; i < 7; i++) pen.Shine(i % 3 == 0 ? Alarm : new Color(1f, 0.76f, 0.40f)).Box(-0.72f + i * 0.24f, 0.99f, -0.2f, 0.10f, 0.02f, 0.10f);
        }

        void Core(Pen pen, Vector3 at, float wide)
        {
            float roof = cave.Roof(at.x, at.z);
            pen.Paint(Black).Tube(at, at + new Vector3(0f, 0.55f, 0f), wide, wide * 0.86f, 20).Tube(at + new Vector3(0f, roof - 0.7f, 0f), at + new Vector3(0f, roof, 0f), wide * 0.7f, wide * 0.9f, 20);
            pen.Shine(cave.look.vein).Tube(at + new Vector3(0f, 0.55f, 0f), at + new Vector3(0f, roof - 0.7f, 0f), 0.85f, 0.85f, 18);
            pen.Paint(Steel);
            for (int i = 0; i < 6; i++) { float a = i * Mathf.PI / 3f; var o = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * (wide * 0.62f); pen.Tube(at + o + new Vector3(0f, 0.4f, 0f), at + o + new Vector3(0f, roof - 0.5f, 0f), 0.12f, 0.12f, 8); }
            foreach (float y in new[] { 1.5f, 2.7f, 3.9f }) pen.Paint(Brass).Ring(at + new Vector3(0f, y, 0f), wide * 0.54f, wide * 0.70f, 0.16f, 28);
        }

        static void Sickbay(Pen pen, Vector3 at)
        {
            Color cross = new Color(0.30f, 1f, 0.86f);
            pen.Paint(new Color(0.72f, 0.75f, 0.78f)).Tube(at, at + new Vector3(0f, 0.95f, 0f), 0.95f, 0.72f, 16).Paint(Black).Tube(at + new Vector3(0f, 0.95f, 0f), at + new Vector3(0f, 1.05f, 0f), 0.76f, 0.76f, 16);
            pen.Shine(cross).Dome(at + new Vector3(0f, 1.05f, 0f), new Vector3(0.5f, 0.42f, 0.5f), 0f, 1f, 14, 5);
            for (int i = 0; i < 4; i++) { float a = i * Mathf.PI / 2f; var o = at + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * 0.88f + new Vector3(0f, 0.52f, 0f); bool side = i % 2 == 0; pen.Box(o, side ? new Vector3(0.34f, 0.11f, 0.06f) : new Vector3(0.06f, 0.11f, 0.34f)).Box(o, side ? new Vector3(0.11f, 0.34f, 0.06f) : new Vector3(0.06f, 0.34f, 0.11f)); }
        }

        // ------------------------------------------------------------ the lifts

        /// <param name="free">Null for the one they came by. Red as long as the officer holds it.</param>
        void Lift(Pen pen, Vector3 at, Vector3 way, Color light, bool? free)
        {
            var side = Vector3.Cross(Vector3.up, way);
            pen.On(at, side, Vector3.up, way);
            const float Half = 1.45f, Tall = 3.1f;
            foreach (float s in new[] { -1f, 1f })
            {
                pen.Paint(Pen.Shade(cave.look.rock, 0.6f)).Box(s * (Half + 0.32f), Tall * 0.5f + 0.2f, 0f, 0.6f, Tall + 0.4f, 0.9f);
                pen.Shine(light).Box(s * (Half + 0.32f), Tall * 0.5f, 0.47f, 0.08f, Tall * 0.8f, 0.03f);
                // Its doors stand open once it can be used
                float in_ = free == false ? 0.5f : 0.88f;
                pen.Paint(Steel).Box(s * Half * in_, Tall * 0.5f, -0.05f, Half * (free == false ? 0.98f : 0.26f), Tall, 0.12f).Paint(Brass).Box(s * Half * in_, Tall * 0.5f, 0.02f, Half * (free == false ? 0.9f : 0.2f), 0.10f, 0.03f);
            }
            pen.Paint(Pen.Shade(cave.look.rock, 0.6f)).Box(0f, Tall + 0.35f, 0f, Half * 2f + 1.24f, 0.7f, 0.95f).Shine(light).Box(0f, Tall + 0.35f, 0.49f, 1.5f, 0.24f, 0.03f);
            pen.Paint(Black).Box(0f, 0.03f, 0.2f, Half * 2f, 0.06f, 0.9f).Box(0f, Tall * 0.5f, -0.42f, Half * 2f, Tall, 0.08f);
            if (free != false) pen.Shine(Pen.Shade(light, 0.5f)).Box(0f, Tall - 0.2f, -0.34f, Half * 1.7f, 0.10f, 0.04f);
            else for (int i = 0; i < 3; i++) pen.Shine(light).Box(0f, 0.8f + i * 0.75f, 0.06f, Half * 1.9f, 0.05f, 0.03f);
            pen.At(Vector3.zero);
        }

        // ------------------------------------------------------------ the bridge

        /// <summary>On an arc round the middle of the bridge: degrees from straight ahead, how far out, and how high.</summary>
        static Vector3 Arc(float degrees, float r, float y) { float a = degrees * Mathf.Deg2Rad; return Cavern.Centre + new Vector3(Mathf.Sin(a) * r, y, Mathf.Cos(a) * r); }

        void Command(Pen made)
        {
            var s = Cavern.Seat;
            // The chair she is commanded from, on its steps
            made.Paint(Black).Tube(s + new Vector3(0f, -0.3f, 1.4f), s + new Vector3(0f, 0.02f, 1.4f), 5.2f, 5.0f, 9).Paint(Crimson).Tube(s + new Vector3(0f, 0f, 1.6f), s + new Vector3(0f, 0.24f, 1.6f), 2.7f, 2.6f, 20);
            made.Paint(Black).Box(s + new Vector3(0f, 0.62f, 1.6f), new Vector3(1.3f, 0.7f, 1.2f), 0.92f).Box(s + new Vector3(0f, 1.75f, 2.15f), new Vector3(1.35f, 2.2f, 0.28f), 0.7f).Paint(Crimson).Box(s + new Vector3(0f, 1.02f, 1.5f), new Vector3(1.0f, 0.12f, 1.0f)).Box(s + new Vector3(0f, 1.8f, 1.99f), new Vector3(0.9f, 1.5f, 0.06f), 0.8f);
            foreach (float side in new[] { -1f, 1f }) made.Paint(Brass).Box(s + new Vector3(side * 0.72f, 1.2f, 1.55f), new Vector3(0.16f, 0.12f, 1.1f)).Shine(Alarm).Box(s + new Vector3(side * 0.72f, 1.27f, 1.15f), new Vector3(0.09f, 0.02f, 0.2f));
            // Consoles in a ring, where the braziers are in the mountain
            foreach (var t in cave.things)
            {
                if ((t.at - Cavern.Centre).magnitude > 23f || (t.at - s).magnitude < 3f) continue;
                var out_ = (t.at - Cavern.Centre).normalized;
                var had = made.Frame;
                made.On(t.at, Vector3.Cross(Vector3.up, out_), Vector3.up, out_);
                Desk(made);
                made.Paint(Black).Tube(new Vector3(0f, 0f, 0.9f), new Vector3(0f, 3.6f, 0.9f), 0.14f, 0.10f, 8).Shine(cave.look.lamp).Dome(new Vector3(0f, 3.6f, 0.9f), Vector3.one * 0.26f, -1f, 1f, 10, 6);
                made.Frame = had;
            }
            // The window: stars, and Mercury below, with the day on one side of it
            var glass = new Pen().Seed(41);
            for (int i = -4; i < 4; i++)
            {
                float a = i * 8.5f, b = a + 8.5f;
                made.Paint(new Color(0.012f, 0.014f, 0.026f)).Quad(Arc(a, 27.1f, 2.6f), Arc(a, 27.1f, 12.6f), Arc(b, 27.1f, 12.6f), Arc(b, 27.1f, 2.6f)).Quad(Arc(b, 27.1f, 2.6f), Arc(b, 27.1f, 12.6f), Arc(a, 27.1f, 12.6f), Arc(a, 27.1f, 2.6f));
                made.Paint(Black).Tube(Arc(a, 26.9f, 2.4f), Arc(a, 26.9f, 12.8f), 0.16f, 0.16f, 6);
                for (int k = 0; k < 22; k++) made.Shine(Color.Lerp(Color.white, new Color(0.7f, 0.82f, 1f), glass.Next())).Box(Arc(glass.Next(a + 0.4f, b - 0.4f), 26.95f, glass.Next(3f, 12.3f)), Vector3.one * glass.Next(0.03f, 0.10f));
            }
            made.Paint(Black).Tube(Arc(34f, 26.9f, 2.4f), Arc(34f, 26.9f, 12.8f), 0.16f, 0.16f, 6);
            for (int i = -34; i < 34; i += 4) foreach (float y in new[] { 2.4f, 12.8f }) made.Paint(Steel).Tube(Arc(i, 26.8f, y), Arc(i + 4, 26.8f, y), 0.24f, 0.24f, 6);
            Vector3 world = Arc(15f, 26.6f, 5.2f), across = Vector3.Cross(Vector3.up, (world - Cavern.Centre).normalized);
            for (int i = 0; i < 26; i++)
            {
                // A disc in strips, brighter towards the Sun
                float x0 = -1f + i / 13f, x1 = x0 + 1f / 13f, h = 2.3f * Mathf.Sqrt(Mathf.Max(0f, 1f - Mathf.Pow((x0 + x1) * 0.5f, 2f)));
                var c = Color.Lerp(new Color(0.05f, 0.045f, 0.045f), new Color(0.74f, 0.66f, 0.56f), Mathf.SmoothStep(0f, 1f, (i - 6f) / 17f));
                made.Shine(c).Box(world + across * ((x0 + x1) * 1.15f), new Vector3(0.19f, h * 2f, 0.03f));
            }
            // Banners beside the window and down the hall
            foreach (float side in new[] { -1f, 1f })
            {
                foreach (float a in new[] { 44f, 122f }) Hangs(made, Arc(side * a, 26.4f, 11.4f), (Cavern.Centre - Arc(side * a, 26.4f, 0f)).normalized, 0.9f);
                foreach (float z in new[] { 9.5f, 18.5f }) Hangs(made, new Vector3(side * (Cavern.HallWide - 0.9f), 4.75f, z), new Vector3(-side, 0f, 0f), 0.42f);
            }
            Lift(made, cave.down, cave.downWay, new Color(1f, 0.78f, 0.44f), null);
            bright = Screens(true);
            dim = Screens(false);
            Wakes(false);
        }

        /// <summary>Four great screens round the bridge, lit or dead.</summary>
        Transform Screens(bool on)
        {
            var pen = new Pen().Seed(19);
            foreach (float a in new[] { -92f, -66f, 66f, 92f })
            {
                Vector3 at = Arc(a, 25.6f, 6.6f), in_ = (new Vector3(Cavern.Centre.x, 6.6f, Cavern.Centre.z) - at).normalized;
                var had = pen.Frame;
                pen.On(at, Vector3.Cross(Vector3.up, in_), Vector3.up, in_);
                pen.Paint(Black).Box(0f, 0f, -0.16f, 9.6f, 5.6f, 0.3f);
                if (!on) pen.Paint(new Color(0.03f, 0.035f, 0.05f)).Box(0f, 0f, 0.02f, 9.0f, 5.0f, 0.05f);
                else
                {
                    pen.Shine(new Color(0.42f, 0.05f, 0.07f)).Box(0f, 0f, 0.02f, 9.0f, 5.0f, 0.05f);
                    // A head and shoulders, dark against it, and the lines of the picture
                    pen.Paint(Black).Box(0f, -1.55f, 0.07f, 4.6f, 1.9f, 0.04f, 0.82f).Box(0f, 0.35f, 0.07f, 1.35f, 1.9f, 0.04f, 0.92f);
                    for (int i = 0; i < 12; i++) pen.Shine(new Color(0.85f, 0.14f, 0.15f)).Box(0f, -2.3f + i * 0.42f, 0.10f, 9f, 0.03f, 0.01f);
                }
                pen.Frame = had;
            }
            var t = new GameObject(on ? "Screens, lit" : "Screens").transform;
            t.SetParent(root, false);
            Baked(t, pen, "Screens", 0f, true);
            return t;
        }

        /// <summary>Every screen on the bridge goes on, or black.</summary>
        public void Wakes(bool on) { if (bright == null) return; bright.gameObject.SetActive(on); dim.gameObject.SetActive(!on); }
    }
}
