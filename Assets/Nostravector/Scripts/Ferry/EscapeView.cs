using UnityEngine;
using UnityEngine.UIElements;

namespace Nostravector
{
    /// <summary>What the wanderer's own eyes add to the picture: red at the edges, darkness closing in, eyelids, and cards on black.</summary>
    public partial class FrontierView
    {
        VisualElement red, tunnel, lidTop, lidBottom, black, card;
        Label cardSmall, cardBig, cardNote;
        Texture2D rim, hole;

        void FindEyes()
        {
            if (red != null) return;
            rim = Rim(0.42f, 1.08f, 1.5f);
            hole = Rim(0.16f, 0.86f, 1.2f);
            VisualElement Cover(string style = null)
            {
                var e = new VisualElement { pickingMode = PickingMode.Ignore };
                e.AddToClassList("cover");
                if (style != null) e.AddToClassList(style);
                return e;
            }
            red = Cover(); tunnel = Cover();
            foreach (var (e, picture, tint) in new[] { (red, rim, new Color(0.24f, 0.004f, 0.010f)), (tunnel, hole, new Color(0.008f, 0.004f, 0.006f)) })
            {
                e.style.backgroundImage = new StyleBackground(picture);
                e.style.backgroundSize = new BackgroundSize(Length.Percent(100f), Length.Percent(100f));
                e.style.unityBackgroundImageTintColor = tint;
                e.style.opacity = 0f;
            }
            lidTop = Lid("lid--top"); lidBottom = Lid("lid--bottom");
            black = Cover(); black.style.backgroundColor = Color.black; black.style.opacity = 0f;
            card = Cover("ending");
            cardSmall = Line("ending__small"); cardBig = Line("ending__big"); cardNote = Line("ending__note");
            // Under the bars and the words, over the world.
            int at = screen.IndexOf(barTop);
            foreach (var e in new[] { red, tunnel, lidTop, lidBottom, black, card }) screen.Insert(at++, e);
            Lids = 0f;

            VisualElement Lid(string side)
            {
                var lid = new VisualElement { pickingMode = PickingMode.Ignore };
                lid.AddToClassList("lid"); lid.AddToClassList(side);
                var edge = new VisualElement { pickingMode = PickingMode.Ignore };
                edge.AddToClassList("lid__edge"); edge.AddToClassList(side == "lid--top" ? "lid__edge--top" : "lid__edge--bottom");
                lid.style.backgroundColor = Color.black;
                edge.style.backgroundColor = new Color(0f, 0f, 0f, 0.5f);
                lid.Add(edge);
                return lid;
            }
            Label Line(string style)
            {
                var label = new Label { pickingMode = PickingMode.Ignore };
                label.AddToClassList(style);
                card.Add(label);
                return label;
            }
        }

        /// <summary>Clear in the middle and solid at the edge.</summary>
        static Texture2D Rim(float from, float to, float power)
        {
            const int Wide = 96, High = 54;
            var t = new Texture2D(Wide, High, TextureFormat.RGBA32, false) { name = "Rim", wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave };
            var c = new Color32[Wide * High];
            for (int y = 0; y < High; y++)
                for (int x = 0; x < Wide; x++)
                {
                    float u = (x + 0.5f) / Wide * 2f - 1f, v = (y + 0.5f) / High * 2f - 1f;
                    float a = Mathf.Pow(Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(from, to, Mathf.Sqrt(u * u + v * v) * 0.86f)), power);
                    c[y * Wide + x] = new Color32(255, 255, 255, (byte)(a * 255f));
                }
            t.SetPixels32(c);
            t.Apply();
            return t;
        }

        public float Red { set { FindEyes(); red.style.opacity = Mathf.Clamp01(value); } }
        public float Tunnel { set { FindEyes(); tunnel.style.opacity = Mathf.Clamp01(value); } }
        public float Black { set { FindEyes(); black.style.opacity = Mathf.Clamp01(value); } }
        /// <summary>0 wide awake, 1 eyes closed.</summary>
        public float Lids
        {
            set
            {
                FindEyes();
                value = Mathf.Clamp01(value);
                lidTop.style.translate = new Translate(0f, Length.Percent(-106f + 106f * value));
                lidBottom.style.translate = new Translate(0f, Length.Percent(106f - 106f * value));
            }
        }

        /// <summary>Words in the middle of the picture. Null takes them away.</summary>
        public void Card(string small, string big = "", string note = "")
        {
            FindEyes();
            Show(card, small != null);
            if (small == null) return;
            cardSmall.text = small; cardBig.text = big; cardNote.text = note;
        }
    }
}
