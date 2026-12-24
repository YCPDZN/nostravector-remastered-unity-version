using UnityEngine;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>What a bout adds to the screen: the health and breath of both, a mark on whoever is fought, and a word when something special happens.</summary>
    public partial class FrontierView
    {
        VisualElement foe, foeTwo, foeHealth, foeBreath, own, ownHealth, ownBreath, foeMark, flare, duelHints;
        Label foeName, foeLevel, foeWarning, foeTwoName, foeTwoLevel, foeTwoWarning, word;
        bool dueling;
        float wordUntil, flash;

        void FindDuel(VisualElement root)
        {
            foe = root.Q("foe"); foeHealth = root.Q("foeHealth"); foeBreath = root.Q("foeBreath"); foeName = root.Q<Label>("foeName");
            foeLevel = root.Q<Label>("foeLevel"); foeWarning = root.Q<Label>("foeWarning");
            foeTwo = root.Q("foeTwo"); foeTwoName = root.Q<Label>("foeTwoName"); foeTwoLevel = root.Q<Label>("foeTwoLevel"); foeTwoWarning = root.Q<Label>("foeTwoWarning");
            own = root.Q("own"); ownHealth = root.Q("ownHealth"); ownBreath = root.Q("ownBreath");
            foeMark = root.Q("foeMark"); flare = root.Q("flare"); duelHints = root.Q("duelHints"); word = root.Q<Label>("word");
        }

        /// <param name="now">This is the moment to strike back.</param>
        /// <param name="open">They cannot defend themselves.</param>
        /// <param name="level">Theirs, for whoever is worth a warning. 0 for nothing about it.</param>
        /// <param name="yours">The player's.</param>
        public void Duel(string name, float theirs, float theirBreath, float mine, float breath, Vector3 chest, bool locked, bool now, bool open, Camera view, int level = 0, int yours = 0)
        {
            if (!dueling)
            {
                dueling = true;
                Show(hints, false);
                Show(duelHints, true);
                speech.AddToClassList("speech--duel");
            }
            foeName.text = name;
            foeLevel.text = level > 0 ? $"LEVEL {level}" : "";
            foeWarning.style.display = level > yours ? DisplayStyle.Flex : DisplayStyle.None;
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

        /// <summary>Another one who is after them, below the first. He cannot be harmed either. Null for nobody.</summary>
        public void Second(string name, int level = 0, int yours = 0)
        {
            bool on = name != null && !filming;
            Show(foeTwo, on);
            // What is announced meanwhile stands further down.
            notice.EnableInClassList("notice--low", on);
            if (!on) return;
            foeTwoName.text = name;
            foeTwoLevel.text = $"LEVEL {level}";
            foeTwoWarning.style.display = level > yours ? DisplayStyle.Flex : DisplayStyle.None;
        }

        public void EndDuel()
        {
            dueling = false;
            Second(null);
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
