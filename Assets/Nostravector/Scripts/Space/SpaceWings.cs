using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// The war as one meets it between the worlds of Sol: Terra Imperia's fighters come instead of pirates, and once Silas Brennan has given
    /// his word two ships of Nox Imperia, black with blue engines, drop out of nowhere to fight them. They need no orders, and they leave
    /// when it is over. They can be hit by nobody, so nobody has to look after them.
    /// </summary>
    public partial class SpaceDirector
    {
        class Wing { public ShipModel model; public double3 at; public Quaternion turn; public float speed, cool, warp = 1f, until; public Vector3 aside; public int burst; }
        readonly List<Wing> wings = new List<Wing>();
        float wingsIn = 2.4f, wingsLeave;
        bool warring;

        /// <summary>His fleets are still out there, and nobody else dares to be.</summary>
        bool Contested => save.station.AtWar && save.station.fractured && !save.station.hawthorneBeaten && heavens.system.id == "sol";

        /// <summary>Two or three of his, all around.</summary>
        void Raids_red()
        {
            int many = Mathf.Clamp(2 + (Random.value < 0.4f ? 1 : 0) + (space.kills > 25 ? 1 : 0), 2, 4);
            var his = Faction.Get(Faction.Imperia);
            var ahead = heading * Vector3.forward;
            for (int i = 0; i < many; i++)
            {
                var side = Quaternion.AngleAxis(i * 360f / many + Random.Range(-20f, 20f), ahead) * (heading * Vector3.up);
                var at = here + (double3)(float3)(ahead * Random.Range(900f, 1500f) + side * Random.Range(260f, 620f));
                Join(at, Quaternion.LookRotation((Vector3)(float3)(here - at)), false, false, Raiders.Navy(his, Random.Range(1, 99999)));
            }
            if (pulsing) { pulsing = false; speed = Mathf.Min(speed, Ship.speed); }
            Sound(warp, 0.7f, 0.6f);
            shake = 0.7f;
            warring = true;
            wingsIn = Random.Range(2.2f, 3.6f);
            ui.Notice("TERRA IMPERIA", $"{many} SHIPS", 4f, save.station.noxAllied ? "Hold them. Nox Imperia is on its way" : "They are looking for you");
            raidIn = Random.Range(150f, 280f);
        }

        /// <summary>Every frame in flight.</summary>
        void Wings(float dt)
        {
            if (foes.Count == 0 || doing != Doing.Flies)
            {
                warring = false;
                if (wings.Count > 0 && ((wingsLeave += dt) > 3.2f || doing != Doing.Flies)) Parts_wings();
            }
            else wingsLeave = 0f;
            if (warring && wings.Count == 0 && save.station.noxAllied && (wingsIn -= dt) <= 0f)
            {
                var theirs = Faction.Get(Faction.Nox);
                for (int i = 0; i < 2; i++)
                {
                    var at = here + (double3)(float3)(heading * new Vector3(i == 0 ? -150f : 170f, 46f - 30f * i, -260f));
                    var w = new Wing { model = ShipModel.Begin(transform, Raiders.Navy(theirs, 71 + i * 40), false), at = at, turn = heading, speed = 520f, cool = Time.time + 1.2f };
                    w.model.thrust = 1f;
                    wings.Add(w);
                    blasts.Glint(at, 260f, w.model.design.engine, 2f, 0.6f);
                }
                Sound(warp, 0.6f, 0.9f);
                ui.Notice("NOX IMPERIA", "TWO SHIPS WITH YOU", 3f, "");
                Say("NOX IMPERIA", Night_calls);
            }
            foreach (var w in wings) Escorts(w, dt);
        }
        static readonly string[] Night_calls = { "Blue on your left. Keep your nose on them.", "Silas sends his regards. So do our guns.", "We know how they fly. We taught half of them.", "Night Two, on your wing." };

        void Parts_wings()
        {
            foreach (var w in wings) { blasts.Glint(w.at, 160f, w.model.design.engine, 1.6f, 0.5f); Destroy(w.model.gameObject); }
            wings.Clear();
            wingsLeave = 0f;
        }

        void Escorts(Wing w, float dt)
        {
            Foe foe = null;
            float least = 1e9f;
            foreach (var f in foes) { float d = (float)math.length(f.at - w.at); if (f == target) d *= 1.6f; if (d < least) { least = d; foe = f; } }
            Vector3 way = w.turn * Vector3.forward, goal;
            var to = foe != null ? (Vector3)(float3)(foe.at - w.at) : Vector3.zero;
            float far = to.magnitude;
            if (foe == null) goal = (Vector3)(float3)(here - w.at) + heading * new Vector3(w == wings[0] ? -90f : 90f, 20f, 160f);
            else if (Time.time < w.until) goal = w.aside * 600f;
            else
            {
                goal = Lead(to, foe.Moves, Fast);
                if (far < 170f) { w.until = Time.time + Random.Range(1.1f, 2.2f); w.aside = (Vector3.Cross(to, Random.onUnitSphere).normalized * 1.2f + way * 0.7f).normalized; }
            }
            // Not into her, and not into a world
            var gap = (Vector3)(float3)(w.at - here);
            if (gap.sqrMagnitude < 70f * 70f) goal += gap.normalized * 420f;
            foreach (var b in heavens.bodies) { var off = (Vector3)(float3)(w.at - b.at); float room = off.magnitude - b.radius * 1.05f; if (room < 700f) goal += off.normalized * (900f - room); if (room < 20f) w.at += (double3)(float3)(off.normalized * (20f - room)); }
            if (goal.sqrMagnitude < 1f) goal = way;
            w.warp = Mathf.MoveTowards(w.warp, 0f, dt * 1.2f);
            w.turn = Quaternion.RotateTowards(w.turn, Quaternion.LookRotation(goal.normalized, w.turn * Vector3.up), 74f * dt);
            float want = foe == null ? Mathf.Clamp(speed + goal.magnitude * 0.3f, 60f, 900f) : far > 1200f ? 420f : 250f;
            w.speed = Mathf.Lerp(w.speed, want, 1f - Mathf.Exp(-dt * 1.7f));
            w.at += (double3)(float3)(w.turn * Vector3.forward * (w.speed * dt));
            var (at, small) = Heavens.Drawn(w.at, here);
            w.model.transform.localPosition = at - w.turn * w.model.Heart * small;
            w.model.transform.localRotation = w.turn;
            w.model.transform.localScale = new Vector3(1f, 1f, 1f + 5f * w.warp * w.warp) * small;
            w.model.thrust = 0.8f;
            if (foe == null || Time.time < w.cool || far > 1100f || Vector3.Angle(w.turn * Vector3.forward, Lead(to, foe.Moves, Fast)) > 7f) return;
            if (w.burst <= 0) w.burst = Random.Range(3, 6);
            w.burst--;
            w.cool = Time.time + (w.burst > 0 ? 0.14f : Random.Range(1.4f, 2.6f));
            var aim = Quaternion.Euler(Random.Range(-1.6f, 1.6f), Random.Range(-1.6f, 1.6f), 0f) * Lead(to, foe.Moves, Fast).normalized;
            Shoot(w.at + (double3)(float3)(w.turn * new Vector3(w.burst % 2 == 0 ? 3f : -3f, 0f, 6f)), aim * Fast, 6f, Ice_, false);
            Near(zap, w.at, 0.14f, Random.Range(1.05f, 1.2f));
        }
    }
}
