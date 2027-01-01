using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>
    /// The galaxy as the browser game draws it: a spiral disc seen at a tilt with every star system on it. Drag it, zoom with the wheel or
    /// two fingers, and press a star to choose it. Close up, every star has its name.
    /// </summary>
    public class StarMap : VisualElement
    {
        const float Turn = -0.35f, Tilt = 0.62f, Farthest = 0.7f, Closest = 11f;
        /// <summary>From these zooms on the uncharted stars glow, and have their names.</summary>
        const float Glowing = 3.4f, Named = 5.5f;
        /// <summary>How near a press has to be to a star, and how far a finger may slip while it presses.</summary>
        const float Near = 26f, Slip = 8f;
        const int Names = 40;
        /// <summary>A realm with fewer systems than this has its name under its star, and only from close by.</summary>
        const int Empire = 5;
        static readonly Color32 Deep = new Color32(1, 1, 4, 255), Marked = new Color32(199, 180, 255, 255), Home = new Color32(159, 230, 255, 255), Ember = new Color32(255, 207, 138, 255);

        class Star { public StarSystem system; public Vector2 at; public Color32 colour; public Color32? banner; }

        public Action<StarSystem> Picked;
        /// <summary>Where the player is.</summary>
        public StarSystem Here;

        readonly HashSet<string> fallen = new HashSet<string>();
        string him = "";
        int rank;
        static readonly Color32 Crimson = new Color32(255, 58, 70, 255);
        /// <summary>The systems that Orion Mascar has taken get a red ring, and he himself a mark and a name.</summary>
        public void Conquest(ICollection<string> taken, string where, int level)
        {
            rank = level;
            fallen.Clear();
            if (taken != null) fallen.UnionWith(taken);
            him = where ?? "";
            Show();
        }

        readonly VisualElement sky = new VisualElement { pickingMode = PickingMode.Ignore };
        readonly List<Label> names = new List<Label>();
        readonly List<Star> stars;
        /// <summary>The realms of the moment: the name, the colour, how many systems, and the star in the thick of them.</summary>
        readonly List<(string name, Color32 colour, int many, Vector2 at)> realms = new List<(string, Color32, int, Vector2)>();
        readonly List<Label> banners = new List<Label>();
        readonly Dictionary<int, Vector2> fingers = new Dictionary<int, Vector2>();
        Star chosen;
        Vector2 middle;
        Vector2? towards;
        float zoom = 2.3f, moved, apart;

        /// <summary>The colours of the realms as they are now.</summary>
        public void Recolour(int chapter)
        {
            foreach (var s in stars) s.banner = Galaxy.Banner(s.system.Flag(chapter));
            Realms(chapter);
            Show();
        }

        /// <summary>Who there is, and where their name goes: over the star that has the most of their others around it.</summary>
        void Realms(int chapter)
        {
            const float Around = 0.16f;
            realms.Clear();
            foreach (var realm in stars.Where(s => s.banner.HasValue).GroupBy(s => Galaxy.Realm(s.system.Flag(chapter))))
            {
                var those = realm.ToList();
                var heart = those.OrderByDescending(s => those.Count(o => (o.at - s.at).sqrMagnitude < Around * Around)).First();
                // Not the star itself but the middle of what is around it
                var near = those.Where(o => (o.at - heart.at).sqrMagnitude < Around * Around).ToList();
                realms.Add((realm.Key, those[0].banner.Value, those.Count, near.Aggregate(Vector2.zero, (sum, o) => sum + o.at) / near.Count));
            }
            realms.Sort((a, b) => b.many.CompareTo(a.many));
            while (banners.Count < realms.Count)
            {
                var name = new Label { pickingMode = PickingMode.Ignore, enableRichText = false };
                name.AddToClassList("stars__name");
                name.style.letterSpacing = 2f;
                name.style.unityTextAlign = TextAnchor.MiddleCenter;
                banners.Add(name);
                Add(name);
            }
        }

        /// <summary>The galaxy that is on it, empty for the Milky Way, and how far it reaches.</summary>
        public readonly string Place_;
        readonly float size = 1f;

        public StarMap(int chapter, string galaxy = "")
        {
            Place_ = galaxy ?? "";
            size = Galaxies.Get(Place_)?.size ?? 1f;
            stars = Galaxy.In(Place_).Select(s => new Star { system = s, at = Seen(s.At / size), colour = Galaxy.Colour(s.colour, Color.white), banner = Galaxy.Banner(s.Flag(chapter)) }).ToList();
            style.overflow = Overflow.Hidden;
            style.backgroundColor = (Color)Deep;
            sky.style.position = Position.Absolute;
            sky.style.left = sky.style.top = sky.style.right = sky.style.bottom = 0f;
            sky.generateVisualContent += Draw;
            Add(sky);
            for (int i = 0; i < Names; i++)
            {
                var name = new Label { pickingMode = PickingMode.Ignore, enableRichText = false };
                name.AddToClassList("stars__name");
                name.style.display = DisplayStyle.None;
                names.Add(name);
                Add(name);
            }
            Realms(chapter);
            RegisterCallback<GeometryChangedEvent>(_ => Show());
            RegisterCallback<PointerDownEvent>(e =>
            {
                if (fingers.Count == 0) moved = 0f;
                fingers[e.pointerId] = e.localPosition;
                apart = 0f;
                towards = null;
                this.CapturePointer(e.pointerId);
            });
            RegisterCallback<PointerMoveEvent>(e =>
            {
                if (!fingers.TryGetValue(e.pointerId, out var before)) return;
                Vector2 now = e.localPosition;
                fingers[e.pointerId] = now;
                if (fingers.Count == 1)
                {
                    moved += (now - before).magnitude;
                    if (moved >= Slip) Look(middle - (now - before) / Scale);
                    return;
                }
                moved = 99f;
                var two = fingers.Values.Take(2).ToArray();
                float far = (two[0] - two[1]).magnitude;
                if (apart > 1f) Zoom(far / apart);
                apart = far;
            });
            RegisterCallback<PointerUpEvent>(e =>
            {
                if (!fingers.Remove(e.pointerId)) return;
                this.ReleasePointer(e.pointerId);
                apart = 0f;
                if (fingers.Count == 0 && moved < Slip) Pick(e.localPosition);
            });
            RegisterCallback<PointerCancelEvent>(e => { fingers.Remove(e.pointerId); apart = 0f; });
            RegisterCallback<WheelEvent>(e => { e.StopPropagation(); Zoom(e.delta.y > 0f ? 0.9f : 1.11f); });
        }

        // ------------------------------------------------------------ looking about

        /// <summary>A place on the disc, turned and tilted.</summary>
        static Vector2 Seen(Vector2 p)
        {
            float c = Mathf.Cos(Turn), s = Mathf.Sin(Turn);
            return new Vector2(p.x * c - p.y * s, (p.x * s + p.y * c) * Tilt);
        }

        float Scale => Mathf.Max(1f, Mathf.Min(contentRect.width, contentRect.height)) * 0.46f * zoom;
        Vector2 Place(Vector2 seen) => contentRect.size * 0.5f + (seen - middle) * Scale;

        void Look(Vector2 at) { middle = new Vector2(Mathf.Clamp(at.x, -1.1f, 1.1f), Mathf.Clamp(at.y, -0.8f, 0.8f)); Show(); }
        public void Zoom(float by) { zoom = Mathf.Clamp(zoom * by, Farthest, Closest); Show(); }

        /// <summary>Marks a star and moves over to it.</summary>
        public void Choose(StarSystem s, bool atOnce = false)
        {
            chosen = stars.Find(o => o.system == s);
            if (chosen == null) return;
            towards = chosen.at;
            if (atOnce || GameSettings.ReducedMotion) { towards = null; Look(chosen.at); } else Show();
        }

        /// <summary>Every frame.</summary>
        public void Tick(float dt)
        {
            if (!(towards is Vector2 to)) return;
            if ((to - middle).magnitude * Scale < 0.5f) towards = null;
            Look(towards == null ? to : Vector2.Lerp(middle, to, Mathf.Min(1f, dt * 5f)));
        }

        void Pick(Vector2 at)
        {
            Star best = null;
            float least = Near;
            foreach (var s in stars) { float far = (Place(s.at) - at).magnitude; if (far < least) { least = far; best = s; } }
            if (best != null) Picked?.Invoke(best.system);
        }

        bool InView(Vector2 p, float edge) => p.x > -edge && p.y > -edge && p.x < contentRect.width + edge && p.y < contentRect.height + edge;

        /// <summary>Paints it anew and hangs up the names, the most important first. A name that would lie across another is left out.</summary>
        void Show()
        {
            sky.MarkDirtyRepaint();
            var taken = new List<Rect>();
            int used = 0;
            for (int i = 0; i < banners.Count; i++)
            {
                var label = banners[i];
                bool on = false;
                if (i < realms.Count && zoom < Named && (realms[i].many >= Empire || zoom >= 1.6f))
                {
                    var r = realms[i];
                    string called = r.name.ToUpperInvariant();
                    var p = Place(r.at);
                    float wide = called.Length * 11f + 12f;
                    // Under a single star, whose own name stands beside it; and where another name is already, a line further
                    foreach (float down in r.many < Empire ? new[] { 22f, 40f, -26f } : new[] { 0f, -24f, 24f, -46f, 46f })
                    {
                        var room = new Rect(p.x - wide * 0.5f, p.y + down - 9f, wide, 18f);
                        if (!InView(p, 0f) || taken.Exists(o => o.Overlaps(room))) continue;
                        taken.Add(room);
                        label.text = called;
                        label.style.left = room.x; label.style.top = room.y; label.style.width = wide;
                        label.style.color = Color.Lerp(r.colour, Color.white, 0.18f);
                        on = true;
                        break;
                    }
                }
                label.style.display = on ? DisplayStyle.Flex : DisplayStyle.None;
            }
            foreach (var s in stars.Where(s => s == chosen || s.system.charted || zoom >= Named || s.system.id == him).OrderBy(s => s == chosen || s.system.id == him ? 0 : s.system == Here ? 1 : s.system.charted ? 2 : 3))
            {
                if (used == Names) break;
                var p = Place(s.at);
                if (!InView(p, 0f)) continue;
                string called = s.system.id == him ? $"{s.system.name}  \u00b7  Orion Mascar  \u00b7  LV {rank}" : s.system.name;
                var room = new Rect(p.x + 10f, p.y - 9f, called.Length * 8.5f + 6f, 18f);
                if (taken.Exists(o => o.Overlaps(room))) continue;
                taken.Add(room);
                var name = names[used++];
                name.text = called.ToUpperInvariant();
                name.EnableInClassList("is-vengeful", s.system.id == him);
                name.style.left = room.x;
                name.style.top = room.y;
                name.EnableInClassList("is-chosen", s == chosen);
                name.style.display = DisplayStyle.Flex;
            }
            for (int i = used; i < Names; i++) names[i].style.display = DisplayStyle.None;
        }

        // ------------------------------------------------------------ painting

        readonly List<Vertex> points = new List<Vertex>();
        readonly List<ushort> corners = new List<ushort>();

        ushort Point(Vector2 p, Color32 c) { points.Add(new Vertex { position = new Vector3(p.x, p.y, Vertex.nearZ), tint = c }); return (ushort)(points.Count - 1); }

        /// <summary>A round spot, with one colour in the middle and another at the rim.</summary>
        void Spot(Vector2 p, float r, Color32 inside, Color32 rim, int sides)
        {
            ushort centre = Point(p, inside), first = (ushort)(centre + 1);
            for (int i = 0; i < sides; i++) { float a = i * Mathf.PI * 2f / sides; Point(p + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r, rim); }
            for (int i = 0; i < sides; i++) { corners.Add(centre); corners.Add((ushort)(first + i)); corners.Add((ushort)(first + (i + 1) % sides)); }
        }

        void Stroke(Vector2 a, Vector2 b, float wide, Color32 c)
        {
            var along = (b - a).normalized * (wide * 0.5f);
            var side = new Vector2(-along.y, along.x);
            ushort first = Point(a - side, c);
            Point(b - side, c); Point(b + side, c); Point(a + side, c);
            foreach (int i in new[] { 0, 1, 2, 0, 2, 3 }) corners.Add((ushort)(first + i));
        }

        void Ring(Vector2 p, float wide, float high, float turn, float thick, Color32 c)
        {
            const int Sides = 24;
            Vector2 On(int i) { float a = i * Mathf.PI * 2f / Sides, x = Mathf.Cos(a) * wide, y = Mathf.Sin(a) * high; return p + new Vector2(x * Mathf.Cos(turn) - y * Mathf.Sin(turn), x * Mathf.Sin(turn) + y * Mathf.Cos(turn)); }
            for (int i = 0; i < Sides; i++) Stroke(On(i), On(i + 1), thick, c);
        }

        static Color32 Fade(Color32 c, byte alpha) => new Color32(c.r, c.g, c.b, alpha);

        void Draw(MeshGenerationContext context)
        {
            if (contentRect.width < 2f || contentRect.height < 2f) return;
            var disc = context.Allocate(4, 6, Place_.Length == 0 ? Disc : Beyond(Place_));
            foreach (var c in new[] { new Vector2(-1f, -1f), new Vector2(1f, -1f), new Vector2(1f, 1f), new Vector2(-1f, 1f) })
            {
                var p = Place(Seen(c));
                var uv = c * 0.5f + new Vector2(0.5f, 0.5f);
                disc.SetNextVertex(new Vertex { position = new Vector3(p.x, p.y, Vertex.nearZ), tint = Color.white, uv = uv });
            }
            foreach (ushort i in new ushort[] { 0, 1, 2, 0, 2, 3 }) disc.SetNextIndex(i);

            points.Clear();
            corners.Clear();
            // Whose space it is, as a soft wash behind the stars.
            foreach (var s in stars)
            {
                bool lost = fallen.Count > 0 && fallen.Contains(s.system.id);
                if (!((lost ? Crimson : s.banner) is Color32 b)) continue;
                var p = Place(s.at);
                float r = s.system.charted ? 26f + 14f * zoom : 16f + 8f * zoom;
                if (InView(p, r)) Spot(p, r, Fade(b, 48), Fade(b, 0), 12);
            }
            if (chosen != null && Here != null && chosen.system != Here) Way(Place(Seen(Here.At / size)), Place(chosen.at));
            foreach (var s in stars)
            {
                var p = Place(s.at);
                if (!InView(p, 20f)) continue;
                bool known = s.system.charted;
                if (known || zoom >= Glowing || s == chosen) Spot(p, known ? 16f : 10f, s.system.hole ? (Color32)Galaxy.Colour(s.system.disc, new Color32(255, 190, 120, 230)) : s.colour, Fade(s.colour, 0), 12);
                Spot(p, s.system.hole ? 4.5f : known ? 3.6f : zoom < 1.6f ? 1.5f : 2.4f, s.system.hole ? new Color32(0, 0, 0, 255) : s.colour, s.system.hole ? new Color32(0, 0, 0, 255) : s.colour, 9);
                if (s.system.hole) Ring(p, 9f, 3.4f, -0.2f, 1.2f, (Color32)Galaxy.Colour(s.system.disc, Ember));
                if (s.system == Here) Ring(p, 9f, 9f, 0f, 1.4f, Home);
                if (fallen.Count > 0 && fallen.Contains(s.system.id)) Ring(p, 7f, 7f, 0f, 1.4f, Crimson);
                if (s.system.id == him)
                {
                    Vector2 up = new Vector2(0f, -13f), out_ = new Vector2(13f, 0f);
                    foreach (var (a, b) in new[] { (up, out_), (out_, -up), (-up, -out_), (-out_, up) }) Stroke(p + a, p + b, 2.4f, Crimson);
                }
                if (s != chosen) continue;
                foreach (var way in new[] { new Vector2(-1f, -1f), new Vector2(1f, -1f), new Vector2(1f, 1f), new Vector2(-1f, 1f) })
                {
                    var corner = p + way * 14f;
                    Stroke(corner, corner - new Vector2(way.x * 6f, 0f), 1.6f, Marked);
                    Stroke(corner, corner - new Vector2(0f, way.y * 6f), 1.6f, Marked);
                }
            }
            if (corners.Count == 0) return;
            var mesh = context.Allocate(points.Count, corners.Count);
            mesh.SetAllVertices(points.ToArray());
            mesh.SetAllIndices(corners.ToArray());
        }

        /// <summary>From here to there, in dashes.</summary>
        void Way(Vector2 from, Vector2 to)
        {
            const float Dash = 6f;
            float far = (to - from).magnitude;
            var along = (to - from).normalized;
            for (float d = 12f; d < far - 14f; d += Dash * 2f)
            {
                var a = from + along * d;
                if (InView(a, Dash)) Stroke(a, a + along * Dash, 1.4f, Fade(Marked, 200));
            }
        }

        // ------------------------------------------------------------ the disc

        static Texture2D disc;
        /// <summary>The spiral, painted once, dot for dot as in the browser game.</summary>
        static Texture2D Disc => disc != null ? disc : disc = Paint();

        static readonly Dictionary<string, Texture2D> discs = new Dictionary<string, Texture2D>();
        /// <summary>A galaxy beyond Sagittarius A*. Its light lies where its stars are: a cloud of smaller ones around each, old and yellow near the heart and young further out.</summary>
        static Texture2D Beyond(string galaxy)
        {
            if (discs.TryGetValue(galaxy, out var known) && known != null) return known;
            var far = Galaxies.Get(galaxy);
            const int N = 1024;
            const float C = N / 2f;
            long seed = 77;
            double Next() => (seed = seed * 16807 % 2147483647) / 2147483647.0;
            double Bell() => (Next() + Next() + Next() - 1.5) / 1.5;
            var light = new Vector3[N * N];
            void Dot(double left, double top, float wide, Color c, float alpha)
            {
                float x0 = (float)left, y0 = (float)top;
                for (int y = Mathf.Max(0, Mathf.FloorToInt(y0)); y < Mathf.Min(N, y0 + wide); y++)
                    for (int x = Mathf.Max(0, Mathf.FloorToInt(x0)); x < Mathf.Min(N, x0 + wide); x++)
                        light[y * N + x] += new Vector3(c.r, c.g, c.b) * (alpha * (Mathf.Min(x + 1, x0 + wide) - Mathf.Max(x, x0)) * (Mathf.Min(y + 1, y0 + wide) - Mathf.Max(y, y0)));
            }
            var all = Galaxy.In(galaxy);
            int each = Mathf.Clamp(60000 / all.Length, 26, 300);
            // Where there are few of them their light runs together, or one would see a cloud around each
            double loose = Mathf.Clamp(Mathf.Sqrt(600f / all.Length), 1f, 2.1f);
            foreach (var s in all)
            {
                float x = C + s.x / far.size * C, y = C + s.y / far.size * C, out_ = Mathf.Clamp01(s.At.magnitude / far.size * 1.5f);
                for (int i = 0; i < each; i++)
                {
                    double wide = (i % 3 == 0 ? 54 : 22) * loose;
                    Dot(x + Bell() * wide, y + Bell() * wide, Next() < 0.03 ? 2.4f : 1.3f, Color.Lerp(far.old, i % 7 == 0 ? far.colour : far.young, out_ * 0.8f + 0.2f * (float)Next()), (0.24f + 0.46f * (float)Next()) * (1f - 0.35f * out_));
                }
                // Here and there gas that young stars have lit
                if (Next() < 0.05) for (int i = 0; i < 130; i++) Dot(x + Bell() * 15, y + Bell() * 15, 2.2f, far.colour, 0.10f);
            }
            var dots = new Color32[N * N];
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float d = Mathf.Sqrt((x + 0.5f - C) * (x + 0.5f - C) + (y + 0.5f - C) * (y + 0.5f - C)) / C, heart = 0.85f * Mathf.Exp(-d * d * 240f) + 0.30f * Mathf.Exp(-d * d * 26f), haze = 0.07f * Mathf.Exp(-d * d * 4f);
                    var l = light[y * N + x];
                    dots[y * N + x] = new Color32((byte)Mathf.Min(255f, Deep.r + 255f * (l.x + far.old.r * heart + far.colour.r * haze)), (byte)Mathf.Min(255f, Deep.g + 255f * (l.y + far.old.g * heart + far.colour.g * haze)), (byte)Mathf.Min(255f, Deep.b + 255f * (l.z + far.old.b * heart + far.colour.b * haze)), 255);
                }
            var picture = new Texture2D(N, N, TextureFormat.RGBA32, true) { name = far.name, wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear, hideFlags = HideFlags.DontSave };
            picture.SetPixels32(dots);
            picture.Apply(true, true);
            return discs[galaxy] = picture;
        }

        static Texture2D Paint()
        {
            const int N = 1024;
            const float C = N / 2f;
            long seed = 9;
            double Next() => (seed = seed * 16807 % 2147483647) / 2147483647.0;
            double Bell() => (Next() + Next() + Next() - 1.5) / 1.5;
            var dots = new Color32[N * N];

            // The glow of the heart.
            var stops = new[] { (0f, new Vector4(255, 226, 180, 0.95f)), (0.08f, new Vector4(255, 190, 120, 0.45f)), (0.3f, new Vector4(120, 110, 170, 0.12f)), (1f, new Vector4(20, 20, 60, 0f)) };
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float r = Mathf.Min(1f, Mathf.Sqrt((x + 0.5f - C) * (x + 0.5f - C) + (y + 0.5f - C) * (y + 0.5f - C)) / C);
                    int k = r < stops[1].Item1 ? 0 : r < stops[2].Item1 ? 1 : 2;
                    var glow = Vector4.Lerp(stops[k].Item2, stops[k + 1].Item2, (r - stops[k].Item1) / (stops[k + 1].Item1 - stops[k].Item1));
                    dots[y * N + x] = new Color32((byte)Mathf.Lerp(Deep.r, glow.x, glow.w), (byte)Mathf.Lerp(Deep.g, glow.y, glow.w), (byte)Mathf.Lerp(Deep.b, glow.z, glow.w), 255);
                }

            void Dot(double left, double top, float size, float r, float g, float b, float alpha)
            {
                float x0 = (float)left, y0 = (float)top;
                for (int y = Mathf.Max(0, Mathf.FloorToInt(y0)); y < Mathf.Min(N, y0 + size); y++)
                    for (int x = Mathf.Max(0, Mathf.FloorToInt(x0)); x < Mathf.Min(N, x0 + size); x++)
                    {
                        float part = alpha * (Mathf.Min(x + 1, x0 + size) - Mathf.Max(x, x0)) * (Mathf.Min(y + 1, y0 + size) - Mathf.Max(y, y0));
                        ref var d = ref dots[y * N + x];
                        d.r = (byte)Mathf.Min(255f, d.r + r * part); d.g = (byte)Mathf.Min(255f, d.g + g * part); d.b = (byte)Mathf.Min(255f, d.b + b * part);
                    }
            }

            // Two great arms and two lesser ones, and dust between them.
            for (int i = 0; i < 42000; i++)
            {
                int arm = i % 4;
                bool great = arm < 2;
                double t = Math.Pow(Next(), great ? 0.75 : 0.9) * (great ? 1.0 : 0.85);
                double a = arm * Math.PI / 2 + (great ? 0.0 : 0.35) + Math.Log(t * 9 + 1) * 2.25 + Bell() * (0.18 + (great ? 0.1 : 0.25) * (1 - t)), r = t * C * 0.96 + Bell() * 10;
                double warm = Math.Max(0, 1 - t * 2.2), alpha = (great ? 0.5 : 0.3) * (0.4 + Next() * 0.6) * (1 - t * 0.5);
                Dot(C + Math.Cos(a) * r, C + Math.Sin(a) * r, Next() < 0.04 ? 2.4f : 1.3f, (int)(170 + warm * 85), (int)(185 + warm * 40), (int)(255 - warm * 90), (float)alpha);
            }
            for (int i = 0; i < 9000; i++)
            {
                double a = Next() * Math.PI * 2, r = Math.Pow(Next(), 0.6) * C * 0.98;
                Dot(C + Math.Cos(a) * r, C + Math.Sin(a) * r, 1f, 160, 170, 230, (float)(0.12 + Next() * 0.12));
            }
            var picture = new Texture2D(N, N, TextureFormat.RGBA32, true) { name = "Milky Way", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Trilinear, hideFlags = HideFlags.DontSave };
            picture.SetPixels32(dots);
            picture.Apply(true, true);
            return picture;
        }
    }
}
