using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>Everything flat in the prologue: quotes, subtitles, suit alarm, frost, eyelids and the fade.</summary>
    public class PrologueView
    {
        readonly VisualElement fader, frost, lidTop, lidBottom, barTop, barBottom, quoteBox, place, alert, speech, sol, chapter, hint, yearBox, pageBox;
        readonly Label year, page, quote, quoteNumber, temperature, who, line, hintText;

        /// <summary>Continue the line, and leave this part.</summary>
        public event Action Next, Skip;

        public PrologueView(VisualElement root)
        {
            var screen = root.Q("screen");
            fader = root.Q("fader"); frost = root.Q("frost");
            lidTop = root.Q("lidTop"); lidBottom = root.Q("lidBottom");
            barTop = root.Q("barTop"); barBottom = root.Q("barBottom");
            quoteBox = root.Q("quoteBox"); quote = root.Q<Label>("quote"); quoteNumber = root.Q<Label>("quoteNumber");
            place = root.Q("place"); alert = root.Q("alert"); temperature = root.Q<Label>("temperature");
            speech = root.Q("speech"); who = root.Q<Label>("who"); line = root.Q<Label>("line");
            sol = root.Q("sol"); chapter = root.Q("chapter"); hint = root.Q("hint"); hintText = root.Q<Label>("hintText");

            yearBox = root.Q("yearBox"); year = root.Q<Label>("year"); pageBox = root.Q("pageBox"); page = root.Q<Label>("page");

            screen.RegisterCallback<KeyDownEvent>(e =>
            {
                // A key that is held down says so again and again, and would go through one scene after the other
                if (!held.Add(e.keyCode)) return;
                if (e.keyCode == KeyCode.Escape) { if (SkipKey.Pressed()) Skip?.Invoke(); }
                else if (e.keyCode == KeyCode.Space || e.keyCode == KeyCode.Return || e.keyCode == KeyCode.KeypadEnter) Next?.Invoke();
            });
            screen.RegisterCallback<PointerDownEvent>(_ => Next?.Invoke());
            if (Mobile.On)
            {
                hint.pickingMode = PickingMode.Position;
                hint.RegisterCallback<PointerDownEvent>(e => { e.StopPropagation(); if (hint.ClassListContains("is-on")) Skip?.Invoke(); });
            }
            // A gamepad has no key events: submit and cancel arrive as navigation. Keyboards send both, so theirs are ignored here.
            screen.RegisterCallback<NavigationSubmitEvent>(_ => { if (!Keyboard) Next?.Invoke(); });
            screen.RegisterCallback<NavigationCancelEvent>(_ => { if (!Keyboard && SkipKey.Pressed()) Skip?.Invoke(); });
            screen.schedule.Execute(() => screen.Focus());
            // Whatever is still held down from before this scene does not count either
            foreach (var key in new[] { KeyCode.Escape, KeyCode.Space, KeyCode.Return, KeyCode.KeypadEnter }) if (Down(key)) held.Add(key);
            screen.schedule.Execute(() =>
            {
                held.RemoveWhere(key => !Down(key));
                if (skips) hintText.text = SkipKey.Text;
            }).Every(50);
        }

        readonly System.Collections.Generic.HashSet<KeyCode> held = new System.Collections.Generic.HashSet<KeyCode>();
        bool skips;

        static bool Down(KeyCode key)
        {
            var keys = UnityEngine.InputSystem.Keyboard.current;
            return keys != null && key switch
            {
                KeyCode.Escape => keys.escapeKey.isPressed, KeyCode.Space => keys.spaceKey.isPressed, KeyCode.Return => keys.enterKey.isPressed, KeyCode.KeypadEnter => keys.numpadEnterKey.isPressed, _ => false
            };
        }

        static bool Keyboard => UnityEngine.InputSystem.Keyboard.current != null && UnityEngine.InputSystem.Keyboard.current.anyKey.isPressed;

        public float Fade { set { fader.style.opacity = value; } }
        public Color FadeColour { get => fader.style.backgroundColor.value; set { fader.style.backgroundColor = value; } }
        public float Frost { set { frost.style.opacity = value; } }

        /// <summary>0 wide awake, 1 eyes closed.</summary>
        public float Lids
        {
            set
            {
                lidTop.style.translate = new Translate(0f, Length.Percent(-106f + 106f * value));
                lidBottom.style.translate = new Translate(0f, Length.Percent(106f - 106f * value));
            }
        }

        public void Quote(int number, string text)
        {
            Show(quoteBox, text != null);
            if (text == null) return;
            quote.text = text;
            quoteNumber.text = $"{new[] { "I", "II", "III", "IV", "V" }[number]}  \u00b7  V";
        }

        /// <summary>The introduction: the year over the middle of the screen, and the words in it. Null fades them out.</summary>
        public void Year(string text) { Show(yearBox, text != null); if (text != null) year.text = text; }
        /// <param name="large">For a word that stands alone.</param>
        public void Page(string text, bool large)
        {
            Show(pageBox, text != null);
            if (text == null) return;
            page.text = text;
            page.EnableInClassList("page__words--large", large);
        }

        /// <summary>The ring around our own sun. The position is in viewport space, from the bottom left.</summary>
        public void Sol(Vector3 viewport, float opacity)
        {
            sol.style.opacity = viewport.z > 0f ? opacity : 0f;
            sol.style.left = Length.Percent(viewport.x * 100f);
            sol.style.top = Length.Percent(100f - viewport.y * 100f);
        }

        public void Letterbox(bool on) { Show(barTop, on); Show(barBottom, on); }
        public void Place(bool on) => Show(place, on);
        public void Alert(bool on) => Show(alert, on);
        public void Chapter(bool on) => Show(chapter, on);
        /// <summary>The same card with other words on it, in a colour of its own.</summary>
        public void Card(string small, string big, Color ink)
        {
            foreach (var (style, text) in new[] { ("chapter__number", small), ("chapter__name", big) })
            {
                var label = chapter.Q<Label>(className: style);
                label.text = text;
                label.style.color = ink;
            }
            Chapter(true);
        }
        public void Hint(bool on, string text = null) { Show(hint, on); if (text != null) { hintText.text = text; skips = text == "Skip"; } }

        public float Temperature
        {
            set { temperature.text = "CORE TEMP " + value.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + " \u00b0C"; }
        }

        public void Speak(string name) { who.text = name; who.style.color = Hues.Of(name); line.text = ""; Show(speech, true); }
        public void Hush() => Show(speech, false);

        /// <summary>The rest of the line stays in place, invisible, so words never jump to the next row while it types.</summary>
        public void Type(string text, int shown) =>
            line.text = shown >= text.Length ? text : text.Substring(0, shown) + "<alpha=#00>" + text.Substring(shown);

        static void Show(VisualElement element, bool on) => element.EnableInClassList("is-on", on);
    }
}
