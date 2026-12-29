using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Orion's way with the carapace rifle, on foot in space (Characters/Drill.cs has the moves, SpaceLesson.cs how they learn them): which press means which
    /// move, whom it is meant for, and what the ring and the grenade do to everybody around.
    /// </summary>
    public partial class SpaceDirector
    {
        /// <summary>Where the one stands whom the next round is meant for. Null for nobody.</summary>
        Vector3? aimedAt;
        /// <summary>Which way a leap or a charge carries them.</summary>
        float rushes;
        /// <summary>When the next grenade is ready.</summary>
        float loaded_;
        Drill does_;

        /// <summary>Every frame on foot, before anything is begun.</summary>
        void Readies_(float ahead)
        {
            bool knows = save.station.orionTaught && walker.Grip == Grip.Rifle && quarrel == null && lesson == null;
            walker.drilled = knows;
            if (!knows) { walker.spring = null; does_ = Drill.None; return; }
            if (!walker.Attacking || walker.Charging) Lines_up();
            float far = aimedAt is Vector3 at ? (Flat(at) - Flat(feet)).magnitude : float.MaxValue;
            walker.spring = !airborne && !swims && far < PrologueActor.Springs ? far : (float?)null;
            walker.headroom = (decks != null ? decks.Roof(deck, feet) : cave != null ? cave.Roof(feet.x, feet.z) : 12f) - 1.95f;
            if (!walker.Carried) rushes = aimedAt.HasValue && aims.HasValue ? aims.Value : ahead;
            if (walker.Drill == does_) return;
            does_ = walker.Drill;
            if (does_ == Drill.Leap) { if (bout.On) bout.Spend(12f); Sound(swing, 0.7f, 0.62f); }
            else if (does_ == Drill.Charge) Sound(swing, 0.7f, 0.5f);
            else if (does_ is Drill.Butt or Drill.Lob) Sound(swing, 0.5f, 0.85f);
        }

        /// <summary>What a press of the trigger is now: the shoulder at a run, the butt for whoever is too close, and otherwise a shot.</summary>
        bool Trigger_(bool sprint, Vector2 to)
        {
            if (!walker.drilled || airborne || swims) return walker.Attack();
            if (sprint && to != Vector2.zero)
            {
                if (!walker.Drills(Drill.Charge)) return false;
                rushes = Direction(to);
                return true;
            }
            return aimedAt is Vector3 at && (Flat(at) - Flat(feet)).magnitude < 1.9f ? walker.Drills(Drill.Butt) : walker.Attack();
        }

        /// <summary>R, or the trigger behind a guard.</summary>
        /// <returns>True if a grenade is on its way.</returns>
        bool Lobs_(Keys keys)
        {
            if (!walker.drilled || Building || airborne || swims || !(keys.rotate || keys.guard && keys.fired)) return false;
            if (Time.time < loaded_) { if (keys.rotate) Sound(beep, 0.2f, 0.6f); return false; }
            if (!walker.Drills(Drill.Lob)) return false;
            loaded_ = Time.time + Shell.Again;
            return true;
        }

        /// <summary>After they have moved: what comes down with them, and what leaves their hand.</summary>
        void Feels_()
        {
            if (!walker.drilled) return;
            if (walker.Struck && walker.Drill == Drill.Leap)
            {
                Shell.Stamp(walker.transform.parent, walker.ground, Brood.Hunting, PrologueActor.Stamps);
                jolted = Mathf.Max(jolted, 0.9f);
            }
            if (walker.Struck && walker.Shoots) jolted = Mathf.Max(jolted, 0.12f);
            if (!walker.Thrown) return;
            var from = walker.PalmOf("L", new Vector3(0f, -0.6f, 0f));
            var out_ = aimedAt is Vector3 at && (Flat(at) - Flat(feet)).magnitude < Shell.Throws ? Flat(at) - Flat(feet) : Ahead(aims ?? facing) * 8f;
            var to = feet + new Vector3(out_.x, 0f, out_.y);
            // Up to the wall, and not through it
            float open = 1f;
            var high = new Vector3(0f, 1.2f, 0f);
            if (decks != null) open = decks.Sees(deck, feet + high, to + high);
            else if (cave != null && !cave.Sees(feet, to)) { open = 0f; for (float k = 0.9f; k > 0.05f; k -= 0.1f) if (cave.Sees(feet, Vector3.Lerp(feet, to, k))) { open = k; break; } }
            if (open < 0.999f) to = Vector3.Lerp(feet, to, Mathf.Max(0f, open - 0.5f / Mathf.Max(out_.magnitude, 1f)));
            Shell.Throw(walker.transform.parent, from, to, Brood.Hunting, Blasts_);
        }

        /// <summary>A grenade has gone off there.</summary>
        void Blasts_(Vector3 at)
        {
            if (leaving || walker == null) return;
            float far = (Flat(at) - Flat(feet)).magnitude;
            jolted = Mathf.Max(jolted, 0.8f / (1f + far * far / 90f));
            if (bout.On) { bout.Blast(at, Shell.Wide, Shell.Worth); return; }
            if (scripted || attends) return;
            float reach = Shell.Wide - 1.9f;
            var (grip, matter) = (Grip.Rifle, Arms.Carapace);
            Vector3? met = null;
            float hurt = Wounding(grip, matter, Shell.Worth);
            if (brood != null) met = brood.Struck(at, 0f, reach, 180f, Shell.Worth, 8)?.at;
            else if (cave != null) { met = StruckHim(at, 0f, reach, 180f, hurt); met ??= beasts?.Struck(at, 0f, reach, 180f, hurt, true, 8); }
            if (met is Vector3 where) folk.Hurt(where, Mathf.RoundToInt(hurt), Blow.Heavy);
        }

        /// <summary>What something is worth that hits as hard as so many plain shots.</summary>
        float Wounding(Grip grip, Matter matter, float shots) => Difficulties.DamageDealt((8f + Arms.Bite(grip, matter)) * shots * Levels.Might(save.growth.Level - 1));
    }
}
