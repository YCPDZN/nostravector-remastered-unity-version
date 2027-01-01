using System;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Where a cell of a sloping roof sits in its row. Rows of the same roof rise from both eaves to one ridge, so nobody has to choose
    /// between lower halves, upper halves and ridges: they all work it out from who lies next to them. SiteView fills it in.
    /// </summary>
    public struct Pitch
    {
        /// <summary>Metres it rises for each metre towards the ridge, and how far above its storey it starts.</summary>
        public const float Rise = 0.75f, Foot = -0.06f;
        /// <summary>How far it hangs over at the eaves and at the gables.</summary>
        public const float Eaves = 0.5f, Verge = 0.35f;
        const float Half = Pieces.Cell * 0.5f;

        /// <summary>Its place in the row, from 0, and how long the row is.</summary>
        public int at, of;
        /// <summary>Nothing lies beyond it on that side, so it hangs over: at its own lower and upper end, left and right.</summary>
        public bool openLow, openHigh, openLeft, openRight;
        /// <summary>The roof ends on that side, or goes on in another shape: a gable closes it.</summary>
        public bool gableLeft, gableRight;
        /// <summary>For a chimney: how high it goes. For a lamp: how much further up its ceiling is than a flat one.</summary>
        public float top;

        public float Length => Mathf.Max(of, 1) * Pieces.Cell;
        public float Ridge => Foot + Rise * Length * 0.5f;
        /// <summary>The surface above its storey, so many metres along the row.</summary>
        public float High(float along) => Foot + Rise * Mathf.Min(along, Length - along);
        /// <summary>Metres along the row, from the middle of the cell.</summary>
        public float Along(float z) => at * Pieces.Cell + Half + z;

        public static Pitch Alone => new Pitch { of = 1, openLow = true, openHigh = true, openLeft = true, openRight = true, gableLeft = true, gableRight = true };

        /// <param name="roof">The sloping piece of a cell, or null.</param>
        /// <param name="flat">Whether a floor or a flat roof lies there.</param>
        public static Pitch Of(Placed p, int x, int z, Func<int, int, Placed> roof, Func<int, int, bool> flat)
        {
            bool turned = (Pieces.Quarter(p.turn) & 1) == 1;
            // The same way as the pen turns: along the slope, and to the right of it.
            var (ux, uz) = turned ? (1, 0) : (0, 1);
            var (rx, rz) = turned ? (0, -1) : (1, 0);
            bool Same(Placed o) => o != null && o.kind == p.kind && (Pieces.Quarter(o.turn) & 1) == 1 == turned;
            (int at, int of) Row(int cx, int cz)
            {
                int down = 0, up = 0;
                while (down < 40 && Same(roof(cx - ux * (down + 1), cz - uz * (down + 1)))) down++;
                while (up < 40 && Same(roof(cx + ux * (up + 1), cz + uz * (up + 1)))) up++;
                return (down, down + up + 1);
            }
            var mine = Row(x, z);
            bool Empty(int cx, int cz) => roof(cx, cz) == null && !flat(cx, cz);
            bool Ends(int cx, int cz) => !Same(roof(cx, cz)) || Row(cx, cz) != mine;
            return new Pitch
            {
                at = mine.at, of = mine.of,
                openLow = mine.at == 0 && Empty(x - ux, z - uz), openHigh = mine.at == mine.of - 1 && Empty(x + ux, z + uz),
                openLeft = Empty(x - rx, z - rz), openRight = Empty(x + rx, z + rz),
                gableLeft = Ends(x - rx, z - rz), gableRight = Ends(x + rx, z + rz)
            };
        }

        /// <summary>The cell's slopes from eaves to ridge, each from one z to another with what is under it on both ends. One, or two with the ridge between them.</summary>
        public void Slopes(Action<float, float> each)
        {
            float middle = Length * 0.5f - at * Pieces.Cell - Half;
            if (middle > -Half + 0.01f && middle < Half - 0.01f) { each(-Half, middle); each(Half, middle); }
            else if (middle >= Half - 0.01f) each(-Half, Half);
            else each(Half, -Half);
        }

        public void Blocks(Action<float, float, float, float, float, float, int> add)
        {
            var me = this;
            Slopes((low, high) =>
            {
                float y0 = me.High(me.Along(low)), y1 = me.High(me.Along(high)), z0 = Mathf.Min(low, high), z1 = Mathf.Max(low, high);
                add(-Half, Half, y0, y1, z0, z1, low < high ? 1 : 3);
                // What is under the tiles counts as roof: nobody hides up there, and the camera stays in the room.
                add(-Half, Half, -0.2f, y0 + 0.01f, z0, z1, 0);
            });
        }
    }
}
