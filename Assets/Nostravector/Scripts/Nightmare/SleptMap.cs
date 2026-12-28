using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// The two years while the wanderer lay as dead, over a map of the galaxy, as in the browser game: every empire's space in its own colour
    /// with its name across it. The Catharsis begins as the small puppet of the Grek around the core, sacks Carax, and takes the galaxy star by
    /// star, until it holds what it holds in Chapter IV. Each line of the narrator has a step here (Slept.json); the systems are Galaxy.cs's.
    /// </summary>
    public class SleptMap : VisualElement
    {
        enum Realm { None, Catharsis, Grek, Chompy, Timpur, Sol, Mascar }

        class Star
        {
            public StarSystem system;
            public Vector2 at;
            public Realm own, later;
            public Color colour, from;
            /// <summary>When it changed hands, and when a ring last went out from it.</summary>
            public float since = -9f, ring = -9f;
            public bool big;
        }

        class Banner { public Label label; public VisualElement bar; public Vector2 at, to; public float seen; public int many; }

        static readonly (Realm realm, string name, Color colour)[] Realms =
        {
            (Realm.Mascar, "IMPERIUM OF ORION MASCAR", Items.Hex(0xFF8C1A)), (Realm.Catharsis, "CATHARSIS", Items.Hex(0xFF2B2B)), (Realm.Grek, "GREK EMPIRE", Items.Hex(0x3FD36C)),
            (Realm.Chompy, "CHOMPY EMPIRE", Items.Hex(0xA35CFF)), (Realm.Timpur, "REPUBLIC OF TIMPUR", Items.Hex(0x36E2F0)), (Realm.Sol, "HUMAN FEDERATION OF SOL", Items.Hex(0x4F8FFF))
        };
        static Color Of(Realm r) => Array.Find(Realms, x => x.realm == r).colour;

        /// <summary>One star changes hands, or a great one falls.</summary>
        public Action Blip, Fell;

        readonly List<Star> stars;
        readonly List<(float at, int star, Realm to, bool big)> due = new List<(float, int, Realm, bool)>();
        readonly Dictionary<Realm, Banner> banners = new Dictionary<Realm, Banner>();
        readonly Dictionary<Realm, Label> counts = new Dictionary<Realm, Label>();
        readonly VisualElement land = new VisualElement(), sky = new VisualElement();
        readonly Label year = new Label();
        readonly VisualElement legend = new VisualElement();

        // The land: for every spot the nearest star that belongs to somebody, and how far away it is
        const float Low = -1.06f, Span = 2.12f, Reach = 0.078f;
        readonly int wide;
        readonly short[] nearest;
        readonly float[] far;
        readonly Color32[] raw, paint;
        readonly Texture2D picture;

        readonly int core, sol;
        readonly List<int> first, second, back, third, rest, border;
        readonly Vector2 middle, chompy, timpur;
        readonly float fit;
        Vector3 eye;
        float now, begun, years = 2125f, yearTo = 2125f, dim, dimTo, shake, painted = -1f, named, blipped, shown;
        int step = -1;
        Realm pulse;

        static Realm Whose(string flag) =>
            flag.StartsWith("The Catharsis") ? Realm.Catharsis : flag.Contains("Timpur") ? Realm.Timpur : flag.Contains("Chompy") ? Realm.Chompy : flag.Contains("Grek") || flag.Contains("Order of Archamus") ? Realm.Grek
            : flag.StartsWith("Human Federation") || flag.StartsWith("Terra Imperia") || flag.StartsWith("The Erisian") ? Realm.Sol : Realm.None;

        /// <param name="screen">The map lies under everything else that is on it.</param>
        public static SleptMap Begin(VisualElement screen)
        {
            var m = new SleptMap();
            screen.Insert(0, m);
            return m;
        }

        SleptMap()
        {
            pickingMode = PickingMode.Ignore;
            Cover(this);
            style.backgroundColor = new Color(0.008f, 0.008f, 0.031f);
            style.overflow = Overflow.Hidden;
            style.opacity = 0f;

            stars = Galaxy.Systems.Select(s =>
            {
                var r = s.id == "sol" ? Realm.Sol : Whose(s.Native(3));
                return new Star { system = s, at = s.At, own = r, later = s.id == "sol" ? Realm.Sol : Whose(s.Native(4)), colour = Of(r) };
            }).ToList();

            List<int> All(Func<Star, bool> which) => Enumerable.Range(0, stars.Count).Where(i => which(stars[i])).OrderBy(i => stars[i].at.sqrMagnitude).ToList();
            core = stars.FindIndex(s => s.system.id == "sgra");
            sol = stars.FindIndex(s => s.system.id == "sol");
            // From the core outwards
            var lost = All(s => s.own == Realm.Grek && s.later == Realm.Catharsis && s.system.id != "sgra");
            int Cut(float part) => Mathf.RoundToInt(lost.Count * part);
            List<int> Part(float a, float b) => lost.GetRange(Cut(a), Cut(b) - Cut(a));
            first = Part(0f, 0.25f); second = Part(0.25f, 0.45f); back = Part(0.35f, 0.45f); third = Part(0.45f, 0.65f); rest = Part(0.65f, 1f);
            border = All(s => s.own == Realm.Chompy).Take(12).ToList();
            Vector2 Heart(Realm r) { var l = All(s => s.own == r); return l.Count == 0 ? Vector2.zero : l.Aggregate(Vector2.zero, (sum, i) => sum + stars[i].at) / l.Count; }
            chompy = Heart(Realm.Chompy); timpur = Heart(Realm.Timpur);
            var held = stars.Where(s => s.own != Realm.None).ToList();
            float x0 = held.Min(s => s.at.x), x1 = held.Max(s => s.at.x), y0 = held.Min(s => s.at.y), y1 = held.Max(s => s.at.y);
            middle = new Vector2((x0 + x1) / 2f, (y0 + y1) / 2f);
            fit = 1.42f / Mathf.Max(0.4f, x1 - x0, (y1 - y0) * 1.1f);
            eye = new Vector3(middle.x, middle.y, fit * 0.85f);

            wide = PhoneGraphics.Sparing ? 220 : 512;
            nearest = new short[wide * wide]; far = new float[wide * wide]; raw = new Color32[wide * wide]; paint = new Color32[wide * wide];
            Survey();
            picture = new Texture2D(wide, wide, TextureFormat.RGBA32, false) { name = "Whose space it is", filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp };

            land.pickingMode = sky.pickingMode = PickingMode.Ignore;
            land.style.position = Position.Absolute;
            land.style.backgroundImage = new StyleBackground(picture);
            Add(land);
            Cover(sky);
            sky.generateVisualContent += Draw;
            Add(sky);
            foreach (var (realm, name, colour) in Realms)
            {
                var b = new Banner { label = Words(name, 20f, Color.white), bar = new VisualElement { pickingMode = PickingMode.Ignore } };
                b.label.style.position = b.bar.style.position = Position.Absolute;
                b.label.style.unityTextAlign = TextAnchor.MiddleCenter;
                b.label.style.textShadow = new TextShadow { offset = new Vector2(0f, 2f), blurRadius = 14f, color = Color.black };
                b.bar.style.backgroundColor = colour;
                b.bar.style.height = 3f;
                Add(b.bar);
                Add(b.label);
                banners[realm] = b;
            }

            var corner = new VisualElement { pickingMode = PickingMode.Ignore };
            corner.style.position = Position.Absolute; corner.style.left = 70f; corner.style.top = 56f;
            var over = Words("THE GALAXY", 15f, new Color(0.55f, 0.58f, 0.63f));
            over.style.letterSpacing = 14f;
            year.pickingMode = PickingMode.Ignore;
            year.style.fontSize = 46f; year.style.letterSpacing = 14f; year.style.color = new Color(0.90f, 0.91f, 0.94f);
            corner.Add(over); corner.Add(year);
            Add(corner);

            legend.pickingMode = PickingMode.Ignore;
            legend.style.position = Position.Absolute; legend.style.right = 70f; legend.style.top = 60f;
            foreach (var (realm, name, colour) in Realms)
            {
                var row = new VisualElement { pickingMode = PickingMode.Ignore };
                row.style.flexDirection = FlexDirection.Row; row.style.justifyContent = Justify.FlexEnd; row.style.alignItems = Align.Center; row.style.marginBottom = 7f;
                var says = Words(name, 15f, new Color(0.78f, 0.80f, 0.84f));
                says.style.letterSpacing = 5f;
                var many = Words("0", 17f, Color.white);
                many.style.width = 58f; many.style.unityTextAlign = TextAnchor.MiddleRight;
                var dot = new VisualElement { pickingMode = PickingMode.Ignore };
                dot.style.width = dot.style.height = 13f; dot.style.marginLeft = 14f; dot.style.backgroundColor = colour;
                row.Add(says); row.Add(many); row.Add(dot);
                legend.Add(row);
                counts[realm] = many;
            }
            Add(legend);
            RegisterCallback<DetachFromPanelEvent>(_ => UnityEngine.Object.Destroy(picture));
        }

        static void Cover(VisualElement e) { e.style.position = Position.Absolute; e.style.left = e.style.top = e.style.right = e.style.bottom = 0f; }

        static Label Words(string text, float size, Color colour)
        {
            var l = new Label(text) { pickingMode = PickingMode.Ignore, enableRichText = false };
            l.style.fontSize = size; l.style.color = colour; l.style.whiteSpace = WhiteSpace.NoWrap;
            l.style.marginLeft = l.style.marginRight = l.style.marginTop = l.style.marginBottom = 0f;
            l.style.paddingLeft = l.style.paddingRight = l.style.paddingTop = l.style.paddingBottom = 0f;
            return l;
        }

        /// <summary>Which star each spot of the land belongs to. That never changes, only who has the star.</summary>
        void Survey()
        {
            const int Boxes = 24;
            var boxes = new List<int>[Boxes * Boxes];
            int Box(float v) => Mathf.Clamp(Mathf.FloorToInt((v - Low) / Span * Boxes), 0, Boxes - 1);
            for (int i = 0; i < stars.Count; i++) if (stars[i].own != Realm.None || stars[i].later != Realm.None) (boxes[Box(stars[i].at.y) * Boxes + Box(stars[i].at.x)] ??= new List<int>()).Add(i);
            for (int j = 0; j < wide; j++)
                for (int i = 0; i < wide; i++)
                {
                    float x = Low + (i + 0.5f) * Span / wide, y = Low + (j + 0.5f) * Span / wide, least = Reach;
                    int best = -1, bx = Box(x), by = Box(y);
                    for (int v = Mathf.Max(0, by - 1); v <= Mathf.Min(Boxes - 1, by + 1); v++)
                        for (int u = Mathf.Max(0, bx - 1); u <= Mathf.Min(Boxes - 1, bx + 1); u++)
                            if (boxes[v * Boxes + u] is List<int> here)
                                foreach (int k in here) { float d = (stars[k].at - new Vector2(x, y)).magnitude; if (d < least) { least = d; best = k; } }
                    nearest[j * wide + i] = (short)best;
                    far[j * wide + i] = least / Reach;
                }
        }

        // ------------------------------------------------------------ what happens

        /// <summary>These change hands one after the other, from so many seconds into the line on and for so long.</summary>
        void Flip(IEnumerable<int> which, Realm to, float at, float span)
        {
            var l = which.Where(i => i >= 0).ToList();
            for (int k = 0; k < l.Count; k++) due.Add((now + at + (l.Count > 1 ? k / (l.Count - 1f) : 0f) * span, l[k], to, false));
        }
        void Falls(int star, Realm to, float at) => due.Add((now + at, star, to, true));

        List<int> AroundSol => Enumerable.Range(0, stars.Count).Where(i => i != sol && stars[i].own != Realm.None).OrderBy(i => (stars[i].at - stars[sol].at).sqrMagnitude).Take(12).ToList();

        /// <summary>The line of the narrator that begins now: 0 to 9, and 10 to 12 for what Orion Mascar does if his son was killed. -1 puts the map away.</summary>
        public void Step(int n)
        {
            // Whoever hurries the words along still gets all of it
            foreach (var d in due.ToArray()) if (d.star >= 0) Take(d.star, d.to, now - 0.5f, false);
            due.Clear();
            step = n;
            begun = now;
            shown = n < 0 ? 0f : 1f;
            const Realm Red = Realm.Catharsis;
            switch (n)
            {
                case 0: pulse = Red; break;
                case 1: pulse = Red; Falls(core, Red, 2.2f); break;
                case 2: Flip(first, Red, 0.5f, 4f); break;
                case 3: pulse = Red; Flip(second, Red, 0.3f, 3.4f); Flip(border.Take(4), Red, 1.4f, 2.4f); yearTo = 2125.5f; break;
                case 4: Flip(back, Realm.Grek, 0.2f, 1.6f); Flip(border.Take(2), Realm.Chompy, 0.6f, 1f); Flip(border.Skip(4).Take(3), Red, 1.8f, 1.8f); yearTo = 2125.9f; break;
                case 5: Flip(back.Concat(third), Red, 0.2f, 3.2f); Flip(border.Take(2), Red, 1.2f, 1.2f); yearTo = 2126.3f; break;
                case 6: Flip(rest, Red, 0.4f, 5.2f); yearTo = 2126.8f; break;
                case 7: Flip(border.Take(7), Realm.Chompy, 0.3f, 1.6f); Flip(border.Take(6), Red, 2.6f, 1.6f); Flip(border, Realm.Chompy, 4.9f, 1.6f); yearTo = 2127.1f; break;
                case 8: pulse = Realm.None; yearTo = 2127.3f; break;
                // And it settles on the galaxy of Chapter IV
                case 9: dimTo = 1f; for (int i = 0; i < stars.Count; i++) if (stars[i].later != Realm.None && stars[i].own != stars[i].later) due.Add((now + 0.2f + 1.4f * i / stars.Count, i, stars[i].later, false)); yearTo = 2127.4f; break;
                case 10: pulse = Realm.None; stars[sol].ring = now + 1f; shake = 0.4f; break;
                case 11: { var l = AroundSol; pulse = Realm.Mascar; Flip(l, Realm.Mascar, 0.6f, 3.6f); Flip(l, Red, 5.4f, 1.8f); break; }
                case 12: pulse = Realm.None; stars[sol].ring = now + 1f; yearTo = 2127.35f; break;
            }
        }

        /// <summary>Where the map is looked at: x, y and how close.</summary>
        Vector3 Eye
        {
            get
            {
                Vector3 At(Vector2 p, float zoom) => new Vector3(p.x, p.y, zoom);
                var home = stars[sol].at;
                return step switch
                {
                    0 => At(middle, fit), 1 => At(Vector2.zero, 2.7f), 2 => At(Vector2.zero, 2f), 3 => At(chompy * 0.4f, 1.25f), 4 => At(chompy * 0.5f, 1.4f), 5 => At(chompy * 0.3f, 1.15f), 6 => At(Vector2.zero, 1.6f),
                    7 => At(chompy * 0.55f, 2.2f), 8 => now - begun < 4.2f ? At(timpur, 2.2f) : At(home, 3f), 10 => At(home, 3f), 11 => At(home, 2f), 12 => At(home, 3.4f), _ => At(middle, fit * 0.9f)
                };
            }
        }

        void Take(int i, Realm to, float when, bool heard)
        {
            var s = stars[i];
            if (s.own == to) return;
            s.from = s.colour; s.own = to; s.since = s.ring = when;
            if (heard && now - blipped > 0.13f) { blipped = now; Blip?.Invoke(); }
        }

        // ------------------------------------------------------------ every frame

        public void Tick(float dt)
        {
            now += dt;
            style.opacity = Mathf.MoveTowards(style.opacity.value, shown, dt / 1.5f);
            if (style.opacity.value <= 0f) return;
            due.Sort((a, b) => a.at.CompareTo(b.at));
            while (due.Count > 0 && due[0].at <= now)
            {
                var d = due[0];
                due.RemoveAt(0);
                Take(d.star, d.to, now, !d.big);
                if (d.big) { stars[d.star].big = true; stars[d.star].ring = now; shake = 1f; Fell?.Invoke(); }
            }
            eye = Vector3.Lerp(eye, Eye, Mathf.Min(1f, dt * 0.9f));
            if (shake > 0f && !GameSettings.ReducedMotion) { eye.x += (Random.value - 0.5f) * 0.006f * shake; eye.y += (Random.value - 0.5f) * 0.006f * shake; }
            shake = Mathf.Max(0f, shake - dt * 1.4f);
            dim = Mathf.Lerp(dim, dimTo, Mathf.Min(1f, dt * 0.8f));
            years = Mathf.Lerp(years, yearTo, Mathf.Min(1f, dt * 0.7f));
            year.text = $"{Mathf.FloorToInt(years + 0.001f)} AD";
            foreach (var s in stars) if (s.own != Realm.None) s.colour = Color.Lerp(s.from.a > 0f ? s.from : Of(s.own), Of(s.own), Mathf.Clamp01((now - s.since) / 0.6f));

            if (now - painted > 0.033f) { painted = now; Colour(); }
            float k = Scale;
            if (k < 2f) return;
            var corner = Place(new Vector2(Low, Low));
            land.style.left = corner.x; land.style.top = corner.y; land.style.width = land.style.height = Span * k;
            sky.MarkDirtyRepaint();
            if ((named -= dt) <= 0f) { named = 0.4f; Name(); }
            Hang(dt);
        }

        float Scale => Mathf.Min(contentRect.width, contentRect.height) * 0.46f * eye.z;
        /// <summary>What it looks at is a little over the middle of the screen: the words lie over the lower part.</summary>
        Vector2 Place(Vector2 p) => new Vector2(contentRect.width * 0.5f, contentRect.height * 0.41f) + (p - new Vector2(eye.x, eye.y)) * Scale;

        void Colour()
        {
            float beat = pulse == Realm.None ? 0f : 0.12f * (0.5f + 0.5f * Mathf.Sin(now * 3.2f)), faded = 1f - dim * 0.55f;
            Parallel.For(0, wide, j =>
            {
                for (int i = 0; i < wide; i++)
                {
                    int p = j * wide + i, q = nearest[p], o = (wide - 1 - j) * wide + i;       // a picture begins at the bottom
                    if (q < 0 || stars[q].own == Realm.None) { raw[o] = default; continue; }
                    var s = stars[q];
                    bool Other(int n) => nearest[n] < 0 || stars[nearest[n]].own != s.own;
                    bool edge = i == 0 || j == 0 || i == wide - 1 || j == wide - 1 || Other(p + 1) || Other(p - 1) || Other(p + wide) || Other(p - wide);
                    float a = edge ? 0.90f : 0.30f + 0.12f * (1f - far[p] * far[p] * far[p]);
                    a += 0.45f * Mathf.Clamp01(1f - (now - s.since) / 1.2f);
                    if (s.own == pulse) a += beat;
                    Color32 c = s.colour;
                    c.a = (byte)(Mathf.Clamp01(a * faded) * 255f);
                    raw[o] = c;
                }
            });
            // Soft edges: every spot with its neighbours, the nearer the more
            Parallel.For(1, wide - 1, j =>
            {
                for (int i = 1; i < wide - 1; i++)
                {
                    int r = 0, g = 0, b = 0, a = 0;
                    for (int v = -1; v <= 1; v++)
                        for (int u = -1; u <= 1; u++)
                        {
                            var c = raw[(j + v) * wide + i + u];
                            int w = (2 - v * v) * (2 - u * u) * c.a;
                            r += c.r * w; g += c.g * w; b += c.b * w; a += w;
                        }
                    paint[j * wide + i] = a == 0 ? default : new Color32((byte)(r / a), (byte)(g / a), (byte)(b / a), (byte)(a / 16));
                }
            });
            picture.SetPixels32(paint);
            picture.Apply(false);
        }

        /// <summary>Each name goes where its realm is thickest, and never on top of another. And how many stars each has.</summary>
        void Name()
        {
            var taken = new List<Rect>();
            foreach (var (realm, name, _) in Realms)
            {
                var b = banners[realm];
                var mine = stars.Where(s => s.own == realm).ToList();
                b.many = mine.Count;
                counts[realm].text = mine.Count.ToString();
                counts[realm].parent.style.opacity = mine.Count > 0 ? 1f : 0.25f;
                if (realm == Realm.Mascar) counts[realm].parent.style.display = mine.Count > 0 ? DisplayStyle.Flex : DisplayStyle.None;
                if (mine.Count == 0) continue;
                var size = new Vector2(name.Length * Letter(b) * 0.82f, Letter(b) * 2.2f) / Scale;
                Star best = null;
                float most = float.MinValue;
                foreach (var s in mine)
                {
                    float score = mine.Count(o => (o.at - s.at).sqrMagnitude < 0.0169f);
                    var room = new Rect(s.at - size * 0.5f, size);
                    foreach (var t in taken) if (t.Overlaps(room)) score -= 1000f;
                    if (score > most) { most = score; best = s; }
                }
                taken.Add(new Rect(best.at - size * 0.5f, size));
                b.to = best.at;
                if (b.seen <= 0.01f) b.at = b.to;
            }
        }

        float Letter(Banner b) => Mathf.Clamp(17f + Mathf.Sqrt(b.many) * 2.6f, 18f, 40f) * Mathf.Min(1.4f, Mathf.Sqrt(eye.z));

        void Hang(float dt)
        {
            foreach (var b in banners.Values)
            {
                b.at = Vector2.Lerp(b.at, b.to, Mathf.Min(1f, dt * 2.2f));
                // Not for land that is out of the picture
                var lies = Place(b.at);
                bool there = lies.x > -40f && lies.x < contentRect.width + 40f && lies.y > -40f && lies.y < contentRect.height - 210f;
                b.seen = Mathf.MoveTowards(b.seen, b.many > 0 && there ? 1f : 0f, dt * 1.8f);
                bool on = b.seen > 0.01f;
                b.label.style.display = b.bar.style.display = on ? DisplayStyle.Flex : DisplayStyle.None;
                if (!on) continue;
                float size = Letter(b), long_ = Mathf.Max(b.label.text.Length * size * 0.82f, 10f);
                var p = Place(b.at);
                // Wholly on the screen, and off the words, the year and the list
                p.x = Mathf.Clamp(p.x, long_ * 0.5f + 40f, Mathf.Max(long_ * 0.5f + 40f, contentRect.width - long_ * 0.5f - 40f));
                p.y = Mathf.Clamp(p.y, (Mathf.Abs(p.x - contentRect.width * 0.5f) + long_ * 0.5f > contentRect.width * 0.5f - 520f ? 290f : 60f) + size, contentRect.height - 270f);
                b.label.style.fontSize = size; b.label.style.letterSpacing = size * 0.36f;
                b.label.style.width = long_; b.label.style.left = p.x - long_ * 0.5f; b.label.style.top = p.y - size * 1.1f;
                b.bar.style.width = size * 2.8f; b.bar.style.left = p.x - size * 1.4f; b.bar.style.top = p.y + size * 0.42f;
                b.label.style.opacity = b.bar.style.opacity = b.seen * (1f - dim * 0.5f);
            }
        }

        // ------------------------------------------------------------ the stars

        readonly List<Vertex> points = new List<Vertex>();
        readonly List<ushort> corners = new List<ushort>();

        void Four(Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color32 tint)
        {
            ushort n = (ushort)points.Count;
            foreach (var p in new[] { a, b, c, d }) points.Add(new Vertex { position = new Vector3(p.x, p.y, Vertex.nearZ), tint = tint });
            corners.Add(n); corners.Add((ushort)(n + 1)); corners.Add((ushort)(n + 2)); corners.Add(n); corners.Add((ushort)(n + 2)); corners.Add((ushort)(n + 3));
        }

        void Draw(MeshGenerationContext context)
        {
            points.Clear(); corners.Clear();
            float r = 1.5f * Mathf.Sqrt(eye.z) + 0.6f;
            foreach (var s in stars)
            {
                var p = Place(s.at);
                if (p.x < -60f || p.y < -60f || p.x > contentRect.width + 60f || p.y > contentRect.height + 60f) continue;
                Color c = s.own == Realm.None ? new Color(0.59f, 0.63f, 0.73f, 0.38f) : Color.Lerp(s.colour, Color.white, 0.38f);
                Four(p + new Vector2(0f, -r * 1.4f), p + new Vector2(r * 1.4f, 0f), p + new Vector2(0f, r * 1.4f), p + new Vector2(-r * 1.4f, 0f), c);
                float u = (now - s.ring) / 1.1f;
                if (u < 0f || u >= 1f) continue;
                float wide_ = 5f + u * 24f * (s.big ? 5f : 1f);
                Color line = s.colour;
                line.a = 1f - u;
                const int Sides = 28;
                for (int i = 0; i < Sides; i++)
                {
                    float a = i * Mathf.PI * 2f / Sides, b = (i + 1) * Mathf.PI * 2f / Sides;
                    Vector2 A = new Vector2(Mathf.Cos(a), Mathf.Sin(a)), B = new Vector2(Mathf.Cos(b), Mathf.Sin(b));
                    Four(p + A * wide_, p + B * wide_, p + B * (wide_ + 2.4f), p + A * (wide_ + 2.4f), line);
                }
            }
            if (points.Count == 0) return;
            var mesh = context.Allocate(points.Count, corners.Count);
            mesh.SetAllVertices(points.ToArray());
            mesh.SetAllIndices(corners.ToArray());
        }
    }

    public partial class NightmareDirector
    {
        /// <summary>The two years while they lay as dead, told over a map of the galaxy. Straight after Landfall.</summary>
        public const string Slept = "Slept";
        /// <summary>In that film, for whoever did not kill Croxian Mascar: his father has nothing to do with it then.</summary>
        const string Unavenged = "mascar.quiet";

        SleptMap map;

        /// <summary>The narrator tells it as it went: Orion Mascar is only in it if he hunts whoever killed his son.</summary>
        void Tells_two_years()
        {
            if (showing != Slept) return;
            var s = save.station;
            if (s == null || !s.chosenBadly.Contains(Fate.Croxian) || s.chosenWell.Contains(Fate.Orion)) file.Spares(Unavenged);
            // Driven off the Earth before the two years, he does not wait for them there
            else if (s.mascar.InSpace) file.shots = Array.FindAll(file.shots, q => !Array.Exists(q.lines, l => l.clip == "SleptMascar_3"));
        }

        void Maps()
        {
            if (showing != Slept) return;
            var tick = Sounds.Ping();
            map = SleptMap.Begin(GetComponent<UIDocument>().rootVisualElement.Q("screen"));
            map.Blip = () => Sound(tick, 0.07f);
            map.Fell = () => { Sound(thud, 1f); Sound(smash, 0.5f); };
        }
    }
}
