using UnityEngine;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>
    /// The chart of the browser game: an upright bar from cyan through grey to red, filled from its middle to wherever somebody stands,
    /// with a mark there. For somebody nobody can read the mark waits in the middle with a question mark on it.
    /// </summary>
    public class AlignmentChart : VisualElement
    {
        static readonly Color[] Bar = { Items.Hex(0x56D4EE), Items.Hex(0x6F8C96), Items.Hex(0x7F8389), Items.Hex(0x957270), Items.Hex(0xE0473F) };
        static readonly float[] Stops = { 0f, 0.18f, 0.5f, 0.82f, 1f };
        static readonly Color Rim = Items.Hex(0x0B0F15), Unread = Items.Hex(0x7D8288);

        readonly Label question = new Label("?") { pickingMode = PickingMode.Ignore };
        readonly float wide, mark;
        float at, shown;
        bool unread;

        /// <param name="wide">How wide the bar is, and how wide the mark on it.</param>
        public AlignmentChart(float wide, float mark)
        {
            this.wide = wide; this.mark = mark;
            pickingMode = PickingMode.Ignore;
            style.width = mark + 8f;
            question.AddToClassList("align__question");
            question.style.fontSize = mark * 0.62f;
            question.style.left = 0f;
            question.style.right = 0f;
            question.style.height = mark;
            Add(question);
            generateVisualContent += Draw;
        }

        /// <param name="glide">The mark moves there instead of jumping.</param>
        public void Show(float at, bool unread, bool glide = false)
        {
            this.at = unread ? 0f : at;
            this.unread = unread;
            question.style.display = unread ? DisplayStyle.Flex : DisplayStyle.None;
            if (!glide) shown = this.at;
            MarkDirtyRepaint();
        }

        public void Tick(float dt)
        {
            if (Mathf.Approximately(shown, at)) return;
            shown = Mathf.Abs(shown - at) < 0.2f ? at : Mathf.Lerp(shown, at, 1f - Mathf.Exp(-dt * 7f));
            MarkDirtyRepaint();
        }

        void Draw(MeshGenerationContext context)
        {
            float high = contentRect.height, x = contentRect.width * 0.5f, end = mark * 0.5f + 2f;
            if (float.IsNaN(high) || high < mark * 2f) return;
            float Y(float value) => Mathf.Lerp(high - end, end, (value + 100f) / 200f);
            var p = context.painter2D;

            // One short stroke for every bit of the bar, each in its own colour.
            const int Bits = 48;
            float top = end, tall = high - end * 2f;
            void Cap(float y, Color colour) { p.fillColor = colour; p.BeginPath(); p.Arc(new Vector2(x, y), wide * 0.5f, 0f, 360f); p.Fill(); }
            Cap(top, Bar[0]);
            Cap(top + tall, Bar[4]);
            for (int i = 0; i < Bits; i++)
            {
                float from = i / (float)Bits, to = (i + 1) / (float)Bits;
                Box(p, x, top + from * tall, top + to * tall + 0.6f, wide, Shade((from + to) * 0.5f));
            }
            var colour = unread ? Unread : Morals.Colour(shown);
            var fill = colour;
            fill.a = 0.62f;
            float middle = Y(0f), spot = Y(shown);
            if (Mathf.Abs(spot - middle) > 0.5f) Box(p, x, Mathf.Min(middle, spot), Mathf.Max(middle, spot), wide, fill);
            Box(p, x, middle - 0.75f, middle + 0.75f, wide + 8f, new Color(1f, 1f, 1f, 0.45f));

            var halo = colour;
            halo.a = 0.22f;
            Dot(p, new Vector2(x, spot), mark * 0.5f + 4f, halo);
            Dot(p, new Vector2(x, spot), mark * 0.5f, Rim);
            Dot(p, new Vector2(x, spot), mark * 0.5f - 2f, colour);
            question.style.top = spot - mark * 0.5f;
        }

        static Color Shade(float t)
        {
            for (int i = 1; i < Stops.Length; i++) if (t <= Stops[i]) return Color.Lerp(Bar[i - 1], Bar[i], Mathf.InverseLerp(Stops[i - 1], Stops[i], t));
            return Bar[4];
        }

        static void Box(Painter2D p, float x, float top, float bottom, float wide, Color colour)
        {
            p.fillColor = colour;
            p.BeginPath();
            p.MoveTo(new Vector2(x - wide * 0.5f, top)); p.LineTo(new Vector2(x + wide * 0.5f, top));
            p.LineTo(new Vector2(x + wide * 0.5f, bottom)); p.LineTo(new Vector2(x - wide * 0.5f, bottom));
            p.ClosePath();
            p.Fill();
        }

        static void Dot(Painter2D p, Vector2 at, float radius, Color colour)
        {
            p.fillColor = colour;
            p.BeginPath();
            p.Arc(at, radius, 0f, 360f);
            p.Fill();
        }
    }
}
