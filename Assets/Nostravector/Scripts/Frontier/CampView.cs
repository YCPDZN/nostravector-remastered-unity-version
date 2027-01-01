using UnityEngine;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>What crafting adds to the screen: things that went into the bag, what was learnt from it, the piece about to be built, and the warmth of the suit.</summary>
    public partial class FrontierView
    {
        VisualElement plan, heatBox, heat, done;
        Label level, more, planTitle, planPrice, planWhy, heatText, stormText, swapHint, trackKey, trackHint;
        string whyNow;
        float whyUntil, moreUntil;
        int learnt;

        public CraftSheet Sheet { get; private set; }

        void FindCamp(VisualElement root)
        {
            Sheet = new CraftSheet(root);
            Sheet.Closing += CloseSheet;
            level = root.Q<Label>("level"); done = root.Q("levelDone"); more = root.Q<Label>("levelMore");
            plan = root.Q("plan"); heatBox = root.Q("heatBox"); heat = root.Q("heat");
            planTitle = root.Q<Label>("planTitle"); planPrice = root.Q<Label>("planPrice"); planWhy = root.Q<Label>("planWhy");
            heatText = root.Q<Label>("heatText"); stormText = root.Q<Label>("stormText"); swapHint = root.Q<Label>("swapHint"); trackKey = root.Q<Label>("trackKey"); trackHint = root.Q<Label>("trackHint");
            Seated(false);
        }

        /// <summary>The wanderer's level, and how far it is to the next.</summary>
        /// <param name="gained">What they have just learnt. It adds up for as long as it can be read.</param>
        public void Grown(int experience, int gained)
        {
            var (now, into, need) = Levels.Of(experience);
            level.text = $"LEVEL {now}";
            done.style.width = Length.Percent(need > 0 ? 100f * into / need : 100f);
            if (gained <= 0) return;
            learnt = clock < moreUntil ? learnt + gained : gained;
            moreUntil = clock + 3.5f;
            more.text = $"+{learnt} XP";
            Show(more, true);
        }

        void TickLevel() { if (clock >= moreUntil) Show(more, false); }

        /// <summary>A line in the corner that nobody says: "+3 wood".</summary>
        public void Gain(string text, bool good = true)
        {
            var line = new Label(Keymap.Words(text)) { pickingMode = PickingMode.Ignore };
            line.AddToClassList("log__line");
            line.AddToClassList(good ? "log__line--gain" : "log__line--fail");
            log.Add(line);
            entries.Add((line, clock + 7f));
            while (entries.Count > LogLines) Drop();
        }

        /// <summary>In a rover the key that changes weapons turns the radio, and there is something to skip.</summary>
        public void Seated(bool driving)
        {
            swapHint.text = driving ? "Station" : "Weapon";
            trackKey.style.display = trackHint.style.display = driving ? DisplayStyle.Flex : DisplayStyle.None;
        }

        public void CloseSheet()
        {
            Sheet.Close();
            Show(hints, !dueling);
            screen.Focus();
        }

        /// <summary>The piece in hand while building. Null for not building.</summary>
        public void Plan(Builder builder)
        {
            bool on = builder != null;
            Show(plan, on);
            if (on || plan.ClassListContains("was-on")) Show(hints, !on && !filming && !MapOpen && !dueling);
            plan.EnableInClassList("was-on", on);
            if (!on) return;
            planTitle.text = builder.Title;
            planPrice.text = builder.Price;
            planWhy.text = clock < whyUntil ? whyNow : builder.Why ?? "";
        }

        /// <summary>Why something did not work, for a moment.</summary>
        public void PlanSays(string why) { whyNow = why; whyUntil = clock + 2.2f; }

        /// <param name="left">0 to 100.</param>
        /// <param name="storm">What the line under it says; null hides everything once the suit is warm.</param>
        public void Heat(float left, string storm)
        {
            Show(heatBox, !filming && !MapOpen && !dueling && (storm != null || left < 99f));
            heat.style.width = Length.Percent(left);
            heatBox.EnableInClassList("is-low", left < 30f);
            heatText.text = left < 30f ? "SUIT HEAT CRITICAL" : "SUIT HEAT";
            stormText.text = storm ?? "";
            stormText.style.display = storm != null ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }
}
