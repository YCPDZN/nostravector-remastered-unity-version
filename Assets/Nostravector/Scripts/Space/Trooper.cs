using System;
using UnityEngine;

namespace Nostravector
{
    /// <summary>Somebody on two legs among what lives on a floor: a soldier of Terra Imperia, or one who was anointed. MarsBeasts.cs decides what they do, and this moves a person accordingly.</summary>
    public class Trooper : Creature
    {
        public readonly PrologueActor actor;
        float kneels;

        public Trooper(Kind kind, PrologueActor actor, Vector3 at, float heading) : base(kind, actor.transform, at, heading)
        {
            this.actor = actor;
            actor.pace = 0f;
        }

        /// <summary>What they are up to, before they are moved.</summary>
        public void Does(MarsBeasts.One o, float dt)
        {
            var a = actor;
            bool down = o.does == MarsBeasts.Does.Kneels, falls = o.does == MarsBeasts.Does.Falls;
            kneels = Mathf.MoveTowards(kneels, down ? 1f : 0f, dt * 2.2f);
            a.kneel = kneels;
            a.headPitch = 18f * kneels;
            a.hunch = 14f * kneels + (o.does == MarsBeasts.Does.Recovers ? 7f : 0f);
            a.headYaw = Mathf.Clamp(looking, -60f, 60f);
            a.poised = MarsBeasts.Awake(o);
            if (falls) { a.pace = -1f; a.collapse = Mathf.Clamp01(o.time / 0.9f); }
            else a.pace = down || o.does == MarsBeasts.Does.Strikes ? 0f : speed;
        }

        public override void Pose(float dt, bool bend)
        {
            stance.clock += dt;
            actor.ground = at;
            actor.yaw = heading;
            actor.Pose(dt);
        }

        public override void Remove() { if (actor != null) UnityEngine.Object.Destroy(actor.gameObject); }
    }

    // What makes soldiers of them, beside the beasts of the mountain.
    public partial class MarsBeasts
    {
        static Kind Man(string id, float walk, float run) => new Kind { id = id, name = id, walk = walk, run = run, room = 0.5f, leg = 0.9f, varies = 0f, lives = _ => 0f };
        static readonly Color Spark = new Color(1f, 0.52f, 0.30f);

        public static readonly Sort
            Legionary = new Sort { person = true, arms = "weapon.sword.iron", name = "Legionary", health = 72f, harm = 9f, run = 4.9f, reach = 2.5f, gathers = 0.55f, rests = 1.25f, leap = 1.6f, thick = 0.42f, chest = 1.2f, worth = 26, ember = Spark, kind = Man("legionary", 1.3f, 4.9f) },
            Lancer = new Sort { person = true, arms = "weapon.spear.iron", name = "Lancer", health = 64f, harm = 10f, run = 4.6f, reach = 3.3f, gathers = 0.62f, rests = 1.35f, leap = 2.2f, thick = 0.42f, chest = 1.2f, worth = 28, ember = Spark, kind = Man("lancer", 1.2f, 4.6f) },
            Praetorian = new Sort { person = true, arms = "weapon.naginata.obsidian", name = "Praetorian", health = 150f, harm = 14f, run = 5.0f, reach = 3.1f, gathers = 0.60f, rests = 1.10f, leap = 2.4f, thick = 0.45f, chest = 1.25f, worth = 60, ember = Spark, kind = Man("praetorian", 1.2f, 5f) },
            Anointed = new Sort { person = true, name = "Anointed", health = 620f, harm = 16f, run = 5.6f, reach = 3.2f, gathers = 0.58f, rests = 0.95f, leap = 3.2f, thick = 0.48f, chest = 1.3f, worth = 160, ember = new Color(1f, 0.20f, 0.20f), kind = Man("anointed", 1.4f, 5.6f) };

        /// <summary>A body for a soldier, dressed and armed: which sort, and the number they are known by.</summary>
        public Func<Sort, int, (PrologueActor body, string name, bool woman)> Enlists;
        int enlisted;

        /// <summary>Her decks: a few in every bay, and at the lift that leads on an officer with two Praetorians. Those three can be anointed.</summary>
        void Musters()
        {
            int deck = Cygnus.Deck(cave.floor);
            enlisted = deck * 40;
            foreach (var r in cave.rooms)
            {
                if (r == cave.path[0]) continue;
                if (r == cave.path[cave.path.Count - 1])
                {
                    Soldier(Praetorian, r.Middle + new Vector3(0f, 0f, 2.5f), true, true);
                    foreach (float s in new[] { -1f, 1f }) Soldier(Praetorian, r.Middle + new Vector3(s * 3.6f, 0f, 0.5f), false, true);
                    continue;
                }
                int many = r.aside ? 1 + luck.Next(deck > 2 ? 3 : 2) : 2;
                for (int i = 0; i < many; i++)
                    Soldier(luck.NextDouble() < 0.4 ? Lancer : Legionary, cave.Inside(r.Middle + Quaternion.Euler(0f, i * 137f + r.z * 40f, 0f) * new Vector3(0f, 0f, 3.8f), 0.5f), false, false);
            }
        }

        One Soldier(Sort s, Vector3 at, bool officer, bool elite)
        {
            var (body, name, woman) = Enlists(s, enlisted++);
            var one = Add(s, at, officer, body);
            one.name = officer ? "Centurion " + name : elite ? "Praetorian " + name : null;
            one.elite = elite; one.woman = woman;
            one.body.heading = 180f;
            return one;
        }

        /// <summary>The anointed one steps out of the dark, somewhere the player cannot see.</summary>
        public One Hunts(PrologueActor body, Cygnus.Anointed who, int beaten, Vector3 player)
        {
            var from = cave.rooms.FindAll(r => (r.Middle - player).magnitude > 14f && !cave.Sees(r.Middle, player));
            if (from.Count == 0) from = cave.rooms.FindAll(r => (r.Middle - player).magnitude > 14f);
            var one = Add(Anointed, from[luck.Next(from.Count)].Middle + new Vector3(0f, 0f, 3.4f), false, body);
            one.hunter = who; one.name = who.name; one.woman = who.woman; one.level = Cygnus.HunterLevel(beaten);
            float more = 1f + Cygnus.Grows * beaten;
            one.health = one.most = one.most * more;
            one.harm *= more;
            Set(one, Does.Hunts);
            return one;
        }

        public One Hunter => all.Find(o => o.hunter != null && o.does != Does.Falls);
        /// <summary>Whoever is on their knees within reach.</summary>
        public One Beaten(Vector3 from) => all.Find(o => o.does == Does.Kneels && !o.left && (Flat(o.body.at) - Flat(from)).magnitude < 2.8f);
        /// <summary>The end of somebody who was kneeling.</summary>
        public void Finish(One o) { Set(o, Does.Falls); sound(stamps, 0.6f, 0.7f); }
        /// <summary>Gone, as if they had never stood there.</summary>
        public void Vanish(One o) { o.body.Remove(); all.Remove(o); }
    }
}
