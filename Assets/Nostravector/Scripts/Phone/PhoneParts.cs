using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>Something to press on the phone, with a finger, the mouse, the keyboard or a gamepad.</summary>
    public class PhoneKey : VisualElement
    {
        /// <summary>What finds it again after the page was built anew.</summary>
        public string key = "";
        /// <summary>The page was meant to be opened on this one.</summary>
        public bool first;
        public Action Chosen;

        public PhoneKey(string style, Action chosen = null, string key = "")
        {
            focusable = true;
            this.key = key;
            Chosen = chosen;
            AddToClassList("key");
            if (style.Length > 0) foreach (string s in style.Split(' ')) AddToClassList(s);
            RegisterCallback<ClickEvent>(e => { e.StopPropagation(); Press(); });
            RegisterCallback<NavigationSubmitEvent>(e => { e.StopPropagation(); Press(); });
        }

        public bool Dead { get => ClassListContains("is-dead"); set => EnableInClassList("is-dead", value); }

        void Press() { if (!Dead) Chosen?.Invoke(); }
    }

    /// <summary>The little pictures on the keys, drawn as lines so they are sharp on every screen. They take the colour of the text.</summary>
    public class Glyph : VisualElement
    {
        string shape;
        public string Shape { get => shape; set { if (shape == value) return; shape = value; MarkDirtyRepaint(); } }

        public Glyph(string shape, string style = "")
        {
            this.shape = shape;
            pickingMode = PickingMode.Ignore;
            AddToClassList("glyph");
            if (style.Length > 0) AddToClassList(style);
            generateVisualContent += Draw;
            RegisterCallback<CustomStyleResolvedEvent>(_ => MarkDirtyRepaint());
        }

        void Draw(MeshGenerationContext context)
        {
            float size = Mathf.Min(contentRect.width, contentRect.height) / 24f;
            if (float.IsNaN(size) || size <= 0f) return;
            var off = new Vector2(contentRect.width - size * 24f, contentRect.height - size * 24f) * 0.5f;
            var p = context.painter2D;
            var colour = resolvedStyle.color;
            p.strokeColor = p.fillColor = colour;
            p.lineWidth = 2f * size;
            p.lineCap = LineCap.Round;
            p.lineJoin = LineJoin.Round;

            Vector2 At(float x, float y) => off + new Vector2(x, y) * size;
            void Path(bool fill, bool close, params float[] xy)
            {
                p.BeginPath();
                p.MoveTo(At(xy[0], xy[1]));
                for (int i = 2; i < xy.Length; i += 2) p.LineTo(At(xy[i], xy[i + 1]));
                if (close) p.ClosePath();
                if (fill) p.Fill();
                p.Stroke();
            }
            void Ring(float x, float y, float r, bool fill)
            {
                p.BeginPath();
                p.Arc(At(x, y), r * size, 0f, 360f);
                p.ClosePath();
                if (fill) p.Fill(); else p.Stroke();
            }
            void Round(float x, float y, float w, float h, float r, bool fill)
            {
                p.BeginPath();
                p.MoveTo(At(x + r, y));
                p.LineTo(At(x + w - r, y)); p.ArcTo(At(x + w, y), At(x + w, y + r), r * size);
                p.LineTo(At(x + w, y + h - r)); p.ArcTo(At(x + w, y + h), At(x + w - r, y + h), r * size);
                p.LineTo(At(x + r, y + h)); p.ArcTo(At(x, y + h), At(x, y + h - r), r * size);
                p.LineTo(At(x, y + r)); p.ArcTo(At(x, y), At(x + r, y), r * size);
                p.ClosePath();
                if (fill) p.Fill(); else p.Stroke();
            }

            switch (shape)
            {
                case "back": Path(false, false, 14.5f, 5f, 7.5f, 12f, 14.5f, 19f); break;
                case "close": Path(false, false, 6f, 6f, 18f, 18f); Path(false, false, 18f, 6f, 6f, 18f); break;
                case "play": Path(true, true, 7.5f, 5f, 18.5f, 12f, 7.5f, 19f); break;
                case "tube":
                    Round(2f, 4.5f, 20f, 15f, 4.5f, true);
                    p.strokeColor = p.fillColor = new Color(1f, 1f, 1f, colour.a);
                    p.lineWidth = 1.2f * size;
                    Path(true, true, 10f, 8.6f, 15.6f, 12f, 10f, 15.4f);
                    break;
                case "bubble":
                    Round(2.5f, 4f, 19f, 13f, 4f, true);
                    Path(true, true, 6.5f, 15f, 6.5f, 20.5f, 12f, 16f);
                    break;
                case "camera": Round(2.5f, 6f, 13f, 12f, 2.5f, true); Path(true, true, 17f, 11f, 21.5f, 8f, 21.5f, 16f, 17f, 13f); break;
                case "book":
                    Path(false, true, 12f, 6.5f, 4f, 4.5f, 4f, 18f, 12f, 20f, 20f, 18f, 20f, 4.5f); Path(false, false, 12f, 6.5f, 12f, 20f);
                    p.lineWidth = 1.4f * size;
                    Path(false, false, 6.6f, 9f, 9.4f, 9.7f); Path(false, false, 6.6f, 12.5f, 9.4f, 13.2f); Path(false, false, 14.6f, 9.7f, 17.4f, 9f); Path(false, false, 14.6f, 13.2f, 17.4f, 12.5f);
                    break;
                case "pen": Path(true, true, 5f, 19f, 6f, 14.5f, 16f, 4.5f, 19.5f, 8f, 9.5f, 18f); break;
                case "lens": Round(2.5f, 6.5f, 19f, 13f, 2.5f, false); Path(true, true, 8.5f, 6f, 9.8f, 3.8f, 14.2f, 3.8f, 15.5f, 6f); Ring(12f, 13f, 3.6f, false); break;
                case "send": Path(true, true, 4f, 4.5f, 21f, 12f, 4f, 19.5f, 7f, 12f); break;
                case "up": Path(true, true, 8f, 11f, 12f, 3.5f, 14f, 5f, 13.2f, 9.5f, 19.5f, 9.5f, 18f, 19.5f, 8f, 19.5f); Path(false, false, 4.2f, 11f, 4.2f, 19.5f); break;
                case "down": Path(true, true, 8f, 13f, 12f, 20.5f, 14f, 19f, 13.2f, 14.5f, 19.5f, 14.5f, 18f, 4.5f, 8f, 4.5f); Path(false, false, 4.2f, 13f, 4.2f, 4.5f); break;
                case "again":
                    p.BeginPath(); p.Arc(At(12f, 12.5f), 7.5f * size, -50f, 230f); p.Stroke();
                    Path(true, true, 17f, 2.8f, 17.8f, 8.2f, 12.6f, 7f);
                    break;
                case "next": Path(true, true, 5.5f, 5f, 14.5f, 12f, 5.5f, 19f); Path(false, false, 18f, 5f, 18f, 19f); break;
                case "person": Ring(12f, 8f, 4.2f, true); p.BeginPath(); p.MoveTo(At(4f, 20.5f)); p.BezierCurveTo(At(4.5f, 11.5f), At(19.5f, 11.5f), At(20f, 20.5f)); p.ClosePath(); p.Fill(); break;
                case "house": Path(true, true, 3.5f, 11.5f, 12f, 4f, 20.5f, 11.5f, 18f, 11.5f, 18f, 20f, 6f, 20f, 6f, 11.5f); break;
                case "away": Path(false, false, 5f, 7f, 19f, 7f); Path(false, true, 7f, 7f, 8f, 20f, 16f, 20f, 17f, 7f); Path(false, false, 10f, 4f, 14f, 4f); break;
                case "mast":
                    Path(false, false, 12f, 10f, 12f, 21f); Path(false, false, 8.5f, 21f, 15.5f, 21f); Ring(12f, 8f, 1.8f, true);
                    p.BeginPath(); p.Arc(At(12f, 8f), 5f * size, -45f, 45f); p.Stroke(); p.BeginPath(); p.Arc(At(12f, 8f), 5f * size, 135f, 225f); p.Stroke();
                    p.BeginPath(); p.Arc(At(12f, 8f), 8.6f * size, -40f, 40f); p.Stroke(); p.BeginPath(); p.Arc(At(12f, 8f), 8.6f * size, 140f, 220f); p.Stroke();
                    break;
                case "coin": Ring(12f, 12f, 9f, false); Path(false, false, 9.2f, 15.6f, 9.2f, 8.4f, 14.8f, 15.6f, 14.8f, 8.4f); break;
                case "phone": Round(6.5f, 2.5f, 11f, 19f, 2.5f, false); Path(false, false, 10.8f, 18.3f, 13.2f, 18.3f); break;
                case "penguin":
                    // The prize: a small bird on a stand.
                    p.BeginPath(); p.MoveTo(At(12f, 2f)); p.BezierCurveTo(At(18f, 3f), At(17.5f, 14f), At(16f, 18f)); p.LineTo(At(8f, 18f)); p.BezierCurveTo(At(6.5f, 14f), At(6f, 3f), At(12f, 2f)); p.ClosePath(); p.Fill();
                    Path(false, false, 6f, 21.5f, 18f, 21.5f); Path(false, false, 6.8f, 9f, 4.6f, 13.5f); Path(false, false, 17.2f, 9f, 19.4f, 13.5f);
                    p.strokeColor = p.fillColor = new Color(0.02f, 0.03f, 0.05f, 0.75f * colour.a);
                    Ring(10.2f, 6f, 0.9f, true); Ring(13.8f, 6f, 0.9f, true);
                    p.lineWidth = 0.6f * size;
                    Path(true, true, 11f, 7.8f, 13f, 7.8f, 12f, 9.6f);
                    p.BeginPath(); p.MoveTo(At(12f, 11.2f)); p.BezierCurveTo(At(15.6f, 11.6f), At(14.8f, 16f), At(14f, 17.6f)); p.LineTo(At(10f, 17.6f)); p.BezierCurveTo(At(9.2f, 16f), At(8.4f, 11.6f), At(12f, 11.2f)); p.ClosePath(); p.Fill();
                    break;
                case "plus": Path(false, false, 5f, 12f, 19f, 12f); Path(false, false, 12f, 5f, 12f, 19f); break;
                case "minus": Path(false, false, 5f, 12f, 19f, 12f); break;
                case "spiral":
                    // Two arms round a bright heart.
                    Ring(12f, 12f, 1.8f, true);
                    foreach (float side in new[] { 1f, -1f })
                    {
                        p.BeginPath();
                        for (int i = 0; i <= 14; i++)
                        {
                            float a = i * 0.27f, r = 3.4f + i * 0.5f;
                            var at = At(12f + side * Mathf.Cos(a) * r, 12f + side * Mathf.Sin(a) * r * 0.86f);
                            if (i == 0) p.MoveTo(at); else p.LineTo(at);
                        }
                        p.Stroke();
                    }
                    break;
                case "battery":
                    p.lineWidth = 1.5f * size;
                    Round(1.5f, 7f, 18.5f, 10f, 2.5f, false); Path(false, false, 22.3f, 10.5f, 22.3f, 13.5f); Round(4f, 9.4f, 10f, 5.2f, 1f, true);
                    break;
            }
        }
    }

    /// <summary>A round picture of somebody, or with their first letter.</summary>
    public class Avatar : VisualElement
    {
        public Avatar(string name, Color colour, string size = "", string glyph = null, Texture2D face = null)
        {
            pickingMode = PickingMode.Ignore;
            AddToClassList("avatar");
            if (size.Length > 0) AddToClassList(size);
            Paint(colour);
            if (face != null) { style.backgroundImage = Background.FromTexture2D(face); return; }
            if (glyph != null) { Add(new Glyph(glyph, "avatar__glyph")); return; }
            string letter = "?";
            foreach (char c in name) if (char.IsLetterOrDigit(c)) { letter = char.ToUpperInvariant(c).ToString(); break; }
            var label = new Label(letter) { pickingMode = PickingMode.Ignore };
            label.AddToClassList("avatar__letter");
            Add(label);
        }

        void Paint(Color colour)
        {
            style.backgroundColor = Color.Lerp(colour, Palette.Void, 0.52f);
            style.color = Color.Lerp(colour, Color.white, 0.55f);
            Color rim = colour;
            rim.a = 0.75f;
            style.borderTopColor = style.borderBottomColor = style.borderLeftColor = style.borderRightColor = rim;
        }
    }
}
