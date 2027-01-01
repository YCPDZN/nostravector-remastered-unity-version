using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>One line of a sheet, and what stands beside it while it is chosen.</summary>
    public class SheetRow
    {
        public string label = "", side = "", title = "", about = "";
        public bool heading, dim;
        /// <summary>Name, how full its bar is, and what is written after it.</summary>
        public (string name, float much, string value)[] stats = Array.Empty<(string, float, string)>();
        public Action chosen;
    }

    public class SheetPage
    {
        public string title = "", sub = "", foot = "";
        public readonly List<SheetRow> rows = new List<SheetRow>();
        /// <summary>Told of every line the player looks at, so that a scene can show it.</summary>
        public Action<SheetRow> looks;
        public Action back;
    }

    /// <summary>Everything that is written over space: the cockpit, the marks, the sheets of a station and the map of the galaxy.</summary>
    public partial class SpaceView
    {
        readonly VisualElement hud, over, fader, barTop, barBottom, dash, sheet, rows, about, hull, shield, throttle, map, info, pain;
        readonly VisualElement keys, bright;
        /// <summary>The screen of Earth, which shows everything that is there as well.</summary>
        public FrontierView Earth;
        (string, string)[] keysNow;
        readonly Label speed, mode, arms, title, sub, foot, infoName, infoText, infoFoot;
        readonly List<(VisualElement box, VisualElement dot, Label text)> marks = new List<(VisualElement, VisualElement, Label)>();
        StarMap stars;
        float speechUntil;
        int marked;

        static VisualElement Box(VisualElement into, string style)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore };
            e.AddToClassList(style);
            into.Add(e);
            return e;
        }
        static Label Text(VisualElement into, string style, string text = "")
        {
            var l = new Label(text) { pickingMode = PickingMode.Ignore };
            l.AddToClassList(style);
            into.Add(l);
            return l;
        }
        static void Show(VisualElement e, bool on) => e.style.display = on ? DisplayStyle.Flex : DisplayStyle.None;

        public SpaceView(VisualElement root)
        {
            hud = root.Q("hud"); over = root.Q("over"); fader = root.Q("fader"); barTop = root.Q("barTop"); barBottom = root.Q("barBottom");
            dash = Box(hud, "space__dash");
            speed = Text(dash, "space__speed"); mode = Text(dash, "space__mode");
            throttle = Box(Box(dash, "space__track"), "space__fill");
            throttle.AddToClassList("space__fill--push");
            // Shield over hull, side by side with what they are called
            var life = Box(dash, "space__life");
            VisualElement Bar(string name, string style) { var line = Box(life, "space__lifeline"); Text(line, "space__lifename", name); var fill = Box(Box(line, "space__lifetrack"), "space__fill"); fill.AddToClassList(style); return fill; }
            shield = Bar("SHIELD", "space__fill--shield");
            hull = Bar("HULL", "space__fill--hull");
            arms = Text(dash, "space__arms");
            Glass = new SpaceGlass();
            hud.Add(Glass);
            Glass.SendToBack();
            pain = Box(hud, "space__pain");
            pain.SendToBack();
            pain.generateVisualContent += c =>
            {
                const int Rings = 16;
                const float Wide = 6f;
                var r = pain.contentRect;
                if (float.IsNaN(r.width) || r.width < Rings * Wide * 2f || r.height < Rings * Wide * 2f) return;
                var p = c.painter2D;
                p.lineWidth = Wide;
                for (int i = 0; i < Rings; i++)
                {
                    float k = 1f - i / (float)Rings, d = (i + 0.5f) * Wide;
                    p.strokeColor = new Color(0.84f, 0.17f, 0.11f, 0.62f * k * k);
                    p.BeginPath(); p.MoveTo(new Vector2(d, d)); p.LineTo(new Vector2(r.width - d, d)); p.LineTo(new Vector2(r.width - d, r.height - d)); p.LineTo(new Vector2(d, r.height - d)); p.ClosePath(); p.Stroke();
                }
            };
            // The same row as on Earth
            keys = Box(hud, "hints");
            keys.AddToClassList("keys");
            keys.AddToClassList("space__keys");
            Show(keys, false);
            // Lightning, over the picture and under the words
            bright = Box(hud, "space__flash");
            bright.SendToBack();
            Show(bright, false);
            sheet = Box(over, "sheet");
            sheet.pickingMode = PickingMode.Position;
            title = Text(sheet, "sheet__title"); sub = Text(sheet, "sheet__sub");
            var body = Box(sheet, "sheet__body");
            var scroll = new ScrollView(ScrollViewMode.Vertical) { verticalScrollerVisibility = ScrollerVisibility.Hidden, horizontalScrollerVisibility = ScrollerVisibility.Hidden, focusable = false };
            scroll.AddToClassList("sheet__rows");
            body.Add(scroll);
            rows = scroll;
            about = Box(body, "sheet__about");
            foot = Text(sheet, "sheet__foot");

            map = Box(over, "space__map");
            map.pickingMode = PickingMode.Position;
            stars = Chart("");
            map.Add(stars);
            info = Box(map, "space__mapinfo");
            infoName = Text(info, "sheet__title"); infoText = Text(info, "sheet__abouttext"); infoFoot = Text(info, "sheet__foot");
            infoFoot.style.whiteSpace = WhiteSpace.Normal;
            foreach (var into in new[] { sheet, map })
            {
                var close = Text(into, "space__close", "Close");
                close.pickingMode = PickingMode.Position;
                close.RegisterCallback<ClickEvent>(_ => Shut?.Invoke());
            }
            foreach (var e in new[] { sheet, map }) Show(e, false);
            PlanBegin();
        }

        /// <summary>What is drawn over the scene in flight.</summary>
        public SpaceGlass Glass { get; }
        float hurt;
        public void Struck() => Glass.Struck();
        public void Hurt(float much) => hurt = Mathf.Max(hurt, much);

        public Action<StarSystem> Picked;
        /// <summary>The word in the corner of a sheet or of the map was pressed.</summary>
        public Action Shut;

        // ------------------------------------------------------------ the picture

        public float Black { set { fader.style.opacity = value; fader.style.display = value > 0.001f ? DisplayStyle.Flex : DisplayStyle.None; } }
        public void Letterbox(bool on)
        {
            barTop.EnableInClassList("is-on", on);
            barBottom.EnableInClassList("is-on", on);
            Show(hud, !on);
            Earth?.Films(on);
            Films = on;
        }

        /// <summary>A scene has the whole screen.</summary>
        public bool Films { get; private set; }

        /// <summary>The cockpit is only there in flight.</summary>
        public void Flying(bool on) { Show(dash, on); Show(Glass, on); if (!on) Marks(0); }

        /// <summary>The whole picture lights up. Not for anybody who wants less of that.</summary>
        public void Lightning(float much, Color colour)
        {
            much *= GameSettings.ReducedMotion ? 0f : 0.42f;
            Show(bright, much > 0.004f);
            if (much <= 0.004f) return;
            colour.a = much * much * 2.2f;
            bright.style.backgroundColor = colour;
        }
        /// <summary>The keys along the bottom. Null for none.</summary>
        public void Shortcuts((string key, string what)[] now, bool flight)
        {
            if (now == keysNow) return;
            keysNow = now;
            Show(keys, now != null);
            keys.EnableInClassList("is-on", now != null);
            keys.EnableInClassList("space__keys--flight", flight);
            if (now == null) return;
            keys.Clear();
            foreach (var (key, what) in now)
            {
                var pair = Box(keys, "space__key");
                Text(pair, "hints__key", Keymap.Cap(key)).userData = key; Text(pair, "hints__text", what);
            }
        }
        public void Dash(float metres, string how, float push, float whole, float guard, int rockets, string high)
        {
            shield.style.width = Length.Percent(100f * Mathf.Clamp01(guard));
            hull.EnableInClassList("is-low", whole < 0.35f);
            arms.text = $"{rockets} rockets" + (high.Length > 0 ? "  \u00b7  " + high : "");
            speed.text = metres >= 1000f ? $"{metres / 1000f:0.0} km/s" : $"{metres:0} m/s";
            mode.text = how;
            throttle.style.width = Length.Percent(100f * Mathf.Clamp01(push));
            hull.style.width = Length.Percent(100f * Mathf.Clamp01(whole));
        }

        public void Mode(string how) => mode.text = how;

        public void Prompt(string text) => Earth.Prompt(text);
        public void Notice(string above, string main, float seconds, string below = "") => Earth.Notice(above, main, seconds, below);
        public void Gain(string text) => Earth.Gain(text);

        /// <param name="lasts">Seconds of the recording, if there is one: the words stay at least as long.</param>
        public void Speak(string who, string text, float lasts = 0f)
        {
            Earth.Speak(who);
            Earth.Type(text, text.Length);
            speechUntil = Time.time + Mathf.Max(2.2f + text.Length * 0.05f, lasts);
        }

        public void Tick(float dt)
        {
            hurt = Mathf.MoveTowards(hurt, 0f, dt * 1.6f);
            pain.style.opacity = hurt * 0.8f;
            if (speechUntil > 0f && Time.time > speechUntil) { speechUntil = 0f; Earth.Hush(); }
            if (MapOpen) stars.Tick(dt);
        }

        // ------------------------------------------------------------ marks on things that are far away

        public void MarksBegin() => marked = 0;
        public void Mark(Camera view, Vector3 at, string name, string far, Color colour)
        {
            var p = view.WorldToViewportPoint(at);
            if (p.z <= 0f || p.x < 0.02f || p.x > 0.98f || p.y < 0.04f || p.y > 0.96f) return;
            if (marked == marks.Count)
            {
                var box = Box(hud, "space__mark");
                box.SendToBack();
                marks.Add((box, Box(box, "space__dot"), Text(box, "space__marktext")));
            }
            var m = marks[marked++];
            Show(m.box, true);
            m.dot.style.borderTopColor = m.dot.style.borderBottomColor = m.dot.style.borderLeftColor = m.dot.style.borderRightColor = colour;
            m.text.text = $"{name}\n{far}";
            m.text.style.color = colour;
            var size = hud.contentRect.size;
            m.box.style.translate = new Translate(p.x * size.x - 130f, (1f - p.y) * size.y - 7f);
        }
        public void MarksEnd() => Marks(marked);
        void Marks(int keep) { for (int i = keep; i < marks.Count; i++) Show(marks[i].box, false); }

        // ------------------------------------------------------------ sheets

        SheetPage page;
        readonly List<(SheetRow row, VisualElement line)> lines = new List<(SheetRow, VisualElement)>();
        int at;
        float opened;
        public bool SheetOpen => page != null;

        public void Open(SheetPage next, int start = 0)
        {
            page = next;
            opened = Time.unscaledTime;
            title.text = next.title; sub.text = next.sub; foot.text = next.foot;
            rows.Clear();
            lines.Clear();
            foreach (var r in next.rows)
            {
                if (r.heading) { Text(rows, "sheet__group", r.label); continue; }
                var line = Box(rows, "sheet__row");
                line.pickingMode = PickingMode.Position;
                line.EnableInClassList("is-dim", r.dim);
                Text(line, "sheet__label", r.label);
                Text(line, "sheet__side", r.side);
                int mine = lines.Count;
                line.RegisterCallback<PointerEnterEvent>(_ => Look(mine));
                // A finger looks at it first and chooses it with the second tap.
                line.RegisterCallback<ClickEvent>(_ => { if (Mobile.On && at != mine) Look(mine); else { Look(mine); Choose(); } });
                lines.Add((r, line));
            }
            Show(sheet, true);
            Look(Mathf.Clamp(start, 0, Mathf.Max(0, lines.Count - 1)));
        }

        public void CloseSheet() { page = null; Show(sheet, false); }
        /// <summary>One page back, or out of it.</summary>
        public void Back() { var b = page?.back; if (b != null) b(); else CloseSheet(); }

        public void Step(int down)
        {
            if (lines.Count == 0) return;
            Look((at + down + lines.Count) % lines.Count);
            (rows as ScrollView).ScrollTo(lines[at].line);
        }
        public int Row => at;

        public void Choose()
        {
            if (page == null || lines.Count == 0 || Time.unscaledTime - opened < 0.12f) return;
            var r = lines[at].row;
            if (!r.dim) r.chosen?.Invoke();
        }

        void Look(int which)
        {
            at = which;
            for (int i = 0; i < lines.Count; i++) lines[i].line.EnableInClassList("is-on", i == at);
            about.Clear();
            if (lines.Count == 0) return;
            var r = lines[at].row;
            if (r.title.Length > 0) Text(about, "sheet__abouttitle", r.title);
            if (r.about.Length > 0) Text(about, "sheet__abouttext", r.about);
            foreach (var (name, much, value) in r.stats)
            {
                var line = Box(about, "sheet__stat");
                Text(line, "sheet__statname", name);
                Box(Box(line, "sheet__stattrack"), "space__fill").style.width = Length.Percent(100f * Mathf.Clamp01(much));
                Text(line, "sheet__statvalue", value);
            }
            page?.looks?.Invoke(r);
        }

        // ------------------------------------------------------------ the galaxy

        public bool MapOpen { get; private set; }
        StarMap Chart(string galaxy)
        {
            var chart = new StarMap(Galaxy.Now, galaxy);
            chart.style.position = Position.Absolute;
            chart.style.left = chart.style.top = chart.style.right = chart.style.bottom = 0f;
            chart.Picked += s => Picked?.Invoke(s);
            return chart;
        }
        public void Map(bool on, StarSystem here = null)
        {
            // Another galaxy has a map of its own
            if (on && here != null && here.galaxy != stars.Place_)
            {
                int at = map.IndexOf(stars);
                stars.RemoveFromHierarchy();
                map.Insert(at, stars = Chart(here.galaxy));
            }
            MapOpen = on;
            Show(map, on);
            if (!on) return;
            stars.Recolour(Galaxy.Now);
            stars.Here = here;
            stars.Choose(here, true);
        }
        /// <summary>What Orion Mascar has taken, and where he is now. Null and "" while he is not out there.</summary>
        public void Conquest(ICollection<string> fallen, string him, int level) => stars.Conquest(fallen, him, level);
        public void Zoom(float by) => stars.Zoom(by);
        public void Choose(StarSystem s) => stars.Choose(s);
        public void Info(string name, string text, string below) { infoName.text = name.ToUpperInvariant(); infoText.text = text; infoFoot.text = below; }
    }
}
