using System;
using System.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The way to a place on a world, for somebody in flight. A place on the far side does not hide behind its world: its mark goes round it ahead of
    /// the ship. And from anywhere over that world she finds her own way there and comes down before it.
    /// </summary>
    public partial class SpaceDirector
    {
        /// <summary>A place on this side of its world, the way round to it, or the world itself while that is far off.</summary>
        void Leads(Action<double3, float, string, Color> mark, Heavens.Body b, Vector3 way, double3 at, string name, Color c)
        {
            var off = here - b.at;
            float far = (float)math.length(off);
            var over = (Vector3)(float3)(off / far);
            float across = Mathf.Acos(Mathf.Clamp(Vector3.Dot(over, way), -1f, 1f)), edge = Mathf.Acos(Mathf.Clamp01(b.radius / far));
            if (across < edge + 0.05f) { mark(at, 0f, name, c); return; }
            if (far > b.radius * 5f) { mark(b.at, b.radius, $"{name}  \u00b7  on {b.world.name}", c); return; }
            var next = Vector3.RotateTowards(over, way, Mathf.Min(across, edge * 0.8f + 0.22f), 0f).normalized;
            mark(b.at + (double3)(float3)next * (double)(b.radius * 1.07f), 0f, $"{name}  \u00b7  round the other side of {b.world.name}", c);
        }

        /// <summary>What brings them to a world: the place, what the offer says, and how she comes down there.</summary>
        (Vector3 way, string offer, Func<IEnumerator> lands)? Quest_(Heavens.Body near)
        {
            if (near == null) return null;
            if (near.pictured)
            {
                if (!(InSol("earth") == near)) return null;
                if (ToJames) return (Known_[1].way, "Fly to the research station  \u00b7  James Brown", () => Land(true));
                if (WithJosiah) return (Known_[0].way, "Fly to New London  \u00b7  Josiah Williams II", () => Land(false));
                if (ToAdNostra) return (BeforeThem, ToDaniel ? "Fly to the farmhouse  \u00b7  Daniel Brown" : "Fly to Ad-Nostra  \u00b7  MC Irie", () => Comes_down(near, BeforeThem));
                if (Awake4 && save.station.ToAncin) return (Known_[0].way, "Fly to New London  \u00b7  Darius Ancin", () => Land(false));
                return null;
            }
            if (ToSilas && near == Hollow) return (Caloris.Way, "Fly to the old bunker  \u00b7  Silas Brennan", () => Touch(near, Caloris.At(Caloris.Pad)));
            if (ToHold && near.world.id == Gaol.World && Array.Find(Metropolis.All, m => m.id == Gaol.City) is Metropolis city_) return (city_.way, $"Fly to {city_.name}", () => Touch(near, city_.At(city_.Pad)));
            if (ToPalace && near.world.id == Alphinos.World && Metropolis.On(Alphinos.World) is Metropolis his) return (his.way, "Fly to Alphinos  \u00b7  Hak Chompjak", () => Touch(near, his.At(his.Pad)));
            if ((ToTamez || ToBed) && near == Tamez_) return (Tamez.Way, "Fly to Tyrotaronus\u2019s house", () => Touch(near, Tamez.At(Tamez.Pad)));
            if (Seeks && near == Mars) return (Olympus.Shelf, "Fly to Olympus Mons  \u00b7  Khazglar", () => Touch(near, Olympus.At(Olympus.Pad)));
            if (Next_ is Bastion next && next != Bastion.Janira && Stands(next) && World(next) == near) return (next.way, $"Fly to {(next == Bastion.Venus ? "the base of Nox Imperia" : next.name)}", () => Touch(near, next.At(Bastion.Pad)));
            if (ToEris && near == Eris) return (Erisconos.Way, "Fly to the Citadel el Erisconos  \u00b7  Nyrexia", () => Touch(near, Erisconos.At(Erisconos.Pad)));
            if (ToAudience && near == Janira) return (Karribassa.Way, "Fly to Karribassa  \u00b7  Hak Chompjak", () => Touch(near, Karribassa.At(Karribassa.Pad)));
            return null;
        }

        /// <summary>High over a world that the story leads to. Low down she lands where she is, as everywhere.</summary>
        bool Guided(Heavens.Body near, float room, ref string offer, ref Action does)
        {
            if (room < 190f || room > Mathf.Max(2500f, near == null ? 0f : near.radius) || pulsing || foes.Count > 0 || !(Quest_(near) is var (way, says, lands))) return false;
            offer = says;
            does = () => StartCoroutine(Swings(near, way, lands));
            return true;
        }

        /// <summary>Round the world on an arc, until she is over the place; then down.</summary>
        IEnumerator Swings(Heavens.Body b, Vector3 way, Func<IEnumerator> lands)
        {
            doing = Doing.Lands;
            pulsing = false;
            foreach (var h in burning) h.Hide();
            Sound(motor, 0.4f);
            var off = here - b.at;
            double high = math.length(off), low = b.radius + 520.0;
            var from = (Vector3)(float3)(off / high);
            float round = Vector3.Angle(from, way) * Mathf.Deg2Rad, lasts = Mathf.Clamp(round * b.radius / 900f, 0.8f, 6f);
            // Exactly opposite there is no nearest way, and any will do
            var axis = Vector3.Cross(from, way);
            axis = axis.sqrMagnitude > 1e-6f ? axis.normalized : Vector3.Cross(from, Mathf.Abs(from.y) < 0.9f ? Vector3.up : Vector3.right).normalized;
            var had = heading;
            for (float t = 0f; round > 0.02f && t < lasts; t += Time.deltaTime)
            {
                float u = Mathf.SmoothStep(0f, 1f, t / lasts);
                var over = Quaternion.AngleAxis(u * round * Mathf.Rad2Deg, axis) * from;
                here = b.at + (double3)(float3)over * (math.lerp(high, low, (double)u) + Math.Sin(u * Math.PI) * b.radius * 0.08);
                heading = Quaternion.Slerp(had, Quaternion.LookRotation(Vector3.Cross(axis, over), over), Mathf.Min(1f, t * 1.6f));
                ship.thrust = 1f;
                Settle();
                yield return null;
            }
            here = b.at + (double3)(float3)way * low;
            yield return lands();
        }
    }
}
