using System;
using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The alignment chart, with the numbers of the browser game: from -100, an awakened villain, over 0 to +100, an enlightened hero.
    /// Everybody begins in the grey middle.
    /// </summary>
    public static class Morals
    {
        /// <summary>From here on somebody is a hero, or a villain on the other side; and from here on a companion has made up their mind.</summary>
        public const float Turned = 34f, Leaning = 15f;

        static readonly Color Grey = new Color(128f / 255f, 133f / 255f, 140f / 255f), Light = new Color(70f / 255f, 214f / 255f, 1f), Dark = new Color(232f / 255f, 58f / 255f, 48f / 255f);

        public static Alignment Of(float at) => at >= Turned ? Alignment.Hero : at <= -Turned ? Alignment.Villain : Alignment.Neutral;
        public static string Rank(float at) => Of(at) switch { Alignment.Hero => "ENLIGHTENED HERO", Alignment.Villain => "AWAKENED VILLAIN", _ => "NEUTRAL" };
        public static string Number(float at) => at > 0.5f ? $"+{at:0}" : at < -0.5f ? $"\u2212{-at:0}" : "0";

        /// <summary>Grey, with a hint of cyan or red that grows the further somebody goes.</summary>
        public static Color Colour(float at) => Mathf.Abs(at) < 0.5f ? Grey : Color.Lerp(Grey, at > 0f ? Light : Dark, 0.15f + Mathf.Min(1f, Mathf.Abs(at) / 100f) * 0.8f);

        /// <summary>How dark their clothes have become: not at all until -15, as dark as they get at -80.</summary>
        public static float Dusk(float at) => at > -Leaning ? 0f : Mathf.Min(1f, (-at - Leaning) / 65f);
    }

    /// <summary>What one companion has become beside a wanderer.</summary>
    [Serializable]
    public class Bond
    {
        public string id = "";
        /// <summary>Their own place on the chart.</summary>
        public float at;
        /// <summary>0 to 100.</summary>
        public float influence = 50f;
    }

    /// <summary>Where one wanderer stands, and their companions with them. Kept in the save, for each wanderer by themselves.</summary>
    [Serializable]
    public class Standing
    {
        public float at;
        /// <summary>Lights and teleporters they put up. Only the first ten are a good deed.</summary>
        public int lights;
        public List<Bond> bonds = new List<Bond>();

        public Alignment Side => Morals.Of(at);

        /// <summary>Null for somebody who never saw them do anything, good or bad.</summary>
        public Bond Known(string id) => bonds.Find(b => b.id == id);

        public Bond With(string id)
        {
            var bond = Known(id);
            if (bond == null) bonds.Add(bond = new Bond { id = id });
            return bond;
        }

        /// <summary>
        /// A good deed or an evil one, and what everybody who saw it makes of it. As in Knights of the Old Republic it depends on who they
        /// are: a hero approves of good deeds and a villain of evil ones. Whoever approves gains influence and moves towards the player's
        /// own side; whoever does not loses some and moves away from it. So a hero who does evil pushes a good companion down, and a
        /// villain who does good beside a good companion draws them down all the same, because they trust a villain. Whoever has not made
        /// up their mind drifts along with the deed.
        /// </summary>
        /// <returns>What to say about each of them, and whether it is good news.</returns>
        public List<(string text, bool good)> Deed(float points, IEnumerable<CompanionFile> witnesses)
        {
            var said = new List<(string, bool)>();
            at = Mathf.Clamp(at + points, -100f, 100f);
            float size = Mathf.Abs(points);
            foreach (var who in witnesses)
            {
                var bond = With(who.id);
                if (who.unread)
                {
                    // James tells you what you want to hear.
                    bond.influence = Mathf.Min(100f, bond.influence + size * 1.5f);
                    said.Add(($"{who.First} approves", true));
                    continue;
                }
                var before = Morals.Of(bond.at);
                int lean = bond.at >= Morals.Leaning ? 1 : bond.at <= -Morals.Leaning ? -1 : 0;
                if (lean == 0)
                {
                    bond.at = Mathf.Clamp(bond.at + points * 0.35f, -100f, 100f);
                    said.Add(($"{who.First} takes after you", points > 0f));
                }
                else
                {
                    bool approves = points > 0f == lean > 0;
                    // Somebody right in the middle counts as leaning the way of this deed.
                    float you = at != 0f ? Mathf.Sign(at) : Mathf.Sign(points);
                    bond.influence = Mathf.Clamp(bond.influence + (approves ? 2f : -2f) * size, 0f, 100f);
                    bond.at = Mathf.Clamp(bond.at + (approves ? you : -you) * size * 0.4f, -100f, 100f);
                    said.Add(($"{who.First} {(approves ? "approves  \u00b7  influence gained" : "disapproves  \u00b7  influence lost")}", approves));
                }
                var now = Morals.Of(bond.at);
                if (now != before) said.Add((now == Alignment.Neutral ? $"{who.name} is neutral again" : $"{who.name} is now an {(now == Alignment.Hero ? "Enlightened Hero" : "Awakened Villain")}", now != Alignment.Villain));
            }
            return said;
        }
    }
}
