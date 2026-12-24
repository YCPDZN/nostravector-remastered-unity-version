using UnityEngine;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>What a brawl adds to the screen: two names with their health, the rage of whoever is played, a count of blows, and the keys.</summary>
    public partial class FrontierView
    {
        VisualElement brawl, brawlMine, brawlTheirs, brawlRage;
        Label brawlCombo, brawlKeys;
        float comboUntil;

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
            Label Text(VisualElement parent, string style, string text)
            {
                var l = new Label(text) { pickingMode = PickingMode.Ignore };
                l.AddToClassList(style);
                parent.Add(l);
                return l;
            }
            brawl = new VisualElement { pickingMode = PickingMode.Ignore };
            brawl.AddToClassList("brawl");
            screen.Insert(screen.IndexOf(speech), brawl);
            var bars = Box(brawl, "brawl__bars");
            var left = Box(bars, "brawl__side");
            Text(left, "brawl__name", "ORION MASCAR");
            brawlMine = Box(Box(left, "brawl__track"), "brawl__left");
            var rage = Box(left, "brawl__track brawl__track--rage");
            brawlRage = Box(rage, "brawl__left");
            Text(left, "brawl__note", "RAGE");
            Text(bars, "brawl__versus", "VS");
            var right = Box(bars, "brawl__side brawl__side--right");
            Text(right, "brawl__name", "DANIEL BROWN");
            brawlTheirs = Box(Box(right, "brawl__track brawl__track--right"), "brawl__left brawl__left--foe");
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
            brawlMine.style.width = Length.Percent(Mathf.Clamp01(mine) * 100f);
            brawlTheirs.style.width = Length.Percent(Mathf.Clamp01(theirs) * 100f);
            brawlRage.style.width = Length.Percent(Mathf.Clamp01(rage) * 100f);
            brawl.EnableInClassList("is-raging", rage >= 1f);
            if (clock > comboUntil) Show(brawlCombo, false);
        }

        public void Combo(int hits)
        {
            FindBrawl();
            Show(brawlCombo, hits > 1);
            if (hits < 2) return;
            brawlCombo.text = $"{hits} HIT COMBO";
            comboUntil = clock + 1.1f;
        }
    }
}
