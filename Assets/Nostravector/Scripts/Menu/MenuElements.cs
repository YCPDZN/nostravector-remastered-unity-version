using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>A line the player can choose, by pointer, keyboard or gamepad.</summary>
    [UxmlElement]
    public partial class MenuItem : VisualElement
    {
        readonly Label text = new Label { pickingMode = PickingMode.Ignore };
        public event Action Chosen;

        [UxmlAttribute] public string label { get => text.text; set => text.text = value; }
        [UxmlAttribute] public string detail { get; set; } = "";

        public MenuItem()
        {
            focusable = true;
            Add(text);
            RegisterCallback<PointerEnterEvent>(_ => Focus());
            RegisterCallback<ClickEvent>(_ => Chosen?.Invoke());
            RegisterCallback<NavigationSubmitEvent>(e => { e.StopPropagation(); Chosen?.Invoke(); });
        }
    }

    /// <summary>The NV monogram as live vector strokes, so it can draw itself and stay sharp at any resolution.</summary>
    [UxmlElement]
    public partial class VectorEmblem : VisualElement
    {
        static readonly Vector2 Size = new Vector2(128f, 114f);
        static readonly Vector2[] Frame = { new(11.4f, 104.4f), new(32.3f, 12.3f), new(116f, 12.3f), new(95.3f, 104.4f), new(11.4f, 104.4f) };
        static readonly Vector2[] Monogram = { new(34f, 83.1f), new(40.6f, 35.5f), new(57.4f, 81f), new(85.3f, 35.8f) };
        static readonly Vector2[] Needle = { new(62.8f, 37.6f), new(57.7f, 77f) };

        float progress = 1f;
        [UxmlAttribute] public float Progress { get => progress; set { progress = Mathf.Clamp01(value); MarkDirtyRepaint(); } }

        public VectorEmblem() => generateVisualContent += Draw;

        void Draw(MeshGenerationContext context)
        {
            float scale = Mathf.Min(contentRect.width / Size.x, contentRect.height / Size.y);
            if (float.IsNaN(scale) || scale <= 0f) return;
            var p = context.painter2D;
            p.lineCap = LineCap.Butt;
            p.lineJoin = LineJoin.Miter;
            p.miterLimit = 12f;

            p.strokeColor = Color.Lerp(Palette.Slate, Palette.Silver, 0.78f);
            p.lineWidth = 2.6f * scale;
            Stroke(p, Frame, Mathf.Clamp01(progress / 0.6f), scale, true);

            p.strokeColor = Palette.Silver;
            p.lineWidth = 4f * scale;
            Stroke(p, Monogram, Mathf.Clamp01((progress - 0.35f) / 0.5f), scale, false);
            Stroke(p, Needle, Mathf.Clamp01((progress - 0.75f) / 0.25f), scale, false);
        }

        static void Stroke(Painter2D p, Vector2[] line, float amount, float scale, bool closed)
        {
            if (amount <= 0f) return;
            p.BeginPath();
            p.MoveTo(line[0] * scale);
            if (amount >= 1f)
            {
                int last = closed ? line.Length - 1 : line.Length;
                for (int i = 1; i < last; i++) p.LineTo(line[i] * scale);
                if (closed) p.ClosePath();
            }
            else
            {
                float total = 0f;
                for (int i = 1; i < line.Length; i++) total += Vector2.Distance(line[i - 1], line[i]);
                float left = total * amount;
                for (int i = 1; i < line.Length && left > 0f; i++)
                {
                    float length = Vector2.Distance(line[i - 1], line[i]);
                    p.LineTo(Vector2.Lerp(line[i - 1], line[i], Mathf.Min(1f, left / length)) * scale);
                    left -= length;
                }
            }
            p.Stroke();
        }
    }

    /// <summary>The emblem's frame in miniature. It slides to whatever is selected and fills when chosen.</summary>
    [UxmlElement]
    public partial class SelectionMarker : VisualElement
    {
        float fill, presence;
        public float Fill { get => fill; set { if (!Mathf.Approximately(fill, value)) { fill = value; MarkDirtyRepaint(); } } }
        public float Presence { get => presence; set { if (!Mathf.Approximately(presence, value)) { presence = value; MarkDirtyRepaint(); } } }

        public SelectionMarker() => generateVisualContent += Draw;

        void Draw(MeshGenerationContext context)
        {
            if (presence <= 0.01f) return;
            float h = contentRect.height * 0.74f, w = h * 0.91f, slant = h * 0.227f;
            var o = new Vector2((contentRect.width - w - slant) * 0.5f, (contentRect.height - h) * 0.5f);
            Vector2 a = o + new Vector2(slant, 0), b = o + new Vector2(slant + w, 0), c = o + new Vector2(w, h), d = o + new Vector2(0, h);
            var p = context.painter2D;

            if (fill > 0.01f)
            {
                var warm = Palette.Frost; warm.a = fill * presence;
                p.fillColor = warm;
                p.BeginPath();
                p.MoveTo(Vector2.Lerp(d, a, fill)); p.LineTo(Vector2.Lerp(c, b, fill)); p.LineTo(c); p.LineTo(d);
                p.ClosePath();
                p.Fill();
            }
            var line = Palette.Silver; line.a = presence;
            p.strokeColor = line;
            p.lineWidth = 1.7f;
            p.lineJoin = LineJoin.Miter;
            p.BeginPath();
            p.MoveTo(a); p.LineTo(b); p.LineTo(c); p.LineTo(d);
            p.ClosePath();
            p.Stroke();
        }
    }
}
