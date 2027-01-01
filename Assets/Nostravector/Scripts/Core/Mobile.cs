using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
using Screen = UnityEngine.Device.Screen;

namespace Nostravector
{
    /// <summary>
    /// Phones and tablets: makes the interface large enough for fingers, keeps it clear of the camera cut-out, and answers taps.
    /// The smaller layout itself is UI/Touch.uss. Window > General > Device Simulator shows all of this in the Editor.
    /// </summary>
    public static class Mobile
    {
        /// <summary>Also true in the Device Simulator.</summary>
        public static bool On => UnityEngine.Device.Application.isMobilePlatform;

        static readonly Vector2Int Authored = new Vector2Int(1920, 1080);
        // How tall the screen is in style sheet pixels. One of them is about 0.6 of a phone's own points, so 17 px text stays readable.
        const float PointsPerPixel = 0.6f, Lowest = 600f, Highest = 900f, Narrowest = 1066f;
        // These cover the whole glass. Everything else stays inside the safe area.
        static readonly string[] Backdrops = { "scrim", "fader", "lid", "bar", "cover", "tags", "atlas", "dialog" };

        /// <summary>Call this before a screen builds its views.</summary>
        /// <param name="awake">The display may not dim: scenes play for minutes without a touch.</param>
        public static void Fit(UIDocument document, bool awake = false)
        {
            Keymap.Fit(document.rootVisualElement);
            var panel = document.panelSettings;
            if (!On)
            {
                panel.referenceResolution = Authored;
                return;
            }
            UnityEngine.Screen.sleepTimeout = awake ? SleepTimeout.NeverSleep : SleepTimeout.SystemSetting;
#if UNITY_EDITOR
            // The Editor would keep the change in the asset.
            Application.quitting += () => panel.referenceResolution = Authored;
#endif
            var root = document.rootVisualElement;
            root.AddToClassList("touch");
            Rect safe = default;
            Vector2Int size = default;
            int runs = 0;
            void Measure()
            {
                // The second run catches what the views have added since. After that only a turned phone changes anything.
                if (runs > 1 && safe == Screen.safeArea && size.x == Screen.width && size.y == Screen.height) return;
                runs++;
                safe = Screen.safeArea;
                size = new Vector2Int(Screen.width, Screen.height);
                float points = size.y * 160f / (Screen.dpi > 1f ? Screen.dpi : 420f);
                float high = Mathf.Max(Mathf.Clamp(points / PointsPerPixel, Lowest, Highest), Narrowest * size.y / size.x);
                panel.referenceResolution = new Vector2Int(Authored.x, Mathf.RoundToInt(high));
                float unit = high / size.y;
                Inset(root, safe.xMin * unit, (size.x - safe.xMax) * unit);
            }
            Measure();
            root.schedule.Execute(Measure).Every(500);
        }

        static void Inset(VisualElement root, float left, float right)
        {
            var screen = root.Q("screen");
            screen.style.marginLeft = left;
            screen.style.marginRight = right;
            foreach (string name in Backdrops)
                screen.Query(className: name).ForEach(e => { e.style.left = -left; e.style.right = -right; });
            foreach (string name in new[] { "dialog", "pause" })
                root.Query(className: name).ForEach(e => { e.style.paddingLeft = left; e.style.paddingRight = right; });
            // As far from the edge as in Touch.uss.
            root.Query(className: "phone").ForEach(e => e.style.right = 20f + right);
        }

        /// <summary>Where the rows of a long view go. A phone is too low to show them all, so there they scroll.</summary>
        public static VisualElement Rows(VisualElement view)
        {
            if (!On) return view;
            var scroll = new ScrollView(ScrollViewMode.Vertical) { focusable = false };
            scroll.AddToClassList("scroller");
            scroll.verticalScrollerVisibility = scroll.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            view.Add(scroll);
            return scroll;
        }

        // ------------------------------------------------------------ taps

        /// <summary>A finger came down in this frame, anywhere.</summary>
        public static bool Tapped => Any(_ => true);
        /// <summary>A finger came down on this in this frame.</summary>
        public static bool TappedOn(VisualElement element) => element.panel != null && Any(at => Over(element, OnPanel(element.panel, at)));
        /// <summary>A finger is on the glass.</summary>
        public static bool Touching => Touchscreen.current != null && Touchscreen.current.press.isPressed;

        static bool Any(Func<Vector2, bool> where)
        {
            var glass = Touchscreen.current;
            if (glass == null) return false;
            foreach (var touch in glass.touches)
                if (touch.press.wasPressedThisFrame && where(touch.position.ReadValue())) return true;
            return false;
        }

        /// <summary>From pixels, counted from the bottom, to the panel's own units, counted from the top.</summary>
        public static Vector2 OnPanel(IPanel panel, Vector2 pixels) => RuntimePanelUtils.ScreenToPanel(panel, new Vector2(pixels.x, Screen.height - pixels.y));

        /// <summary>Fingers are blunt, so a little beside it counts too.</summary>
        public static bool Over(VisualElement element, Vector2 at)
        {
            const float near = 12f;
            var box = element.worldBound;
            return at.x > box.xMin - near && at.x < box.xMax + near && at.y > box.yMin - near && at.y < box.yMax + near;
        }
    }
}
