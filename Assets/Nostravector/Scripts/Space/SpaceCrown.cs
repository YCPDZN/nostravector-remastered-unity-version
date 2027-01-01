using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// The good ending as a villain lives it, as in the browser game: on the good road, with an alignment of evil, Lord Zark is not taken in chains. The leaders of the galaxy die in the dark
    /// (EndingDark), and the one of the wanderer's own people is left, who has to be beaten in the throne room, gets up again (EndingRises) and has to be beaten once more. After that their
    /// worlds belong to the wanderer. None of those who travel along dies, in the user's words. Crown.cs has what everybody says.
    /// </summary>
    public partial class SpaceDirector
    {
        /// <summary>Lord Zark is about to fall to somebody who wants his throne.</summary>
        bool Usurps_ => Fate.Road(save.station) == "good" && Morals.Of(save.standing?.at ?? 0f) == Alignment.Villain;
        Crown.Leader heir_;
        Crown.Leader Heir_ => heir_ ?? Crown.Of(save.look.species);
        bool Last_(Pont k) => k?.who.heir != null;

        const int FirstLevel = 62, RisenLevel = 150;

        static Rival First_(Crown.Leader l) => new Rival
        {
            heir = l, id = l.id, name = l.name, title = "The last one standing", arms = l.arms, her = l.her, light = l.light, grand = false,
            hint = l.her == "her" ? "She is fighting for everybody who is lying here. Do not wait for her to tire" : "He is fighting for everybody who is lying here. Do not wait for him to tire",
            second = "THE OTHERS ARE DEAD", third = "NOTHING LEFT TO LOSE", waits = l.name + " is waiting for you to get up", begins = l.begins, speaks2 = l.second, speaks3 = l.third, taunts = l.taunts,
            slow = 0.84f, mends = 0.16f, reaps = 1.4f, charges = 1.5f, leaps = 1.3f, volleys = l.key is "dar" or "vis" ? 1.8f : 0.8f, blinks = 0.7f, spirals = l.key == "arch" ? 1.2f : 0.5f, drags = 0.4f, chains = 2
        };

        static Rival Risen_(Crown.Leader l) => new Rival
        {
            heir = l, id = l.id, name = l.became.Split(',')[0], title = l.title, arms = l.arms, her = l.her, light = l.light, risen = true,
            hint = $"Live through {(l.primes.StartsWith("THE ") ? "" : "the ")}{Nice_(l.primes)}, and strike while {(l.her == "her" ? "she" : "he")} is down", second = l.two, third = l.three,
            waits = $"{l.name} has all the time there is", begins = default, speaks2 = l.stage2, speaks3 = l.stage3, beaten = l.falls, taunts = l.taunts2,
            slow = 0.80f, mends = 0.12f, reaps = 1.3f, charges = 1.3f, leaps = 1.5f, volleys = 1.5f, blinks = 1.4f, spirals = 1.3f, drags = 1.0f, chains = 2
        };
        static string Nice_(string caps) => string.Join(" ", caps.ToLowerInvariant().Split(' ').Select((w, i) => i == 0 && w == "the" ? "the" : char.ToUpperInvariant(w[0]) + w.Substring(1)));

        /// <summary>Instead of Lord Zark: the last of them, among the others.</summary>
        void Seats_heir()
        {
            var l = Heir_;
            bool risen = save.station.crown >= 2;
            var who = risen ? Risen_(l) : First_(l);
            const int Real = CaraxTower.ZarkLevel;
            pont = new Pont { who = who, level = risen ? RisenLevel : FirstLevel, hard = (risen ? 1.12f : 1f) * (1f + 0.012f * (Real - 18)), most = (risen ? 27000f : 12500f) * Levels.Might(Real - 15) };
            pont.health = pont.most;
            pont.actor = PrologueActor.Cast(who.name, Of_(l.species, l.person), catalog, inside);
            pont.actor.pace = 0f;
            if (risen) pont.actor.transform.localScale *= l.size;
            pont.actor.Wield(who.arms);
            primed_ = 15f; taunted_ = 9f; vowed_ = 0; raged_ = exposedSaid_ = wasDown_ = false;
            // Where they fell. They are in nobody's way
            int i = 0;
            foreach (var o in Crown.All)
            {
                if (o == l) continue;
                float a = (i++ * 67f + 24f) * Mathf.Deg2Rad;
                var dead = Steps_in(o.id, Cavern.Centre + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * (8.5f + 1.3f * (i % 3)), i * 71f);
                dead.actor.Wield(null);
                dead.down = dead.sinks = 1f; dead.dead = true;
            }
            Awaits();
        }

        // ------------------------------------------------------------ before it begins

        /// <summary>The last thing they said still stands there, and there is one answer to it. Then they answer that.</summary>
        IEnumerator Opens_heir()
        {
            var who = pont.who;
            if (who.risen) yield break;
            var l = who.heir;
            folk.Hush(); folk.Skip(false);
            bool said = false;
            skipped_ = false;
            folk.Ask(l.name.ToUpperInvariant(), l.light, who.title, l.last.text, (l.reply, () => said = true));
            var film = Around_him(0);
            for (float t = 0f; !said; t += Time.deltaTime) { Holds(Mathf.Min(Time.deltaTime, 0.05f)); film(Mathf.Min(t, 9f), 9f); yield return null; if (pont == null) yield break; }
            folk.StopTalking();
            Sound(thud, 0.9f, 0.6f); jolted = Mathf.Max(jolted, 0.35f);
            yield return null;
            folk.Skip(true);
            yield return Growls(who.begins, Around_him(2));
        }

        // ------------------------------------------------------------ while it goes on

        float primed_, taunted_, pulsed_;
        int vowed_, pulse_;
        bool raged_, exposedSaid_, wasDown_;
        Streak surge_;
        const float Inner = 7.2f, Outer = 6.2f, Cracked_ = 8f;
        /// <summary>One of the leaders who died on the top floor of the Bastion.</summary>
        bool Slain_(string id) => save.station.slain.Contains(id == "amgrek" ? "am-grek" : id);
        /// <summary>Which pulses there are: true for the middle of the hall, and false for everything around it.</summary>
        static bool[] Pulses_(int phase) => phase == 1 ? new[] { true, false } : phase == 2 ? new[] { true, false, true } : new[] { true, false, true, false };

        /// <summary>Every frame of both fights.</summary>
        void Haunts_(float dt)
        {
            var k = pont;
            if (!Last_(k) || !k.fights || scripted) return;
            bool down = vigour <= 0f;
            if (k.who.risen && down && !wasDown_ && k.who.heir.down.text != null) Roars(k.who.heir.down);
            wasDown_ = down;
            if (down) return;
            if (!raged_ && k.who.risen && k.health < k.most * 0.10f)
            {
                raged_ = true; k.hard *= 1.12f;
                Roars(k.who.heir.enrage);
                ui.Notice(k.who.Caps, "ENRAGED", 2.6f);
                Sound(blast, 0.9f, 0.5f); jolted = 1f; cavern.flash = 1.2f;
            }
            if (k.who.risen) primed_ -= dt;
            if (k.does is Pont.Does.Howls or Pont.Does.Primes or Pont.Does.Cracks || Time.time < heardTill || voice_.isPlaying || (taunted_ -= dt) > 0f || k.who.taunts == null) return;
            Roars(k.who.taunts[vowed_++ % k.who.taunts.Length]);
            taunted_ = vowed_ < k.who.taunts.Length ? Random.Range(11f, 16f) : Random.Range(20f, 28f);
        }

        /// <summary>They rise over the middle of the hall where nobody reaches them, and the floor goes off: the middle, then everything around it, and again.</summary>
        bool Primes_(Pont k, float dt, float swift)
        {
            var a = k.actor;
            if (k.does == Pont.Does.Primes)
            {
                var all = Pulses_(k.phase);
                float gap = Mathf.Max(1.05f, 1.5f / Mathf.Sqrt(swift));
                if (!k.struck)
                {
                    k.struck = true; pulse_ = 0; pulsed_ = 0f;
                    impacts.Hit(k.Chest, Vector3.up, Void_, 1f);
                    k.at = Cavern.Centre;
                    impacts.Hit(k.Chest, Vector3.up, k.who.light, 1f);
                    Sound(warp, 0.9f, 0.5f); Sound(blast, 0.5f, 0.6f);
                    if (k.who.heir.ult.text != null) Roars(k.who.heir.ult);
                    ui.Notice(k.who.Caps, k.who.heir.primes, 2.6f, "Out of the middle first, and then back into it");
                }
                k.yaw += 60f * dt;
                k.up = Mathf.MoveTowards(k.up, 2.9f, dt * 4f);
                a.leftArm = (new Vector3(-20f, 0f, -68f), new Vector3(-10f, 0f, 0f), 1f); a.rightArm = (new Vector3(-20f, 0f, 68f), new Vector3(-10f, 0f, 0f), 1f);
                a.headPitch = -10f;
                glare.Around(inside.TransformPoint(k.Chest), 3.2f, 1.1f + 0.3f * Mathf.Sin(k.time * 17f));
                if (k.time < 0.5f) return true;
                if (pulse_ < all.Length)
                {
                    pulsed_ += dt;
                    bool middle = all[pulse_];
                    k.middle = middle;
                    Zones_(middle, pulsed_ / gap, pulse_ % 2 == 0 ? k.who.light : k.who.heir.glow);
                    if (pulsed_ < gap) return true;
                    Bursts_(middle, k);
                    pulse_++; pulsed_ = 0f;
                    return true;
                }
                k.middle = null;
                if (surge_ != null) surge_.Hide();
                glare.Hide();
                a.leftArm.much = a.rightArm.much = 0f; a.headPitch = 0f;
                k.up = 0f; a.squash = 1f;
                Sound(thud, 1f, 0.6f); jolted = Mathf.Max(jolted, 0.6f);
                k.Set(Pont.Does.Cracks);
                ui.Notice(k.who.heir.cracks, "STRIKE NOW", 3.2f, $"For {Cracked_:0} seconds every blow counts four times");
                if (!exposedSaid_ && k.who.heir.exposed.text != null) { exposedSaid_ = true; Roars(k.who.heir.exposed); }
                return true;
            }
            if (k.does != Pont.Does.Cracks) return false;
            float low = Mathf.Clamp01(k.time / 0.5f) * Mathf.Clamp01((Cracked_ - k.time) / 0.5f);
            a.kneel = low; a.hunch = 15f * low; a.headPitch = 16f * low;
            glare.Around(inside.TransformPoint(k.Chest), 1.5f, 0.5f + 0.3f * Mathf.Sin(k.time * 21f));
            if (k.time < Cracked_) return true;
            a.kneel = a.hunch = a.headPitch = 0f; glare.Hide();
            primed_ = (k.phase == 1 ? 32f : k.phase == 2 ? 28f : 24f) / (raged_ ? 1.2f : 1f);
            k.wound = 0f;
            Sound(warp, 0.6f, 0.8f);
            k.next = 0.6f; k.Set(Pont.Does.Stalks);
            return true;
        }

        /// <summary>A disc in the middle of the floor, or a ring around it as far as the walls.</summary>
        void Zones_(bool middle, float u, Color of)
        {
            const int Round = 40;
            string called = pulse_ % 2 == 0 ? "Surge" : "Surge of light";
            if (surge_ == null || surge_.name != called) { if (surge_ != null) Destroy(surge_.gameObject); surge_ = Streak.Begin(inside, of, Streak.Kind.Haze, called, Round); }
            var near = new Vector3[Round + 1]; var far = new Vector3[Round + 1];
            float r0 = middle ? 0.05f : Outer, r1 = middle ? Inner : 19f;
            for (int i = 0; i <= Round; i++)
            {
                float g = i / (float)Round * Mathf.PI * 2f;
                var way = new Vector3(Mathf.Sin(g), 0f, Mathf.Cos(g));
                near[i] = inside.TransformPoint(Cavern.Centre + way * r0 + Vector3.up * 0.10f);
                far[i] = inside.TransformPoint(Cavern.Centre + way * r1 + Vector3.up * 0.10f);
            }
            surge_.Edges(near, far, 0.35f + 1.1f * u * u + 0.12f * Mathf.Sin(u * 40f));
        }

        void Bursts_(bool middle, Pont k)
        {
            Sound(blast, 0.9f, middle ? 0.6f : 0.75f); Sound(smash, 0.5f, 0.6f);
            cavern.flash = Mathf.Max(cavern.flash, 1f); jolted = Mathf.Max(jolted, 0.8f);
            bool In_(Vector3 p) { float off = (Flat(p) - Flat(Cavern.Centre)).magnitude; return middle ? off < Inner : off > Outer; }
            for (int i = 0; i < 9; i++) { float g = i * 40f * Mathf.Deg2Rad, r = middle ? Random.Range(1f, Inner) : Random.Range(Outer + 1f, 15f); impacts.Hit(cave.Inside(Cavern.Centre + new Vector3(Mathf.Sin(g), 0f, Mathf.Cos(g)) * r, 0.4f) + Vector3.up * 0.3f, Vector3.up, i % 2 == 0 ? k.who.light : k.who.heir.glow, 1f); }
            if (In_(feet) && height < 1.2f) Wounds(24f * k.hard, Cavern.Centre, "ROLLED THROUGH");
            for (int i = 0; i < Friends; i++) if (Friend(i).down <= 0f && !Friend(i).Body.Untouchable && In_(Friend(i).At)) Knocks(i, Cavern.Centre, true);
        }

        // ------------------------------------------------------------ and how it ends

        /// <summary>The first time they only go down on one knee.</summary>
        IEnumerator Ends_heir()
        {
            var k = pont;
            if (k.who.risen) { yield return Falls_heir(); yield break; }
            Quiets(); Clears_air();
            k.fights = false; Stills(); k.actor.Calm(); k.up = 0f; k.pace = 0f; k.Set(Pont.Does.Kneels);
            Sound(blast, 0.7f, 0.5f); Sound(thud, 1f, 0.5f);
            AudioDirector.Instance?.FadeMusic(0f, 1.6f);
            ui.Notice(k.who.Caps, $"GOES DOWN ON ONE KNEE", 2.6f);
            var gap = Flat(feet) - Flat(k.at);
            var way = gap.sqrMagnitude > 0.01f ? new Vector3(gap.x, 0f, gap.y).normalized : Vector3.back;
            var side = Vector3.Cross(Vector3.up, -way);
            k.yaw = Direction(new Vector2(way.x, way.z)); regards = k.at;
            for (float t = 0f; t < 3.2f; t += Time.deltaTime)
            {
                k.actor.kneel = Mathf.SmoothStep(0f, 1f, t / 0.8f); k.actor.headPitch = 20f * k.actor.kneel; k.actor.hunch = 14f * k.actor.kneel;
                shade_ = Mathf.Clamp01((t - 2.2f) / 0.9f);
                Holds(Mathf.Min(Time.deltaTime, 0.05f));
                Shoots(k.at + way * 3.8f + side * (2.1f - 0.2f * t) + new Vector3(0f, 0.95f, 0f), k.at + new Vector3(0f, 0.95f, 0f), 44f);
                yield return null;
                if (pont == null) yield break;
            }
            if (real && Filmed(NightmareDirector.EndingRises))
            {
                leaving = true;
                NightmareDirector.Showing = NightmareDirector.EndingRises;
                yield return To(NightmareDirector.Here, true);
                yield break;
            }
            Seats_again(2);
        }

        /// <summary>Without a film in between: the same hall, and the next one of them in it.</summary>
        void Seats_again(int stage)
        {
            save.station.crown = stage;
            shade_ = null;
            Lands_carax();
        }

        /// <summary>And the second time they do not get up.</summary>
        IEnumerator Falls_heir()
        {
            var l = pont.who.heir;
            yield return Sinks(true);
            if (pont == null) yield break;
            Vector3 way = toMe, side = Vector3.Cross(Vector3.up, -way), at = pont.at;
            folk.Hush(); folk.Skip(false); voice_.Stop();
            cavern.hush = 1f;
            corpse = pont.actor; pont = null;
            Sound(thud, 0.9f, 0.5f);
            for (float t = 0f; t < 5f; t += Time.deltaTime)
            {
                if (t > 1.4f && Skips_()) break;
                float fall = Mathf.Clamp01(t / 1.3f);
                corpse.kneel = 1f - Mathf.Clamp01(fall * 2f); corpse.pace = -1f; corpse.collapse = Mathf.Lerp(0.45f, 1f, fall); corpse.hunch = corpse.headPitch = 0f; corpse.ground = at;
                if (t > 1.3f) { float u = Mathf.Clamp01((t - 1.3f) / 2.8f); glare.Around(inside.TransformPoint(at + new Vector3(0f, 0.5f + 4f * u, 0f)), 0.6f + 2.4f * u, 1f - u); }
                shade_ = Mathf.Clamp01((t - 4f) / 0.9f);
                Holds(Mathf.Min(Time.deltaTime, 0.05f));
                Shoots(at - way * (0.6f + 0.2f * t) + side * 3.1f + new Vector3(0f, 1.1f + 0.35f * t, 0f), at + way * 0.6f + new Vector3(0f, 0.35f, 0f), 44f);
                yield return null;
                if (cave == null) yield break;
            }
            shade_ = 1f;
            glare.Hide();
            cavern.hush = 0f;
            var s = save.station;
            s.Meets("zark");
            if (!s.slain.Contains(l.id)) s.slain.Add(l.id);
            s.Ends("good");
            s.usurper = true; s.crown = 3;
            Told_("carax.5", 9000f);
            var realm = diplomacy ?? new Diplomacy(save);
            realm.Conquers();
            save.chapter = Mathf.Max(5, save.chapter);
            realm.Conquers();
            Snapshot();
            AudioDirector.Instance?.FadeMusic(1f, 3f);
            shade_ = null; corpse = null;
            Begins_five();
        }
    }
}
