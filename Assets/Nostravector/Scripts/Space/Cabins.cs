using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The bases of the player's residents in a station: six cabins at the foot of the stairs, each with a name over the door and a lamp
    /// that says whether somebody is in. Whoever comes later has a bunk in the wheel, and stands about on the terrace.
    /// </summary>
    public partial class SpaceDirector
    {
        const float CabinWide = 6.2f, CabinDeep = 5.4f, CabinHigh = 3.5f;
        /// <summary>The middle of a cabin's floor. Its door is towards the pads.</summary>
        static Vector3 CabinAt(int i) => new Vector3((i % 2 == 0 ? -1f : 1f) * (21f + i / 2 * 7.1f), 0f, -18.6f);

        List<(Resident who, Vector2 spot, bool there)> tenants = new List<(Resident, Vector2, bool)>();
        float tenantsAt = -99f;
        Transform cabins;
        string cabinSigns;

        /// <summary>Whoever has their base in this station.</summary>
        List<(Resident who, Vector2 spot, bool there)> Tenants
        {
            get
            {
                if (Time.time - tenantsAt < 5f) return tenants;
                tenantsAt = Time.time;
                tenants = lives.Based(heavens.station, DateTime.UtcNow).Select((t, i) => (t.who, i < ResidentLives.Cabins ? Flat(CabinAt(i)) + new Vector2(1.4f, 5.4f) : new Vector2(Residents.Hash(t.who.id + "|bunk") * 50f - 25f, -41f), t.there)).ToList();
                Signs();
                return tenants;
            }
        }

        /// <summary>Puts the cabins up, and again whenever somebody has moved in, come or gone.</summary>
        void Signs()
        {
            if (inside == null) return;
            string now = string.Join("|", tenants.Take(ResidentLives.Cabins).Select(t => t.who.look.callsign + t.there));
            if (cabins != null && now == cabinSigns) return;
            cabinSigns = now;
            if (cabins != null) Destroy(cabins.gameObject);
            cabins = new GameObject("Cabins").transform;
            cabins.SetParent(inside, false);
            var s = heavens.station;
            bool lair_ = s.kind == SpaceStation.Kind.Den;
            var pen = new Pen().Seed(s.seed + 9);
            for (int i = 0; i < ResidentLives.Cabins; i++)
            {
                bool taken = i < tenants.Count;
                var who = taken ? tenants[i].who : null;
                Cabin(pen, CabinAt(i), who, taken && tenants[i].there, lair_ ? Items.Hex(0x7A6656) : Color.Lerp(Items.Hex(0xCDD3DB), s.light, 0.06f), s.light);
            }
            Shown.Under(cabins, pen, "Cabins", false);
        }

        void Cabin(Pen pen, Vector3 at, Resident who, bool home, Color wall, Color light)
        {
            Color dark = Items.Hex(0x343A45), own_ = light;
            if (who != null)
            {
                var coats = catalog[who.look.species].armour;
                own_ = coats != null && coats.Length > 0 ? coats[Mathf.Clamp(who.look.armour, 0, coats.Length - 1)] : Residents.Colour(who.alignment);
            }
            float w = CabinWide, d = CabinDeep, h = CabinHigh, front = d * 0.5f;
            pen.At(at);
            pen.Paint(dark).Box(0f, 0.12f, 0f, w + 0.3f, 0.24f, d + 0.3f);
            pen.Paint(wall).Box(0f, 0.2f + h * 0.5f, 0f, w, h, d, 0.96f);
            // Ribs at the corners, and a band in their own colour all round
            foreach (int x in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 }) pen.Paint(dark).Box(x * (w * 0.5f - 0.18f), 0.2f + h * 0.5f, z * (front - 0.18f), 0.5f, h + 0.1f, 0.5f, 0.96f);
            pen.Paint(who != null ? own_ : Pen.Shade(wall, 0.7f)).Box(0f, 2.62f, 0f, w + 0.05f, 0.26f, d + 0.05f, 0.99f);
            pen.Paint(dark).Box(0f, h + 0.28f, 0f, w * 0.9f, 0.2f, d * 0.9f).Box(-w * 0.26f, h + 0.62f, -0.6f, 1.6f, 0.6f, 1.4f, 0.9f).Tube(new Vector3(w * 0.28f, h + 0.3f, -0.9f), new Vector3(w * 0.28f, h + 1.0f, -0.9f), 0.32f, 0.26f, 10);
            // The door, and the lamp beside it
            pen.Paint(dark).Box(1.4f, 1.25f, front, 1.6f, 2.2f, 0.22f).Paint(Pen.Shade(wall, 0.55f)).Box(1.05f, 1.22f, front + 0.08f, 0.62f, 2.0f, 0.12f).Box(1.75f, 1.22f, front + 0.08f, 0.62f, 2.0f, 0.12f);
            pen.Shine(who == null ? Items.Hex(0x6E7688) : home ? Items.Hex(0x6CFF9A) : Items.Hex(0xFF7A4A)).Box(2.45f, 1.55f, front + 0.08f, 0.2f, 0.34f, 0.08f);
            // A window: light behind it when they are in
            pen.Paint(dark).Box(-1.2f, 1.55f, front, 2.5f, 1.15f, 0.2f);
            if (home) pen.Shine(Items.Hex(0xFFD9A0)).Box(-1.2f, 1.55f, front + 0.08f, 2.25f, 0.92f, 0.08f);
            else pen.Paint(Items.Hex(0x1A2130)).Box(-1.2f, 1.55f, front + 0.08f, 2.25f, 0.92f, 0.08f);
            // Whose it is
            string name = who == null ? "FREE" : who.look.callsign.Length > 14 ? who.look.callsign.Substring(0, 14).TrimEnd() : who.look.callsign;
            pen.Paint(Pen.Shade(dark, 0.7f)).Box(0f, 3.16f, front, w * 0.86f, 0.62f, 0.26f);
            var frame = pen.Frame;
            pen.Within(new Vector3(0f, 3.16f, front + 0.16f), 180f).Shine(who == null ? Items.Hex(0x6E7688) : Items.Hex(0xFFF2D8)).Write(name, Vector3.zero, Mathf.Min(0.42f, 5.4f / Mathf.Max(4, name.Length)));
            pen.Frame = frame;
            if (who == null) return;
            // What they have left outside
            float own1 = Residents.Hash(who.id + "|porch");
            if (own1 < 0.4f) pen.Paint(Items.Hex(0x7A5A3A)).Tube(new Vector3(-2.5f, 0f, front + 0.9f), new Vector3(-2.5f, 0.6f, front + 0.9f), 0.32f, 0.42f, 10).Paint(Items.Hex(0x4E8A44)).Boulder(new Vector3(-2.5f, 1.0f, front + 0.9f), new Vector3(1.1f, 1.0f, 1.1f), 0.3f);
            else if (own1 < 0.7f) pen.Paint(Items.Hex(0xB8763A)).Box(-2.4f, 0.4f, front + 0.9f, 0.9f, 0.8f, 0.8f, 0.96f).Paint(dark).Box(-2.3f, 0.98f, front + 0.9f, 0.6f, 0.36f, 0.55f, 0.96f);
            else pen.Paint(own_).Tube(new Vector3(-2.6f, 0f, front + 0.4f), new Vector3(-2.6f, 2.0f, front + 0.4f), 0.05f, 0.05f, 6).Box(-2.15f, 1.65f, front + 0.4f, 0.9f, 0.6f, 0.04f);
        }

        /// <summary>Round the cabins, for everybody.</summary>
        static Vector3 AroundCabins(Vector3 p, float wide)
        {
            for (int i = 0; i < ResidentLives.Cabins; i++)
            {
                var c = CabinAt(i);
                float x = p.x - c.x, z = p.z - c.z, w = CabinWide * 0.5f + wide, d = CabinDeep * 0.5f + wide;
                if (Mathf.Abs(x) >= w || Mathf.Abs(z) >= d) continue;
                if (w - Mathf.Abs(x) < d - Mathf.Abs(z)) p.x = c.x + Mathf.Sign(x) * w; else p.z = c.z + Mathf.Sign(z) * d;
            }
            return p;
        }

        /// <summary>Somebody knocks.</summary>
        void Knock(Resident who, bool home)
        {
            Sound(thud, 0.3f, 1.8f);
            string name = Speech.Name(who.look.callsign);
            if (home && crowd.Around.Find(a => a.who == who) is ResidentAgent a) { crowd.Say(a, own.Of("up", heavens.station.name, who, a.mind)); return; }
            ui.Speak("", home ? $"{name} is about somewhere." : $"Nobody answers. {name} is {Lower(lives.Words(who, DateTime.UtcNow))}.");
        }
        static string Lower(string s) => s.Length > 0 ? char.ToLowerInvariant(s[0]) + s.Substring(1) : s;
    }
}
