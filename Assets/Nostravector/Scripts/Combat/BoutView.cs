using UnityEngine;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>What a bout adds to the screen: the health and breath of both, a mark on whoever is fought, and a word when something special happens.</summary>
    public partial class FrontierView
    {
        VisualElement foe, foeHealth, foeBreath, own, ownHealth, ownBreath, foeMark, flare, duelHints;
        Label foeName, word;
        bool dueling;
        float wordUntil, flash;

        void FindDuel(VisualElement root)
        {
            foe = root.Q("foe"); foeHealth = root.Q("foeHealth"); foeBreath = root.Q("foeBreath"); foeName = root.Q<Label>("foeName");
            own = root.Q("own"); ownHealth = root.Q("ownHealth"); ownBreath = root.Q("ownBreath");
            foeMark = root.Q("foeMark"); flare = root.Q("flare"); duelHints = root.Q("duelHints"); word = root.Q<Label>("word");
        }

        /// <param name="now">This is the moment to strike back.</param>
        /// <param name="open">They cannot defend themselves.</param>
        public void Duel(string name, float theirs, float theirBreath, float mine, float breath, Vector3 chest, bool locked, bool now, bool open, Camera view)
        {
            if (!dueling)
            {
                dueling = true;
                Show(hints, false);
                Show(duelHints, true);
                foeName.text = name;
                speech.AddToClassList("speech--duel");
            }
            Show(foe, !filming);
            Show(own, !filming);
            foeHealth.style.width = Length.Percent(theirs * 100f);
            foeBreath.style.width = Length.Percent(theirBreath * 100f);
            ownHealth.style.width = Length.Percent(mine * 100f);
            ownBreath.style.width = Length.Percent(breath * 100f);
            own.EnableInClassList("is-low", mine < 0.3f);
            bool seen = locked && screen.panel != null && view.WorldToViewportPoint(chest).z > 0.2f;
            Show(foeMark, seen);
            if (!seen) return;
            var spot = RuntimePanelUtils.CameraTransformWorldToPanel(screen.panel, chest, view);
            foeMark.style.left = spot.x;
            foeMark.style.top = spot.y;
            foeMark.EnableInClassList("is-now", now);
            foeMark.EnableInClassList("is-open", open);
        }

        public void EndDuel()
        {
            dueling = false;
            Show(foe, false);
            Show(own, false);
            Show(foeMark, false);
            Show(duelHints, false);
            Show(hints, !filming && !MapOpen);
        }

        /// <summary>One or two words in the middle, for a moment.</summary>
        public void Word(string text, float seconds)
        {
            word.text = text;
            wordUntil = clock + seconds;
            Show(word, true);
        }

        /// <summary>The whole picture goes white and clears at once.</summary>
        public void Flare() => flash = 0.75f;

        void TickDuel(float dt)
        {
            if (clock > wordUntil) Show(word, false);
            if (!dueling && speech.ClassListContains("speech--duel") && speech.resolvedStyle.opacity < 0.01f) speech.RemoveFromClassList("speech--duel");
            flash = Mathf.MoveTowards(flash, 0f, dt * 2.6f);
            flare.style.opacity = flash;
        }
    }
}
