using Unity.Mathematics;
using UnityEngine;

namespace Nostravector
{
    /// <summary>From Chapter III on the ship can come down anywhere on Earth, and waits there (Space/HomeWorld.cs brings her). This is where she stands then.</summary>
    public partial class Escape
    {
        Moorage Berthed => Told.fled && save.space != null && save.space.berth != null && save.space.berth.set ? save.space.berth : null;
        double OffShip => Berthed is Moorage m ? Planet.Between(planet.DirectionAt(player.at), Terra.Direction(m.latitude, m.longitude)) : double.MaxValue;
        /// <summary>The ship that is nearest is the one out there, and neither the station nor the square has anything to do with it.</summary>
        bool Afield => Berthed != null && !South && !(Standing(london) && Off(london) < 900.0) && OffShip < Abroad;

        bool levelled;

        /// <summary>The most level place close to where she came down: the ground is finer here than it looks from up there.</summary>
        Vector3 BerthAfield
        {
            get
            {
                var m = Berthed;
                var middle = planet.Stand(m.latitude, m.longitude);
                if (levelled || !planet.Ready || OffShip > 900.0) return middle;
                levelled = true;
                var best = middle;
                float least = float.MaxValue;
                for (int r = 0; r < 12; r++)
                    for (int i = 0; i < (r == 0 ? 1 : 16); i++)
                    {
                        float a = i * 22.5f * Mathf.Deg2Rad, far = r * 13f;
                        var p = middle + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * far;
                        float h = planet.Height(p.x, p.z), rough = r * 0.45f;
                        p.y = h;
                        if (h < Planet.SeaLevel(p.x, p.z) + 0.6f) continue;
                        for (int k = 0; k < 8; k++)
                        {
                            float b = k * Mathf.PI * 0.25f;
                            var q = p + new Vector3(Mathf.Sin(b), 0f, Mathf.Cos(b)) * 9f;
                            q.y = planet.Height(q.x, q.z);
                            rough += Mathf.Abs(q.y - h);
                            if (town.Built(q)) rough += 40f;
                        }
                        if (town.Built(p)) rough += 40f;
                        if ((Flat(life.Around(p, 7f)) - Flat(p)).sqrMagnitude > 0.01f) rough += 5f;
                        if (rough < least) { least = rough; best = p; }
                    }
                (m.latitude, m.longitude) = planet.PlaceOf(best);
                return planet.Stand(m.latitude, m.longitude);
            }
        }

        /// <summary>They have come down somewhere. True once they stand beside her.</summary>
        bool StepsOut()
        {
            if (!Afield || !save.space.landed || playing != null || !planet.Ready) return false;
            save.space.landed = false;
            var m = Berthed;
            _ = BerthAfield;
            player.Put(Ramp, Alongside + 90f);
            Face?.Invoke(Alongside + 90f);
            Friend?.who.Put(On(Ramp + Quaternion.Euler(0f, Alongside, 0f) * new Vector3(1.5f, 0f, -1.6f)), Alongside + 90f);
            ui.Notice("THE EARTH", HomeWorld.Named(m.latitude, m.longitude).ToUpperInvariant(), 5f);
            Changed?.Invoke();
            return true;
        }
    }
}
