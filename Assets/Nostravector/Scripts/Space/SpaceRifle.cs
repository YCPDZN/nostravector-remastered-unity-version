using System;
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
        /// <summary>When the next grenade is ready, when they can cross their arms again, and until when a lord of a mountain or a siege is held.</summary>
        float loaded_, crossed_, stilled;
        /// <summary>Seconds of peace, before they are told something.</summary>
        float peace_;
        Drill does_;
        /// <summary>The blow they wish for is one with a foot.</summary>
        bool kicks_;

        /// <summary>Every frame on foot, before anything is begun.</summary>
        void Readies_(float ahead)
        {
            bool knows = save.station.orionTaught && walker.Grip == Grip.Rifle && quarrel == null && lesson == null;
            walker.drilled = knows;
            if (!knows) { walker.spring = null; does_ = Drill.None; return; }
            // While the six rounds go out they can look from one to the next
            if (!walker.Attacking || walker.Charging || walker.Drill == Drill.Hold) Lines_up();
            peace_ = scripted || attends || bout.On || brood != null || talkingTo != null ? 0f : peace_ + Time.deltaTime;
            if (peace_ > 5f && !save.growth.told.Contains("orion.arms"))
            {
                // Whoever had his lesson before there was this one
                save.growth.told.Add("orion.arms");
                ui.Notice("ONE MORE FROM ORION", "CROSS YOUR ARMS", 8f, (Mobile.On ? "Guard and use" : "Z") + ": whoever is around you cannot move, and six rounds go into them");
            }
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
            if (walker.Grip == Grip.None && walker.style != Style.Plain && !airborne && !swims)
            {
                if (kicks_) return walker.Kick();
                // Out of a guard they take hold of somebody
                if (walker.guarding && bout.On) return walker.Seizes();
            }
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

        /// <summary>Z: their arms crossed, and a ring that rolls out.</summary>
        bool Folds_(Keys keys)
        {
            if (!walker.drilled || !keys.arms || Building || airborne || swims) return false;
            if (Time.time < crossed_) { Sound(beep, 0.2f, 0.6f); return false; }
            if (!walker.Drills(Drill.Hold)) return false;
            crossed_ = Time.time + Stasis.Again;
            if (bout.On) bout.Spend(16f);
            var by = walker;
            Stasis.Rolls(by.transform.parent, () => by.ground, Lies_, () => by != null ? by.Ring : -1f);
            return true;
        }

        /// <summary>Where the ring lies: on the ground, and no further than the wall.</summary>
        Vector3 Lies_(Vector3 p)
        {
            var high = new Vector3(0f, 1.2f, 0f);
            if (decks != null) return Vector3.Lerp(feet, p, decks.Sees(deck, feet + high, p + high));
            if (cave != null) return cave.Inside(p, 0.1f);
            return doing == Doing.Ashore ? Footed(p, feet.y + 3f).at : p;
        }

        /// <summary>The ring closes. Whoever is inside it stands still, and if there is nobody the arms come down again.</summary>
        void Catches_()
        {
            var held = new List<Func<Vector3?>>();
            if (bout.On) held.AddRange(bout.Binds(feet, Stasis.Wide, Stasis.Holds));
            else if (!scripted && !attends)
            {
                if (brood != null) held.AddRange(brood.Binds(feet, Stasis.Wide, Stasis.Holds, Stasis.Hard));
                if (pair != null) { foreach (var h in pair.ToArray()) { Takes(h); if (Stills_him() is Func<Vector3?> one) held.Add(one); } Fronts(); }
                else if (cave != null && (brood == null || cave.nest || cave.pinnacle))
                {
                    if (beasts != null) held.AddRange(beasts.Binds(feet, Stasis.Wide, Stasis.Holds, Stasis.Hard));
                    if (Stills_him() is Func<Vector3?> him) held.Add(him);
                }
            }
            var under = walker.transform.parent;
            foreach (var one in held) Stasis.Binds(under, one, Stasis.Holds);
            Stasis.Closes(under, held.Count > 0);
            jolted = Mathf.Max(jolted, held.Count > 0 ? 0.7f : 0.3f);
            if (held.Count > 0) return;
            crossed_ = Time.time + Stasis.Sooner;
            walker.Lets_go();
        }

        /// <summary>The lord of the place, if he is near enough and has both feet on the ground. He is held for less long than anybody else.</summary>
        Func<Vector3?> Stills_him()
        {
            if (!Fights) return null;
            bool Near_(Vector3 at) => (Flat(at) - Flat(feet)).magnitude < Stasis.Wide && cave.Sees(feet, at);
            if (pont != null)
            {
                var p = pont;
                if (!p.fights || p.does is Pont.Does.Waits or Pont.Does.Howls or Pont.Does.Kneels or Pont.Does.Blinks or Pont.Does.Primes or Pont.Does.Cracks || p.up > 1.6f || !Near_(p.at)) return null;
                Stills();
                p.up = 0f; p.actor.Calm(); p.actor.Reel(Stasis.Hard);
                Rest_(Stasis.Hard);
                stilled = Time.time + Stasis.Hard;
                return () => (pont == p || pair != null && pair.Exists(h => h.p == p)) && p.does == Pont.Does.Rests && Time.time < stilled ? inside.TransformPoint(p.at) : (Vector3?)null;
            }
            if (khaz == null || threw || khaz.does is Khaz.Does.Sits or Khaz.Does.Waits or Khaz.Does.Calls or Khaz.Does.Kneels || khaz.up > 1.6f || !Near_(khaz.at)) return null;
            var k = khaz;
            where.Hide(); glare.Hide();
            k.up = 0f; k.actor.hunch = 0f; k.actor.leftArm.much = k.actor.rightArm.much = 0f; k.actor.Calm(); k.actor.Reel(Stasis.Hard);
            k.Set(Khaz.Does.Rests); k.next = Stasis.Hard;
            stilled = Time.time + Stasis.Hard;
            return () => khaz == k && k.does == Khaz.Does.Rests && Time.time < stilled ? inside.TransformPoint(k.at) : (Vector3?)null;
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
            if (walker.Closed) Catches_();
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
            if (cave != null && (brood == null || cave.nest || cave.pinnacle)) { met ??= StruckHim(at, 0f, reach, 180f, hurt); met ??= beasts?.Struck(at, 0f, reach, 180f, hurt, true, 8); }
            if (met is Vector3 where) folk.Hurt(where, Mathf.RoundToInt(hurt), Blow.Heavy);
        }

        /// <summary>What something is worth that hits as hard as so many plain shots.</summary>
        float Wounding(Grip grip, Matter matter, float shots) => Difficulties.DamageDealt((8f + Arms.Bite(grip, matter)) * shots * Levels.Might(save.growth.Level - 1));
    }
}
