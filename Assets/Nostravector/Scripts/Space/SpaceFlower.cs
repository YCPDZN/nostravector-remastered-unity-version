using Unity.Mathematics;
using UnityEngine;

namespace Nostravector
{
    /// <summary>Archiostal and whoever flies there: when its Wards are shut, and what a shot at it does.</summary>
    public partial class SpaceDirector
    {
        bool foldTold;

        /// <summary>At war with whoever holds it, unless it has been taken.</summary>
        bool AtWarWithIt
        {
            get
            {
                if (!Diplomatic || diplomacy == null || heavens == null || !heavens.station.Flower) return false;
                return diplomacy.Refuses(heavens.system, System.Array.Find(heavens.system.worlds, w => w.id == Archiostal.Id)) != null;
            }
        }
        /// <summary>Nobody comes in while the Wards are shut, or while they are on their way.</summary>
        bool Barred => heavens.station.Flower && (Archiostal.Fold > 0.02f || Archiostal.Alarmed || AtWarWithIt);

        void WardsMove(float dt)
        {
            if (heavens == null || heavens.port == null || heavens.system.id != Archiostal.Under) return;
            var p = heavens.ports[0];
            double far = math.length(p.at - here);
            bool war = heavens.port == p && AtWarWithIt;
            Archiostal.Tick(war, far > 30000.0 || space.docked, dt);
            if (doing != Doing.Flies || far > 9000.0 || heavens.port != p) { if (far > 12000.0) foldTold = false; return; }
            if (war && !foldTold)
            {
                foldTold = true;
                ui.Notice("ARCHIOSTAL", "THE WARDS ARE SHUT", 5f, "They are at war with you, and nobody docks there now");
                Sound(thud, 0.5f, 0.5f);
            }
        }

        /// <summary>A bolt of ours that meets the station.</summary>
        bool MeetsStation(Bolt b, Vector3 way, float length)
        {
            var p = heavens.port;
            if (p == null || !p.station.Flower || b.theirs || math.length(p.at - b.at) > Archiostal.Reach + 200.0) return false;
            var from = Quaternion.Inverse(p.turn) * (Vector3)(float3)(b.at - p.at);
            var along = Quaternion.Inverse(p.turn) * way;
            for (float t = 0f; t <= length; t += 12f)
            {
                var q = from + along * t;
                if (!Archiostal.Pushes(ref q, 1f)) continue;
                blasts.Hit(b.at + (double3)(float3)(way * t), -way, new Color(0.65f, 0.9f, 1f));
                if (Archiostal.Alarm() && !AtWarWithIt)
                {
                    ui.Notice("ARCHIOSTAL IS UNDER ATTACK", "THE WARDS ARE CLOSING", 5f, "They open again when nobody shoots at them any more");
                    Sound(thud, 0.8f, 0.45f);
                }
                return true;
            }
            return false;
        }
    }
}
