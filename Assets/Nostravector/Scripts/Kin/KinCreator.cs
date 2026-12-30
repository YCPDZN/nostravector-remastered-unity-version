using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>
    /// The Species Creator. The body stands in the middle, and everything is done with the hand: pull the beads of its spine, drag parts onto it and about on
    /// it, take hold of a foot or a knee, turn the wheel for bigger and smaller. Then paint it, and see how it walks. KinWork.cs does the work.
    /// </summary>
    public class KinCreator
    {
        public const string Taught = "species.taught";
        enum Tab { Build, Paint, Try }
        enum Hold { None, Turns, Knot, Part, End, Knee, New }

        readonly VisualElement root = new VisualElement(), glass = new VisualElement(), leftSide = new VisualElement(), body = new VisualElement(), rightSide = new VisualElement(), ghost = new VisualElement { pickingMode = PickingMode.Ignore };
        readonly VisualElement school = new VisualElement();
        readonly Label hint = new Label { pickingMode = PickingMode.Ignore }, facts = new Label { pickingMode = PickingMode.Ignore }, lessonTitle = new Label { pickingMode = PickingMode.Ignore }, lessonText = new Label { pickingMode = PickingMode.Ignore }, onwards;
        readonly TextField name;
        readonly List<Label> tabs = new List<Label>();
        readonly KinStage stage;
        readonly KinWork work;
        readonly Action<Kin> done;
        readonly Action taught;
        Tab tab;
        KinPart.Kind kind = KinPart.Kind.Mouth;
        bool closed, sure;

        public KinCreator(VisualElement cover, KinStage stage, Kin kin, bool fresh, bool teach, Action<Kin> done, Action taught)
        {
            this.stage = stage;
            this.done = done;
            this.taught = taught;
            work = new KinWork(kin);
            Fill(root); Fill(glass);
            root.pickingMode = PickingMode.Ignore;
            root.Add(glass);
            glass.generateVisualContent += Handles;
            glass.RegisterCallback<PointerDownEvent>(Down);
            glass.RegisterCallback<PointerMoveEvent>(Moves);
            glass.RegisterCallback<PointerUpEvent>(Up);
            glass.RegisterCallback<WheelEvent>(Wheel);

            Side(leftSide, true); Side(rightSide, false);
            var bar = Row(leftSide);
            foreach (Tab t in Enum.GetValues(typeof(Tab))) { var one = t; var l = Chip(bar, one == Tab.Try ? "TRY IT" : one.ToString().ToUpperInvariant(), () => Turn(one)); l.style.fontSize = 21f; tabs.Add(l); }
            body.style.flexGrow = 1f;
            leftSide.Add(body);

            name = new TextField { maxLength = 22, label = "Name" };
            name.AddToClassList("row"); name.AddToClassList("callsign");
            Narrow(name, "unity-base-field__input", Mobile.On ? 140f : 236f);
            name.SetValueWithoutNotify(kin.name);
            name.RegisterValueChangedCallback(e => { work.kin.name = e.newValue; if (e.newValue.Trim().Length > 0) work.did.Add("name"); });

            // Below, in the middle
            var foot = new VisualElement { pickingMode = PickingMode.Ignore };
            foot.style.position = Position.Absolute;
            foot.style.left = foot.style.right = 0f; foot.style.bottom = 26f;
            foot.style.alignItems = Align.Center;
            root.Add(foot);
            Quiet(hint, 17f); hint.style.unityTextAlign = TextAnchor.MiddleCenter; hint.style.height = 28f;
            foot.Add(hint);
            var tools = Row(foot);
            tools.style.backgroundColor = Panel;
            tools.style.paddingLeft = 24f; tools.style.paddingTop = 6f; tools.style.paddingBottom = 4f;
            Chip(tools, "UNDO", Undo); Chip(tools, "SURPRISE ME", () => { work.Becomes(KinWork.Surprise(UnityEngine.Random.Range(1, 1 << 30))); stage.Frame(work.body); Changed(); });
            Chip(tools, "START AGAIN", () => { work.Becomes(Kin.Fresh()); stage.Frame(work.body); Changed(); }); Chip(tools, "HOW IT WORKS", () => Teach(0)); Chip(tools, "SAVE", Save); Chip(tools, "BACK", () => { AudioDirector.Instance?.Play(Cue.Back); if (Back()) done(null); });

            ghost.style.position = Position.Absolute;
            ghost.style.width = ghost.style.height = 96f;
            ghost.style.display = DisplayStyle.None;
            root.Add(ghost);

            // The tutorial, over the middle
            school.style.position = Position.Absolute;
            school.style.top = 34f; school.style.left = Length.Percent(50f); school.style.width = Mobile.On ? 440f : 700f;
            school.style.translate = new Translate(Length.Percent(-50f), 0f);
            school.style.backgroundColor = new Color(Palette.Hull.r, Palette.Hull.g, Palette.Hull.b, 0.94f);
            school.style.paddingLeft = school.style.paddingRight = 28f; school.style.paddingTop = 18f; school.style.paddingBottom = 12f;
            school.style.borderLeftWidth = 3f; school.style.borderLeftColor = Palette.Signal;
            Quiet(lessonTitle, 18f); lessonTitle.style.color = Palette.Signal; lessonTitle.style.letterSpacing = 8f;
            Quiet(lessonText, 20f); lessonText.style.color = Palette.Frost; lessonText.style.marginTop = 6f; lessonText.style.marginBottom = 10f;
            school.Add(lessonTitle); school.Add(lessonText);
            var steps = Row(school);
            onwards = Chip(steps, "NEXT", () => Teach(lesson + 1)); Chip(steps, "SKIP THE TUTORIAL", () => Teach(-1));
            root.Add(school);
            school.style.display = DisplayStyle.None;

            cover.Add(root);
            stage.shift = 0f; stage.yaw = 118f; stage.pitch = 9f;
            stage.Frame(work.body, true);
            stage.Ticked = Tick;
            Turn(Tab.Build);
            if (teach) Teach(0);
        }

        // ------------------------------------------------------------ small things for the screen

        static Color Panel => new Color(Palette.Void.r, Palette.Void.g, Palette.Void.b, 0.72f);
        static void Fill(VisualElement e) { e.style.position = Position.Absolute; e.style.left = e.style.top = e.style.right = e.style.bottom = 0f; }

        void Side(VisualElement e, bool left)
        {
            e.style.position = Position.Absolute;
            e.style.top = 34f; e.style.bottom = 34f;
            if (left) e.style.left = 34f; else e.style.right = 34f;
            e.style.width = Mobile.On ? left ? 300f : 250f : left ? 430f : 390f;
            e.style.backgroundColor = Panel;
            e.style.paddingLeft = e.style.paddingRight = 22f; e.style.paddingTop = e.style.paddingBottom = 18f;
            root.Add(e);
        }

        static VisualElement Row(VisualElement parent, bool wraps = false)
        {
            var r = new VisualElement { pickingMode = PickingMode.Ignore };
            r.style.flexDirection = FlexDirection.Row;
            if (wraps) r.style.flexWrap = Wrap.Wrap;
            r.style.flexShrink = 0f;
            parent.Add(r);
            return r;
        }

        static Label Chip(VisualElement parent, string text, Action chosen)
        {
            var l = new Label(text);
            l.AddToClassList("chip");
            l.RegisterCallback<ClickEvent>(_ => { AudioDirector.Instance?.Play(Cue.Adjust); chosen(); });
            parent.Add(l);
            return l;
        }

        static void Quiet(Label l, float size) { l.style.fontSize = size; l.style.whiteSpace = WhiteSpace.Normal; l.style.color = Palette.Silver; l.style.flexShrink = 0f; }
        static Label Words(VisualElement parent, string text, float size = 17f, float above = 0f)
        {
            var l = new Label(text) { pickingMode = PickingMode.Ignore };
            Quiet(l, size); l.style.marginTop = above; l.style.marginBottom = 8f;
            parent.Add(l);
            return l;
        }

        // ------------------------------------------------------------ the left side

        void Turn(Tab to)
        {
            tab = to;
            for (int i = 0; i < tabs.Count; i++) tabs[i].EnableInClassList("chip--on", i == (int)to);
            hold = Hold.None;
            if (to == Tab.Try) { work.chosen = -1; stage.Try(work.kin); work.did.Add("try"); }
            else if (stage.Trying) { stage.Stop(); stage.yaw = 118f; }
            body.Clear();
            if (to == Tab.Build) Parts(); else if (to == Tab.Paint) Paints(); else Tries();
            Changed();
        }

        void Parts()
        {
            var kinds = Row(body, true);
            kinds.style.marginTop = 8f;
            for (int i = 0; i < KinPart.Kinds.Length; i++) { var k = (KinPart.Kind)i; var c = Chip(kinds, KinPart.Kinds[i], () => { kind = k; Turn(Tab.Build); }); c.EnableInClassList("chip--on", k == kind); c.style.height = 34f; c.style.marginRight = 20f; c.style.fontSize = 17f; }
            Words(body, Mobile.On ? "Drag one onto the body, or tap it." : "Drag one onto the body, or click on it.", 15f, 8f);
            var list = new ScrollView(ScrollViewMode.Vertical) { focusable = false };
            list.verticalScrollerVisibility = list.horizontalScrollerVisibility = ScrollerVisibility.Hidden;
            list.style.flexGrow = 1f;
            body.Add(list);
            var grid = Row(list.contentContainer, true);
            foreach (var p in KinPart.All.Where(p => p.kind == kind))
            {
                var part = p;
                var tile = new VisualElement();
                tile.style.width = Mobile.On ? 78f : 118f; tile.style.marginRight = 8f; tile.style.marginBottom = 10f;
                var image = new VisualElement { pickingMode = PickingMode.Ignore };
                image.style.height = Mobile.On ? 74f : 112f;
                image.style.backgroundImage = Background.FromRenderTexture(stage.Thumb(part));
                tile.Add(image);
                var label = new Label(part.name) { pickingMode = PickingMode.Ignore };
                Quiet(label, 15f); label.style.unityTextAlign = TextAnchor.MiddleCenter; label.style.marginTop = 3f;
                tile.Add(label);
                Vector2 began = default;
                tile.RegisterCallback<PointerEnterEvent>(_ => { if (hold == Hold.None) hint.text = part.about; image.style.opacity = 0.8f; });
                tile.RegisterCallback<PointerLeaveEvent>(_ => { if (hold == Hold.None) hint.text = ""; image.style.opacity = 1f; });
                tile.RegisterCallback<PointerDownEvent>(e => { tile.CapturePointer(e.pointerId); began = e.position; hold = Hold.New; bringing = part; placed = moved = false; e.StopPropagation(); });
                tile.RegisterCallback<PointerMoveEvent>(e =>
                {
                    if (hold != Hold.New || bringing != part || !tile.HasPointerCapture(e.pointerId)) return;
                    if (!moved && ((Vector2)e.position - began).magnitude < 9f) return;
                    moved = true;
                    Brings(glass.WorldToLocal((Vector2)e.position));
                    e.StopPropagation();
                });
                tile.RegisterCallback<PointerUpEvent>(e =>
                {
                    if (!tile.HasPointerCapture(e.pointerId)) return;
                    tile.ReleasePointer(e.pointerId);
                    ghost.style.display = DisplayStyle.None;
                    if (hold != Hold.New) return;
                    hold = Hold.None;
                    if (!moved) { if (Room()) { work.Mark(); var (along, round) = work.Usual(part); work.Put(part.id, along, round); AudioDirector.Instance?.Play(Cue.Confirm); } }
                    else if (placed) AudioDirector.Instance?.Play(Cue.Confirm);
                    Changed();
                });
                grid.Add(tile);
            }
        }
        KinPart bringing;
        bool placed, moved;
        bool Room() { if (!work.Full) return true; hint.text = $"There is no room for more: {Kin.MostBits} parts are the most."; AudioDirector.Instance?.Play(Cue.Back); return false; }

        /// <summary>A new part under the pointer: on the body as soon as it is over it.</summary>
        void Brings(Vector2 at)
        {
            var hit = OnBody(at, placed ? work.chosen : (int?)null);
            if (hit is var (along, round))
            {
                if (!placed) { if (!Room()) { hold = Hold.None; ghost.style.display = DisplayStyle.None; return; } work.Mark(); placed = work.Put(bringing.id, along, round) != null; } else work.Move(work.chosen, along, round);
            }
            else if (placed) { work.Remove(work.chosen); work.Unmark(); placed = false; }
            ghost.style.display = placed ? DisplayStyle.None : DisplayStyle.Flex;
            ghost.style.backgroundImage = Background.FromRenderTexture(stage.Thumb(bringing));
            ghost.style.left = at.x - 48f; ghost.style.top = at.y - 48f;
        }

        void Paints()
        {
            void Swatches(string title, Func<Color32> now, int which)
            {
                Words(body, title, 17f, 12f);
                var row = Row(body, true);
                foreach (var c in KinWork.Colours)
                {
                    var colour = c;
                    var s = new Swatch { Colour = colour, Chosen = now().Equals(colour) };
                    s.style.width = 36f; s.style.height = 31f; s.style.marginBottom = 3f;
                    s.RegisterCallback<ClickEvent>(_ => { AudioDirector.Instance?.Play(Cue.Adjust); work.Mark(); work.Paint(which, colour); Turn(Tab.Paint); });
                    row.Add(s);
                }
            }
            Swatches("Skin", () => work.kin.skin, 0); Swatches("Pattern", () => work.kin.mark, 1); Swatches("Hands, wings, plates and eyes", () => work.kin.trim, 2);
            Words(body, "What the pattern is like", 17f, 14f);
            var chips = Row(body, true);
            for (int i = 0; i < KinBody.Patterns.Length; i++) { int k = i; var c = Chip(chips, KinBody.Patterns[i], () => { work.Mark(); work.Pattern(k); Turn(Tab.Paint); }); c.style.height = 34f; c.style.marginRight = 18f; c.style.fontSize = 17f; c.EnableInClassList("chip--on", work.kin.pattern == k); }
        }

        void Tries()
        {
            Words(body, "See what it does with the body you gave it.", 16f, 14f);
            foreach (var (label, what) in new[] { ("Stand", ""), ("Walk", "walk"), ("Run", "run"), ("Fly", "fly"), ("Talk", "talk"), ("Wave", "wave"), ("Cheer", "cheer"), ("Dance", "dance"), ("Fight", "hit"), ("Sleep", "sleep") })
            {
                if (what == "fly" && !work.kin.Of(KinPart.Kind.Wing).Any()) continue;
                var c = Chip(body, label, () => stage.Do(what));
                c.style.height = 42f; c.style.alignSelf = Align.FlexStart; c.style.fontSize = 21f;
            }
        }

        // ------------------------------------------------------------ the right side

        int told = -2;
        /// <summary>Something is different: the body, and what is written about it.</summary>
        void Changed()
        {
            stage.Show(work, tab == Tab.Build ? work.chosen : -1);
            if (tab == Tab.Try) stage.Try(work.kin);
            facts.text = $"{work.kin.Reads}\n\n{work.body.height:0.0} m high, {work.body.Length:0.0} m long\n{work.kin.bits.Count} of {Kin.MostBits} parts" + (work.kin.Missing is string need ? $"\n\n{need}" : "");
            sure = false;
            if (told == work.chosen && rightSide.childCount > 0) return;
            told = work.chosen;
            rightSide.Clear();
            rightSide.Add(name);
            Quiet(facts, 16f); facts.style.marginTop = 14f; facts.style.marginBottom = 14f;
            rightSide.Add(facts);
            int i = work.chosen;
            if (!(work.Bit is Bit b)) { Words(rightSide, Mobile.On ? "Touch a part to change it." : "Click on a part to change it. The wheel makes what is under the mouse bigger or smaller, and away from the body it brings you closer.", 15f, 10f); return; }
            Words(rightSide, b.Part.name.ToUpperInvariant(), 20f, 8f).style.color = Palette.Frost;
            Words(rightSide, b.Part.about, 15f);
            Slides("Size", () => Mathf.InverseLerp(0.3f, 3f, b.size), v => work.Size(i, Mathf.Lerp(0.3f, 3f, v)));
            Slides("Turned", () => b.turn / 360f + 0.5f, v => work.Turn(i, (v - 0.5f) * 360f));
            if (b.Part.Limb) Words(rightSide, b.Part.kind == KinPart.Kind.Leg ? "Take hold of the foot or the knee and pull." : "Take hold of the hand or the elbow and pull.", 15f, 6f);
            var row = Row(rightSide, true);
            row.style.marginTop = 10f;
            Chip(row, "ANOTHER", () =>
            {
                if (!Room()) return;
                work.Mark();
                var next = work.Put(b.part, Mathf.Clamp(b.along - 0.13f, 0f, 1f), b.Part.Limb ? b.round : b.round);
                if (next != null) { next.size = b.size; next.turn = b.turn; work.Move(work.chosen, next.along, next.round); }
                Changed();
            });
            Chip(row, "TAKE IT OFF", () => { work.Mark(); work.Remove(i); Changed(); });
        }

        void Slides(string label, Func<float> get, Action<float> set)
        {
            var s = new SliderRow(label, "", get, v => { if (Time.unscaledTime - slid > 0.7f) work.Mark(); slid = Time.unscaledTime; set(v); stage.Show(work, work.chosen); });
            Narrow(s, "row__control", Mobile.On ? 130f : 216f);
            rightSide.Add(s);
        }
        float slid = -9f;

        /// <summary>The rows of the settings are made for a wider column.</summary>
        static void Narrow(VisualElement row, string part, float wide) { if (row.Q(null, part) is VisualElement e) e.style.width = wide; }

        // ------------------------------------------------------------ the hand on the body

        Hold hold;
        int held;
        Vector2 last, down;
        int over = -1, overKnot = -1;
        bool off;

        Vector2 Glass(Vector2 seen) => new Vector2(seen.x * glass.contentRect.width, (1f - seen.y) * glass.contentRect.height);
        Vector2 Seen(Vector2 at) => new Vector2(at.x / Mathf.Max(glass.contentRect.width, 1f), 1f - at.y / Mathf.Max(glass.contentRect.height, 1f));
        Vector2 Where(Vector3 at) => Glass(stage.Seen(at));

        /// <summary>The place on the skin under the pointer.</summary>
        (float along, float round)? OnBody(Vector2 at, int? but = null)
        {
            var (from, way) = stage.Ray(Seen(at));
            return work.body.Hit(from, way, -1) is var (_, _, p) ? work.kin.Nearest(p) : ((float, float)?)null;
        }

        IEnumerable<(Hold what, Vector3 at)> Joints()
        {
            if (!(work.Bit is Bit b) || !b.Part.Limb) yield break;
            foreach (var l in b.Part.kind == KinPart.Kind.Leg ? work.body.legs : work.body.arms)
            {
                var root_ = KinBody.Root(work.kin, b);
                if (Mathf.Abs(Mathf.Abs(l.a.x) - root_.x) > 0.001f || Mathf.Abs(l.a.z - root_.z) > 0.001f || Mathf.Abs(l.a.y - root_.y) > 0.001f) continue;
                yield return (Hold.Knee, l.b);
                yield return (Hold.End, b.Part.kind == KinPart.Kind.Leg ? new Vector3(l.c.x, 0f, l.c.z) : l.c);
            }
        }

        void Down(PointerDownEvent e)
        {
            var at = (Vector2)e.localPosition;
            last = down = at;
            off = moved = false;
            (glass.focusController?.focusedElement as VisualElement)?.Blur();
            glass.CapturePointer(e.pointerId);
            hold = Hold.Turns;
            if (tab != Tab.Build || e.button != 0) return;
            float reach = Mobile.On ? 34f : 19f;
            foreach (var (what, p) in Joints()) if ((Where(p) - at).magnitude < reach) { hold = what; held = work.chosen; joint = p; work.Mark(); return; }
            var (from, way) = stage.Ray(Seen(at));
            var hit = work.body.Hit(from, way);
            int knot = KnotAt(at, reach);
            if (hit is var (bit, _, _) && bit >= 0) { work.chosen = bit; hold = Hold.Part; held = bit; Changed(); return; }
            if (knot >= 0) { hold = Hold.Knot; held = knot; work.chosen = -1; work.Mark(); Changed(); return; }
            if (work.chosen >= 0) { work.chosen = -1; Changed(); }
        }
        Vector3 joint;

        int KnotAt(Vector2 at, float reach)
        {
            int best = -1;
            for (int i = 0; i < work.kin.spine.Count; i++) { float d = (Where(work.kin.spine[i].At) - at).magnitude; if (d < reach) { reach = d; best = i; } }
            return best;
        }

        void Moves(PointerMoveEvent e)
        {
            var at = (Vector2)e.localPosition;
            if (!glass.HasPointerCapture(e.pointerId)) { if (hold != Hold.New) Hovers(at); return; }
            var by = at - last;
            last = at;
            if ((at - down).magnitude > 5f) moved = true;
            switch (hold)
            {
                case Hold.Turns:
                    stage.yaw += by.x * 0.32f;
                    stage.pitch = Mathf.Clamp(stage.pitch + by.y * 0.22f, -4f, 78f);
                    break;
                case Hold.Knot:
                {
                    if (!moved) break;
                    var p = work.kin.spine[held].At;
                    // From the side it can go anywhere, and from ahead only up and down
                    bool side = Mathf.Abs(stage.Ahead.x) > 0.3f;
                    if (stage.Meets(Seen(at), p, side ? Vector3.right : stage.Ahead) is Vector3 to) { if (!side) to.z = p.z; held = work.Pull(held, to); stage.Show(work, -1); }
                    break;
                }
                case Hold.Part:
                {
                    if (!moved) break;
                    if (!begun) { begun = true; work.Mark(); }
                    if (OnBody(at) is var (along, round)) { off = false; work.Move(held, along, round); hint.text = ""; }
                    else
                    {
                        var b = work.kin.bits[held];
                        off = (Where(b.Part.Limb ? KinBody.Root(work.kin, b) : work.kin.On(b.along, b.round).at) - at).magnitude > 110f && (Where(Vector3.Scale(work.kin.On(b.along, b.round).at, new Vector3(-1f, 1f, 1f))) - at).magnitude > 110f;
                        hint.text = off ? "Let go, and it is off" : "";
                    }
                    stage.Show(work, held);
                    break;
                }
                case Hold.End:
                case Hold.Knee:
                {
                    if (!moved) break;
                    bool foot = hold == Hold.End && work.kin.bits[held].Part.kind == KinPart.Kind.Leg && stage.pitch > 5f;
                    if (stage.Meets(Seen(at), foot ? Vector3.zero : joint, foot ? Vector3.up : stage.Ahead) is Vector3 to)
                    {
                        joint = to;
                        if (hold == Hold.End) work.Reach(held, to); else work.Bend(held, to);
                        stage.Show(work, held);
                    }
                    break;
                }
            }
        }
        bool begun;

        void Up(PointerUpEvent e)
        {
            if (!glass.HasPointerCapture(e.pointerId)) return;
            glass.ReleasePointer(e.pointerId);
            if (hold == Hold.Part && off) { work.Remove(held); hint.text = ""; AudioDirector.Instance?.Play(Cue.Back); }
            else if (hold is Hold.Knot or Hold.End or Hold.Knee && !moved) work.Unmark();
            else if (hold is not (Hold.None or Hold.Turns) && moved) AudioDirector.Instance?.Play(Cue.Adjust);
            hold = Hold.None;
            begun = off = false;
            told = -2;
            Changed();
        }

        void Hovers(Vector2 at)
        {
            if (tab != Tab.Build) { over = overKnot = -1; return; }
            var (from, way) = stage.Ray(Seen(at));
            over = work.body.Hit(from, way) is var (bit, _, _) ? bit : -2;
            overKnot = over >= 0 ? -1 : KnotAt(at, 26f);
        }

        void Wheel(WheelEvent e)
        {
            float by = Mathf.Clamp(-e.delta.y, -3f, 3f) / 3f;
            if (Mathf.Abs(by) < 0.01f) return;
            e.StopPropagation();
            Hovers(e.localMousePosition);
            bool thing = tab == Tab.Build && (over >= 0 || overKnot >= 0);
            if (!thing) { stage.distance = Mathf.Clamp(stage.distance * (1f - by * 0.09f), 1.2f, 9f); return; }
            if (Time.unscaledTime - slid > 0.7f) work.Mark();
            slid = Time.unscaledTime;
            if (over >= 0) { work.chosen = over; work.Size(over, work.kin.bits[over].size * (1f + by * 0.08f)); } else work.Thicken(overKnot, 1f + by * 0.08f);
            Changed();
        }

        /// <summary>The beads of the spine, and the joints of the limb that is chosen.</summary>
        void Handles(MeshGenerationContext context)
        {
            if (closed || tab != Tab.Build || stage == null) return;
            var p = context.painter2D;
            void Dot(Vector2 at, float size, Color fill, Color edge)
            {
                p.BeginPath(); p.Arc(at, size, 0f, 360f); p.fillColor = fill; p.Fill();
                p.BeginPath(); p.Arc(at, size, 0f, 360f); p.lineWidth = 2f; p.strokeColor = edge; p.Stroke();
            }
            var frost = Palette.Frost; var signal = Palette.Signal;
            Color Thin(Color c, float a) => new Color(c.r, c.g, c.b, a);
            var s = work.kin.spine;
            float strong = work.chosen >= 0 ? 0.35f : 0.9f;
            p.BeginPath(); p.lineWidth = 2f; p.strokeColor = Thin(signal, 0.45f * strong);
            for (int i = 0; i < s.Count; i++) { var at = Where(s[i].At); if (i == 0) p.MoveTo(at); else p.LineTo(at); }
            p.Stroke();
            for (int i = 0; i < s.Count; i++)
            {
                bool end = i == 0 || i == s.Count - 1, now = hold == Hold.Knot ? held == i : overKnot == i;
                Dot(Where(s[i].At), (end ? 10f : 7f) + (now ? 3f : 0f), Thin(now ? frost : signal, now ? 0.95f : 0.45f * strong), Thin(frost, strong));
            }
            foreach (var (what, at) in Joints()) Dot(Where(at), what == Hold.End ? 11f : 8f, Thin(signal, 0.75f), frost);
        }

        void Tick()
        {
            if (closed) return;
            glass.MarkDirtyRepaint();
            School();
            var keys = Keyboard.current;
            if (keys == null || glass.focusController?.focusedElement is TextField || root.Q<TextField>()?.focusController?.focusedElement == name) return;
            if (work.chosen >= 0 && tab == Tab.Build && (keys.deleteKey.wasPressedThisFrame || keys.backspaceKey.wasPressedThisFrame)) { work.Mark(); work.Remove(work.chosen); Changed(); }
            if (keys.ctrlKey.isPressed && keys.zKey.wasPressedThisFrame) Undo();
        }

        void Undo() { if (!work.CanUndo) return; work.Undo(); told = -2; if (tab == Tab.Paint) Turn(Tab.Paint); else Changed(); }

        // ------------------------------------------------------------ the end of it

        void Save()
        {
            string need = work.kin.Missing ?? (string.IsNullOrWhiteSpace(work.kin.name) ? "What are they called? Write it in the field on the right." : null);
            if (need != null) { hint.text = need; AudioDirector.Instance?.Play(Cue.Back); if (work.kin.Missing == null) name.Focus(); return; }
            work.kin.name = work.kin.name.Trim();
            taught?.Invoke();
            done(work.kin);
        }

        /// <summary>False the first time, when something would be lost.</summary>
        public bool Back()
        {
            if (sure || !work.CanUndo) return true;
            sure = true;
            hint.text = "This species is not saved yet. Choose this again to leave without it.";
            return false;
        }

        public void Close()
        {
            closed = true;
            stage.Ticked = null;
            stage.Stop();
            root.RemoveFromHierarchy();
        }

        // ------------------------------------------------------------ the tutorial

        int lesson = -1;
        class Step { public string title, text, tap, does; public KinPart.Kind? opens; public Tab? tab; }
        static readonly Step[] Steps =
        {
            new Step { title = "THE SPECIES CREATOR", text = "Here you make a species of your own. This small round body is where every one of them begins. Drag beside it to look at it from all sides." },
            new Step { title = "PULL ITS SPINE", text = "The round beads inside the body are its spine. Take one with the mouse and pull it up, down, forward or back.", tap = "The round beads inside the body are its spine. Put your finger on one and pull.", does = "spine" },
            new Step { title = "MAKE IT LONGER", text = "Take the big bead at one of the two ends and pull it away from the body. The spine grows: a tail, a neck, a whole serpent.", does = "longer" },
            new Step { title = "THICK OR THIN", text = "Hold the mouse over a bead and turn the wheel. That makes the body thicker or thinner there.", tap = "On a phone the parts have a slider for their size. Go on.", does = "thick" },
            new Step { title = "GIVE IT A MOUTH", text = "Drag a mouth from the left onto the body, and let go where it should be. If you only click on it, it finds a place by itself. It needs one, to eat and to talk.", does = "Mouth", opens = KinPart.Kind.Mouth },
            new Step { title = "AND EYES", text = "The same with eyes. What you put on one side is on the other side as well. In the very middle there is only one of it.", does = "Eye", opens = KinPart.Kind.Eye },
            new Step { title = "LEGS", text = "Two, four, six, eight: as many as you like. Without any it glides along on its belly, and that is fine too.", does = "Leg", opens = KinPart.Kind.Leg },
            new Step { title = "FEET AND KNEES", text = "Click on a leg. Two round handles appear on it: pull the foot to where it should stand, and the knee to where it should bend. Arms work in the same way.", does = "reach", opens = KinPart.Kind.Leg },
            new Step { title = "ANYTHING ELSE", text = "Arms, ears, wings, horns and details are on the left. To move a part, drag it about on the body. To get rid of it, pull it off. UNDO takes back whatever went wrong.", opens = KinPart.Kind.Detail },
            new Step { title = "PAINT IT", text = "Open PAINT on the left. Choose three colours, and a pattern for its skin.", does = "paint", tab = Tab.Paint },
            new Step { title = "TRY IT OUT", text = "Open TRY IT, and see how it walks, runs, dances and fights with the body you gave it.", does = "try", tab = Tab.Try },
            new Step { title = "A NAME, AND SAVE", text = "Write down on the right what they are called, and choose SAVE below. They belong to this game from then on.", does = "name" },
            new Step { title = "WHAT THEY ARE FOR", text = "You find all your species in the pause menu. Any of them can become a resident and live in this world, in every chapter. In Chapter IV Hak Chompjak asks you for five: then you uplift them, and they become your crew, your governors or empires of their own." }
        };

        void Teach(int step)
        {
            if (step < 0 || step >= Steps.Length) { lesson = -1; school.style.display = DisplayStyle.None; taught?.Invoke(); return; }
            lesson = step;
            var s = Steps[step];
            if (s.does != null && s.does != "try" && step > 0) work.did.Remove(s.does);
            school.style.display = DisplayStyle.Flex;
            lessonTitle.text = $"{s.title}   \u00b7   {step + 1} OF {Steps.Length}";
            lessonText.text = Mobile.On && s.tap != null ? s.tap : s.text;
            onwards.text = step == Steps.Length - 1 ? "DONE" : "NEXT";
            if (s.opens is KinPart.Kind k && (tab != Tab.Build || kind != k)) { kind = k; Turn(Tab.Build); }
            else if (s.tab == null && tab != Tab.Build && step < 9) Turn(Tab.Build);
        }

        /// <summary>On to the next as soon as it has been done, and nothing is in their hand any more.</summary>
        void School()
        {
            if (lesson < 0 || hold != Hold.None || !(Steps[lesson].does is string what) || !work.did.Contains(what)) return;
            if (what == "name" && (glass.focusController?.focusedElement != null || work.kin.name.Trim().Length < 2)) return;
            AudioDirector.Instance?.Play(Cue.Confirm);
            Teach(lesson + 1);
        }
    }
}
