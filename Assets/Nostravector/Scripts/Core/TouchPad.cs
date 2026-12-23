using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using Screen = UnityEngine.Device.Screen;

namespace Nostravector
{
    /// <summary>
    /// Thumbs instead of keys. The left one walks, with a stick that appears wherever it lands; pushing past the ring sprints.
    /// The right one looks around and presses the buttons. It reads the glass itself, so every finger counts at once.
    /// </summary>
    public class TouchPad
    {
        public class Button
        {
            internal VisualElement element;
            internal bool turns;
            /// <summary>In this frame.</summary>
            public bool Pressed { get; internal set; }
            public bool Held { get; internal set; }
            /// <summary>What it says.</summary>
            public string Text { set { if (element is Label label) label.text = value; } }
        }

        class Finger
        {
            public Button button;
            public bool walks, turns;
            public Vector2 from, last;
        }

        // Reach is in style sheet pixels, half the ring in Touch.uss. Turn is in degrees for a drag as long as the screen is high.
        const float Reach = 74f, Still = 0.14f, Past = 1.45f, Turning = 150f, TipSeconds = 9f;

        /// <summary>At most 1 long, forward is up.</summary>
        public Vector2 Move { get; private set; }
        /// <summary>Degrees since the last frame, right and up.</summary>
        public Vector2 Turn { get; private set; }
        public bool Sprint { get; private set; }
        /// <summary>What the prompt offers. The prompt itself is the button.</summary>
        public Button Use { get; }
        public Button Menu { get; }

        readonly VisualElement layer = new VisualElement { pickingMode = PickingMode.Ignore }, ring, knob;
        readonly Label tip;
        readonly List<Button> buttons = new List<Button>();
        readonly Dictionary<int, Finger> fingers = new Dictionary<int, Finger>();
        readonly HashSet<int> down = new HashSet<int>();
        readonly List<int> lifted = new List<int>();
        float shown;

        public TouchPad(VisualElement root, string help)
        {
            var screen = root.Q("screen");
            layer.AddToClassList("pad");
            screen.Insert(screen.IndexOf(root.Q("fader")), layer);
            ring = Piece(layer, new VisualElement(), "pad__ring");
            knob = Piece(ring, new VisualElement(), "pad__knob");
            tip = Piece(layer, new Label(help), "pad__tip");
            Menu = Add("MENU", "pad__menu");
            Use = new Button { element = root.Q("prompt") };
            buttons.Add(Use);
        }

        /// <param name="turns">Dragging on from the button looks around, so the thumb that flies can also steer.</param>
        public Button Add(string text, string style, bool turns = false)
        {
            var label = Piece(layer, new Label(text), "pad__button");
            label.AddToClassList(style);
            label.AddToClassList("is-on");
            var button = new Button { element = label, turns = turns };
            buttons.Add(button);
            return button;
        }

        static T Piece<T>(VisualElement parent, T piece, string style) where T : VisualElement
        {
            piece.pickingMode = PickingMode.Ignore;
            piece.AddToClassList(style);
            parent.Add(piece);
            return piece;
        }

        /// <summary>Once a frame, before anything is read from it.</summary>
        /// <param name="on">Off while a menu, a conversation or a scene has the screen. Fingers that are down then count for nothing until they lift.</param>
        public void Tick(bool on)
        {
            Move = Turn = Vector2.zero;
            Sprint = false;
            foreach (var b in buttons) b.Pressed = b.Held = false;
            layer.EnableInClassList("is-on", on);
            if (on) shown += Time.unscaledDeltaTime;
            tip.EnableInClassList("is-on", shown < TipSeconds);

            down.Clear();
            var glass = Touchscreen.current;
            if (glass != null && layer.panel != null)
                foreach (var touch in glass.touches)
                {
                    if (!touch.isInProgress) continue;
                    int id = touch.touchId.ReadValue();
                    var pixels = touch.position.ReadValue();
                    var at = Mobile.OnPanel(layer.panel, pixels);
                    down.Add(id);
                    if (!fingers.TryGetValue(id, out var finger)) fingers[id] = finger = on ? Land(at, pixels) : new Finger();
                    else if (!on) fingers[id] = finger = new Finger();
                    if (finger.button != null) finger.button.Held = true;
                    if (finger.turns) Turn += (pixels - finger.last) * (Turning / Screen.height);
                    if (finger.walks) Walk(at - finger.from);
                    finger.last = pixels;
                }

            lifted.Clear();
            foreach (int id in fingers.Keys) if (!down.Contains(id)) lifted.Add(id);
            foreach (int id in lifted) fingers.Remove(id);
            foreach (var b in buttons) b.element.EnableInClassList("is-held", b.Held);
            if (!Walking && ring.ClassListContains("is-held")) Rest();
        }

        bool Walking { get { foreach (var f in fingers.Values) if (f.walks) return true; return false; } }

        Finger Land(Vector2 at, Vector2 pixels)
        {
            var finger = new Finger { from = at, last = pixels };
            foreach (var b in buttons)
            {
                if (!b.element.ClassListContains("is-on") || !Mobile.Over(b.element, at)) continue;
                finger.button = b;
                finger.turns = b.turns;
                b.Pressed = true;
                return finger;
            }
            var all = layer.worldBound;
            finger.walks = !Walking && at.x < all.xMin + all.width * 0.42f && at.y > all.yMin + all.height * 0.25f;
            finger.turns = !finger.walks;
            if (!finger.walks) return finger;
            var spot = layer.WorldToLocal(at);
            ring.style.left = spot.x - Reach;
            ring.style.top = spot.y - Reach;
            return finger;
        }

        void Walk(Vector2 pull)
        {
            float far = pull.magnitude / Reach;
            var way = far > 0f ? pull / (Reach * Mathf.Max(far, 1f)) : Vector2.zero;
            knob.style.translate = new Translate(way.x * Reach, way.y * Reach);
            if (far > Still) Move = new Vector2(way.x, -way.y);
            Sprint = far > Past;
            ring.EnableInClassList("is-held", true);
            ring.EnableInClassList("pad__ring--sprint", Sprint);
        }

        /// <summary>Back to its place in the corner.</summary>
        void Rest()
        {
            ring.style.left = ring.style.top = StyleKeyword.Null;
            knob.style.translate = StyleKeyword.Null;
            ring.RemoveFromClassList("is-held");
            ring.RemoveFromClassList("pad__ring--sprint");
        }
    }
}
