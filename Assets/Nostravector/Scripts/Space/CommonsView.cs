using UnityEngine;

namespace Nostravector
{
    /// <summary>The House of Commons from inside, drawn by the trial (NightmareTrial.cs) and lit like a floor.</summary>
    public partial class CavernView
    {
        /// <summary>The doors, and the emblem over the chair. Null anywhere else.</summary>
        public Portal portal;

        void House(Pen made)
        {
            made.At(Cavern.Centre, 180f);
            NightmareSets.DrawHouse(made, Commons.Rows, Commons.Wider, false);
            // The lobby has walls and a ceiling here: soldiers come out of it, and the camera looks in from the side
            made.Paint(new Color(0.42f, 0.35f, 0.26f));
            foreach (float s in new[] { -1f, 1f }) made.Box(s * 4.5f, 3.2f, 20.9f, 0.3f, 6.6f, 5.6f);
            made.Paint(new Color(0.24f, 0.19f, 0.14f)).Box(0f, 6.6f, 20.9f, 9.3f, 0.3f, 5.6f);
            made.At(Vector3.zero);
            var o = new GameObject("Doors").transform;
            o.SetParent(root, false);
            o.localPosition = Cavern.Centre;
            o.localRotation = Quaternion.Euler(0f, 180f, 0f);
            portal = Portal.Begin(o);
        }
    }

    // How large it is, and what lights it.
    public partial class Cavern
    {
        /// <summary>The House of Commons, and whether its doors stand open.</summary>
        public readonly bool house;
        public bool ajar;
        /// <summary>Whoever is asked for now may go out into the lobby.</summary>
        public bool lobby;

        void Sits()
        {
            down = up = Commons.Doors;
            downWay = upWay = Vector3.forward;
            // The three wheels under the roof, the windows, the lobby, and the emblem over the chair
            foreach (float z in new[] { 10f, 2f, -6f }) glows.Add(new Glow { at = Centre + new Vector3(0f, 7.6f, z), colour = look.lamp, bright = 5.2f, reach = 22f });
            foreach (float s in new[] { -1f, 1f })
                foreach (float z in new[] { -12f, -4f, 4f, 12f }) glows.Add(new Glow { at = Centre + new Vector3(s * 10.4f, 6.4f, z), colour = new Color(0.62f, 0.78f, 1f), bright = 2.6f, reach = 13f });
            glows.Add(new Glow { at = Centre + new Vector3(0f, 5.6f, 14.2f), colour = look.vein, bright = 3.0f, reach = 12f });
            glows.Add(new Glow { at = new Vector3(0f, 2.8f, 38.4f), colour = look.lamp, bright = 3.4f, reach = 9f });
        }
    }
}
