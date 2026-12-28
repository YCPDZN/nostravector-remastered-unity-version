using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>What a villain's menu writes over the picture: their lines, words that flash up, whispers, laughter, and the dark.</summary>
    public class VillainOverlay
    {
        class Word { public Label label; public float left, seconds; public bool soft; public Vector2 at; }

        const int Room = 7, Rows = 1080;
        readonly VisualElement behind, before, black;
        readonly Label line, name, laugh, dark;
        readonly VisualElement[] strips = new VisualElement[5];
        readonly List<Word> words = new List<Word>();
        readonly Texture2D rows;
        string says = "";
        int shown = -1;
        float laughing, darkness;

        readonly bool cold;

        /// <param name="cold">Thomas Hawthorne's, in the cyan of Terra Imperia (HawthorneAlone.cs).</param>
        public VillainOverlay(VisualElement screen, bool cold = false)
        {
            this.cold = cold;
            behind = Layer("nightmare");
            before = Layer("nightmare");
            behind.EnableInClassList("nightmare--cold", cold);
            before.EnableInClassList("nightmare--cold", cold);
            // Under the menu: it can always be read.
            screen.Insert(1, behind);
            screen.Insert(screen.IndexOf(screen.Q("dialog")), before);

            // One picture as tall as the screen. A small one that repeats would be drawn as a rectangle for every repeat, hundreds of thousands of them.
            var dots = new Color32[Rows];
            for (int i = 0; i < Rows; i += 3) dots[i] = new Color32(0, 0, 0, 58);
            rows = new Texture2D(1, Rows, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave };
            rows.SetPixels32(dots);
            rows.Apply();
            var lines = Add(behind, "nightmare__rows");
            lines.style.backgroundImage = new StyleBackground(rows);
            lines.style.backgroundSize = new BackgroundSize(Length.Percent(100f), Length.Percent(100f));

            for (int i = 0; i < strips.Length; i++) strips[i] = Add(behind, "nightmare__strip");
            for (int i = 0; i < Room; i++) words.Add(new Word { label = Text(behind, "nightmare__word") });
            laugh = Text(behind, "nightmare__laugh");
            line = Text(behind, "nightmare__line");
            name = Text(behind, "nightmare__name");
            black = Add(before, "nightmare__black");
            dark = Text(before, "nightmare__dark");
            Clear();
        }

        static VisualElement Layer(string of) { var e = new VisualElement { pickingMode = PickingMode.Ignore }; e.AddToClassList(of); return e; }
        static VisualElement Add(VisualElement to, string of) { var e = Layer(of); to.Add(e); return e; }
        static Label Text(VisualElement to, string of) { var e = new Label { pickingMode = PickingMode.Ignore }; e.AddToClassList(of); to.Add(e); return e; }

        public bool Shown { set => behind.style.display = before.style.display = value ? DisplayStyle.Flex : DisplayStyle.None; }

        public void Clear()
        {
            foreach (var w in words) { w.left = 0f; w.label.style.opacity = 0f; }
            foreach (var s in strips) s.style.opacity = 0f;
            laughing = darkness = 0f;
            laugh.style.opacity = dark.style.opacity = black.style.opacity = 0f;
            Say("", "");
        }

        public void Remove()
        {
            behind.RemoveFromHierarchy();
            before.RemoveFromHierarchy();
            Object.Destroy(rows);
        }

        // ------------------------------------------------------------ their lines

        public void Say(string text, string who)
        {
            says = text;
            shown = -1;
            line.text = "";
            name.text = text.Length > 0 ? who : "";
            name.style.color = Hues.Of(who);
            Line = text.Length > 0 ? 1f : 0f;
        }

        public void Type(int letters)
        {
            letters = Mathf.Clamp(letters, 0, says.Length);
            if (letters == shown) return;
            shown = letters;
            // The rest is there already, unseen, so the lines do not jump.
            line.text = says.Substring(0, letters) + "<alpha=#00>" + says.Substring(letters);
        }

        public float Line { set => line.style.opacity = name.style.opacity = value; }

        // ------------------------------------------------------------ words

        /// <param name="size">1 for an ordinary shout.</param>
        public void Flash(string text, float size = 1f, bool whisper = false)
        {
            var w = words.Find(x => x.left <= 0f);
            if (w == null) return;
            w.soft = whisper;
            w.seconds = w.left = whisper ? Random.Range(2.2f, 3.2f) : size > 1.5f ? 1.3f : Random.Range(0.9f, 1.5f);
            w.at = new Vector2(Random.Range(55f, 82f), Random.Range(8f, 60f));
            w.label.text = text;
            w.label.style.translate = new Translate(Length.Percent(-50f), 0f);
            w.label.EnableInClassList("nightmare__word--soft", whisper);
            w.label.style.fontSize = (Mobile.On ? 21f : 34f) * size * (whisper ? 0.72f : Random.Range(0.75f, 1.45f));
        }

        /// <summary>A word for a moment, in the dark.</summary>
        public void InTheDark(string text) { dark.text = text; darkness = 0.12f; }

        public void Laugh(string text) { laugh.text = text.Replace(' ', '\n'); laughing = 2.4f; }

        /// <param name="torn">How badly the picture is torn, 0 to 1.</param>
        /// <param name="lights">0 for complete darkness.</param>
        public void Tick(float dt, float torn, float lights)
        {
            foreach (var w in words)
            {
                if (w.left <= 0f) continue;
                w.left -= dt;
                float u = 1f - Mathf.Max(w.left, 0f) / w.seconds;
                // Shouts jump about in a few held frames; whispers come and go like breath.
                float seen = w.left <= 0f ? 0f : w.soft ? Mathf.Sin(u * Mathf.PI) * 0.75f : u < 0.08f ? 0.4f : u < 0.8f ? 0.95f : 0.35f;
                float step = Mathf.Floor(u * 7f);
                var jump = w.soft ? new Vector2(0f, -1.6f * u) : new Vector2(Mathf.Sin(step * 12.9f + w.at.x) * 0.5f, Mathf.Sin(step * 7.3f + w.at.y) * 0.5f);
                w.label.style.left = Length.Percent(w.at.x + jump.x);
                w.label.style.top = Length.Percent(w.at.y + jump.y);
                w.label.style.opacity = seen;
            }
            foreach (var s in strips)
            {
                bool on = torn > 0f && Random.value < 0.35f + 0.5f * torn;
                s.style.opacity = on ? Random.Range(0.10f, 0.30f) : 0f;
                if (!on) continue;
                s.style.top = Length.Percent(Random.Range(0f, 100f));
                s.style.height = Length.Percent(Random.Range(0.3f, 5f));
                s.style.left = Length.Percent(Random.Range(-10f, 40f));
                s.style.width = Length.Percent(Random.Range(30f, 110f));
                float tone = Random.value;
                s.style.backgroundColor = cold ? tone < 0.4f ? new Color(0.10f, 0.80f, 1f) : tone < 0.55f ? new Color(0.85f, 0.97f, 1f) : Color.black
                    : tone < 0.4f ? new Color(1f, 0.06f, 0.05f) : tone < 0.6f ? new Color(0.25f, 0.8f, 0.8f) : Color.black;
            }
            if (laughing > 0f)
            {
                laughing -= dt;
                float u = 1f - Mathf.Max(laughing, 0f) / 2.4f, beat = Mathf.Floor(u * 16f);
                laugh.style.opacity = laughing <= 0f ? 0f : beat % 5 == 4 ? 0.25f : 0.9f;
                laugh.style.translate = new Translate(Mathf.Sin(beat * 9.1f) * 9f, Mathf.Sin(beat * 5.7f) * 7f);
            }
            darkness = Mathf.Max(0f, darkness - dt);
            dark.style.opacity = darkness > 0f ? 1f : 0f;
            black.style.opacity = darkness > 0f ? 0.96f : 1f - lights;
        }
    }
}
