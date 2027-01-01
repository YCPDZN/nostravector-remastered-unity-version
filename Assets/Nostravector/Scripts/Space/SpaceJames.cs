using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// James Brown, Pontifex Maximus, in the ice below his own station: how they come down to him, the fight in three parts, and what the
    /// wanderer does with him in the end. That is the second of the choices which will be remembered. What a blow, a ring and a wave do is in SpaceKhazglar.cs.
    /// </summary>
    public partial class SpaceDirector
    {
        /// <summary>The station loads this scene to take them down to him (StationStorm.cs). It sets this first, and it is asked once.</summary>
        public static bool Below;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void NotBelow() => Below = false;

        /// <summary>Who it is that fights like this. Two more of them stand on the bridge of the Cygnus (SpaceCygnus.cs).</summary>
        class Rival
        {
            public string id, name, title, arms, hint, second, third, waits, her = "his";
            public Color light = new Color(1f, 0.16f, 0.17f);
            public Crypt.Line begins, speaks2, speaks3, beaten, spared, alone;
            /// <summary>The last leader of the galaxy, for a villain at the end of Chapter IV (SpaceCrown.cs), what they say in between, and whether they have got up again.</summary>
            public Crown.Leader heir;
            public Crypt.Line[] taunts;
            public bool risen;
            /// <summary>How long each move and each rest takes, against James Brown's, and how likely each move is.</summary>
            public float slow = 1f;
            /// <summary>How much of their strength comes back each time the player goes down. As much as the player takes off in one life, and the fight never ends.</summary>
            public float mends = 0.4f;
            public float reaps = 1f, charges = 1f, leaps = 1f, volleys = 1f, blinks = 1f, spirals = 1f, drags = 1f, prays;
            /// <summary>How far they like to be from whoever they fight, for those who would rather not be close. 0 for everybody else.</summary>
            public float keeps;
            /// <summary>How often they turn on their heel at the end of a charge, in the last part of the fight. 0 for once, perhaps.</summary>
            public int chains;
            /// <summary>The ground shakes with them, and the roof comes down. Not for somebody who only looks the part.</summary>
            public bool grand = true;
            /// <summary>So many blows of the player fell them, whatever they are struck with. 0 for somebody who has to be worn down.</summary>
            public int frail;
            public string Caps => name.ToUpperInvariant();
        }

        static readonly Rival Brown = new Rival
        {
            id = "james", name = "James Brown", title = "Pontifex Maximus of Terra Imperia", arms = "weapon.scythe.pontifex", hint = "Space to roll out of a ring or off his line, right mouse button to guard",
            second = "THE ICE IS COMING DOWN", third = "HE WILL DRAG YOU WITH HIM", waits = "James Brown is waiting for you to get up",
            begins = Crypt.Begins, speaks2 = Crypt.Second, speaks3 = Crypt.Third, beaten = Crypt.Beaten, spared = Crypt.Spared
        };

        class Pont
        {
            public enum Does { Waits, Stalks, Reaps, Charges, Leaps, Volleys, Blinks, Drags, Spirals, Prays, Rests, Howls, Kneels, Primes, Cracks }
            public const float Reap = 4.3f, Drop = 3.7f, Quake = 11f, Lane = 1.35f, Run = 14f;

            public PrologueActor actor;
            public Vector3 at, from, to;
            public float yaw, pace, up, health, most, time, next, wound, hard = 1f, blinked, prayedAt;
            public int phase = 1, whom, level, chained;
            public Does last = Does.Waits, does = Does.Waits;
            public bool fights, struck, sudden;
            public Rival who;
            /// <summary>While the floor is about to go off: true when it is the middle of it, and false when it is everything else.</summary>
            public bool? middle;
            public Vector3 Chest => at + new Vector3(0f, up + 1.35f, 0f);
            public void Set(Does what) { does = what; time = 0f; struck = false; }

            /// <summary>Whoever stands there should not, and which way is out of it.</summary>
            public Vector2? Threatens(Vector3 p)
            {
                if (does == Does.Primes)
                {
                    var from_ = Flat_(p - Cavern.Centre);
                    if (!(middle is bool inner) || (inner ? from_.magnitude > Inner + 0.4f : from_.magnitude < Outer - 0.4f)) return null;
                    var out_ = from_.sqrMagnitude > 0.01f ? from_.normalized : Vector2.right;
                    return inner ? out_ : -out_;
                }
                if (does == Does.Charges && !struck)
                {
                    var way = Flat_(to - from).normalized;
                    var rel = Flat_(p - from);
                    float aside = rel.x * way.y - rel.y * way.x;
                    return Vector2.Dot(rel, way) > -1f && Mathf.Abs(aside) < Lane + 0.5f ? new Vector2(way.y, -way.x) * (aside >= 0f ? 1f : -1f) : (Vector2?)null;
                }
                (Vector3 mid, float reach) = does switch { Does.Reaps when !struck => (at, Reap), Does.Leaps => (to, Drop), Does.Drags when time > 1.3f => (at, 4f), _ => (at, 0f) };
                var off = Flat_(p - mid);
                if (reach <= 0f || off.magnitude > reach + 0.4f) return null;
                return off.sqrMagnitude > 0.01f ? off.normalized : Vector2.right;
            }
            static Vector2 Flat_(Vector3 v) => new Vector2(v.x, v.z);
        }

        Pont pont;
        PrologueActor corpse;
        class Bolt_ { public Vector3 at, way; public float life; public Streak ball, tail; }
        readonly List<Bolt_> bolts_ = new List<Bolt_>();
        Streak lane, furnace, veil_;
        Light ember_;
        float spun, icefall, kindled = 1f;
        AudioClip beatClip;
        float beats;
        static readonly Color Blood_ = new Color(1f, 0.16f, 0.17f), Void_ = new Color(0.66f, 0.30f, 1f);

        // ------------------------------------------------------------ down there

        /// <summary>Straight from the stairs of the station, wherever their ship is. The save still says that they stand at its door.</summary>
        void ComesDown()
        {
            space.ground = new Grounded();
            space.docked = false;
            Arrive(false);
            StopAllCoroutines();
            vigour = MostVigour;
            ui.Flying(false);
            Delves(Crypt.Floor, false);
            doing = Doing.Walks;
            AudioDirector.Instance?.FadeMusic(0f, 1f);
            ui.Notice("BELOW THE RESEARCH STATION", cave.look.name.ToUpperInvariant(), 5f, "Something is beating down here");
        }

        /// <summary>The chamber has been put up, and he stands in the middle of it.</summary>
        void Forge()
        {
            Kindles();
            if (save.station.jamesBeaten) return;
            int level = Mathf.Max(18, save.growth.Level);
            pont = new Pont { who = Brown, level = level, hard = 1f + 0.012f * (level - 18), most = 4700f * Levels.Might(level - 15) };
            pont.health = pont.most;
            pont.actor = PrologueActor.Cast("James Brown", CompanionFile.Get("james-ti").Look(catalog), catalog, inside);
            pont.actor.pace = 0f;
            pont.actor.Wield(Brown.arms);
            kindled = 1f;
            Awaits();
        }

        /// <summary>The rings, lines and lights that such a fight needs.</summary>
        void Kindles()
        {
            curtain = new Streak[7];
            for (int i = 0; i < curtain.Length; i++) curtain[i] = Streak.Begin(inside, i % 2 == 0 ? new Color(1f, 0.10f, 0.12f) : new Color(0.62f, 0.72f, 1f), Streak.Kind.Aurora, "Curtain", 12);
            curtained = 0f;
            cave.shut = false;
            where = Streak.Begin(inside, Blood_, Streak.Kind.Ward, "Where it lands");
            shockwave = Streak.Begin(inside, new Color(1f, 0.34f, 0.32f), Streak.Kind.Wave, "Wave");
            glare = Streak.Begin(inside, Blood_, Streak.Kind.Ball, "Glare");
            lane = Streak.Begin(inside, Blood_, Streak.Kind.Stripe, "Where he runs");
            furnace = Streak.Begin(inside, Blood_, Streak.Kind.Ball, "His heart");
            veil_ = Streak.Begin(inside, Void_, Streak.Kind.Ball, "Gone");
            ember_ = new GameObject("His heart").AddComponent<Light>();
            ember_.transform.SetParent(inside, false);
            ember_.type = LightType.Point; ember_.color = Blood_; ember_.range = 7f; ember_.shadows = LightShadows.None;
            waved = 9f;
            beatClip ??= Sounds.Heart();
            if (voice_ == null) { voice_ = gameObject.AddComponent<AudioSource>(); voice_.playOnAwake = false; }
        }

        /// <summary>With his back to them, in front of the slab he was made on.</summary>
        void Awaits()
        {
            pont.Set(Pont.Does.Waits);
            pont.at = Cavern.Centre + new Vector3(0f, 0f, cave.aboard ? 13f : 9f);
            pont.yaw = 0f; pont.up = pont.pace = 0f;
        }

        void Unforge()
        {
            pont = null; corpse = null;
            pair = null; held_ = front = null; prayer = blessed = null;
            foreach (var b in bolts_) { if (b.ball != null) Destroy(b.ball.gameObject); if (b.tail != null) Destroy(b.tail.gameObject); }
            bolts_.Clear();
            lane = furnace = veil_ = surge_ = null;
            ember_ = null;
        }

        /// <summary>Everything of his, every frame while they walk about in there.</summary>
        void Lurks(float dt)
        {
            Volleyed(dt);
            Burns(dt);
            if (corpse != null) corpse.Pose(dt);
            if (pont == null) return;
            if (pont.fights) Wars(dt);
            else if (pont.does == Pont.Does.Waits && !scripted)
            {
                pont.actor.hunch = 8f;
                pont.actor.headPitch = 14f;
                if (feet.z > (pont.who == Disciple ? 55f : Cavern.HallLong + 6.5f)) StartCoroutine(Turns_round());
            }
            Stood_(dt);
        }

        void Stood_(float dt)
        {
            if (pont == null) return;
            var a = pont.actor;
            a.ground = pont.at + new Vector3(0f, pont.up, 0f);
            a.yaw = pont.yaw;
            a.pace = pont.pace;
            a.airborne = pont.does == Pont.Does.Leaps && pont.up > 0.05f;
            a.climb = pont.does == Pont.Does.Leaps ? (pont.time < 0.85f ? 3f : -3f) : 0f;
            if (pair != null && pont.does == Pont.Does.Kneels) { a.kneel = Mathf.MoveTowards(a.kneel, 1f, dt / 0.8f); a.headPitch = 18f * a.kneel; a.hunch = 14f * a.kneel; }
            a.Pose(dt);
        }

        /// <summary>The furnace in his chest: it lights the ice around him, and one can hear it.</summary>
        void Burns(float dt)
        {
            if (furnace == null || !cave.deep) return;
            var a = pont?.actor ?? corpse;
            if (a == null || !a.Body.gameObject.activeInHierarchy) { furnace.Hide(); ember_.intensity = 0f; return; }
            float fast = pont == null ? 0.6f : pont.fights ? 1.2f + 0.45f * pont.phase : 1f, beat = Mathf.Pow(Mathf.Max(0f, Mathf.Sin(Time.time * Mathf.PI * fast)), 4f);
            kindled = Mathf.MoveTowards(kindled, pont == null ? 0f : 1f, dt / 3.2f);
            var at = a.Bone("Chest").position + a.transform.forward * 0.16f + a.transform.up * 0.20f;
            furnace.Around(at, 0.50f + 0.25f * beat + (pont != null && pont.phase > 1 ? 0.20f : 0f), kindled * (0.16f + 0.30f * beat));
            ember_.transform.position = at + a.transform.forward * 0.9f;
            ember_.intensity = kindled * (0.9f + 1.8f * beat);
            if ((beats -= dt * fast) > 0f || kindled <= 0f) return;
            beats = 1f;
            float far = (a.ground - feet).magnitude;
            Sound(beatClip, kindled * Mathf.Lerp(0.55f, 0.10f, Mathf.Clamp01(far / 34f)), 0.85f);
        }

        // ------------------------------------------------------------ what he has to say

        /// <summary>One line of his. The scene stands still around it.</summary>
        IEnumerator Growls(Crypt.Line line, Action<float, float> film) => Growls(line, film, pont.who.Caps, pont.actor);

        /// <param name="who">Whoever moves their mouth, or null.</param>
        IEnumerator Growls(Crypt.Line line, Action<float, float> film, string name, PrologueActor who)
        {
            var clip = line.at == "" ? null : Resources.Load<AudioClip>(line.Recording);
            float length = clip != null ? clip.length : line.text.Length * 0.062f + 1.2f, rate = Mathf.Clamp(length * 0.82f / line.text.Length, 0.012f, 0.075f);
            if (clip != null) { voice_.clip = clip; voice_.volume = GameSettings.Master; voice_.Play(); }
            who?.Body.Speak(voice_, line.text, length);
            folk.Speak(name);
            // Not the last one's words under the next one's name, for a frame
            folk.Type("", 0);
            yield return null;
            // The first press shows all the words while the voice goes on, and the second goes on to the next line
            bool whole_ = false;
            for (float t = 0f; t < length + 0.5f; t += Time.deltaTime)
            {
                if (cave == null || pont == null && corpse == null && !parley) yield break;
                if (Skips_()) { skipped_ = true; break; }
                if (Onward_()) { if (whole_ || t >= line.text.Length * rate) break; whole_ = true; }
                folk.Type(line.text, whole_ ? line.text.Length : (int)(t / rate));
                Holds(Mathf.Min(Time.deltaTime, 0.05f));
                film(t, length);
                yield return null;
            }
            voice_.Stop();
            if (who != null) who.Body.Hush();
        }

        /// <summary>He says something while the fight goes on.</summary>
        void Roars(Crypt.Line line)
        {
            // Somebody without a word to say
            if (line.text == null) { Sound(Sounds.Roar(0), 0.7f, 0.75f); return; }
            var clip = line.at == "" ? null : Resources.Load<AudioClip>(line.Recording);
            party?.Hush();
            if (clip != null) { voice_.clip = clip; voice_.volume = GameSettings.Master; voice_.Play(); }
            pont.actor.Body.Speak(voice_, line.text, clip != null ? clip.length : 3f);
            ui.Speak(pont.who.Caps, line.text, clip != null ? clip.length : 0f);
            heardTill = Time.time + (clip != null ? clip.length : 1f + line.text.Length * 0.055f);
        }

        /// <summary>They have come close enough. The way back closes, and he turns round.</summary>
        IEnumerator Turns_round()
        {
            scripted = staged = true;
            skipped_ = false;
            cave.shut = true;
            doing = Doing.Delves;
            ui.Prompt(null);
            ui.Letterbox(true);
            folk.EndDuel();
            party?.Hush(true);
            regards = pont.at;
            if (cave.aboard) Plays_();
            var stand = new Vector3(Mathf.Clamp(feet.x, -3f, 3f), 0f, Mathf.Max(feet.z, Cavern.HallLong + 7f));
            feet = stand;
            Gathers(stand);
            Behind_(stand, Vector3.back);
            walker.Wield(null);
            Sound(warp, 0.4f, 0.6f);
            Vector3 from = pont.at, goal = stand + new Vector3(0f, 0f, 7.2f);
            // He does not hurry
            const float Long = 4.6f;
            bool rings = false;
            for (float t = 0f; t < Long && !skipped_; t += Time.deltaTime)
            {
                float dt = Mathf.Min(Time.deltaTime, 0.05f), k = Mathf.Clamp01((t - 1.1f) / 3.2f);
                if (Skips_()) skipped_ = true;
                pont.yaw = Mathf.MoveTowardsAngle(pont.yaw, 180f, (t > 0.5f ? 190f : 0f) * dt);
                if (pont.who == Disciple) pont.actor.kneel = 1f - Mathf.SmoothStep(0f, 1f, (t - 0.2f) / 1.0f);
                pont.actor.hunch = Mathf.Lerp(8f, 2f, k); pont.actor.headPitch = Mathf.Lerp(14f, 0f, k);
                var was = pont.at;
                pont.at = Vector3.Lerp(from, goal, Mathf.SmoothStep(0f, 1f, k));
                pont.pace = dt > 0f ? Mathf.Min(3.4f, (pont.at - was).magnitude / dt) : 0f;
                regards = pont.at;
                if (!rings && t > 0.6f) { rings = true; if (pont.who.grand) { cavern.flash = 1.2f; Sound(thud, 0.8f, 0.5f); } }
                Holds(dt);
                if (t < 1.7f) Shoots(pont.at + new Vector3(1.6f, 1.2f, 2.9f - 0.2f * t), pont.at + new Vector3(0f, 1.6f, 0f), 40f);
                else Shoots(feet + new Vector3(1.5f, 1.85f, -2.4f), pont.at + new Vector3(0f, 1.35f, 0f), Mathf.Lerp(44f, 34f, k));
                yield return null;
                if (pont == null) yield break;
            }
            pont.at = goal; pont.yaw = 180f; pont.pace = 0f; pont.actor.hunch = pont.actor.headPitch = 0f;
            regards = pont.at;
            folk.Skip(true);
            if (pont.who == Double) yield return Debates();
            else if (cave.pinnacle) { if (!skipped_ && !hisSaid) yield return Opens_needle(); }
            else if (!skipped_ && !hisSaid) yield return Growls(pont.who.begins, Around_him(0));
            if (pont == null) yield break;
            hisSaid = true;
            Squares();
        }
        bool hisSaid;

        /// <summary>Everything has been said, and it begins.</summary>
        void Squares()
        {
            folk.Hush();
            folk.Skip(false);
            staged = scripted = false;
            ui.Letterbox(false);
            doing = Doing.Walks;
            placed = false;
            orbit = facing = Direction(Flat(pont.at) - Flat(feet));
            tilt = 12f;
            vigour = MostVigour;
            pont.fights = true;
            pont.phase = 1;
            pont.next = 1.2f;
            pont.Set(Pont.Does.Stalks);
            unhurt = 0f;
            foreach (var a in allies) a.next = Random.Range(0.5f, 1.6f);
            ui.Notice(pont.who.title.ToUpperInvariant(), pont.who.Caps, 3.5f, pont.who.hint);
        }

        /// <summary>Those with them stand on either side.</summary>
        void Gathers(Vector3 stand)
        {
            int n = 0;
            foreach (var a in allies)
            {
                float s = a.who.file.id == "orion" ? -1f : a.who.file.id == "nico" ? 1f : (n % 2 == 0 ? -1f : 1f) * (2f + n / 2);
                n++;
                a.down = 0f;
                a.who.who.Put(cave.Inside(stand + new Vector3(s * 1.9f, 0f, -0.7f - Mathf.Abs(s) * 0.3f), 0.4f), 0f);
                a.who.who.actor.Wield(null);
                a.who.pack.Jumped();
            }
        }

        /// <summary>Whoever came along from the guild steps back in a row, where they are in nobody's way.</summary>
        /// <param name="away">From him to the player.</param>
        void Behind_(Vector3 stand, Vector3 away)
        {
            Counts_();
            var side = Vector3.Cross(Vector3.up, away);
            for (int i = 0; i < guests.Count; i++)
            {
                guests[i].down = 0f;
                var at = cave.Inside(stand + away * (4.6f + 1.3f * (i / 6)) + side * ((i % 6 - 2.5f) * 1.3f), 0.4f);
                band.Set(guests[i].guest, at, Direction(Flat(-away)));
            }
        }

        Action<float, float> Around_him(int shot)
        {
            Vector3 him = pont.at, me_ = feet, side = Vector3.Cross(Vector3.up, (him - me_).normalized), out_ = (me_ - him).normalized;
            return shot switch
            {
                0 => (t, l) => { if (t < l * 0.45f) Shoots(him + out_ * (2.9f - 0.12f * t) + side * 1.1f + new Vector3(0f, 0.9f, 0f), him + new Vector3(0f, 1.5f, 0f), 40f); else Shoots(him + out_ * (1.6f - 0.03f * t) - side * 0.5f + new Vector3(0f, 1.75f, 0f), him + new Vector3(0f, 1.68f, 0f), 30f); },
                1 => (t, _) => Shoots(me_ + out_ * 1.4f + side * (0.95f - 0.03f * t) + new Vector3(0f, 1.75f, 0f), him + new Vector3(0f, 0.95f, 0f), 38f),
                2 => (t, _) => Shoots(him + out_ * (1.45f - 0.03f * t) + side * 0.65f + new Vector3(0f, 0.95f, 0f), him + new Vector3(0f, 1.15f, 0f), 34f),
                _ => (t, _) => Shoots(him - out_ * 1.7f + side * (1.1f - 0.03f * t) + new Vector3(0f, 1.05f, 0f), me_ + new Vector3(0f, 1.45f, 0f), 42f)
            };
        }

        // ------------------------------------------------------------ the fight

        void Picks()
        {
            var k = pont;
            var can = new List<int> { 0, 0, 0 };
            for (int i = 0; i < Friends; i++)
            {
                if (Friend(i).down > 0f || !Friend(i).Shown) continue;
                can.Add(i + 1);
                if (Friend(i).guest != null) can.Add(0);
                // The one of two whom the player is not busy with has more time for them
                if (pair != null && held_ != front) { can.Add(i + 1); can.Add(i + 1); }
            }
            k.whom = can[Random.Range(0, can.Count)];
            if (k.who.risen && primed_ <= 0f) { k.last = Pont.Does.Primes; Starts(Pont.Does.Primes); return; }
            float far = (Flat(Whom(k.whom)) - Flat(k.at)).magnitude;
            var w = k.who;
            var wish = new List<(Pont.Does what, float much)>
            {
                (Pont.Does.Reaps, far < 4.6f ? 5f * w.reaps : 0f), (Pont.Does.Charges, (far > 5f ? 3f : 0.6f) * w.charges), (Pont.Does.Leaps, far > 3.5f && far < 13f ? 2f * w.leaps : 0f),
                (Pont.Does.Volleys, (far > 5f ? 2f : 0.7f) * w.volleys), (Pont.Does.Blinks, (far > 6f ? 2.2f : 1f) * w.blinks), (Pont.Does.Stalks, far > 4.6f && far < 9f ? 1f : 0f),
                (Pont.Does.Spirals, k.phase >= 2 ? 1.1f * w.spirals : 0f), (Pont.Does.Drags, k.phase >= 3 ? 2.4f * w.drags : 0f), (Pont.Does.Prays, Wishes_prayer(k))
            };
            float all = 0f;
            for (int i = 0; i < wish.Count; i++) { if (wish[i].what == k.last && wish[i].what != Pont.Does.Reaps) wish[i] = (wish[i].what, 0f); all += wish[i].much; }
            float luck = Random.value * all;
            var next = Pont.Does.Stalks;
            foreach (var (what, much) in wish) { if (much <= 0f) continue; next = what; if ((luck -= much) <= 0f) break; }
            if (pair != null) next = Shares_(next);
            k.last = next;
            Starts(next);
        }

        void Starts(Pont.Does next)
        {
            var k = pont;
            k.Set(next);
            k.from = k.at;
            switch (next)
            {
                case Pont.Does.Stalks: k.next = Random.Range(0.6f, 1.3f); break;
                case Pont.Does.Reaps: k.actor.haste = 1f; k.actor.Attack((k.sudden ? 0.34f : k.phase == 3 ? 0.42f : 0.60f) * k.who.slow); Sound(swing, 0.4f, 0.7f); break;
                case Pont.Does.Charges: Aims(); Sound(motor, 0.5f, 1.9f); break;
                case Pont.Does.Leaps: k.actor.squash = 1f; k.to = cave.Inside(Whom(k.whom), 0.8f); break;
                case Pont.Does.Blinks: if (k.who.keeps > 0f) k.to = Elsewhere(k); Sound(warp, 0.7f, 1.3f); impacts.Hit(k.Chest, Vector3.up, Void_, 1f); break;
                case Pont.Does.Drags: folk.Word("\u201CDOWN WITH ME!\u201D", 1.2f, Blood_); Sound(warp, 0.8f, 0.5f); break;
                case Pont.Does.Spirals: spun = 0f; Sound(warp, 0.5f, 0.8f); break;
            }
        }

        /// <summary>A straight line through whoever he means, as long as he can run.</summary>
        void Aims()
        {
            var k = pont;
            var way = Flat(Whom(k.whom)) - Flat(k.at);
            way = way.sqrMagnitude > 0.01f ? way.normalized : Ahead(k.yaw);
            k.from = k.at;
            k.to = cave.Inside(k.at + new Vector3(way.x, 0f, way.y) * Pont.Run, 0.7f);
        }

        void Wars(float dt)
        {
            var k = pont;
            var a = k.actor;
            float swift = (k.phase == 3 ? 1.3f : k.phase == 2 ? 1.14f : 1f) / k.who.slow;
            k.time += dt;
            k.pace = 0f;
            k.blinked = Mathf.Max(0f, k.blinked - dt);
            var goal = Whom(k.whom);
            float towards = Direction(Flat(goal) - Flat(k.at)), far = (Flat(goal) - Flat(k.at)).magnitude;
            void Turn_(float fast) => k.yaw = Mathf.MoveTowardsAngle(k.yaw, towards, fast * dt);
            a.poised = true;
            a.headPitch = a.headYaw = 0f;
            bool ring = false, line = false;
            if (Primes_(k, dt, swift)) { where.Hide(); lane.Hide(); return; }
            switch (k.does)
            {
                case Pont.Does.Stalks:
                    Turn_(300f);
                    if (k.who.keeps > 0f && far < k.who.keeps - 1.5f)
                    {
                        // He would rather not
                        k.pace = -2.6f / k.who.slow;
                        var back = Ahead(k.yaw);
                        k.at = cave.Inside(k.at - new Vector3(back.x, 0f, back.y) * (2.6f / k.who.slow * dt), 0.5f);
                    }
                    else if (far > Mathf.Max(2.8f, k.who.keeps))
                    {
                        k.pace = (3.6f + 0.7f * (k.phase - 1)) * (far > 9f ? 1.5f : 1f) / k.who.slow;
                        var way = Ahead(k.yaw);
                        k.at = cave.Inside(k.at + new Vector3(way.x, 0f, way.y) * (k.pace * dt), 0.5f);
                    }
                    if (k.time > k.next || far < 3.2f && k.time > 0.3f && k.who.keeps <= 0f) Picks();
                    break;

                case Pont.Does.Reaps:
                {
                    // All the way round
                    float wind = (k.sudden ? 0.62f : k.phase == 3 ? 0.72f : 0.95f) * k.who.slow;
                    if (!k.struck) { Turn_(220f); Marks_(k.at, Pont.Reap, k.time / wind); ring = true; if (far > 2.6f) { var on_ = Ahead(k.yaw); k.at = cave.Inside(k.at + new Vector3(on_.x, 0f, on_.y) * (2.6f * dt), 0.5f); } }
                    if (!k.struck && (a.Struck || k.time > 1.8f * k.who.slow)) { k.struck = true; Reaped(k.at); }
                    if (k.struck && !a.Attacking) { bool again = k.phase > 1 && !k.sudden && far < 5f && Random.value < 0.4f; k.sudden = again; if (again) Starts(Pont.Does.Reaps); else Rest_(0.8f / swift); }
                    break;
                }

                case Pont.Does.Charges:
                {
                    float wind = 0.82f / swift; const float Long = 0.46f;
                    if (k.time < wind)
                    {
                        if (k.time < wind - 0.28f) { Aims(); Turn_(500f); }
                        a.hunch = 22f * Mathf.Clamp01(k.time / 0.3f);
                        Lane(k.from, k.to, k.time / wind); line = true;
                        break;
                    }
                    if (!k.struck) { k.struck = true; hammered.Clear(); Sound(swing, 0.9f, 0.6f); Sound(blast, 0.4f, 1.3f); jolted = Mathf.Max(jolted, 0.5f); a.Attack(0.12f); }
                    float u = Mathf.Clamp01((k.time - wind) / Long);
                    var was = k.at;
                    k.at = cave.Inside(Vector3.Lerp(k.from, k.to, 1f - (1f - u) * (1f - u)), 0.45f);
                    k.pace = 9f;
                    haunt?.life.Burst(k.at + Vector3.up * 0.1f, 0.35f, 3);
                    for (int i = 0; i <= Friends; i++)
                    {
                        if (hammered.Contains(i) || Beside(Flat(Whom(i)), Flat(was), Flat(k.at)) > Pont.Lane) continue;
                        hammered.Add(i);
                        if (i == 0) { if (height < 1.3f) Wounds(17f * k.hard, k.at, "DODGED"); }
                        else if (Friend(i - 1).down <= 0f && !Friend(i - 1).Body.Untouchable) Knocks(i - 1, k.at, true);
                    }
                    if (u < 1f) break;
                    a.hunch = 0f;
                    // Later on he turns on his heel and comes back
                    if (k.phase == 3 && (k.who.chains > 0 ? k.chained < k.who.chains : !k.sudden && Random.value < 0.6f)) { k.chained++; k.sudden = true; Starts(Pont.Does.Charges); k.time = 0.25f; } else { k.sudden = false; Rest_((1.05f + 0.35f * k.chained) / swift); }
                    break;
                }

                case Pont.Does.Leaps:
                {
                    const float Crouch = 0.45f, Air = 0.85f;
                    if (k.time < Crouch) { Turn_(420f); k.to = cave.Inside(goal, 0.8f); k.from = k.at; a.hunch = 20f * Mathf.Clamp01(k.time / 0.3f); if (k.time + dt >= Crouch) Sound(swing, 0.7f, 0.6f); Marks_(k.to, Pont.Drop, 0.1f); ring = true; break; }
                    a.hunch = 0f;
                    float u = Mathf.Clamp01((k.time - Crouch) / Air);
                    k.at = Vector3.Lerp(k.from, k.to, u);
                    k.up = 3.8f * 4f * u * (1f - u);
                    Marks_(k.to, Pont.Drop, u); ring = true;
                    if (u < 1f) break;
                    k.up = 0f; a.squash = 1f;
                    Booms(k.to, Pont.Drop, 18f * k.hard, 1f);
                    ring = false;
                    Rest_(1.1f / swift);
                    break;
                }

                case Pont.Does.Volleys:
                {
                    // Out of the heart itself
                    float wind = 0.7f / swift;
                    Turn_(k.struck ? 120f : 420f);
                    a.leftArm = a.rightArm = (Vector3.zero, Vector3.zero, 0f);
                    a.hunch = k.struck ? Mathf.MoveTowards(a.hunch, 0f, dt * 60f) : -14f * Mathf.Clamp01(k.time / wind);
                    glare.Around(inside.TransformPoint(k.Chest), 0.6f + 1.3f * Mathf.Clamp01(k.time / wind), k.struck ? 0f : 1.4f * Mathf.Clamp01(k.time / wind));
                    if (!k.struck && k.time > wind)
                    {
                        k.struck = true;
                        int many = 3 + 2 * k.phase;
                        for (int i = 0; i < many; i++) Shoots_(k.yaw + (i - (many - 1) * 0.5f) * 11f, 13.5f);
                        Sound(zap, 0.8f, 0.6f); jolted = Mathf.Max(jolted, 0.35f);
                    }
                    if (k.time > wind + 0.45f) { a.hunch = 0f; Rest_(0.6f / swift); }
                    break;
                }

                case Pont.Does.Blinks:
                {
                    // Gone, and then behind somebody
                    bool gone = k.time < 0.42f;
                    a.Body.gameObject.SetActive(!gone);
                    if (gone) { if (k.who.keeps <= 0f) k.to = cave.Inside(goal - (Vector3)Way3(HeadingOf(k.whom)) * 2.3f, 0.6f); veil_.Around(inside.TransformPoint(k.time < 0.2f ? k.from + Vector3.up * 1.2f : k.to + Vector3.up * 1.2f), 2.4f * Mathf.Abs(Mathf.Cos(k.time / 0.42f * Mathf.PI)), 1.2f); break; }
                    veil_.Hide();
                    if (!k.struck)
                    {
                        k.struck = true;
                        k.at = k.to; k.yaw = Direction(Flat(goal) - Flat(k.at));
                        k.blinked = 1f;
                        Sound(warp, 0.6f, 1.6f);
                        impacts.Hit(k.Chest, Vector3.up, Void_, 1f);
                        if (k.who.keeps > 0f) { Starts(Pont.Does.Volleys); break; }
                        k.sudden = true;
                        Starts(Pont.Does.Reaps);
                    }
                    break;
                }

                case Pont.Does.Drags:
                {
                    // Towards him, and then the ground goes
                    float pull = Mathf.Clamp01(k.time / 0.4f) * (k.time < 1.75f ? 1f : 0f);
                    Turn_(160f);
                    a.leftArm = (new Vector3(-84f, 0f, -8f), new Vector3(-18f, 0f, 0f), pull);
                    a.hunch = 10f * pull;
                    if (pull > 0f)
                    {
                        if (!walker.Untouchable) Draws(ref feet, 5.6f * pull * dt);
                        lane.Between(inside.TransformPoint(k.Chest), inside.TransformPoint(feet + Vector3.up), 0.35f + 0.15f * Mathf.Sin(Time.time * 40f), 0.7f * pull);
                        line = true;
                        jolted = Mathf.Max(jolted, 0.22f);
                    }
                    if (k.time > 0.55f) { Marks_(k.at, Pont.Quake, (k.time - 0.55f) / 1.2f); ring = true; }
                    if (k.time < 1.75f || k.struck) { if (k.struck && k.time > 2.4f) Rest_(1.1f / swift); break; }
                    k.struck = true;
                    a.leftArm.much = 0f; a.hunch = 0f; a.squash = 1f;
                    Sound(blast, 0.95f, 0.55f); Sound(smash, 0.6f, 0.5f); jolted = 1.3f; cavern.flash = 1.2f;
                    shaken.Clear();
                    Ripple(k.at, Pont.Quake);
                    impacts.Break(k.at + Vector3.up * 0.3f);
                    ring = false;
                    break;
                }

                case Pont.Does.Spirals:
                {
                    // He turns, and it goes out in every direction
                    float every = k.phase == 3 ? 0.055f : 0.075f;
                    const float Wind = 0.6f, Long = 2.0f;
                    glare.Around(inside.TransformPoint(k.Chest), 1.5f, k.time < Wind + Long ? 1.1f : 0f);
                    a.hunch = -8f;
                    a.leftArm = (new Vector3(-20f, 0f, -72f), new Vector3(-8f, 0f, 0f), 1f);
                    if (k.time < Wind) break;
                    k.yaw += 260f * dt;
                    for (; spun < k.time - Wind && spun < Long; spun += every) { float g = spun * 290f; Shoots_(g, 8.5f); Shoots_(g + 180f, 8.5f); if ((int)(spun / every) % 4 == 0) Sound(zap, 0.35f, 1.2f); }
                    if (k.time < Wind + Long + 0.2f) break;
                    a.hunch = 0f; a.leftArm.much = 0f; glare.Hide();
                    Rest_(1.5f / swift);
                    break;
                }

                case Pont.Does.Prays:
                    Turn_(90f);
                    Prays_(dt);
                    break;

                case Pont.Does.Howls:
                    Turn_(120f);
                    a.hunch = -16f * Mathf.Clamp01(Mathf.Min(k.time / 0.35f, (2.1f - k.time) / 0.4f));
                    a.headPitch = -18f;
                    if (k.time > 2.1f) { a.hunch = 0f; Picks(); }
                    break;

                case Pont.Does.Rests:
                    // Now is the time to strike
                    a.hunch = 7f;
                    if (k.time > k.next) { a.hunch = 0f; Picks(); }
                    break;
            }
            if (!ring) where.Hide();
            if (!line) lane.Hide();
            if (k.does != Pont.Does.Volleys && k.does != Pont.Does.Spirals) glare.Hide();
            // Nobody walks through him
            if (k.up < 1f && k.does != Pont.Does.Blinks)
            {
                var off = Flat(feet) - Flat(k.at);
                if (off.magnitude < 0.75f) { off = off.sqrMagnitude > 0.001f ? off.normalized * 0.75f : Vector2.down * 0.75f; feet = cave.Inside(k.at + new Vector3(off.x, 0f, off.y), 0.38f); }
            }
            if (k.phase >= 2 && k.who.grand && (icefall -= dt) <= 0f)
            {
                icefall = k.phase == 3 ? 3.4f : 5.2f;
                Drops(feet + new Vector3(going.x, 0f, going.y) * 0.5f);
                if (k.phase == 3) Drops(cave.Inside(k.at + Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * new Vector3(0f, 0f, Random.Range(4f, 14f)), 1f));
            }
        }

        static Vector3 Way3(float heading) { float a = heading * Mathf.Deg2Rad; return new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)); }
        float HeadingOf(int k) => k <= 0 || k > Friends ? facing : Friend(k - 1).Heading;
        void Rest_(float seconds) { pont.Set(Pont.Does.Rests); pont.next = seconds; pont.sudden = false; pont.chained = 0; }

        /// <summary>Where somebody goes who would rather not be close: across the chamber, as far as there is room.</summary>
        Vector3 Elsewhere(Pont k)
        {
            Vector3 best = k.at; float most = 0f;
            for (int i = 0; i < 9; i++)
            {
                var p = cave.Inside(Cavern.Centre + Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * new Vector3(0f, 0f, Random.Range(4f, 17f)), 0.6f);
                float far = Mathf.Min((Flat(p) - Flat(feet)).magnitude, 14f);
                if (far > most) { most = far; best = p; }
            }
            return best;
        }

        /// <summary>Metres from a point to the way between two others.</summary>
        static float Beside(Vector2 p, Vector2 a, Vector2 b)
        {
            var way = b - a;
            float u = way.sqrMagnitude > 1e-5f ? Mathf.Clamp01(Vector2.Dot(p - a, way) / way.sqrMagnitude) : 0f;
            return (p - a - way * u).magnitude;
        }

        void Draws(ref Vector3 who, float far)
        {
            var off = Flat(pont.at) - Flat(who);
            if (off.magnitude < 1.4f) return;
            off = off.normalized * far;
            who = cave.Inside(who + new Vector3(off.x, 0f, off.y), 0.38f);
        }

        /// <summary>Red on the ice, all the way that he is going to run.</summary>
        void Lane(Vector3 from, Vector3 to, float u)
        {
            var way = Vector3.ProjectOnPlane(to - from, Vector3.up).normalized;
            var side = Vector3.Cross(Vector3.up, way) * Pont.Lane;
            Vector3 Up(Vector3 p) => inside.TransformPoint(new Vector3(p.x, 0.10f, p.z));
            lane.Edges(new[] { Up(from - side), Up(to - side) }, new[] { Up(from + side), Up(to + side) }, 0.35f + 1.0f * u * u);
        }

        void Reaped(Vector3 at)
        {
            Sound(swing, 0.9f, 0.55f); Sound(smash, 0.45f, 0.8f);
            jolted = Mathf.Max(jolted, 0.55f);
            Ripple(at, Pont.Reap + 0.6f);
            if ((Flat(feet) - Flat(at)).magnitude < Pont.Reap && height < 1.6f) Wounds(15f * pont.hard, at, "ROLLED CLEAR");
            for (int i = 0; i < Friends; i++) if (Friend(i).down <= 0f && !Friend(i).Body.Untouchable && (Flat(Friend(i).At) - Flat(at)).magnitude < Pont.Reap * 0.8f) Knocks(i, at, true);
        }

        // ------------------------------------------------------------ what comes out of his chest

        void Shoots_(float heading, float speed)
        {
            var way = Way3(heading);
            bolts_.Add(new Bolt_ { at = pont.at + way * 0.7f + new Vector3(0f, 1.15f, 0f), way = way * speed, life = 26f / speed, ball = Streak.Begin(inside, pont.who.light, Streak.Kind.Ball, "Bolt"), tail = Streak.Begin(inside, pont.who.light, Streak.Kind.Stripe, "Tail") });
        }

        void Volleyed(float dt)
        {
            for (int i = bolts_.Count - 1; i >= 0; i--)
            {
                var b = bolts_[i];
                b.at += b.way * dt;
                b.life -= dt;
                bool over = b.life <= 0f || !cave.Free(new Vector3(b.at.x, 0f, b.at.z), 0.1f);
                if (!over && !scripted && height < 1.1f && Beside(Flat(feet), Flat(b.at - b.way * dt), Flat(b.at)) < 0.55f)
                {
                    if (walker.Untouchable) { folk.Word("DODGED", 0.5f, null); b.life = Mathf.Min(b.life, 0.01f); }
                    else { Wounds(8f * (pont?.hard ?? 1f), b.at - b.way * 0.1f, "DODGED"); over = true; }
                }
                for (int k = 0; k < Friends && !over; k++) if (Friend(k).down <= 0f && !Friend(k).Body.Untouchable && (Flat(Friend(k).At) - Flat(b.at)).magnitude < 0.5f) { Knocks(k, b.at - b.way * 0.1f, false); over = true; }
                if (over)
                {
                    impacts.Hit(b.at, -b.way.normalized, Blood_, 0.3f);
                    Destroy(b.ball.gameObject); Destroy(b.tail.gameObject);
                    bolts_.RemoveAt(i);
                    continue;
                }
                b.ball.Around(inside.TransformPoint(b.at), 0.75f, 1.8f);
                b.tail.Between(inside.TransformPoint(b.at), inside.TransformPoint(b.at - b.way * 0.11f), 0.34f, 1.0f);
            }
        }

        // ------------------------------------------------------------ being hit

        Vector3? StruckJames(Vector3 from, float heading, float further, float sweep, float hurt)
        {
            var k = pont;
            if (!Fights || k.does == Pont.Does.Kneels || k.up > 1.6f || !k.actor.Body.gameObject.activeSelf) return null;
            var gap = Flat(k.at) - Flat(from);
            if (gap.magnitude > 1.9f + further || gap.magnitude > 0.8f && Mathf.Abs(Mathf.DeltaAngle(heading, Direction(gap))) > sweep + 14f) return null;
            if (k.does == Pont.Does.Rests) hurt *= 1.25f;
            if (k.does == Pont.Does.Cracks) hurt *= 4f;
            // He is not worn down: a few blows of the player do it, and those with them only help
            if (k.who.frail > 0) hurt = k.most / k.who.frail * ((Flat(from) - Flat(feet)).sqrMagnitude < 0.04f ? 1f : 0.2f);
            k.health = Mathf.Max(k.health - hurt, Mathf.Min(k.health, Owes_(k)));
            k.wound += hurt;
            impacts.Hit(k.Chest, new Vector3(gap.x, 0f, gap.y).normalized, Blood_, Mathf.Clamp01(hurt / 70f));
            if (k.wound > k.most * 0.075f && k.who.frail == 0 && Time.time > stilled && k.does is Pont.Does.Stalks or Pont.Does.Rests) { k.wound = 0f; k.actor.Flinch(0f, 0.8f); Rest_(0.7f); }
            if (k.health <= 0f && pair != null) { Vector3 chest = k.Chest; Fells_(held_); return chest; }
            if (k.health <= 0f) { k.health = 0f; if (k.who == Reaper) { Vector3 chest = k.Chest; Bends("croxian"); return chest; } if (k.who == Usurper || k.who == Imperarch) { Vector3 chest = k.Chest; Submits(); return chest; } StartCoroutine(cave.tower >= 0 || k.who == Remains || k.who == Disciple ? Lays_() : k.who == President ? Adjourns() : throned && k.who == emperor ? Abdicates() : k.who == Double ? Unmasked() : Falls_()); }
            else if (k.phase == 1 && k.health < k.most * 0.64f) Grows(2);
            else if (k.phase == 2 && k.health < k.most * 0.32f) Grows(3);
            return k.Chest;
        }

        void Grows(int phase)
        {
            var k = pont;
            k.phase = phase;
            if (k.does is Pont.Does.Primes or Pont.Does.Cracks) primed_ = 18f;
            Stills();
            Roars(phase == 2 ? k.who.speaks2 : k.who.speaks3);
            k.up = 0f; k.sudden = false;
            k.Set(Pont.Does.Howls);
            // He only shouts
            if (!k.who.grand) return;
            cavern.anger = phase == 2 ? 0.45f : 1f;
            cavern.flash = 1.4f;
            Sound(blast, 0.8f, 0.5f);
            jolted = 1f;
            shaken.Clear(); for (int i = 0; i <= Friends; i++) shaken.Add(i);
            Ripple(k.at, 9f);
            icefall = 2.4f;
        }

        /// <summary>Whatever he was doing with his body, he stops.</summary>
        void Stills()
        {
            var a = pont.actor;
            a.Body.gameObject.SetActive(true);
            a.leftArm.much = a.rightArm.much = 0f; a.hunch = a.headPitch = 0f;
            if (pont.does is Pont.Does.Primes or Pont.Does.Cracks) a.kneel = 0f;
            pont.middle = null;
            if (surge_ != null) surge_.Hide();
            where.Hide(); glare.Hide(); lane.Hide(); veil_.Hide();
        }

        bool Bars_James()
        {
            if (!Fights || scripted) return false;
            var k = pont;
            bool windup = !k.struck && k.does is Pont.Does.Reaps or Pont.Does.Charges or Pont.Does.Leaps or Pont.Does.Drags, open = k.does is Pont.Does.Rests or Pont.Does.Cracks;
            folk.Duel(k.who.name, k.health / k.most, 1f, vigour / MostVigour, 1f, k.Chest, false, windup && !k.struck, open, view, k.level, save.growth.Level);
            folk.Hold(Weapon_, Mathf.CeilToInt(vigour), Mathf.RoundToInt(MostVigour));
            folk.Phase(k.phase switch { 1 => "", 2 => k.who.second, _ => k.who.third });
            if (pair != null) Bars_other();
            calm = 0f;
            return true;
        }

        /// <summary>He was too much for them this time.</summary>
        void RetriesJames()
        {
            foreach (var r in rocks_) { if (r.rock != null) Destroy(r.rock.gameObject); if (r.ring != null) Destroy(r.ring.gameObject); }
            rocks_.Clear();
            foreach (var b in bolts_) { Destroy(b.ball.gameObject); Destroy(b.tail.gameObject); }
            bolts_.Clear();
            Stills();
            pont.fights = false;
            // What they have done to him still counts for something
            pont.health = Mathf.Min(pont.most, pont.health + pont.most * pont.who.mends);
            pont.phase = 1;
            pont.actor.Calm();
            Awaits();
            cavern.anger = 0f;
            cave.shut = false;
            feet = new Vector3(0f, 0f, 19f);
            facing = orbit = 0f;
        }

        // ------------------------------------------------------------ and what becomes of him

        IEnumerator Falls_()
        {
            yield return Sinks(true);
            if (pont == null) yield break;
            var k = pont;
            Vector3 way = toMe, side = Vector3.Cross(Vector3.up, -way);
            folk.Hush();
            folk.Skip(false);
            skipped_ = false;

            answer = null;
            folk.Ask($"Decide {k.who.her} fate", k.who.light, $"{k.who.name}  \u00b7  {k.who.title}", k.who.beaten.text, (k.who.her == "her" ? "Spare her." : "Spare him.", () => answer = true), (k.who.her == "her" ? "Kill her." : "Kill him.", () => answer = false));
            var film = Around_him(1);
            for (float t = 0f; answer == null; t += Time.deltaTime) { Holds(Mathf.Min(Time.deltaTime, 0.05f)); film(Mathf.Min(t, 12f), 12f); yield return null; if (pont == null) yield break; }
            folk.StopTalking();
            yield return null;
            if (answer == true) yield return k.who == Spy ? Vanishes(way) : Mercy(way); else yield return Mercies_none(way, side);
        }

        /// <summary>From whoever has gone down on one knee to the player.</summary>
        Vector3 toMe;

        /// <summary>Beaten: down on one knee, with everybody round them, and the last thing they have to say.</summary>
        IEnumerator Sinks(bool named)
        {
            scripted = staged = true;
            skipped_ = false;
            var k = pont;
            k.fights = false;
            party?.Hush(true);
            k.Set(Pont.Does.Kneels);
            k.up = 0f; k.pace = 0f;
            var a = k.actor;
            a.Calm();
            Stills();
            foreach (var r in rocks_) { Destroy(r.rock.gameObject); Destroy(r.ring.gameObject); }
            rocks_.Clear();
            foreach (var b in bolts_) { Destroy(b.ball.gameObject); Destroy(b.tail.gameObject); }
            bolts_.Clear();
            folk.EndDuel();
            cavern.anger = 0f; cavern.flash = k.who.grand ? 1.6f : 0f;
            if (k.who.grand) Sound(blast, 0.7f, 0.5f); else Sound(thud, 0.9f, 0.8f);
            doing = Doing.Delves;
            ui.Prompt(null);
            ui.Letterbox(true);
            if (named) ui.Notice(k.who.title.ToUpperInvariant(), k.who.Caps + " KNEELS", 3.6f);
            var gap = Flat(feet) - Flat(k.at);
            var way = toMe = gap.sqrMagnitude > 0.01f ? new Vector3(gap.x, 0f, gap.y).normalized : Vector3.back;
            k.yaw = Direction(new Vector2(way.x, way.z));
            regards = k.at;
            foreach (var m in allies) { m.down = 0f; m.who.who.actor.hunch = 0f; }
            Behind_(feet, way);
            var side = Vector3.Cross(Vector3.up, -way);
            for (float t = 0f; t < (named ? 3f : 1.4f); t += Time.deltaTime)
            {
                a.kneel = Mathf.SmoothStep(0f, 1f, t / 0.8f);
                a.headPitch = 18f * a.kneel; a.hunch = 14f * a.kneel;
                Holds(Mathf.Min(Time.deltaTime, 0.05f));
                Shoots(k.at + way * 4.0f + side * (2.2f - 0.2f * t) + new Vector3(0f, 0.95f, 0f), k.at + new Vector3(0f, 0.9f, 0f), 44f);
                yield return null;
                if (pont == null) yield break;
            }
            feet = cave.Inside(k.at + way * 2.5f, 0.4f);
            int n = 0;
            foreach (var m in allies)
            {
                float s = m.who.file.id == "orion" ? -1f : m.who.file.id == "nico" ? 1f : (n % 2 == 0 ? -1.9f : 1.9f);
                n++;
                m.who.who.Put(cave.Inside(feet + side * (s * 1.8f) + way * 0.9f, 0.4f), Direction(Flat(k.at) - Flat(feet)));
                m.who.who.actor.Wield(null);
                m.who.pack.Jumped();
            }
            Behind_(feet, way);
            folk.Skip(true);
            a.Wield(null);
            yield return Growls(k.who.beaten, Around_him(2));
        }

        /// <summary>He gets up, and he comes along.</summary>
        IEnumerator Mercy(Vector3 way)
        {
            var a = pont.actor;
            folk.Skip(true);
            var film = Around_him(0);
            yield return Growls(Crypt.Spared, (t, l) =>
            {
                float up = 1f - Mathf.SmoothStep(0f, 1f, (t - 5.2f) / 1.5f);
                a.kneel = up; a.headPitch = 18f * up; a.hunch = 14f * up;
                if (t < 5f) Shoots(pont.at + way * (1.5f - 0.02f * t) + Vector3.Cross(Vector3.up, way) * 0.55f + new Vector3(0f, 1.0f, 0f), pont.at + new Vector3(0f, 1.18f, 0f), 34f); else film(l, l);
            });
            if (pont == null) yield break;
            a.kneel = a.headPitch = a.hunch = 0f;
            folk.Hush();
            folk.Skip(false);
            var at = pont.at; float yaw = pont.yaw;
            Destroy(a.gameObject);
            pont = null;
            save.station.jamesSpared = save.station.jamesBeaten = true;
            var had = new List<Vector3>();
            var who = party.Join("james-ti", at, yaw);
            foreach (var m in allies) had.Add(m.who.who.at);
            Allies();
            for (int i = 0; i < allies.Count && i < had.Count; i++) allies[i].who.who.Put(had[i], 0f);
            who?.who.Put(at, yaw);
            Decided(true);
            ui.Notice("JAMES BROWN", "HE JOINS YOUR CREW", 5.5f, "He takes the same orders as everybody else. He has not forgiven you");
        }

        /// <summary>Nobody says anything. The light in his chest goes out.</summary>
        IEnumerator Mercies_none(Vector3 way, Vector3 side)
        {
            var a = pont.actor;
            var who = pont.who;
            voice_.Stop();
            cavern.hush = 1f;
            AudioDirector.Instance?.FadeMusic(0f, 0.8f);
            walker.Wield(camping?.InHand);
            Vector3 at = pont.at;
            bool struck = false;
            for (float t = 0f; t < 6.2f; t += Time.deltaTime)
            {
                float dt = Mathf.Min(Time.deltaTime, 0.05f);
                if (pont != null)
                {
                    // He lifts his head once more
                    a.headPitch = Mathf.Lerp(18f, -12f, Mathf.SmoothStep(0f, 1f, t / 1.4f));
                    if (t > 1.5f && !walker.Attacking && !struck) { struck = true; walker.Attack(); Sound(swing, 0.8f, 0.8f); }
                    if (struck && t > 2.05f) { folk.Flare(); Sound(thud, 1f, 0.5f); impacts.Hit(pont.Chest, -way, who.light, 0.8f); corpse = a; pont = null; }
                }
                else if (corpse != null)
                {
                    float fall = Mathf.Clamp01((t - 2.05f) / 1.3f);
                    corpse.kneel = 1f - Mathf.Clamp01(fall * 2f);
                    corpse.pace = -1f;
                    corpse.collapse = Mathf.Lerp(0.45f, 1f, fall);
                    corpse.hunch = corpse.headPitch = 0f;
                    corpse.ground = at;
                }
                if (pont == null) Burns(dt);
                Holds(dt);
                if (t < 2.05f) Shoots(at + way * 1.9f + side * 1.4f + new Vector3(0f, 0.85f, 0f), at + new Vector3(0f, 1.15f, 0f), 38f);
                else Shoots(at - way * (0.4f + 0.25f * (t - 2f)) + side * 3.1f + new Vector3(0f, 1.0f + 0.25f * (t - 2f), 0f), at + way * 0.7f + new Vector3(0f, 0.3f, 0f), 42f);
                yield return null;
                if (cave == null) yield break;
            }
            walker.Wield(null);
            cavern.hush = 0f;
            if (who == Spy) { Decides(false); ui.Notice(who.Caps, "IS DEAD", 5.5f, "Her files are yours, if anybody ever finds them"); yield break; }
            save.station.jamesSpared = false;
            save.station.jamesBeaten = true;
            Decided(false);
            ui.Notice("JAMES BROWN", "IS DEAD", 5.5f, "For good this time");
        }

        /// <summary>It is done, one way or the other, and everybody who was there has something to say about it.</summary>
        void Decided(bool mercy)
        {
            Settles_();
            Told_("james.beaten", 900f);
            bool counts = Fate.Choose(save.station, Fate.James, mercy);
            StartCoroutine(Judged(mercy ? Crypt.OfMercy : Crypt.OfDeath, mercy ? -12f : 10f, counts));
            Snapshot();
        }

        /// <summary>The way back is open, and they can go where they like again.</summary>
        void Settles_()
        {
            cave.shut = false;
            cavern.Opens(true);
            staged = scripted = false;
            ui.Letterbox(false);
            doing = Doing.Walks;
            placed = false;
            orbit = facing;
            tilt = 10f;
            vigour = MostVigour;
            Sound(ping, 0.5f, 0.6f);
        }

        IEnumerator Judged((string id, string who, string text, string at)[] says, float much, bool counts)
        {
            for (float t = 0f; t < 5.8f; t += Time.deltaTime) yield return null;
            foreach (var (id, who, text, at) in says)
            {
                if (!With(id)) continue;
                while (cave == null || scripted || leaving) { if (leaving) yield break; if (cave == null) break; yield return null; }
                if (cave == null) break;
                party?.Hush();
                var clip = at == "" ? null : Resources.Load<AudioClip>(at);
                float lasts = clip != null ? clip.length + 0.7f : 2.6f + text.Length * 0.05f;
                if (clip != null) { voice_.clip = clip; voice_.volume = GameSettings.Master; voice_.Play(); party?.Mate(id)?.who.actor.Body.Speak(voice_, text, clip.length); }
                ui.Speak(who, text, lasts);
                if (counts && much != 0f)
                {
                    var bond = save.standing.With(id);
                    bond.influence = Mathf.Clamp(bond.influence + much, 0f, 100f);
                    ui.Gain($"{CompanionFile.Get(id).name}: influence {(much < 0f ? "\u2212" : "+")}{Mathf.Abs(much):0}");
                }
                for (float t = 0f; t < lasts; t += Time.deltaTime) yield return null;
            }
            Snapshot();
            if (counts) yield return Remembers(0.6f);
        }

        /// <summary>Up the stairs again and out of the door, where the save says they are.</summary>
        IEnumerator Climbs()
        {
            doing = Doing.Delves;
            party?.Hush(true);
            ui.Prompt(null);
            Snapshot();
            AudioDirector.Instance?.FadeMusic(0.72f, 2f);
#if UNITY_EDITOR
            if (!real) { ui.Notice("THE PREVIEW", "ENDS HERE", 5f, "In the game these stairs lead back up to the station"); doing = Doing.Walks; yield break; }
#endif
            yield return To("Antarctica");
        }
    }
}
