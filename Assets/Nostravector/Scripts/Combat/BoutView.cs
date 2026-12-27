using UnityEngine;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>
    /// What a bout adds to the screen: the health and breath of both, a mark on whoever is fought, what every blow took, how many got
    /// through in a row, red at the edges for whoever is hit, and a word when something special happens. The bars and the mark are drawn
    /// in BoutParts.cs.
    /// </summary>
    public partial class FrontierView
    {
        static readonly Color Theirs = new Color(0.93f, 0.36f, 0.31f), Mine = new Color(0.93f, 0.95f, 0.99f), Low = new Color(1f, 0.55f, 0.30f),
            Wind = new Color(0.45f, 0.67f, 1f), Spent = new Color(0.45f, 0.67f, 1f, 0.35f);

        class Number { public Label text; public Vector3 at; public float gone = 9f, lasts, lean, big; }

        VisualElement foe, foeTwo, own, foeMark, flare, duelHints, pain, score, beside;
        Gauge foeHealth, foeBreath, foeTwoHealth, ownHealth, ownBreath;
        Reticle reticle;
        Label foeName, foeLevel, foeWarning, foeTwoName, foeTwoLevel, foeTwoWarning, word, holding, healthLeft, scoreCount, scoreTaken;
        readonly Number[] numbers = new Number[8];
        int number;
        bool dueling;
        float wordUntil, wordAge = 9f, flash, hurts, weak, scoreAge = 9f;
        Camera duelView;

        void FindDuel(VisualElement root)
        {
            foe = root.Q("foe"); foeName = root.Q<Label>("foeName"); foeLevel = root.Q<Label>("foeLevel"); foeWarning = root.Q<Label>("foeWarning");
            foeTwo = root.Q("foeTwo"); foeTwoName = root.Q<Label>("foeTwoName"); foeTwoLevel = root.Q<Label>("foeTwoLevel"); foeTwoWarning = root.Q<Label>("foeTwoWarning");
            own = root.Q("own"); holding = root.Q<Label>("holding"); healthLeft = root.Q<Label>("healthLeft");
            foeMark = root.Q("foeMark"); flare = root.Q("flare"); duelHints = root.Q("duelHints"); word = root.Q<Label>("word");
            Gauge Bar(VisualElement under, string style, int parts, bool both = false) { var g = new Gauge(style) { parts = parts, both = both }; under.Add(g); return g; }
            foeHealth = Bar(root.Q("foeBars"), "duel__health", 0, true); foeBreath = Bar(root.Q("foeBars"), "duel__breath", 0, true);
            foeTwoHealth = Bar(root.Q("foeTwoBars"), "duel__health", 0, true);
            ownHealth = Bar(root.Q("ownBars"), "duel__health", 10); ownBreath = Bar(root.Q("ownBars"), "duel__breath", 0);
            foeBreath.lost = ownBreath.lost = Spent;
            reticle = new Reticle();
            foeMark.Add(reticle);

            // Numbers go below everything that has words in it.
            beside = Layer("duel__numbers");
            screen.Insert(screen.IndexOf(foe), beside);
            for (int i = 0; i < numbers.Length; i++) { numbers[i] = new Number { text = Text(beside, "duel__number", "") }; numbers[i].text.style.display = DisplayStyle.None; }
            score = Layer("duel__score");
            screen.Insert(screen.IndexOf(word), score);
            scoreCount = Text(score, "duel__count", "");
            scoreTaken = Text(score, "duel__taken", "");
            pain = Layer("duel__pain");
            pain.style.backgroundImage = new StyleBackground(Edges());
            pain.style.opacity = 0f;
            screen.Insert(0, pain);
        }

        static VisualElement Layer(string style)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore };
            e.AddToClassList(style);
            return e;
        }

        static Label Text(VisualElement parent, string style, string text)
        {
            var l = new Label(text) { pickingMode = PickingMode.Ignore };
            foreach (string one in style.Split(' ')) l.AddToClassList(one);
            parent.Add(l);
            return l;
        }

        static Texture2D edges;
        /// <summary>Clear in the middle, and red towards the corners.</summary>
        static Texture2D Edges()
        {
            if (edges != null) return edges;
            const int Wide = 128, Tall = 72;
            var pixels = new Color32[Wide * Tall];
            for (int y = 0; y < Tall; y++)
                for (int x = 0; x < Wide; x++)
                {
                    float u = (x + 0.5f) / Wide * 2f - 1f, v = (y + 0.5f) / Tall * 2f - 1f, r = Mathf.Sqrt(u * u * 0.80f + v * v * 0.75f);
                    pixels[y * Wide + x] = new Color32(196, 26, 18, (byte)(Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.58f, 1.22f, r)) * 235f));
                }
            edges = new Texture2D(Wide, Tall, TextureFormat.RGBA32, false) { name = "Pain", wrapMode = TextureWrapMode.Clamp };
            edges.SetPixels32(pixels);
            edges.Apply();
            return edges;
        }

        /// <param name="now">This is the moment to strike back.</param>
        /// <param name="open">They cannot defend themselves.</param>
        /// <param name="level">Theirs. 0 for nothing about it.</param>
        /// <param name="yours">The player's. Whoever is above it comes with a warning.</param>
        public void Duel(string name, float theirs, float theirBreath, float mine, float breath, Vector3 chest, bool locked, bool now, bool open, Camera view, int level = 0, int yours = 0)
        {
            if (!dueling)
            {
                dueling = true;
                foreach (var g in new[] { foeHealth, foeBreath, ownHealth, ownBreath }) g.Reset();
                Show(hints, false);
                Show(duelHints, true);
                speech.AddToClassList("speech--duel");
                notice.AddToClassList("notice--duel");
            }
            duelView = view;
            foeName.text = name.ToUpperInvariant();
            foeLevel.text = level > 0 ? $"LEVEL {level}" : "";
            foeWarning.style.display = level > yours ? DisplayStyle.Flex : DisplayStyle.None;
            Show(foe, !filming);
            Show(own, !filming);
            weak = Mathf.InverseLerp(0.32f, 0.05f, mine);
            foeHealth.Show(theirs, Theirs);
            foeBreath.Show(theirBreath, open ? Palette.Ember : Wind);
            ownHealth.Show(mine, Color.Lerp(Mine, Low, weak * 2f));
            ownBreath.Show(breath, Wind);
            own.EnableInClassList("is-low", mine < 0.3f);
            bool seen = locked && screen.panel != null && view.WorldToViewportPoint(chest).z > 0.2f;
            Show(foeMark, seen);
            if (!seen) return;
            var spot = RuntimePanelUtils.CameraTransformWorldToPanel(screen.panel, chest, view);
            foeMark.style.left = spot.x;
            foeMark.style.top = spot.y;
            reticle.Set(now, open);
        }

        /// <summary>What the player fights with, and their health in numbers.</summary>
        public void Hold(string what, int health, int most)
        {
            holding.text = what.ToUpperInvariant();
            healthLeft.text = $"{health}<color=#AEB6C4> / {most}</color>";
        }

        /// <summary>How many more there are than the one they look at.</summary>
        public void Rest(int others) { if (others > 0) foeLevel.text += $"  \u00b7  AND {others} MORE"; }

        /// <summary>What part of a long fight it is, after the level.</summary>
        public void Phase(string what) { if (what.Length > 0) foeLevel.text += $"  \u00b7  {what}"; }

        /// <summary>Another one who is after them, below the first. He cannot be harmed either. Null for nobody.</summary>
        public void Second(string name, int level = 0, int yours = 0)
        {
            bool on = name != null && !filming;
            Show(foeTwo, on);
            // What is announced meanwhile stands further down.
            notice.EnableInClassList("notice--low", on);
            if (!on) return;
            foeTwoHealth.Show(1f, Theirs);
            foeTwoName.text = name;
            foeTwoLevel.text = $"LEVEL {level}";
            foeTwoWarning.style.display = level > yours ? DisplayStyle.Flex : DisplayStyle.None;
        }

        public void EndDuel()
        {
            dueling = false;
            weak = 0f;
            notice.RemoveFromClassList("notice--duel");
            holding.text = healthLeft.text = "";
            Second(null);
            Show(foe, false);
            Show(own, false);
            Show(foeMark, false);
            Show(duelHints, false);
            Streak(0, 0);
            foreach (var n in numbers) { n.gone = 9f; n.text.style.display = DisplayStyle.None; }
            Show(hints, !filming && !MapOpen);
        }

        /// <summary>What a blow took, next to whoever it hit.</summary>
        public void Hurt(Vector3 at, int much, Blow how)
        {
            var n = numbers[number = (number + 1) % numbers.Length];
            n.at = at + new Vector3(Random.Range(-0.12f, 0.12f), Random.Range(0.02f, 0.18f), Random.Range(-0.12f, 0.12f));
            n.gone = 0f;
            n.lasts = how >= Blow.Opening ? 1.15f : 0.85f;
            n.lean = Random.value < 0.5f ? -1f : 1f;
            n.big = how switch { Blow.Blocked => 0.62f, Blow.Plain => 1f, Blow.Heavy => 1.3f, _ => 1.6f };
            n.text.text = much.ToString();
            n.text.style.color = how switch { Blow.Blocked => Palette.Slate, Blow.Plain => Palette.Frost, Blow.Heavy => new Color(1f, 0.86f, 0.52f), Blow.Flash => new Color(0.56f, 0.82f, 1f), _ => new Color(1f, 0.62f, 0.26f) };
        }

        /// <summary>The player was hit.</summary>
        /// <param name="much">Of all their health.</param>
        public void Pain(float much) => hurts = Mathf.Clamp01(Mathf.Max(hurts, 0.20f + much * 1.9f));

        /// <summary>Blows in a row, and what they took together. Shown from the second on.</summary>
        public void Streak(int blows, int taken)
        {
            Show(score, blows > 1 && !filming);
            if (blows < 2) return;
            scoreCount.text = $"{blows}<size=45%> HITS</size>";
            scoreTaken.text = $"{taken} DAMAGE";
            scoreAge = 0f;
        }

        /// <summary>One or two words in the middle, for a moment.</summary>
        public void Word(string text, float seconds, Color? colour = null)
        {
            word.text = text;
            word.style.color = colour ?? Palette.Frost;
            wordUntil = clock + seconds;
            wordAge = 0f;
            Show(word, true);
        }

        /// <summary>The whole picture goes white and clears at once.</summary>
        public void Flare() => flash = GameSettings.ReducedMotion ? 0.22f : 0.6f;

        static void Swell(VisualElement e, float size) => e.style.scale = new Scale(new Vector3(size, size, 1f));

        void TickDuel(float dt)
        {
            if (clock > wordUntil) Show(word, false);
            if (!dueling && speech.ClassListContains("speech--duel") && speech.resolvedStyle.opacity < 0.01f) speech.RemoveFromClassList("speech--duel");
            flash = Mathf.MoveTowards(flash, 0f, dt * 2.6f);
            flare.style.opacity = flash;
            // Words and counts come in large and settle.
            bool calm = GameSettings.ReducedMotion;
            float Lands(float age, float from, float seconds) => calm ? 1f : Mathf.LerpUnclamped(from, 1f, 1f - Mathf.Pow(1f - Mathf.Clamp01(age / seconds), 3f));
            if (wordAge < 1f) Swell(word, Lands(wordAge += dt, 1.45f, 0.16f));
            if (scoreAge < 1f) Swell(scoreCount, Lands(scoreAge += dt, 1.5f, 0.18f));
            hurts = Mathf.MoveTowards(hurts, 0f, dt * 1.9f);
            float beat = calm ? 0.5f : 0.5f + 0.5f * Mathf.Sin(clock * 5.2f);
            pain.style.opacity = Mathf.Clamp01(Mathf.Max(hurts, dueling ? weak * (0.42f + 0.30f * beat) : 0f)) * (calm ? 0.7f : 1f);
            if (!dueling) return;
            foreach (var g in new[] { foeHealth, foeBreath, ownHealth, ownBreath }) g.Tick(dt);
            reticle.Tick(dt);
            foreach (var n in numbers)
            {
                if (n.gone > n.lasts) continue;
                n.gone += dt;
                bool seen = n.gone <= n.lasts && duelView != null && screen.panel != null && !filming && duelView.WorldToViewportPoint(n.at).z > 0.2f;
                n.text.style.display = seen ? DisplayStyle.Flex : DisplayStyle.None;
                if (!seen) continue;
                float u = n.gone / n.lasts, out_ = 1f - Mathf.Pow(1f - u, 2.4f);
                var spot = RuntimePanelUtils.CameraTransformWorldToPanel(screen.panel, n.at, duelView);
                n.text.style.left = spot.x + n.lean * (26f + 46f * out_);
                n.text.style.top = spot.y - 34f - 62f * out_;
                n.text.style.opacity = Mathf.Clamp01((1f - u) * 3f);
                Swell(n.text, n.big * Lands(n.gone, 1.9f, 0.14f));
            }
        }
    }
}
