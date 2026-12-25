using UnityEngine;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>What a brawl adds to the screen: two names with their health, the rage of whoever is played, a count of blows, and the keys.</summary>
    public partial class FrontierView
    {
        VisualElement brawl;
        Gauge brawlMine, brawlTheirs, brawlRage;
        Label brawlCombo, brawlKeys;
        float comboUntil, comboAge = 9f, brawlAt;

        void FindBrawl()
        {
            if (brawl != null) return;
            VisualElement Box(VisualElement parent, string style)
            {
                var e = new VisualElement { pickingMode = PickingMode.Ignore };
                foreach (string one in style.Split(' ')) e.AddToClassList(one);
                parent.Add(e);
                return e;
            }
            Gauge Bar(VisualElement parent, string style) { var g = new Gauge(style); parent.Add(g); return g; }
            brawl = new VisualElement { pickingMode = PickingMode.Ignore };
            brawl.AddToClassList("brawl");
            screen.Insert(screen.IndexOf(speech), brawl);
            var bars = Box(brawl, "brawl__bars");
            var left = Box(bars, "brawl__side");
            Text(left, "brawl__name", "ORION MASCAR");
            brawlMine = Bar(left, "brawl__health");
            brawlRage = Bar(left, "brawl__rage");
            Text(left, "brawl__note", "RAGE");
            Text(bars, "brawl__versus", "VS");
            var right = Box(bars, "brawl__side brawl__side--right");
            Text(right, "brawl__name", "DANIEL BROWN");
            brawlTheirs = Bar(right, "brawl__health");
            brawlTheirs.turned = true;
            brawlCombo = Text(brawl, "brawl__combo", "");
            brawlKeys = Text(brawl, "brawl__keys", "");
        }

        /// <summary>Puts it on the screen, or takes it away.</summary>
        public void Brawl(bool on, string keys = "")
        {
            FindBrawl();
            Show(brawl, on);
            brawlKeys.text = keys;
            Combo(0);
            // Whoever shouts stands lower and smaller, so the fight can be seen behind it.
            dueling = on;
            if (on) speech.AddToClassList("speech--duel");
            Show(hints, false);
            Show(duelHints, false);
        }

        /// <param name="rage">1 for ready.</param>
        public void Brawling(float mine, float theirs, float rage)
        {
            FindBrawl();
            float dt = Mathf.Clamp(clock - brawlAt, 0f, 0.1f);
            brawlAt = clock;
            brawlMine.Show(mine, Color.Lerp(Mine, Low, Mathf.InverseLerp(0.4f, 0.1f, mine)));
            brawlTheirs.Show(theirs, Theirs);
            brawlRage.Show(rage, rage >= 1f ? new Color(1f, 0.50f, 0.19f) : new Color(0.69f, 0.36f, 0.20f));
            brawlMine.Tick(dt); brawlTheirs.Tick(dt); brawlRage.Tick(dt);
            if (comboAge < 1f) Swell(brawlCombo, GameSettings.ReducedMotion ? 1f : Mathf.Lerp(1.45f, 1f, 1f - Mathf.Pow(1f - Mathf.Clamp01((comboAge += dt) / 0.18f), 3f)));
            brawl.EnableInClassList("is-raging", rage >= 1f);
            if (clock > comboUntil) Show(brawlCombo, false);
        }

        public void Combo(int hits)
        {
            FindBrawl();
            Show(brawlCombo, hits > 1);
            if (hits < 2) return;
            brawlCombo.text = $"{hits}<size=45%> HITS</size>";
            comboAge = 0f;
            comboUntil = clock + 1.1f;
        }
    }
}
