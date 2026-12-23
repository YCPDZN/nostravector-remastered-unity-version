using UnityEngine;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>What crafting adds to the screen: things that went into the bag, the piece about to be built, and the warmth of the suit.</summary>
    public partial class FrontierView
    {
        VisualElement plan, heatBox, heat;
        Label planTitle, planPrice, planWhy, heatText, stormText, swapHint;
        string whyNow;
        float whyUntil;

        public CraftSheet Sheet { get; private set; }

        void FindCamp(VisualElement root)
        {
            Sheet = new CraftSheet(root);
            Sheet.Closing += CloseSheet;
            plan = root.Q("plan"); heatBox = root.Q("heatBox"); heat = root.Q("heat");
            planTitle = root.Q<Label>("planTitle"); planPrice = root.Q<Label>("planPrice"); planWhy = root.Q<Label>("planWhy");
            heatText = root.Q<Label>("heatText"); stormText = root.Q<Label>("stormText"); swapHint = root.Q<Label>("swapHint");
        }

        /// <summary>A line in the corner that nobody says: "+3 wood".</summary>
        public void Gain(string text, bool good = true)
        {
            var line = new Label(text) { pickingMode = PickingMode.Ignore };
            line.AddToClassList("log__line");
            line.AddToClassList(good ? "log__line--gain" : "log__line--fail");
            log.Add(line);
            entries.Add((line, clock + 7f));
            while (entries.Count > LogLines) Drop();
        }

        /// <summary>In a rover the key that changes weapons turns the radio.</summary>
        public void Seated(bool driving) => swapHint.text = driving ? "Radio" : "Weapon";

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
