using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// Taravesh and Tajiri Juko, both at once, before the heart of the Catharsis outpost. Tajiri goes for whoever is there; the priest keeps away, throws what he
    /// has, and prays for the other one until somebody makes him stop. Each of them fights like James Brown does (SpaceJames.cs), with rings and lines of his own.
    /// The user wants him to be nobody but the Exalted One in here: his name, Tajiri Juko, is for Carax.
    /// Only one of the two winds up a heavy blow at a time. When one is down the other gets worse. Neither dies: they are called back, and Carax is waiting.
    /// </summary>
    public partial class SpaceDirector
    {
        static readonly Rival Heir = new Rival
        {
            id = "tajiri", name = "The Exalted One", title = "Champion of Lord Zark", arms = "weapon.axe.obsidian", hint = "", light = new Color(1f, 0.26f, 0.14f),
            second = "HE IS ANGRY", third = "NOTHING HOLDS HIM BACK", waits = "They are both waiting for you to get up",
            slow = 0.96f, mends = 0.22f, reaps = 1.2f, charges = 1.5f, leaps = 1.3f, volleys = 0f, blinks = 0f, spirals = 0f, drags = 0f, chains = 2
        },
        Priest = new Rival
        {
            id = "taravesh", name = "Taravesh", title = "High Priest of Zark", arms = "weapon.scythe.obsidian", hint = "", light = new Color(0.70f, 0.34f, 1f),
            second = "HE LIKES IT", third = "HE WANTS MORE", waits = "They are both waiting for you to get up", begins = Outpost.Priest1, speaks2 = Outpost.PriestSecond, speaks3 = Outpost.PriestThird, beaten = Outpost.PriestEnds, alone = Outpost.PriestAlone,
            slow = 1.05f, mends = 0.22f, reaps = 0.5f, charges = 0f, leaps = 0f, volleys = 1.6f, blinks = 1.0f, spirals = 1.0f, drags = 0.6f, prays = 1.5f, keeps = 9f, grand = false
        };

        /// <summary>One of the two, and the rings and lights which are his own.</summary>
        class Duellist
        {
            public Pont p;
            public Streak where, lane, glare, veil;
            public float spun, prayed;
            public bool down;
            public bool Up => !down && p.fights;
        }
        List<Duellist> pair;
        /// <summary>Whose turn it is in the code, and whom the player is busy with.</summary>
        Duellist held_, front;
        float frontAt, beatsOn;
        bool pairSaid;
        /// <summary>The light that goes from the priest to the other one, and the shell of it round him.</summary>
        Streak prayer, blessed;
        /// <summary>He is being prayed for: little gets through to him.</summary>
        bool Blessed_ => pair != null && pair.Exists(h => h.Up && h.p.does == Pont.Does.Prays && h.p.time > 0.7f);
        Duellist Other(Duellist h) => pair?.Find(o => o != h);

        string Pair_goal
        {
            get
            {
                if (pair == null) return "";
                var up_ = pair.Where(h => !h.down).ToList();
                return up_.Count == 1 ? $"Beat {up_[0].p.who.name.Replace("The ", "the ")}" : Blessed_ ? "Taravesh is praying for the other one  \u00b7  strike him" : "Beat Taravesh and the Exalted One";
            }
        }

        /// <summary>Everything that Pont's fight uses is that of this one now.</summary>
        void Takes(Duellist h)
        {
            if (held_ != null) held_.spun = spun;
            held_ = h;
            pont = h?.p;
            if (h == null) return;
            where = h.where; lane = h.lane; glare = h.glare; veil_ = h.veil; spun = h.spun;
        }

        // ------------------------------------------------------------ they stand before the heart

        void Forges_pair()
        {
            pair = null; held_ = front = null;
            Kindles();
            if (save.station.xoBeaten) return;
            Pont Made(Rival who, WandererLook look, float most)
            {
                var p = new Pont { who = who, level = Outpost.Level, hard = 1f + 0.012f * (Outpost.Level - 18), most = most * Levels.Might(Outpost.Level - 15) };
                p.health = p.most;
                p.actor = PrologueActor.Cast(who.name, look, catalog, inside);
                p.actor.pace = 0f;
                p.actor.Wield(who.arms);
                return p;
            }
            pair = new List<Duellist>
            {
                new Duellist { p = Made(Heir, Person_("TajiriJuko", 0, "THE EXALTED ONE"), 5600f), where = where, lane = lane, glare = glare, veil = veil_ },
                new Duellist
                {
                    p = Made(Priest, Of_(Species.Grek, "Taravesh"), 4500f), where = Streak.Begin(inside, Void_, Streak.Kind.Ward, "Where it lands"), lane = Streak.Begin(inside, Void_, Streak.Kind.Stripe, "What he pulls with"),
                    glare = Streak.Begin(inside, Priest.light, Streak.Kind.Ball, "Glare"), veil = Streak.Begin(inside, Void_, Streak.Kind.Ball, "Gone")
                }
            };
            foreach (var h in pair) foreach (var s in new[] { h.where, h.lane, h.glare, h.veil }) s.Hide();
            prayer = Streak.Begin(inside, Priest.light, Streak.Kind.Stripe, "Prayer");
            blessed = Streak.Begin(inside, Priest.light, Streak.Kind.Ball, "Blessed");
            prayer.Hide(); blessed.Hide();
            Awaits_pair();
        }

        /// <summary>One on his knees before the heart, with his back to them, and the other beside him, who has seen them long ago.</summary>
        void Awaits_pair()
        {
            foreach (var h in pair)
            {
                Takes(h);
                bool priest = h.p.who == Priest;
                h.p.Set(Pont.Does.Waits);
                h.p.fights = false;
                h.p.at = Cavern.Centre + new Vector3(priest ? -2.6f : 3.0f, 0f, priest ? 11f : 8f);
                h.p.yaw = priest ? 0f : 190f; h.p.up = h.p.pace = 0f;
                h.p.actor.Body.gameObject.SetActive(true);
                h.p.actor.poised = false;
                h.p.actor.kneel = priest ? 1f : 0f;
                // On Carax: Malia looks at the altar as well, and the two dead stand side by side
                if (Tower && !priest) h.p.yaw = 0f;
                if (Tower && cave.tower == 4) h.p.at = Cavern.Centre + new Vector3(h == pair[0] ? -2.3f : 2.3f, 0f, 9f);
            }
            front = pair[0];
            Takes(front);
        }

        /// <summary>Everything of theirs, every frame while somebody walks about in there.</summary>
        void Duos(float dt)
        {
            Volleyed(dt);
            Pulses(dt);
            if (pair == null) return;
            if (!scripted && pair.TrueForAll(h => h.p.does == Pont.Does.Waits))
            {
                var him = pair[0].p;
                him.actor.headYaw = Mathf.Clamp(Mathf.DeltaAngle(him.yaw, Direction(Flat(feet) - Flat(him.at))), -50f, 50f);
                if (feet.z > Cavern.HallLong + 6.5f) StartCoroutine(!Tower ? Meets_pair() : cave.tower == 4 ? Meets_dead() : Meets_scorned());
            }
            foreach (var h in pair.ToArray())
            {
                Takes(h);
                if (h.p.fights) Wars(dt);
                if (pair == null) return;
                Stood_(dt);
            }
            Prayers();
            Preaching(dt);
            Fronts();
        }

        /// <summary>In a scene: only their bodies.</summary>
        void Stands_pair(float dt)
        {
            Pulses(dt);
            if (pair == null) return;
            foreach (var h in pair) { Takes(h); Stood_(dt); }
            Takes(front ?? pair[0]);
        }

        /// <summary>The heart behind them. One hears it everywhere in there.</summary>
        void Pulses(float dt)
        {
            if (Tower) return;
            float since = (Fights ? 0.8f : 1.15f) - beatsOn;
            cavern?.Swells(1f + 0.045f * Mathf.Exp(-since * 7f) * Mathf.Clamp01(since * 14f));
            if (save.station.outpost > 0 || (beatsOn -= dt) > 0f) return;
            beatsOn = Fights ? 0.8f : 1.15f;
            float far = (Flat(Cavern.Seat) - Flat(feet)).magnitude;
            Sound(beatClip ??= Sounds.Heart(), Mathf.Lerp(0.5f, 0.10f, Mathf.Clamp01(far / 60f)), 0.62f);
            if (cavern != null) cavern.flash = Mathf.Max(cavern.flash, 0.14f);
        }

        /// <summary>Whom the player means: the last one struck, or else the nearest that still stands.</summary>
        void Fronts()
        {
            if (front == null || front.down || Time.time - frontAt > 3.5f) front = pair.Where(h => !h.down).OrderBy(h => (Flat(h.p.at) - Flat(feet)).sqrMagnitude).FirstOrDefault() ?? pair[0];
            Takes(front);
        }

        /// <summary>For those who fight beside the player: the other one, so that nobody has both on them.</summary>
        Duellist Left_over()
        {
            if (front == null || front.down) return pair.Find(h => !h.down);
            return pair.Find(h => h != front && !h.down) ?? front;
        }

        /// <summary>Whoever stands there should not, whichever of them it comes from.</summary>
        Vector2? Warns_(Vector3 p)
        {
            foreach (var h in pair) if (h.Up && h.p.Threatens(p) is Vector2 out_) return out_;
            return null;
        }

        // ------------------------------------------------------------ what they have to say first

        IEnumerator Meets_pair()
        {
            Quiets();
            cave.shut = true;
            Duellist heir = pair[0], priest = pair[1];
            var stand = new Vector3(Mathf.Clamp(feet.x, -2f, 2f), 0f, Mathf.Max(feet.z, Cavern.HallLong + 7f));
            feet = stand; facing = 0f; regards = (heir.p.at + priest.p.at) * 0.5f;
            Gathers(stand);
            Sound(warp, 0.4f, 0.5f);
            Vector3 his = stand + new Vector3(2.5f, 0f, 8.6f), theirs = stand + new Vector3(-2.5f, 0f, 9.6f), from1 = heir.p.at, from2 = priest.p.at;
            // The two of them, and what is behind them
            float went = 0f;
            void Comes(float dt, float u1, float u2)
            {
                foreach (var (h, from, to, u) in new[] { (heir, from1, his, u1), (priest, from2, theirs, u2) })
                {
                    var was = h.p.at;
                    h.p.at = Vector3.Lerp(from, to, Mathf.SmoothStep(0f, 1f, u));
                    h.p.pace = dt > 0f ? Mathf.Min(3.4f, (h.p.at - was).magnitude / dt) : 0f;
                }
            }
            for (float t = 0f; t < 3.0f && !skipped_; t += Time.deltaTime)
            {
                if (Skips_()) skipped_ = true;
                Holds(Mathf.Min(Time.deltaTime, 0.05f));
                Shoots(new Vector3(0f, 1.1f + 0.05f * t, stand.z + 3f + 1.2f * t), Cavern.Seat + new Vector3(0f, 4.2f - 0.5f * t, 0f), 50f - 2f * t);
                yield return null;
                if (pair == null) yield break;
            }
            folk.Skip(true);
            if (!pairSaid && !skipped_)
            {
                yield return Growls(Outpost.Priest1, (t, l) =>
                {
                    float k = Mathf.Clamp01((t - l * 0.42f) / 1.3f);
                    priest.p.actor.kneel = 1f - Mathf.SmoothStep(0f, 1f, k);
                    if (k > 0.5f) priest.p.yaw = Mathf.MoveTowardsAngle(priest.p.yaw, 180f, 170f * Time.deltaTime);
                    Vector3 at = from2;
                    if (t < l * 0.40f) Shoots(at + new Vector3(-1.7f, 0.9f, -2.5f + 0.1f * t), at + new Vector3(0.2f, 1.35f, 0f), 40f); else Shoots(at + new Vector3(0.7f, 1.75f, -2.3f), at + new Vector3(0f, 1.75f, 0f), 36f);
                }, Priest.Caps, priest.p.actor);
                if (pair == null) yield break;
                priest.p.actor.kneel = 0f; priest.p.yaw = 180f; heir.p.yaw = 180f;
                if (!skipped_) yield return Growls(Outpost.Priest2, (t, _) => Shoots(from2 + new Vector3(-0.75f, 1.7f, -1.9f + 0.03f * t), from2 + new Vector3(0f, 1.78f, 0f), 34f), Priest.Caps, priest.p.actor);
                if (pair == null) yield break;
                if (!skipped_ && space.told.Contains("taravesh.met"))
                {
                    yield return Growls(Outpost.PriestKnows, (t, _) => Shoots(from2 + new Vector3(0.85f, 1.75f, -1.7f + 0.02f * t), from2 + new Vector3(0f, 1.8f, 0f), 31f), Priest.Caps, priest.p.actor);
                    if (pair == null) yield break;
                }
                // The other one has nothing to say. He only looks at them
                if (!skipped_) yield return Growls(Outpost.Priest3, (t, _) => Shoots(from1 + new Vector3(-0.8f, 1.55f, -1.9f + 0.05f * t), from1 + new Vector3(0f, 1.7f, 0f), 36f), Priest.Caps, priest.p.actor);
                if (pair == null) yield break;
                if (!skipped_) yield return Growls(Outpost.Priest4, (t, l) =>
                {
                    went = Mathf.Clamp01(t / Mathf.Max(3.6f, l * 0.85f));
                    Comes(Mathf.Min(Time.deltaTime, 0.05f), went, went);
                    regards = (heir.p.at + priest.p.at) * 0.5f;
                    Shoots(stand + new Vector3(1.7f, 2.0f, -3.0f), (heir.p.at + priest.p.at) * 0.5f + new Vector3(0f, 1.2f, 0f), 46f);
                }, Priest.Caps, priest.p.actor);
                if (pair == null) yield break;
            }
            pairSaid = true;
            heir.p.at = his; priest.p.at = theirs;
            foreach (var h in pair) { h.p.pace = 0f; h.p.yaw = 180f; h.p.actor.kneel = h.p.actor.headYaw = 0f; }
            Begins_pair();
        }

        void Begins_pair()
        {
            regards = pair[0].p.at;
            facing = 0f;
            Stirs();
            tilt = 12f;
            vigour = MostVigour;
            unhurt = 0f;
            foreach (var h in pair)
            {
                h.p.fights = true; h.down = false; h.prayed = 0f;
                h.p.phase = 1; h.p.chained = 0;
                // They do not both come at the same moment
                h.p.next = h == pair[0] ? 0.8f : 2.0f;
                h.p.Set(Pont.Does.Stalks);
            }
            foreach (var a in allies) a.next = Random.Range(0.5f, 1.6f);
            if (Tower && cave.tower == 4) ui.Notice($"LEVEL {CaraxTower.HawthorneLevel} AND {CaraxTower.OrionLevel}", "THOMAS HAWTHORNE AND ORION MASCAR", 4.5f, "Do not let them get you between them");
            else if (Tower) ui.Notice($"LEVEL {CaraxTower.PriestLevel}, BOTH OF THEM", "TARAVESH AND MALIA DE TORO", 4.5f, "Taravesh prays for her: strike him and he stops");
            else ui.Notice($"LEVEL {Outpost.Level}, BOTH OF THEM", "TARAVESH AND THE EXALTED ONE", 4.5f, "Taravesh prays for the other one: strike him and he stops");
        }

        // ------------------------------------------------------------ what Taravesh has to say while it goes on

        /// <summary>Until when somebody is being heard, for lines without a recording as well.</summary>
        float heardTill, sermonIn = 9f;
        int prayers_, broken_;
        readonly List<int> sermons = new List<int>();

        /// <param name="over">Even if he is in the middle of something else.</param>
        void Preaches(Crypt.Line line, bool over = false)
        {
            var priest = pair?.Find(h => h.p.who == Priest);
            // On Carax he may be alone
            if (pair == null && pont?.who == Zealot_ && (over || Time.time >= heardTill && !voice_.isPlaying)) { Roars(line); sermonIn = Mathf.Max(sermonIn, 7f); return; }
            if (priest == null || !over && (Time.time < heardTill || voice_.isPlaying)) return;
            var had = held_;
            Takes(priest);
            Roars(line);
            Takes(had);
            sermonIn = Mathf.Max(sermonIn, 7f);
        }

        /// <summary>He cannot keep his mouth shut for long, and says nothing twice before he has said it all.</summary>
        void Preaching(float dt)
        {
            var p = pair != null ? pair.Find(h => h.p.who == Priest) is Duellist priest && priest.Up ? priest.p : null : pont?.who == Zealot_ && pont.fights ? pont : null;
            if (p == null || scripted || vigour <= 0f || (sermonIn -= dt) > 0f || p.does is Pont.Does.Howls or Pont.Does.Prays or Pont.Does.Blinks || Time.time < heardTill || voice_.isPlaying) return;
            if (sermons.Count == 0) { sermons.AddRange(Enumerable.Range(0, Outpost.Sermons.Length)); for (int i = sermons.Count - 1; i > 0; i--) { int j = Random.Range(0, i + 1); (sermons[i], sermons[j]) = (sermons[j], sermons[i]); } }
            int n = sermons[sermons.Count - 1];
            sermons.RemoveAt(sermons.Count - 1);
            // That one is for Javek
            if (Outpost.Sermons[n].text.StartsWith("Thief") && party?.Mate("javek") == null) return;
            Preaches(Outpost.Sermons[n]);
            sermonIn = Random.Range(10f, 15f);
        }

        // ------------------------------------------------------------ how they share it

        static bool Heavy(Pont.Does d) => d is Pont.Does.Reaps or Pont.Does.Charges or Pont.Does.Leaps or Pont.Does.Drags or Pont.Does.Spirals;
        /// <summary>While one of them winds up the other waits, or does something smaller.</summary>
        Pont.Does Shares_(Pont.Does next)
        {
            var o = Other(held_);
            if (o == null || !o.Up || !Heavy(next)) return next;
            bool busy = Heavy(o.p.does) && !o.p.struck || o.p.does == Pont.Does.Spirals;
            return busy ? Pont.Does.Stalks : next;
        }

        /// <summary>The priest prays when there is somebody to pray for, and never twice in a row.</summary>
        float Wishes_prayer(Pont k)
        {
            if (k.who.prays <= 0f || pair == null) return 0f;
            var o = Other(held_);
            if (o == null || !o.Up || k.prayedAt > 0f && Time.time - k.prayedAt < 14f) return 0f;
            return k.who.prays * (o.p.health < o.p.most * 0.85f ? 1.6f : 0.3f);
        }

        /// <summary>How that looks, and what it does.</summary>
        void Prayers()
        {
            var by = pair.Find(h => h.Up && h.p.does == Pont.Does.Prays);
            var o = by != null ? Other(by) : null;
            if (o == null || !o.Up || by.p.time < 0.5f) { prayer.Hide(); blessed.Hide(); return; }
            float k = Mathf.Clamp01((by.p.time - 0.5f) / 0.5f);
            prayer.Between(inside.TransformPoint(by.p.Chest + Vector3.up * 0.4f), inside.TransformPoint(o.p.Chest), 0.20f + 0.05f * Mathf.Sin(Time.time * 18f), 0.7f * k);
            blessed.Around(inside.TransformPoint(o.p.Chest - Vector3.up * 0.2f), 2.5f + 0.1f * Mathf.Sin(Time.time * 9f), 0.55f * k);
        }

        /// <summary>What a prayer is, for as long as it lasts. Called from the fight, for him who prays.</summary>
        void Prays_(float dt)
        {
            var k = pont;
            const float Long = 5.2f;
            float u = Mathf.Clamp01(k.time / 0.5f);
            k.actor.leftArm = (new Vector3(-150f, 0f, -14f), new Vector3(-14f, 0f, 0f), u);
            k.actor.headPitch = -24f * u; k.actor.hunch = -8f * u;
            var o = Other(held_);
            if (!k.struck && k.time > 0.5f) { k.struck = true; Sound(warp, 0.6f, 0.45f); Preaches(Tower ? Outpost.Prayers[2] : Outpost.Prayers[prayers_++ % Outpost.Prayers.Length]); if (!save.growth.told.Contains("taravesh.prays")) { save.growth.told.Add("taravesh.prays"); ui.Notice("TARAVESH IS PRAYING", "STRIKE HIM", 3.4f, "Until he stops, almost nothing gets through to the other one"); } }
            if (o != null && o.Up && k.time > 0.7f) o.p.health = Mathf.Min(o.p.most, o.p.health + o.p.most * 0.016f * dt);
            if (k.time < Long && o != null && o.Up) return;
            Lowers_(k);
            Rest_(0.8f);
        }
        void Lowers_(Pont k) { k.actor.leftArm.much = 0f; k.actor.headPitch = k.actor.hunch = 0f; k.prayedAt = Time.time; held_.prayed = 0f; }

        // ------------------------------------------------------------ being hit

        /// <summary>A blow against either of them. A wide one gets both.</summary>
        Vector3? StruckPair(Vector3 from, float heading, float further, float sweep, float hurt)
        {
            Vector3? met = null;
            bool mine = (Flat(from) - Flat(feet)).sqrMagnitude < 0.04f || sweep >= 180f;
            foreach (var h in pair.Where(h => h.Up).OrderBy(h => (Flat(h.p.at) - Flat(from)).sqrMagnitude).ToArray())
            {
                if (met.HasValue && sweep < 40f) break;
                bool kept = h.p.who != Priest && Blessed_;
                Takes(h);
                float much = hurt * (kept ? 0.25f : 1f) * (met.HasValue ? 0.6f : 1f);
                var at = StruckJames(from, heading, further, sweep, much);
                if (!at.HasValue) continue;
                if (kept && mine) folk.Word("BLESSED", 0.6f, Priest.light);
                if (mine && !met.HasValue) { front = h; frontAt = Time.time; }
                met ??= at;
                if (pair == null) return met;
                if (h.Up && h.p.does == Pont.Does.Prays && (h.prayed += much) > h.p.most * 0.018f)
                {
                    Lowers_(h.p);
                    h.p.actor.Flinch(0f, 1f);
                    Rest_(1.7f);
                    folk.Word("THE PRAYER IS BROKEN", 1.2f, Gold);
                    Sound(smash, 0.6f, 1.5f);
                    if (h.Up) Preaches(Outpost.Broken[broken_++ % Outpost.Broken.Length], true);
                }
            }
            if (pair != null) Fronts();
            return met;
        }

        /// <summary>One of them has nothing left. The other one does not take it well.</summary>
        void Fells_(Duellist h)
        {
            var p = h.p;
            h.down = true;
            p.fights = false; p.health = 0f; p.up = p.pace = 0f;
            Stills();
            p.actor.Calm();
            p.Set(Pont.Does.Kneels);
            Sound(thud, 0.9f, 0.7f); jolted = Mathf.Max(jolted, 0.8f);
            var o = Other(h);
            if (o == null || o.down) { StartCoroutine(!Tower ? Ends_pair() : cave.tower == 4 ? Ends_dead() : Ends_scorned()); return; }
            Told_("pair.first", 300f);
            ui.Notice($"{p.who.Caps} IS ON {p.who.her.ToUpperInvariant()} KNEES", o.p.who.Caps + " IS LEFT", 4f);
            Takes(o);
            Stills();
            o.p.up = 0f; o.p.sudden = false; o.p.phase = Mathf.Max(Tower && cave.tower == 4 ? 3 : 2, o.p.phase); o.p.hard *= 1.10f;
            // Alone he does everything a little sooner, and the priest comes closer
            o.p.Set(Pont.Does.Howls);
            Roars(Tower && o.p.who == Priest ? CaraxTower.PriestAlone : o.p.who.alone);
            if (p.who == Priest && !Tower) Preaches(Outpost.PriestKneels, true);
            cavern.anger = Mathf.Max(cavern.anger, 0.6f); cavern.flash = 1.4f; jolted = 1f;
            Sound(blast, 0.7f, 0.5f);
            front = o; frontAt = Time.time;
        }

        /// <summary>The bars show the one, and beside his name how much is left of the other.</summary>
        void Bars_other()
        {
            var o = Other(front);
            if (o == null || front == null) return;
            folk.Phase(o.down ? "" : $"{o.p.who.Caps} {Mathf.CeilToInt(100f * o.p.health / o.p.most)}%");
        }

        void Clears_air()
        {
            foreach (var r in rocks_) { if (r.rock != null) Destroy(r.rock.gameObject); if (r.ring != null) Destroy(r.ring.gameObject); }
            rocks_.Clear();
            foreach (var b in bolts_) { if (b.ball != null) Destroy(b.ball.gameObject); if (b.tail != null) Destroy(b.tail.gameObject); }
            bolts_.Clear();
            prayer?.Hide(); blessed?.Hide();
        }

        /// <summary>They were too much this time. Both get some of it back, and whoever knelt gets up.</summary>
        void Regroups_pair()
        {
            Clears_air();
            foreach (var h in pair)
            {
                Takes(h);
                Stills();
                h.down = false;
                h.p.health = Mathf.Min(h.p.most, h.p.health + h.p.most * h.p.who.mends);
                h.p.hard = 1f + 0.012f * (h.p.level - 18);
                h.p.phase = 1; h.p.prayedAt = 0f;
                h.p.actor.Calm();
            }
            Awaits_pair();
            cavern.anger = 0f;
            cave.shut = false;
            feet = new Vector3(0f, 0f, 19f);
            facing = orbit = 0f;
        }

        // ------------------------------------------------------------ and they are called back

        IEnumerator Ends_pair()
        {
            Quiets();
            Clears_air();
            Duellist heir = pair[0], priest = pair[1];
            foreach (var h in pair) { Takes(h); Stills(); h.p.actor.Calm(); h.p.up = 0f; h.p.Set(Pont.Does.Kneels); }
            cavern.anger = 0f; cavern.flash = 1.6f;
            Sound(blast, 0.7f, 0.5f);
            // Side by side, in front of what they were there for
            Vector3 his = Cavern.Centre + new Vector3(1.9f, 0f, 9.4f), theirs = Cavern.Centre + new Vector3(-1.9f, 0f, 10.0f);
            var stand = Cavern.Centre + new Vector3(0f, 0f, 4.6f);
            for (float t = 0f; t < 0.45f; t += Time.deltaTime) { shade_ = t / 0.45f; Holds(Mathf.Min(Time.deltaTime, 0.05f)); yield return null; if (pair == null) yield break; }
            heir.p.at = his; priest.p.at = theirs; heir.p.yaw = 186f; priest.p.yaw = 174f;
            feet = stand; facing = 0f; regards = (his + theirs) * 0.5f;
            Musters_beside();
            foreach (var m in allies) m.who.who.actor.Wield(null);
            ui.Notice("THE CATHARSIS OUTPOST", "TARAVESH AND THE EXALTED ONE ARE BEATEN", 4f);
            for (float t = 0f; t < 2.6f; t += Time.deltaTime)
            {
                shade_ = 1f - Mathf.Clamp01(t / 0.5f);
                Holds(Mathf.Min(Time.deltaTime, 0.05f));
                Shoots(stand + new Vector3(2.6f - 0.2f * t, 1.3f, -2.6f), (his + theirs) * 0.5f + new Vector3(0f, 1.2f, 0f), 46f);
                yield return null;
                if (pair == null) yield break;
            }
            shade_ = null; black = 0f; ui.Black = 0f;
            folk.Skip(true);
            yield return Growls(Outpost.PriestEnds, (t, _) => Shoots(theirs + new Vector3(0.9f, 1.0f, -1.9f + 0.03f * t), theirs + new Vector3(0f, 1.22f, 0f), 37f), Priest.Caps, priest.p.actor);
            if (pair == null) yield break;
            if (!skipped_) yield return Growls(Outpost.PriestLeaves, (t, _) => Shoots(theirs + new Vector3(-0.8f, 1.05f, -1.7f + 0.03f * t), theirs + new Vector3(0f, 1.24f, 0f), 33f), Priest.Caps, priest.p.actor);
            if (pair == null) yield break;
            folk.Hush();
            // Somebody has use for them yet
            Sound(warp, 0.9f, 0.5f);
            bool gone = false;
            for (float t = 0f; t < 3.2f; t += Time.deltaTime)
            {
                float k = Mathf.Clamp01(t / 1.8f);
                foreach (var h in pair)
                {
                    h.p.up = 1.1f * Mathf.SmoothStep(0f, 1f, k);
                    h.veil.Around(inside.TransformPoint(h.p.at + new Vector3(0f, h.p.up + 1.0f, 0f)), Mathf.Lerp(0.4f, 3.0f, k) * (gone ? Mathf.Clamp01(1f - (t - 1.9f) / 0.5f) : 1f), gone ? Mathf.Clamp01(1.4f - (t - 1.9f) * 2.6f) : 1.1f * k);
                }
                if (t > 1.9f && !gone) { gone = true; foreach (var h in pair) h.p.actor.Body.gameObject.SetActive(false); Sound(thud, 0.9f, 0.6f); Sound(warp, 0.7f, 1.4f); jolted = 0.8f; ui.Notice("SOMEBODY HAS CALLED THEM BACK", "THEY ARE GONE", 4.4f, "Lord Zark is not done with them. Nobody is left to guard the heart"); }
                if (gone) foreach (var h in pair) h.p.actor.Body.gameObject.SetActive(false);
                Holds(Mathf.Min(Time.deltaTime, 0.05f));
                if (gone) foreach (var h in pair) h.p.actor.Body.gameObject.SetActive(false);
                Shoots(stand + new Vector3(0.6f, 1.8f, -3.6f), (his + theirs) * 0.5f + new Vector3(0f, 1.6f, 0f), 50f);
                yield return null;
                if (pair == null) yield break;
            }
            foreach (var h in pair) { foreach (var s in new[] { h.where, h.lane, h.glare, h.veil }) s.Hide(); Destroy(h.p.actor.gameObject); }
            pair = null; held_ = front = null; pont = null;
            save.station.xoBeaten = true;
            save.station.xoFloors = Outpost.Floors;
            // Who the other one is they only learn on Carax: his file stays closed until then
            save.station.Meets("taravesh");
            cave.shut = false;
            Told_("pair", 1400f);
            Snapshot();
            for (float t = 0f; t < 1.6f; t += Time.deltaTime) { Holds(Mathf.Min(Time.deltaTime, 0.05f)); Shoots(stand + new Vector3(0.6f, 1.8f, -3.6f), Cavern.Seat + new Vector3(0f, 4f, 0f), 50f); yield return null; if (cave == null) yield break; }
            yield return Decides_outpost();
        }
    }
}
