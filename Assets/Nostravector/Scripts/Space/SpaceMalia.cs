using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Chapter IV, aboard: Malia de Toro knows whose son Orion Brown is, and has it out with Nico. It happens once, the first time both are on
    /// the ship after Daniel Brown's farmhouse. If Croxian lives he told her himself, and comes between them. If he was killed she has found an
    /// old photograph, and does not say a word. Halfway through it is no film any more: the player is Nico, and has Malia in front of them.
    /// Win or lose, it goes on from there. Words and recordings are the browser game's.
    /// </summary>
    public partial class SpaceDirector
    {
        /// <summary>One line: who, their words, the number of the recording, what happens meanwhile, whom they say it to, and for a silence how long it is and what one sees.</summary>
        public class Strife
        {
            public string who, text, beats, to, sees;
            public int number;
            public float quiet;
            public string Recording => "Malia/Nico_" + number;
        }
        static Strife L(string who, string text, int number, string beats = "", string to = null) => new Strife { who = who, text = text, number = number, beats = beats, to = to };
        static Strife Q(float quiet, string beats = "", string sees = null) => new Strife { beats = beats, quiet = quiet, sees = sees };
        /// <summary>From here on they play.</summary>
        static readonly Strife Bouts_ = new Strife();

        /// <summary>Croxian is there. The words of 25 stop before Thomas Hawthorne, who is dead by now.</summary>
        public static readonly Strife[] Knows =
        {
            L("malia", "Nico. A word.", 1, "close"),
            L("nico", "Malia. If this is about the house\u2026", 2),
            L("malia", "He told me. On the walk back to the ship, he told me all of it. Every fucking word.", 3),
            L("malia", "That summer outside Ad-Nostra, I was in that camp. I wrote the patrol rosters myself. Every night he wasn\u2019t where I\u2019d put him, I covered for him. I covered for him so he could crawl into your bed.", 4),
            L("nico", "Don\u2019t you put this on me. He came to my door. I didn\u2019t go looking for him.", 5),
            L("malia", "Did you know about me? Did he tell you someone was waiting for him in that camp?", 6),
            L("nico", "\u2026Yes. He told me. And I told him I was married. We were both lying to someone, Malia. I\u2019m not going to stand here and pretend we weren\u2019t.", 7),
            L("malia", "You knew. You fucking knew.", 8, "p:malia>nico@900"),
            L("nico", "That one you get. I had it coming. The next one, I won\u2019t take.", 9),
            L("malia", "Hostia! You don\u2019t get to tell me what you had coming!", 10, "p:malia>nico"),
            L("nico", "I said that one you get!", 11, "p:nico>malia"),
            L("malia", "Years I gave that man. Years! And you get a fucking baby out of one summer?", 12, "shove:malia>nico"),
            L("nico", "I didn\u2019t GET anything! I gave birth on a farmhouse floor with lions at the door, and then I walked away from him! Don\u2019t you dare tell me what I got!", 13, "p:nico>malia,p:nico>malia@900"),
            L("malia", "Joder! You think that makes you a martyr?", 14, "p:malia>nico,down:nico@700"),
            L("nico", "Is that it? Is that all a general of Terra Imperia\u2019s got?", 15, "up:nico@1200"),
            L("malia", "You want more? Come on, then!", 16, "close"),
            Bouts_,
            L("croxian", "ENOUGH! Both of you, enough!", 17, "part"),
            L("malia", "Get your hands off me, Croxian. Don\u2019t you fucking touch me right now.", 18, "", "croxian"),
            L("croxian", "Then hit me. She isn\u2019t the one who lied to you. I am. I should have told you years ago, and I let you find out from a farmhouse door.", 19, "", "malia"),
            L("malia", "Yes. You should have.", 20, "", "croxian"),
            L("croxian", "I\u2019m not asking you to forgive it. I\u2019m asking you not to go.", 21, "", "malia"),
            L("nico", "You hit like Hawthorne trained you.", 22),
            L("malia", "He did. Remember that the next time you open your mouth about Croxian.", 23),
            L("nico", "So what happens now? You walk off this ship?", 24),
            L("malia", "I\u2019m not going anywhere. Not because of you. Not even because of him.", 25),
            L("malia", "But stay the fuck away from me, Nico. For a long while.", 26),
            L("nico", "That\u2019s fair. For what it\u2019s worth, he talked about you. That whole summer, he never shut up about you.", 27),
            L("malia", "\u2026That might be the worst thing you could have told me.", 28),
            L("croxian", "Malia\u2026", 29, "", "malia"),
            L("malia", "Later, Croxian. Tonight, you sleep in the cargo bay. And get some ice on her face.", 30, "", "croxian")
        };

        /// <summary>He is dead. She has the photograph, and never speaks.</summary>
        public static readonly Strife[] Found_ =
        {
            Q(2.6f, "", "malia"), Q(3.4f, "", "photo"), Q(2.6f, "close", "pair"),
            L("nico", "Malia? You\u2019ve been down here for hours. Did you eat any\u2026", 31),
            Q(2.4f, "show", "photo"),
            L("nico", "\u2026Where did you find that?", 32),
            Q(1.5f, "", "malia"),
            L("nico", "Malia, listen to me. It was one summer. Before Hawthorne, before any of this. It was over before it\u2026", 33, "p:malia>nico@6400"),
            L("nico", "Okay. Okay. I had that coming.", 34),
            Q(1.1f, "p:malia>nico", "pair"),
            L("nico", "Malia, stop. Please. He\u2019s gone. Hitting me won\u2019t bring him back.", 35, "shove:malia>nico@300"),
            L("nico", "You want to hit someone? Fine! Come on, then! You think you\u2019re the only one who fucking lost him?", 36, "p:nico>malia@400"),
            Bouts_,
            L("nico", "\u2026He had a son, Malia. Croxian had a son. He never even knew. He never got to know.", 37),
            Q(2.4f, "drop", "malia"), Q(2.2f, "leave", "pair"),
            L("nico", "\u2026His name is Orion.", 38),
            Q(2.4f)
        };

        /// <summary>One of those in the scene, and what they are doing in it.</summary>
        class Player_
        {
            public string id, name;
            public PrologueActor actor;
            public Vector3 at;
            public Vector3? goal;
            public float yaw, down, downTo, shove = 9f, spread;
            public Vector3 push;
            public Player_ on;
        }

        class Quarrel
        {
            public bool dead, fights;
            /// <summary>She has not noticed Nico yet.</summary>
            public bool alone;
            public Player_ malia, nico, croxian, orion, me;
            public readonly List<Player_> all = new List<Player_>();
            public Vector3 middle, along, across;
            /// <summary>The jetpack of the wanderer, who is Nico for a while.</summary>
            public Jetpack pack;
            public PrologueActor walker;
            public Transform photo;
            /// <summary>In her hand, held up, falling, and on the floor.</summary>
            public int held;
            public float fell, blows, since;
            public Vector3 from, to;
            public string sees, shown;
            public Player_ says, hears;
            public float side = 1f;
        }
        Quarrel quarrel;

        /// <summary>Both are aboard, and she knows, or is about to.</summary>
        bool ToQuarrel => Awake4 && save.station.danielDone && !save.station.maliaKnows && !save.station.chosenBadly.Contains(Fate.Malia) && decks != null && !sealed_
            && hands_.Exists(h => h.id == "malia") && hands_.Exists(h => h.id == "nico");

        IEnumerator Quarrels(float after)
        {
            yield return Quiet_(after);
            if (!ToQuarrel || leaving || quarrel != null) yield break;
            // Not out of the middle of the lift, or while they are building or asleep
            while (doing != Doing.Walks || dozes) yield return null;
            var (at, look) = (feet, facing);
            int was = deck;
            Attends(true);
            for (float b = black; b < 1f; b = Mathf.MoveTowards(b, 1f, Time.deltaTime / 0.8f)) { shade_ = b; yield return null; }
            shade_ = 1f;
            var q = Sets();
            yield return null;
            StartCoroutine(Shades(0f, 1.2f));
            ui.Notice("ABOARD", decks[deck].name.ToUpperInvariant(), 3f);
            for (float t = 0f; t < 1.8f && !Skipped_(); t += Time.deltaTime) yield return null;
            foreach (var l in q.dead ? Found_ : Knows)
            {
                if (skipped_) break;
                if (l == Bouts_) { yield return Faces_her(q); continue; }
                foreach (string b in l.beats.Split(',')) if (b.Length > 0) StartCoroutine(Beats(q, b));
                q.sees = l.sees;
                if (l.who == null) { for (float t = 0f; t < l.quiet && !Skipped_(); t += Time.deltaTime) yield return null; continue; }
                q.says = q.all.Find(p => p.id == l.who);
                q.hears = l.to != null ? q.all.Find(p => p.id == l.to) : q.says == q.nico ? q.malia : q.nico;
                yield return Speaks_(q.says.name, q.says.actor, l.text, l.Recording);
            }
            folk.Hush();
            yield return Shades(1f, skipped_ ? 0.35f : 1.4f);
            quarrel = null;
            view.nearClipPlane = 0.25f;
            foreach (var p in q.all) if (p != q.me && p.actor != null) Destroy(p.actor.gameObject);
            if (q.photo != null) Destroy(q.photo.gameObject);
            Attends(false);
            save.station.maliaKnows = true;
            walker.kneel = walker.hunch = walker.headYaw = walker.headPitch = 0f;
            Musters();
            Onto_(was, "lift");
            feet = decks.Inside(was, at, 0.4f);
            facing = orbit = look;
            Snapshot();
            yield return Shades(0f, 1f);
            shade_ = null; black = 0f;
            ui.Notice("MALIA KNOWS", q.dead ? "SHE HAS NOT SAID A WORD SINCE" : "SHE IS STAYING", 5f, q.dead ? "Malia found a photo of Croxian and Nico" : "For now, and not for Nico");
        }
        bool Skipped_() { if (Skips_()) skipped_ = true; return skipped_; }

        // ------------------------------------------------------------ the stage

        /// <summary>The deck with the most room on it, and where on it: an open floor in one room, and which way it is longest.</summary>
        static (int deck, Vector3 middle, bool lengthwise) Arena(Decks ship)
        {
            (int, Vector3, bool) best = (1, new Vector3(ship.landing.x, 0f, ship.landing.y), true);
            float most = -1f;
            foreach (var d in ship.decks)
                foreach (var r in d.rooms)
                {
                    if (r.kind is Quarter.Lift or Quarter.Cabin or Quarter.Cockpit or Quarter.Hall) continue;
                    var b = r.box.Grown(-0.4f);
                    for (float x = b.x0; x <= b.x1; x += 0.5f) for (float z = b.z0; z <= b.z1; z += 0.5f) foreach (bool longways in new[] { true, false })
                    {
                        float free = 0f;
                        for (int i = -3; i <= 3; i++) for (int k = -2; k <= 2; k++)
                        {
                            float u = i * 0.8f, v = k * 0.8f;
                            var p = longways ? new Vector3(x + v, 0f, z + u) : new Vector3(x + u, 0f, z + v);
                            if (b.Has(new Vector2(p.x, p.z)) && (ship.Inside(d.number, p, 0.34f) - p).sqrMagnitude < 0.0004f) free += 1f / (1f + 0.12f * (Mathf.Abs(i) + Mathf.Abs(k)));
                        }
                        // Among the bunks and tables rather than on the bridge, where it is the same
                        if (r.kind is Quarter.Mess or Quarter.Bunks or Quarter.Lounge or Quarter.Hold) free += 0.6f;
                        if (free > most) { most = free; best = (d.number, new Vector3(x, 0f, z), longways); }
                    }
                }
            return best;
        }

        /// <summary>Everybody else is away for as long as it lasts, and those it is about stand on their marks.</summary>
        Quarrel Sets()
        {
            bool orion = hands_.Exists(h => h.id == "orion");
            var q = new Quarrel { dead = !save.station.CroxianSpared, walker = walker, pack = pack };
            Unmeet();
            hands_.Clear();
            if (party != null) foreach (var c in party.Imported) c.elsewhere = true;
            var (to, middle, longways) = Arena(decks);
            if (rooms != null) Destroy(rooms.gameObject);
            deck = space.aboard = to;
            rooms = DecksView.Begin(inside, decks, to, outdoors);
            Lit_();
            Lands();
            q.middle = middle;
            q.along = longways ? Vector3.forward : Vector3.right;
            q.across = longways ? Vector3.right : Vector3.back;
            // Filmed from where there is more room
            var high = new Vector3(0f, 1.4f, 0f);
            q.side = decks.Sees(deck, middle + high, middle + high + q.across * 3.6f) >= decks.Sees(deck, middle + high, middle + high - q.across * 3.6f) ? 1f : -1f;
            q.across *= q.side;
            Player_ Puts_(string id, PrologueActor body, float u, float v, float turn)
            {
                body.pace = 0f; body.walk = 0f;
                body.Wield(null);
                var p = new Player_ { id = id, name = id == "me" ? "" : CompanionFile.Get(id).name.ToUpperInvariant(), actor = body, at = decks.Inside(deck, middle + q.along * u + q.across * v, 0.34f), yaw = turn };
                body.ground = p.at; body.yaw = turn; body.Calm(); body.Pose(0f);
                q.all.Add(p);
                return p;
            }
            PrologueActor Cast_(string id) => PrologueActor.Cast(CompanionFile.Get(id).name, CompanionFile.Get(id).Look(catalog), catalog, inside);
            float ahead = Direction(Flat(q.along));
            q.malia = Puts_("malia", Cast_("malia"), -1.15f, 0f, q.dead ? ahead + 180f : ahead);
            q.nico = Puts_("nico", Cast_("nico"), q.dead ? 1.9f : 1.15f, 0f, ahead + 180f);
            q.malia.on = q.nico; q.nico.on = q.malia;
            if (!q.dead) { q.croxian = Puts_("croxian", Cast_("croxian"), -1.7f, -1.5f, ahead); q.croxian.on = q.malia; }
            // Whoever is there and has nothing to say stands on the far side of it
            if (orion) q.orion = Puts_("orion", Cast_("orion"), -2.6f, -1.1f, ahead);
            q.me = Puts_("me", walker, 1.9f, -1.6f, ahead + 180f);
            feet = q.me.at; facing = q.me.yaw;
            if (q.dead) { Prints(q); q.alone = true; }
            quarrel = q;
            q.says = q.malia; q.hears = q.nico;
            return q;
        }

        /// <summary>The photograph: both of them outside the farmhouse, that summer.</summary>
        void Prints(Quarrel q)
        {
            q.photo = new GameObject("Photograph").transform;
            q.photo.SetParent(inside, false);
            var pen = new Pen();
            pen.Paint(new Color(0.86f, 0.83f, 0.76f)).Box(new Vector3(0f, 0f, 0.0015f), new Vector3(PhotoWide + 0.012f, PhotoWide / 1.5f + 0.012f, 0.002f));
            Shown.Under(q.photo, pen, "Photograph", false);
            var paper = Resources.Load<Texture2D>("Malia/Photo");
            if (paper == null) return;
            float w = PhotoWide * 0.5f, h = w / 1.5f;
            var mesh = new Mesh { name = "Picture" };
            // It is looked at from where -z points
            mesh.vertices = new[] { new Vector3(-w, -h, -0.0012f), new Vector3(-w, h, -0.0012f), new Vector3(w, h, -0.0012f), new Vector3(w, -h, -0.0012f) };
            mesh.uv = new[] { new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(1f, 0f) };
            mesh.normals = new[] { Vector3.back, Vector3.back, Vector3.back, Vector3.back };
            mesh.triangles = new[] { 0, 1, 2, 0, 2, 3 };
            mesh.RecalculateBounds();
            var material = new Material(Resources.Load<Material>("Nightmare/BurningWorld")) { name = "Photograph" };
            material.SetTexture("_BaseMap", paper);
            material.SetColor("_Tint", new Color(0.92f, 0.90f, 0.86f));
            material.SetColor("_Air", Color.black);
            material.SetFloat("_Drift", 0f);
            Shown.Mesh(q.photo, mesh, material, "Picture", false);
        }
        const float PhotoWide = 0.18f;

        // ------------------------------------------------------------ what they do

        /// <summary>"p:malia&gt;nico@400" is a blow after 400 milliseconds.</summary>
        IEnumerator Beats(Quarrel q, string beat)
        {
            var parts = beat.Split('@');
            if (parts.Length > 1) for (float t = 0f, until = int.Parse(parts[1]) / 1000f; t < until; t += Time.deltaTime) { if (quarrel != q || q.fights || skipped_) yield break; yield return null; }
            if (quarrel != q || q.fights) yield break;
            string what = parts[0].Split(':')[0], who = parts[0].Contains(":") ? parts[0].Split(':')[1] : "";
            Player_ m = q.malia, n = q.nico;
            var way = new Vector3(n.at.x - m.at.x, 0f, n.at.z - m.at.z).normalized;
            switch (what)
            {
                case "close": if (q.dead) n.goal = m.at + way * 1.3f; else m.goal = n.at - way * 1.12f; break;
                case "p": case "shove":
                {
                    var by = q.all.Find(p => p.id == who.Split('>')[0]);
                    var on_ = q.all.Find(p => p.id == who.Split('>')[1]);
                    q.blows = 1.7f;
                    // A step closer first, if it takes one
                    for (float t = 0f; t < 0.7f && Flat(on_.at - by.at).magnitude > 1.3f; t += Time.deltaTime) { by.goal = on_.at + (by.at - on_.at).normalized * 1.1f; q.blows = 1.7f; yield return null; }
                    if (quarrel != q || q.fights) yield break;
                    Sound(swing, 0.4f);
                    if (what == "shove") { by.shove = 0f; for (float t = 0f; t < 0.18f; t += Time.deltaTime) yield return null; Lands_(q, by, on_, 0.35f, 2.6f); }
                    else by.actor.Attack();
                    break;
                }
                case "down": q.all.Find(p => p.id == who).downTo = 1f; q.blows = 2.2f; Sound(thud, 0.9f, 0.8f); break;
                case "up": q.all.Find(p => p.id == who).downTo = 0f; break;
                case "part":
                {
                    // He comes between them, and holds them apart
                    var mid = (m.at + n.at) * 0.5f;
                    if (Flat(n.at - m.at).magnitude < 0.3f) way = q.along;
                    var c = q.croxian;
                    if (Flat(c.at - mid).magnitude > 1.6f) c.at = decks.Inside(deck, mid - q.across * 1.6f, 0.34f);
                    c.goal = mid - q.across * 0.35f; c.on = null; c.spread = 1f;
                    m.goal = mid - way * 1.25f; n.goal = mid + way * 1.25f;
                    m.downTo = n.downTo = 0f;
                    q.blows = 2.4f;
                    Sound(thud, 0.6f);
                    for (float t = 0f; t < 2.3f; t += Time.deltaTime) yield return null;
                    c.spread = 0f; c.on = m;
                    c.goal = c.at - q.across * 0.55f;
                    break;
                }
                case "show": q.alone = false; q.held = 1; break;
                case "drop": if (q.photo != null) { q.held = 2; q.fell = 0f; q.from = q.photo.position; q.to = decks.Inside(deck, Vector3.Lerp(m.at, n.at, 0.45f), 0.1f) + new Vector3(0f, 0.012f, 0f); } break;
                case "leave":
                    // Out, past Nico, and she does not look back
                    m.on = null;
                    m.goal = decks.Inside(deck, m.at - q.along * 3.4f - q.across * 0.6f, 0.36f);
                    break;
            }
        }

        /// <summary>It got them.</summary>
        void Lands_(Quarrel q, Player_ by, Player_ on_, float hard, float away)
        {
            var way = new Vector3(on_.at.x - by.at.x, 0f, on_.at.z - by.at.z).normalized;
            on_.actor.Flinch(by.actor.Slant, hard);
            on_.push = way * away;
            Sound(thud, 0.8f);
            jolted = Mathf.Max(jolted, 0.55f);
        }

        void Plays(Quarrel q, Player_ p, float dt)
        {
            var a = p.actor;
            if (a == null) return;
            float goes = 0f;
            Vector3? line = null;
            if (p.goal is Vector3 goal)
            {
                var to = Flat(goal - p.at);
                float step = Mathf.Min(to.magnitude, 1.75f * dt);
                if (to.magnitude < 0.05f) p.goal = null;
                else { line = new Vector3(to.normalized.x, 0f, to.normalized.y); p.at += line.Value * step; goes = 1.75f; }
            }
            if (a.Attacking && p.on != null && Flat(p.on.at - p.at).magnitude > 1.05f) p.at += Quaternion.Euler(0f, p.yaw, 0f) * Vector3.forward * (a.Rush * dt);
            p.at += p.push * dt;
            p.push = Vector3.MoveTowards(p.push, Vector3.zero, dt * 7f);
            var was = p.at;
            p.at = decks.Inside(deck, p.at, 0.34f);
            // Whatever stands there, they stop in front of it
            if (goes > 0f && (was - p.at).sqrMagnitude > 0.0001f && Flat(p.goal.Value - p.at).magnitude < 0.6f) p.goal = null;
            float want = p.on != null && p.on.actor != null ? Direction(Flat(p.on.at - p.at)) : line is Vector3 l && p.spread <= 0f ? Direction(Flat(l)) : p.spread > 0f ? Direction(Flat(q.across)) : p.yaw;
            // Until she hears Nico she has her back to the room
            if (!(p == q.malia && q.alone)) p.yaw = Mathf.MoveTowardsAngle(p.yaw, want, 420f * dt);
            a.stray = goes > 0f && line is Vector3 ahead ? Mathf.DeltaAngle(p.yaw, Direction(Flat(ahead))) : 0f;
            a.pace = Mathf.MoveTowards(a.pace, goes, dt * 14f);
            p.down = Mathf.MoveTowards(p.down, p.downTo, dt * (p.downTo > p.down ? 3.4f : 1.3f));
            float kneels = Mathf.SmoothStep(0f, 1f, p.down);
            bool talks = q.says == p && voice_ != null && voice_.isPlaying;
            a.kneel = kneels;
            a.hunch = 20f * kneels + (talks ? 2f + 1.6f * Mathf.Sin(Time.time * 2.3f) : 0f);
            a.headPitch = -6f * kneels + (talks ? 2.6f * Mathf.Sin(Time.time * 6.1f) : 0f) + (p == q.malia && q.photo != null && q.held == 0 ? 24f : 0f);
            a.poised = q.blows > 0f && (p == q.malia || p == q.nico) && p.down < 0.2f && a.pace < 0.2f;
            Arms_(q, p, a, dt);
            a.ground = p.at; a.yaw = p.yaw;
            a.Pose(dt);
            if (a.Struck && p.on != null && Flat(p.on.at - p.at).magnitude < 1.75f) Lands_(q, p, p.on, 0.6f, 1.5f);
        }

        void Arms_(Quarrel q, Player_ p, PrologueActor a, float dt)
        {
            a.leftArm.much = Mathf.MoveTowards(a.leftArm.much, 0f, dt * 4f);
            a.rightArm.much = Mathf.MoveTowards(a.rightArm.much, 0f, dt * 4f);
            if (p.shove < 0.55f)
            {
                p.shove += dt;
                float k = Mathf.Sin(Mathf.Clamp01(p.shove / 0.55f) * Mathf.PI);
                a.leftArm = (new Vector3(-82f, 0f, 8f), new Vector3(Mathf.Lerp(-70f, -6f, k), 0f, 0f), Mathf.Clamp01(k * 1.6f));
                a.rightArm = (new Vector3(-82f, 0f, -8f), new Vector3(Mathf.Lerp(-70f, -6f, k), 0f, 0f), Mathf.Clamp01(k * 1.6f));
            }
            if (p.spread > 0f)
            {
                a.leftArm = (new Vector3(-16f, 0f, -72f), new Vector3(-12f, 0f, 0f), Mathf.MoveTowards(a.leftArm.much, 1f, dt * 9f));
                a.rightArm = (new Vector3(-16f, 0f, 72f), new Vector3(-12f, 0f, 0f), Mathf.MoveTowards(a.rightArm.much, 1f, dt * 9f));
            }
            if (p == q.malia && q.photo != null && q.held < 2 && !a.Attacking && !a.Shaken && p.shove > 0.5f)
                a.rightArm = q.held == 0 ? (new Vector3(-34f, 0f, -8f), new Vector3(-72f, -22f, 0f), Mathf.MoveTowards(a.rightArm.much, 1f, dt * 9f))
                    : (new Vector3(-74f, 0f, -4f), new Vector3(-14f, 0f, 0f), Mathf.MoveTowards(a.rightArm.much, 1f, dt * 9f));
        }

        /// <summary>The photograph goes where her hand goes, until she lets go of it.</summary>
        void Held(Quarrel q, float dt)
        {
            if (q.photo == null) return;
            var a = q.malia.actor;
            if (q.held < 2)
            {
                var palm = a.PalmOf("R", new Vector3(0f, -0.6f, 0f));
                var eyes = q.held == 0 ? a.Head.position + Quaternion.Euler(0f, q.malia.yaw, 0f) * new Vector3(0f, 0.04f, 0.10f) : q.nico.actor.Head.position + new Vector3(0f, 0.06f, 0f);
                q.photo.rotation = Quaternion.LookRotation(palm - eyes);
                q.photo.position = palm + q.photo.up * 0.07f;
                return;
            }
            q.fell = Mathf.MoveTowards(q.fell, 1f, dt / 0.9f);
            var p = Vector3.Lerp(q.from, q.to, q.fell);
            p.y = Mathf.Lerp(q.from.y, q.to.y, q.fell * q.fell);
            q.photo.position = p;
            q.photo.rotation = Quaternion.Slerp(q.photo.rotation, Quaternion.LookRotation(Vector3.down, q.along + q.across * 0.4f), q.fell);
        }

        // ------------------------------------------------------------ the fight

        /// <summary>Malia de Toro with her bare hands. She steps aside for the walls and nobody else.</summary>
        class FoeMalia : Nostravector.Foe
        {
            readonly Player_ her, nico;
            readonly Func<Vector3, Vector3> clear;
            readonly Func<bool> here;
            public FoeMalia(Player_ her, Player_ nico, int level, Func<Vector3, Vector3> clear, Func<bool> here, string armed = null)
            {
                this.her = her; this.nico = nico; this.clear = clear; this.here = here; this.level = level;
                name = CompanionFile.Get("malia").name;
                fists = 1.15f;
                fire = 0.12f; wit = 0.10f;
                // With her sword it is no longer about a bruise (SpaceUlmira.cs)
                weapon = armed;
                if (armed != null) fire = 0.20f;
                her.actor.Wield(armed);
            }
            public override PrologueActor Body => her.actor;
            public override bool Here => here();
            public override void Go(Vector2 speed, bool dashing, float face, float dt)
            {
                her.at += new Vector3(speed.x, 0f, speed.y) * dt;
                var off = her.at - nico.at;
                off.y = 0f;
                if (off.sqrMagnitude < 0.49f && off.sqrMagnitude > 1e-6f) her.at = nico.at + off.normalized * 0.7f;
                her.at = clear(her.at);
                her.yaw = Mathf.MoveTowardsAngle(her.yaw, face, 620f * dt);
                her.actor.pace = dashing ? 0f : Mathf.MoveTowards(her.actor.pace, speed.magnitude, dt * 22f);
                her.actor.stray = !dashing && speed.sqrMagnitude > 0.09f ? Mathf.DeltaAngle(her.yaw, Mathf.Atan2(speed.x, speed.y) * Mathf.Rad2Deg) : 0f;
                her.actor.ground = her.at; her.actor.yaw = her.yaw;
                her.actor.Pose(dt);
            }
            public override void End(bool? won) { her.actor.Calm(); her.actor.cheer = 0f; }
        }

        /// <summary>
        /// The player is Nico until one of them is down. Malia says what she always says in a fight, though not over the photograph: then she says nothing.
        /// </summary>
        IEnumerator Faces_her(Quarrel q)
        {
            Player_ m = q.malia, n = q.nico;
            for (float t = 0f; t < 0.5f; t += Time.deltaTime) yield return null;
            Attends(false);
            foreach (var p in q.all) { p.goal = null; p.push = Vector3.zero; p.down = p.downTo = 0f; p.actor.kneel = p.actor.hunch = p.actor.headPitch = p.actor.headYaw = 0f; p.actor.leftArm.much = p.actor.rightArm.much = 0f; p.actor.Calm(); }
            if (q.photo != null) q.photo.gameObject.SetActive(false);
            walker = me.actor = n.actor;
            pack = null;
            feet = n.at; facing = orbit = n.yaw;
            going = Vector2.zero;
            wished = dodged = 0f;
            tilt = 14f;
            placed = false;
            q.fights = true;
            var her = CompanionFile.Get("malia");
            bout.Begin(new FoeMalia(m, n, Mathf.Max(save.growth.Level, her.level), p => decks.Inside(deck, p, 0.36f), () => quarrel == q && q.fights), "YOU ARE NICO", "FACE MALIA DE TORO");
            bout.Ends = won => won ? ("MALIA DE TORO", "IS ON HER KNEES") : ("NICO", "IS ON HER KNEES");
            int said = 0;
            float over = 0f, quiet = 0f;
            while (bout.On && over < 0.5f)
            {
                if (bout.Over) over += Time.deltaTime;
                quiet = voice_.isPlaying ? 0f : quiet + Time.deltaTime;
                if (!q.dead && quiet > 0.5f)
                {
                    // Her own words of a fight, each at its moment (CompanionLines.json)
                    int next = (said & 1) == 0 && !bout.Over ? 0 : bout.Fighting && (said & 4) == 0 && bout.Theirs < 0.66f ? 2 : bout.Fighting && (said & 8) == 0 && bout.Mine < 0.5f ? 3
                        : bout.Fighting && (said & 2) == 0 && bout.Mine < 0.25f ? 1 : bout.Fighting && (said & 16) == 0 && bout.Theirs < 0.30f ? 4 : -1;
                    if (next >= 0)
                    {
                        said |= 1 << next;
                        quiet = 0f;
                        Shouts(her.name.ToUpperInvariant(), her.villain[next], $"Companions/{her.voice}_Villain_{next + 1}", m.actor);
                    }
                }
                yield return null;
            }
            bool won_ = bout.Won;
            bout.Stop(null);
            q.fights = false;
            n.at = feet; n.yaw = facing;
            walker = me.actor = q.walker;
            pack = q.pack;
            feet = q.me.at; facing = q.me.yaw;
            m.actor.Body.Hush();
            Attends(true);
            foreach (var p in q.all) if (p.actor != null) p.actor.Body.gameObject.SetActive(true);
            if (q.photo != null) q.photo.gameObject.SetActive(true);
            (won_ ? m : n).down = (won_ ? m : n).downTo = 1f;
            q.shown = null;
            // Without him nobody comes between them. They have simply had enough
            if (!q.dead) yield break;
            q.held = 0; q.sees = "pair"; q.says = null;
            for (float t = 0f; t < 1.6f && !Skipped_(); t += Time.deltaTime) yield return null;
            m.downTo = n.downTo = 0f;
            for (float t = 0f; t < 1.4f && !Skipped_(); t += Time.deltaTime) yield return null;
        }

        // ------------------------------------------------------------ every frame

        void Quarrelled(Keys keys, float dt)
        {
            var q = quarrel;
            ui.Prompt(null);
            stand.Clear();
            foreach (var p in q.all) stand.Add(p.at);
            if (rooms.Tick(stand, dt)) Sound(swing, 0.07f, 0.55f);
            q.blows -= dt;
            if (!q.fights)
            {
                // What still flies about from the last blow
                if (!bout.On) bout.Tick(dt, view);
                foreach (var p in q.all) Plays(q, p, dt);
                Held(q, dt);
                Films_quarrel(q, dt);
                return;
            }
            keys.swap = 0;
            Turns(keys, dt);
            Leaps(keys, 0.4f, dt);
            var step = Moves(keys, null, 0f, dt);
            feet = decks.Inside(deck, feet + new Vector3(step.x, 0f, step.y), 0.36f);
            Poses(height, dt);
            q.nico.at = feet; q.nico.yaw = facing;
            // The others keep out of it, and look on
            foreach (var p in q.all)
            {
                if (p == q.malia || p == q.nico) continue;
                foreach (var o in new[] { q.malia, q.nico })
                {
                    var off = p.at - o.at;
                    off.y = 0f;
                    if (off.magnitude < 1.5f && off.magnitude > 0.01f) p.goal = p.at + off.normalized * 0.8f;
                }
                p.on = q.malia;
                Plays(q, p, dt);
            }
            me.at = feet; me.heading = facing;
            bout.Tick(dt, view);
            jolted = Mathf.Max(jolted, bout.TakeJolt());
            Peers(dt);
            foreach (var p in q.all) if (p != q.malia && p != q.nico) p.actor.Body.gameObject.SetActive(!InTheWay(p.at) && Flat(p.at - eye).magnitude > 0.9f);
        }

        /// <summary>Over a shoulder at whoever speaks, from the side when somebody strikes, and close to the photograph.</summary>
        void Films_quarrel(Quarrel q, float dt)
        {
            Player_ m = q.malia, n = q.nico, s = q.says ?? n, l = q.hears ?? m;
            Vector3 up = Vector3.up, from, to;
            float wide = 40f;
            q.since += dt;
            string shot = q.photo != null && q.sees is "photo" or "malia" && q.held < 2 ? q.sees + q.held : q.sees == "malia" ? "malia" : q.blows > 0f || q.sees == "pair" || q.says == null ? "pair" : s.id + ">" + l.id;
            if (shot != q.shown) q.since = 0f;
            var mid = (m.at + n.at) * 0.5f;
            Vector3 Eyes(Player_ p) => p.actor.Head.position + new Vector3(0f, 0.05f, 0f);
            if (shot.StartsWith("photo"))
            {
                // As the one who looks at it sees it
                to = q.photo.position;
                from = to - q.photo.forward * (0.36f - 0.02f * q.since) + q.photo.up * 0.02f;
                wide = 34f;
            }
            else if (shot == "malia0")
            {
                // Over her shoulder, at what she has in her hand
                var ahead = Quaternion.Euler(0f, m.yaw, 0f);
                to = q.photo.position + up * 0.05f;
                from = Eyes(m) + ahead * new Vector3(-0.46f, 0.30f, -0.52f + 0.02f * q.since);
                wide = 38f;
            }
            else if (shot.StartsWith("malia") && !shot.Contains(">"))
            {
                var ahead = Quaternion.Euler(0f, m.yaw, 0f);
                to = Eyes(m) - up * 0.04f;
                float hand = Vector3.Dot(ahead * Vector3.right, q.across) >= 0f ? 1f : -1f;
                from = to + ahead * new Vector3(0.62f * hand, 0.02f, 1.15f - 0.03f * q.since);
                wide = 34f;
            }
            else if (shot == "pair")
            {
                var line = Flat(n.at - m.at);
                float apart = Mathf.Max(line.magnitude, 1f), low = Mathf.Max(m.down, n.down);
                to = mid + up * (1.22f - 0.22f * low);
                from = mid + q.across * (2.35f + 0.55f * apart) + q.along * 0.5f + up * (1.5f - 0.1f * low);
                wide = 46f;
            }
            else
            {
                var back = l.at - s.at;
                back.y = 0f;
                back = back.sqrMagnitude > 0.01f ? back.normalized : q.along;
                to = Eyes(s) - up * 0.07f;
                from = l.at + back * 0.62f + q.across * 0.58f;
                from.y = Mathf.Lerp(Eyes(l).y + 0.02f, 1.62f, 0.5f);
                wide = 36f;
                // With somebody or something in between, from right in front of them
                if (q.all.Exists(p => p != s && p != l && Off(p.at, from, s.at) < 0.42f) || Off(l.at, from, s.at) < 0.24f || decks.Sees(deck, to, from) < 0.99f)
                {
                    from = to + back * 1.15f + q.across * 0.5f + up * 0.02f;
                    wide = 34f;
                }
                from -= back * (0.02f * q.since);
            }
            float roof = decks.Roof(deck, mid) - 0.3f;
            if (!shot.StartsWith("photo"))
            {
                from.y = Mathf.Clamp(from.y, 0.4f, roof);
                from = Vector3.Lerp(to, from, decks.Sees(deck, to, from));
            }
            // A cut from one to the next, and softly along with whoever moves
            if (shot != q.shown) { eye = from; focusAt = to; q.shown = shot; view.fieldOfView = wide; }
            else { float k = 1f - Mathf.Exp(-dt * (shot == "pair" ? 5f : 9f)); eye = Vector3.Lerp(eye, from, k); focusAt = Vector3.Lerp(focusAt, to, k); }
            jolted = Mathf.MoveTowards(jolted, 0f, dt * 2.2f);
            float shake = GameSettings.ReducedMotion ? 0f : jolted * 1.4f;
            view.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(focusAt - eye) * Quaternion.Euler(Mathf.Sin(Time.time * 71f) * shake, Mathf.Sin(Time.time * 57f) * shake, 0f));
            view.nearClipPlane = shot.StartsWith("photo") ? 0.05f : 0.25f;
            // Nobody stands right in front of the lens
            foreach (var p in q.all)
            {
                bool about = p == s || shot == "pair" && (p == m || p == n);
                p.actor.Body.gameObject.SetActive(about ? !shot.StartsWith("photo") || p == m : shot.StartsWith("photo") ? p == m : Flat(p.at - eye).magnitude > 0.55f && (p == l || Off(p.at, eye, focusAt) > 0.5f));
            }
        }

        /// <summary>How far somebody stands from the line between two places. Far, for whoever is not between them.</summary>
        static float Off(Vector3 at, Vector3 from, Vector3 to)
        {
            Vector2 line = Flat(to - from), off = Flat(at - from);
            float along = line.sqrMagnitude > 0.0001f ? Vector2.Dot(off, line) / line.sqrMagnitude : 0f;
            return along < 0.02f || along > 0.97f ? 9f : (off - line * along).magnitude;
        }
    }
}
