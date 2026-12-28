using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>
    /// The words of the story's cutscenes, and there is one style for all of them, from the ice of Chapter I to the two years on the map. Each word
    /// comes up like a star that is lit. Over what is said hangs a constellation, one of its own for every line, and it is drawn on as far as has
    /// been spoken. A title has a longer one. PrologueView, FrontierView and StationView all have these for their scenes, so whatever is changed
    /// here changes everywhere. What is said while somebody plays keeps the ordinary subtitles.
    /// The sizes are those of a screen 1080 high.
    /// </summary>
    public class FilmWords : VisualElement
    {
        const string Voice = "Voice", Heading = "Beacon";
        const float Size = 36f;
        static readonly Color Text = new Color32(0xF1, 0xF4, 0xFB, 255), Gold = Hues.Gold;
        static readonly TextShadow Under = new TextShadow { offset = new Vector2(0f, 2f), blurRadius = 14f, color = new Color(0f, 0f, 0f, 0.95f) };
        static bool Calm => GameSettings.ReducedMotion;
        /// <summary>On a phone everything flat is larger already.</summary>
        static float Fit => Mobile.On ? 0.72f : 1f;

        /// <summary>One word, or one letter of a title.</summary>
        class Word
        {
            public Label label;
            public int start;
            public float born = -1f, seed;
            public bool settled;
        }

        /// <summary>Something said, or a title, until it has gone. The next may be there already.</summary>
        class Shown
        {
            public VisualElement box, row;
            public Label small, note;
            /// <summary>The colour of whoever speaks (Hues.cs). A title is gold.</summary>
            public Color ink = Hues.Gold;
            public string text;
            public readonly List<Word> words = new List<Word>();
            public bool title, loud;
            public float born, gone = -1f, hurry = 0.40f, drawn;
        }

        readonly List<Shown> all = new List<Shown>();
        readonly VisualElement shade = new VisualElement { pickingMode = PickingMode.Ignore }, sky = new VisualElement { pickingMode = PickingMode.Ignore }, veil = new VisualElement { pickingMode = PickingMode.Ignore };
        readonly Texture2D dusk, band;
        Shown line, title;
        string who = "";
        bool shouted, fresh;
        float now, last, dark, veiled, struck;

        /// <param name="screen">Everything flat of the scene. The words lie over the pictures and the fade, and under what can be pressed.</param>
        /// <param name="over">The name of what they stay under.</param>
        public static FilmWords Begin(VisualElement screen, string over)
        {
            var w = new FilmWords();
            var hint = screen.Q(over);
            while (hint != null && hint.parent != screen) hint = hint.parent;
            screen.Insert(hint != null ? screen.IndexOf(hint) : screen.childCount, w);
            return w;
        }

        FilmWords()
        {
            pickingMode = PickingMode.Ignore;
            Cover(this);
            // The words need something dark behind them, but not a box
            dusk = new Texture2D(1, 64, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int i = 0; i < 64; i++) { float u = 1f - i / 63f; dusk.SetPixel(0, i, new Color(0f, 0f, 0.01f, 0.90f * Mathf.SmoothStep(0f, 1f, Mathf.Min(1f, u * 1.5f)))); }
            dusk.Apply(false, true);
            shade.style.position = Position.Absolute;
            shade.style.left = shade.style.right = shade.style.bottom = 0f;
            shade.style.height = 430f;
            shade.style.backgroundImage = new StyleBackground(dusk);
            shade.style.opacity = 0f;
            Add(shade);
            // And a title a soft band across the picture, which may be of snow
            band = new Texture2D(1, 64, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int i = 0; i < 64; i++) { float u = Mathf.Sin(i / 63f * Mathf.PI); band.SetPixel(0, i, new Color(0f, 0f, 0.01f, 0.62f * u * u)); }
            band.Apply(false, true);
            veil.style.position = Position.Absolute;
            veil.style.left = veil.style.right = 0f;
            veil.style.top = veil.style.bottom = Part(24f);
            veil.style.backgroundImage = new StyleBackground(band);
            veil.style.opacity = 0f;
            Add(veil);
            Cover(sky);
            sky.generateVisualContent += Draw;
            Add(sky);
            last = Time.unscaledTime;
            schedule.Execute(() => { float t = Time.unscaledTime; Tick(Mathf.Min(t - last, 0.05f)); last = t; }).Every(1);
            RegisterCallback<DetachFromPanelEvent>(_ => { Object.Destroy(dusk); Object.Destroy(band); });
        }

        static void Cover(VisualElement e) { e.style.position = Position.Absolute; e.style.left = e.style.top = e.style.right = e.style.bottom = 0f; }
        static Length Part(float percent) => new Length(percent, LengthUnit.Percent);

        static Label Words(string text, string face, float size, Color colour)
        {
            var l = new Label(text) { pickingMode = PickingMode.Ignore, enableRichText = false };
            var s = l.style;
            s.fontSize = size; s.color = colour; s.whiteSpace = WhiteSpace.Pre; s.textShadow = Under;
            s.marginLeft = s.marginRight = s.marginTop = s.marginBottom = 0f;
            s.paddingLeft = s.paddingRight = s.paddingTop = s.paddingBottom = 0f;
            Set(l, face);
            return l;
        }

        static void Set(VisualElement e, string face)
        {
            if (e != null && Resources.Load<Font>("Fonts/" + face) is Font font) e.style.unityFontDefinition = new StyleFontDefinition(FontDefinition.FromFont(font));
        }

        /// <summary>For words that a scene has a place of its own for, such as those of the introduction, so that they are in the same hand.</summary>
        public static void Hand(params VisualElement[] told) { foreach (var e in told) Set(e, Voice); }
        /// <summary>And for a year, or a few words in capitals.</summary>
        public static void Capitals(params VisualElement[] told) { foreach (var e in told) Set(e, Heading); }

        // ------------------------------------------------------------ for the scene

        /// <param name="loud">Shouted: larger, and it strikes.</param>
        public void Speak(string name, bool loud = false)
        {
            Hush();
            who = name ?? "";
            shouted = loud;
            fresh = true;
        }

        /// <summary>The text, and how many letters of it have been spoken. The rest keeps its place, so nothing ever jumps.</summary>
        public void Type(string text, int spoken)
        {
            if (fresh || line == null || line.text != text) { Hush(); line = Build(text); fresh = false; }
            // Where a whole line comes at once, its words still come up one after the other
            float after = Mathf.Min(0.06f, 2f / Mathf.Max(1, line.words.Count));
            int n = 0;
            foreach (var w in line.words)
            {
                if (w.born >= 0f || spoken < w.start) continue;
                w.born = now + after * n++;
                if (line.loud) struck = 1f;
            }
        }

        public void Hush() { if (line != null) line.gone = now; line = null; }

        Shown Build(string text)
        {
            // What is still on its way out makes room
            foreach (var before in all) if (!before.title && before.gone >= 0f) before.hurry = 0.18f;
            var s = new Shown { text = text, loud = shouted, born = now, ink = Hues.Of(who), box = new VisualElement { pickingMode = PickingMode.Ignore }, row = new VisualElement { pickingMode = PickingMode.Ignore } };
            var b = s.box.style;
            b.position = Position.Absolute;
            b.left = b.right = Part(5f);
            b.bottom = Mobile.On ? 44f : 124f;
            b.alignItems = Align.Center;
            if (who.Length > 0)
            {
                s.small = Words(who.Replace(" ", "  "), Heading, 17f * Fit, s.ink);
                // It is a thin typeface, and this is small
                s.small.style.unityTextOutlineColor = s.ink; s.small.style.unityTextOutlineWidth = 0.35f;
                s.small.style.letterSpacing = 7f * Fit;
                s.small.style.marginBottom = 10f;
                s.box.Add(s.small);
            }
            s.row.style.flexDirection = FlexDirection.Row;
            s.row.style.flexWrap = Wrap.Wrap;
            s.row.style.justifyContent = Justify.Center;
            s.row.style.width = Part(100f);
            s.row.style.maxWidth = 1280f;
            s.box.Add(s.row);

            // A long speech is smaller, or it would climb over the faces
            float size = Size * Fit * (shouted ? 1.12f : 1f) * (text.Length > 240 ? 0.80f : text.Length > 150 ? 0.90f : 1f);
            int at = 0;
            foreach (string part in text.Split('\n'))
            {
                if (at > 0) { var end = new VisualElement { pickingMode = PickingMode.Ignore }; end.style.width = Part(100f); end.style.height = 0f; s.row.Add(end); }
                foreach (string word in part.Split(' '))
                {
                    if (word.Length == 0) { at++; continue; }
                    var l = Words(word, Voice, size, Text);
                    l.style.marginLeft = l.style.marginRight = size * 0.14f;
                    l.style.opacity = 0f;
                    s.row.Add(l);
                    s.words.Add(new Word { label = l, start = at, seed = Random.value });
                    at += word.Length + 1;
                }
            }
            all.Add(s);
            Add(s.box);
            return s;
        }

        /// <summary>A title in the middle of the picture: a small line and a big one, letter by letter.</summary>
        /// <param name="note">A sentence under it.</param>
        public void Title(string small, string big, string note = "")
        {
            TitleOff();
            foreach (var before in all) if (before.title) before.hurry = 0.2f;
            title = new Shown { title = true, text = big, born = now, box = new VisualElement { pickingMode = PickingMode.Ignore }, row = new VisualElement { pickingMode = PickingMode.Ignore } };
            Cover(title.box);
            title.box.style.alignItems = Align.Center; title.box.style.justifyContent = Justify.Center;
            title.small = Words(small.Replace(" ", "  "), Heading, 20f * Fit, Gold);
            title.small.style.unityTextOutlineColor = Gold; title.small.style.unityTextOutlineWidth = 0.35f;
            title.small.style.letterSpacing = (small.Length > 34 ? 7f : 13f) * Fit; title.small.style.opacity = 0f; title.small.style.marginBottom = 20f;
            title.box.Add(title.small);
            var row = title.row.style;
            row.flexDirection = FlexDirection.Row; row.flexWrap = Wrap.Wrap; row.justifyContent = Justify.Center; row.maxWidth = Part(92f);
            float size = (big.Length > 22 ? 48f : 64f) * Fit;
            int n = 0;
            foreach (string word in big.Split(' '))
            {
                var whole = new VisualElement { pickingMode = PickingMode.Ignore };
                whole.style.flexDirection = FlexDirection.Row; whole.style.marginRight = whole.style.marginLeft = size * 0.20f;
                foreach (char c in word)
                {
                    var l = Words(c.ToString(), Heading, size, Text);
                    l.style.marginRight = size * 0.07f; l.style.opacity = 0f;
                    whole.Add(l);
                    title.words.Add(new Word { label = l, seed = Random.value, born = now + 0.3f + 0.05f * n++ });
                }
                title.row.Add(whole);
            }
            title.box.Add(title.row);
            if (note.Length > 0)
            {
                title.note = Words(note, Voice, 27f * Fit, Text);
                title.note.style.whiteSpace = WhiteSpace.Normal; title.note.style.unityTextAlign = TextAnchor.MiddleCenter; title.note.style.maxWidth = Part(70f);
                title.note.style.marginTop = 28f; title.note.style.opacity = 0f;
                title.box.Add(title.note);
            }
            all.Add(title);
            Add(title.box);
        }

        public void TitleOff() { if (title != null) { title.gone = now; title.hurry = 0.7f; } title = null; }

        // ------------------------------------------------------------ every frame

        void Tick(float dt)
        {
            now += dt;
            struck = Mathf.MoveTowards(struck, 0f, dt * 4f);
            dark = Mathf.MoveTowards(dark, line != null ? 1f : 0f, dt * 2.6f);
            shade.style.opacity = dark;
            veiled = Mathf.MoveTowards(veiled, title != null ? 1f : 0f, dt * 1.6f);
            veil.style.opacity = veiled;
            if (all.Count == 0) return;
            for (int i = all.Count - 1; i >= 0; i--)
            {
                var s = all[i];
                float off = s.gone < 0f ? 0f : Mathf.Clamp01((now - s.gone) / s.hurry);
                if (off >= 1f) { s.box.RemoveFromHierarchy(); all.RemoveAt(i); continue; }
                // They go up a little as they go out
                s.box.style.opacity = 1f - off;
                float x = 0f, y = Calm ? 0f : -12f * off * off;
                if (s.loud && !Calm) { x = 8f * struck * Mathf.Sin(now * 71f); y += 5f * struck * Mathf.Sin(now * 57f); }
                s.box.style.translate = new Translate(x, y);
                if (s.small != null) s.small.style.opacity = Mathf.Clamp01((now - s.born - 0.16f) / (s.title ? 0.6f : 0.2f));
                if (s.note != null) s.note.style.opacity = Mathf.Clamp01((now - s.born - 1.2f) / 0.8f);
                int lit = 0;
                foreach (var w in s.words)
                {
                    if (w.born < 0f || now < w.born) continue;
                    lit++;
                    if (!w.settled) Light(w, s);
                }
                float far = s.words.Count == 0 ? 1f : (float)lit / s.words.Count;
                s.drawn = Calm ? 1f : Mathf.MoveTowards(s.drawn, far, dt * (0.35f + 3f * Mathf.Abs(far - s.drawn)));
            }
            sky.MarkDirtyRepaint();
        }

        /// <summary>A word comes up: brighter than it stays, and then it is there.</summary>
        void Light(Word w, Shown of)
        {
            bool loud = of.loud;
            float age = now - w.born;
            var l = w.label.style;
            if (Calm) { l.opacity = Mathf.Clamp01(age / 0.25f); w.settled = age > 0.3f; return; }
            float k = Mathf.Clamp01(age / (loud ? 0.18f : 0.55f)), bright = Mathf.Exp(-Mathf.Pow((age - 0.16f) * 7f, 2f));
            l.opacity = Mathf.SmoothStep(0f, 1f, k);
            float scale = 1f + (loud ? 0.45f * (1f - k) * (1f - k) : 0.07f * bright);
            l.scale = new Scale(new Vector2(scale, scale));
            l.translate = new Translate(0f, loud ? 0f : 9f * (1f - k) * (1f - k));
            l.color = Color.Lerp(Color.Lerp(of.ink, Text, Mathf.Clamp01(age / 0.7f)), Color.white, bright);
            w.settled = age > 1f;
        }

        // ------------------------------------------------------------ the constellations

        void Draw(MeshGenerationContext context)
        {
            var p = context.painter2D;
            foreach (var s in all)
            {
                var top = s.small ?? s.row;
                Rect row = s.row.layout, over = top.layout, box = s.box.layout;
                if (float.IsNaN(row.width) || row.width <= 0f || float.IsNaN(over.y)) continue;
                float there = s.gone < 0f ? 1f : Mathf.Clamp01(1f - (now - s.gone) / s.hurry), middle = box.x + row.center.x, y = box.y + over.y;
                if (s.title) Stars(p, s, middle, y - 58f, Mathf.Min(row.width, 1000f), 11, 46f, there);
                else Stars(p, s, middle, y - 30f, 460f, 7, 26f, there);
            }
        }

        void Stars(Painter2D p, Shown s, float middle, float y, float wide, int many, float high, float there)
        {
            // The same words always have the same one
            int seed = 17;
            foreach (char c in s.text) seed = unchecked(seed * 31 + c);
            var random = new System.Random(seed);
            float far = s.drawn * (many - 1);
            Vector2 before = default;
            p.lineWidth = 1.3f;
            for (int i = 0; i < many; i++)
            {
                var at = new Vector2(middle - wide * 0.5f + wide * (i + 0.2f + 0.6f * (float)random.NextDouble()) / many, y - high * (float)random.NextDouble());
                bool large = random.NextDouble() < 0.34;
                float reached = Mathf.Clamp01(far - i + 1f);
                if (i > 0 && reached > 0f)
                {
                    p.strokeColor = new Color(s.ink.r, s.ink.g, s.ink.b, 0.55f * there);
                    p.BeginPath(); p.MoveTo(before); p.LineTo(Vector2.Lerp(before, at, reached)); p.Stroke();
                }
                // All of them are there from the beginning, faint, and those that it has come to are lit
                float lit = i == 0 ? 1f : reached >= 1f ? 1f : 0.22f, blink = Calm ? 1f : 0.85f + 0.15f * Mathf.Sin(now * 2.6f + i * 2.1f);
                Spark(p, at, (large ? 9f : 5.5f) * (0.6f + 0.4f * lit), Color.Lerp(s.ink, Color.white, 0.35f * lit), lit * blink * there);
                before = at;
            }
        }

        /// <summary>A star with four points.</summary>
        static void Spark(Painter2D p, Vector2 at, float r, Color c, float much)
        {
            float q = r * 0.24f;
            p.fillColor = new Color(c.r, c.g, c.b, much);
            p.BeginPath();
            p.MoveTo(at + new Vector2(0f, -r));
            p.LineTo(at + new Vector2(q, -q)); p.LineTo(at + new Vector2(r, 0f));
            p.LineTo(at + new Vector2(q, q)); p.LineTo(at + new Vector2(0f, r));
            p.LineTo(at + new Vector2(-q, q)); p.LineTo(at + new Vector2(-r, 0f));
            p.LineTo(at + new Vector2(-q, -q));
            p.ClosePath();
            p.Fill();
        }
    }
}
