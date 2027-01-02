using UnityEngine;

namespace Nostravector
{
    /// <summary>Orion's way with the carapace rifle on Earth: the same moves on the same keys as in space (Characters/Drill.cs, Space/SpaceRifle.cs).</summary>
    public partial class FrontierDirector
    {
        /// <summary>Which way a leap or a charge carries them, which way they run, and when the next grenade is ready and their arms can be crossed again.</summary>
        float carries, reloaded, refolded;
        Vector2 runsTo;
        Drill doing_;
        /// <summary>The blow they wish for is one with a foot.</summary>
        bool kicks;

        void Readies(float towards, bool feet)
        {
            var body = player.actor;
            body.drilled = save.station.orionTaught && body.Grip == Grip.Rifle;
            if (!body.drilled) { body.spring = null; doing_ = Drill.None; return; }
            Vector3? foe = bout.On && !bout.Over && bout.Nearest(player.at) is Vector3 near ? bout.Locked ? bout.Target : near : (Vector3?)null;
            float far = foe is Vector3 at ? (Flat(at) - Flat(player.at)).magnitude : float.MaxValue;
            body.spring = feet && far < PrologueActor.Springs ? far : (float?)null;
            if (!body.Carried) carries = foe is Vector3 one ? Angle(Flat(player.at), Flat(one)) : towards;
            if (body.Drill == doing_) return;
            doing_ = body.Drill;
            if (doing_ != Drill.Leap) return;
            bout.Spend(12f);
            Sing(swing, 0.6f);
        }

        /// <summary>The shoulder at a run, the butt for whoever is too close, and otherwise a shot.</summary>
        bool Trigger()
        {
            var body = player.actor;
            if (body.Grip == Grip.None && body.style != Style.Plain && !player.airborne)
            {
                if (kicks) return body.Kick();
                // Out of a guard they take hold of somebody
                if (body.guarding && bout.On) return body.Seizes();
            }
            if (!body.drilled || player.airborne) return body.Attack();
            if (runsTo != Vector2.zero)
            {
                if (!body.Drills(Drill.Charge)) return false;
                carries = Direction(runsTo);
                return true;
            }
            return body.spring < 1.9f ? body.Drills(Drill.Butt) : body.Attack();
        }

        /// <summary>R, or a blow from behind a guard.</summary>
        bool Lobs(Keys keys)
        {
            var body = player.actor;
            if (!body.drilled || camp.Building || !(keys.rotate || keys.guard && keys.attack) || Time.time < reloaded || !body.Drills(Drill.Lob)) return false;
            reloaded = Time.time + Shell.Again;
            Sing(swing, 0.4f);
            return true;
        }

        /// <summary>Z: their arms crossed, and a ring that rolls out.</summary>
        bool Folds(Keys keys)
        {
            var body = player.actor;
            if (!body.drilled || !keys.arms || camp.Building || Time.time < refolded || !body.Drills(Drill.Hold)) return false;
            refolded = Time.time + Stasis.Again;
            bout.Spend(16f);
            Stasis.Rolls(body.transform.parent, () => body.ground, p =>
            {
                float high = Mathf.Max(planet.Height(p.x, p.z), Planet.SeaLevel(p.x, p.z));
                // On a roof or a floor it stays on that
                return new Vector3(p.x, Mathf.Abs(high - player.at.y) > 5f ? player.at.y : high, p.z);
            }, () => body != null ? body.Ring : -1f);
            return true;
        }

        /// <summary>The ring closes. Without anybody inside it the arms come down again.</summary>
        void Catches()
        {
            var body = player.actor;
            var under = body.transform.parent;
            var held = bout.Binds(player.at, Stasis.Wide, Stasis.Holds);
            foreach (var one in held) Stasis.Binds(under, one, Stasis.Holds);
            Stasis.Closes(under, held.Count > 0);
            shake = Mathf.Max(shake, held.Count > 0 ? 0.6f : 0.3f);
            if (held.Count > 0) return;
            refolded = Time.time + Stasis.Sooner;
            body.Lets_go();
        }

        /// <summary>What comes down with them, and what leaves their hand.</summary>
        void Recoils()
        {
            var body = player.actor;
            if (!body.drilled) return;
            if (body.Struck && body.Drill == Drill.Leap)
            {
                Shell.Stamp(body.transform.parent, body.ground, Brood.Hunting, PrologueActor.Stamps);
                shake = Mathf.Max(shake, 0.9f);
            }
            if (body.Closed) Catches();
            if (!body.Thrown) return;
            float far = body.spring ?? 8f;
            var way = Ahead(carries) * far;
            var to = player.at + new Vector3(way.x, 0f, way.y);
            to.y = Mathf.Max(planet.Height(to.x, to.z), Planet.SeaLevel(to.x, to.z));
            // Onto a floor or a roof rather than under it
            if (Mathf.Abs(to.y - player.at.y) > 2.5f) to.y = player.at.y;
            Shell.Throw(body.transform.parent, body.PalmOf("L", new Vector3(0f, -0.6f, 0f)), to, Brood.Hunting, at =>
            {
                if (leaving) return;
                shake = Mathf.Max(shake, 0.6f);
                if (bout.On) bout.Blast(at, Shell.Wide, Shell.Worth);
            });
        }
    }
}
