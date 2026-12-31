using System;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// What the Catharsis grow in the pods of their outpost on Xonexi: thralls, veined with crimson and blind to fear. They are built like what lives in Olympus
    /// Mons and move like it, in colours of their own. The strongest on each floor keeps the way on.
    /// </summary>
    public partial class MarsBeasts
    {
        static Sort[] thralls_;
        /// <summary>Made when they are first asked for: what they are made from is in the other file.</summary>
        static Sort[] Thralls => thralls_ ??= new[]
        {
            Grown(Hound, "thrall.runner", "Catharsis runner", 0xFF4A34), Grown(Stalker, "thrall.stalker", "Catharsis stalker", 0xFF5A46), Grown(Brute, "thrall.brute", "Catharsis hulk", 0xFF3A24),
            Grown(Crawler, "thrall.crawler", "Catharsis coil", 0xFF6A3A), Grown(Wing, "thrall.wing", "Catharsis shrike", 0xFF5AA0)
        };
        static Sort Runner => Thralls[0];
        static Sort Hulk => Thralls[2];
        static Sort Coil => Thralls[3];

        static Sort Grown(Sort from, string id, string name, int ember)
        {
            var k = from.kind;
            return new Sort
            {
                like = from, name = name, health = from.health, harm = from.harm, run = from.run, reach = from.reach, gathers = from.gathers, rests = from.rests, leap = from.leap, thick = from.thick, chest = from.chest, flies = from.flies, stamps = from.stamps, worth = from.worth, ember = Hex(ember),
                kind = new Kind { id = id, name = name, moves = k.moves, walk = k.walk, run = k.run, room = k.room, leg = k.leg, high = k.high, varies = k.varies, lives = _ => 0f, draw = plain => Veined(k.draw(plain)) }
            };
        }

        /// <summary>The same body in black and crimson: the dark of it stays dark, and what was bright runs red.</summary>
        static Flesh Veined(Flesh body)
        {
            Color black = Hex(0x1C0A10), skin = Hex(0x5E1622), raw = Hex(0xC23A34);
            for (int i = 0; i < body.colours.Count; i++)
            {
                var c = body.colours[i];
                float light = (c.r * 0.3f + c.g * 0.59f + c.b * 0.11f) / 255f, vein = Mathf.PerlinNoise(body.points[i].z * 6.1f + 3f, body.points[i].y * 7.3f + body.points[i].x * 2.7f);
                var to = Color.Lerp(Color.Lerp(black, skin, Mathf.Clamp01(light * 2.6f)), raw, Mathf.Clamp01((vein - 0.56f) * 5f) * 0.8f);
                body.colours[i] = new Color32((byte)(to.r * 255f), (byte)(to.g * 255f), (byte)(to.b * 255f), c.a);
            }
            return body;
        }

        /// <summary>Some in every room but the first, and the keeper of the floor before the way on.</summary>
        void Hatch(bool warden)
        {
            int depth = Outpost.Depth(cave.floor);
            foreach (var r in cave.rooms)
            {
                if (r == cave.path[0]) continue;
                if (r == cave.path[cave.path.Count - 1]) { if (warden) Add(depth % 3 == 2 ? Coil : Hulk, r.Middle, true); continue; }
                var s = Of(cave.look.lives[luck.Next(cave.look.lives.Length)]);
                int many = s.Is(Hound) ? 2 + luck.Next(2) + (depth > 5 ? 1 : 0) : s.Is(Wing) ? 2 : s.Is(Stalker) && depth > 4 ? 2 : 1;
                if (r.far == 1) many = Mathf.Min(many, 2);
                for (int i = 0; i < many; i++) Add(s, cave.Inside(r.Middle + Quaternion.Euler(0f, i * 137f, 0f) * new Vector3(0f, 0f, 3.6f), s.thick), false);
            }
        }
    }
}
