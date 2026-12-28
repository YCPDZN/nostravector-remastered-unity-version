using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// Janira Prime, once the Cygnus is theirs: back to Hak Chompjak on the bridge, what they see there, his rage and his prayer; Orion Mascar goes
    /// back to the ship; Terra Imperia lands, and three rulers fight beside them; and what young Thomas Hawthorne wants to know. What is
    /// said is in Siege.cs, and what happens in the base itself in SpaceCamp.cs.
    /// </summary>
    public partial class SpaceDirector
    {
        /// <summary>Hak Chompjak wants to know what happened, and has something to tell them.</summary>
        bool ToBack => save.station.cygnusTaken && !save.station.hakPrayed;
        bool ToAudience => ToHak || ToBack;
        /// <summary>He has prayed, and they are nearly here.</summary>
        bool ToStart => save.station.hakPrayed && !save.station.siegeOn;
        bool ToBase => save.station.Blockaded;
        /// <summary>His father has heard it all.</summary>
        bool ToGrief => save.station.siegeWon && save.station.joined && !save.station.orionGone && save.station.chosenBadly.Contains(Fate.Croxian);
        bool Filmed(string film) => Application.CanStreamedLevelBeLoaded(NightmareDirector.Here) && NightmareFile.Named(film) != null;
        /// <summary>Those three walk with them, wherever there is still something to be done about it.</summary>
        bool Marshalled => ToBase && !save.station.siegeDecided && (cave != null ? cave.camp : on != null && on == Janira);

        string Besieged
        {
            get
            {
                bool here_ = on != null && on == Janira;
                if (ToBack) return Janira == null ? "Jump to Janira Proxima, and return to Hak Chompjak" : here_ ? CityNear < 260f ? "Return to Hak Chompjak, on the bridge" : "Fly to Karribassa" : "Return to Hak Chompjak in Karribassa, on Janira Prime";
                if (ToStart) return "Something is coming";
                if (Restoring is string war) return war;
                if (ToBase) return Janira == null ? "Go back to Janira Prime, and end the blockade" : here_ ? FortNear < 260f ? "Storm Terra Imperia\u2019s base" : "End the blockade: take Terra Imperia\u2019s base, south of Karribassa" : "Land in Karribassa, and end the blockade of Janira Prime";
                return null;
            }
        }

        // ------------------------------------------------------------ on the bridge

        /// <summary>From wherever they had got to: what he tells them, what they see, and what that does to him.</summary>
        IEnumerator Returned()
        {
            var hak = Who_("hak");
            if (hak == null) yield break;
            if (!save.station.hakBack)
            {
                Attends(true);
                speaks = hak;
                Faces(hak);
                for (int i = 0; i < Siege.Back.Length; i++) yield return Utters(Siege.Back[i], new[] { 0, 1, 2, 1, 3 }[i]);
                int said = 2;
                if (!skipped_) yield return Picks_(HakTitled, Siege.Back[Siege.Back.Length - 1].text, n => said = n, Siege.Replies.Select(r => r.say).ToArray());
                foreach (var line in Siege.Replies[said].back) yield return Utters(line, 1);
                bool allied = diplomacy?.State.treaties.Exists(t => t.with == "chompy" && t.terms == Terms.Restored) ?? false;
                yield return Utters(allied ? Siege.Allied : Siege.Offered, 2);
                if (!attends) yield break;
                Attends(false);
                save.station.hakBack = true;
                Snapshot();
            }
            if (!save.station.karrVision)
            {
                if (real && Filmed(NightmareDirector.Vision))
                {
                    leaving = true;
                    party?.Hush(true);
                    ui.Prompt(null);
                    AudioDirector.Instance?.FadeMusic(0f, 0.8f);
                    Sound(Sounds.Heart(), 1f, 0.8f); Sound(warp, 0.8f, 0.4f);
                    jolted = 1f;
                    NightmareDirector.Showing = NightmareDirector.Vision;
                    yield return To(NightmareDirector.Here);
                    yield break;
                }
                save.station.karrVision = true;
            }
            yield return Comes_round();
        }
        const string HakTitled = "Emperor of the Chompy Empire";

        /// <summary>A question to the player while somebody on the ground is waiting for the answer.</summary>
        IEnumerator Picks_(string about, string line, Action<int> chosen, params string[] says)
        {
            var f = speaks;
            int picked = -1;
            folk.Hush();
            folk.Skip(false);
            angleOf = 1; saidFor = 0f;
            folk.Ask(f.id == "hak" ? "Hak Chompjak V" : f.id == "orion-thomas" ? "Young Thomas Hawthorne" : CompanionFile.Get(f.id).name, f.id == "hak" ? Royal : Gold, about, line, says.Select((s, n) => (s, (Action)(() => picked = n))).ToArray());
            while (picked < 0 && attends && f.actor != null) yield return null;
            folk.StopTalking();
            skipped_ = false;
            folk.Skip(true);
            // The press that chose is over
            yield return null;
            chosen(Mathf.Max(0, picked));
        }

        /// <summary>The scene has begun again after what they have seen. They are on the bridge, and not beside their ship.</summary>
        IEnumerator Awakes()
        {
            for (float t = 0f; t < 20f && !(doing == Doing.Ashore && on != null && on == Janira && city != null && Who_("hak") != null); t += Time.deltaTime)
            {
                // They have gone somewhere else after all, and can come back to him
                if (doing is Doing.Flies or Doing.Walks || doing == Doing.Ashore && (on != Janira || CityNear > 400f)) { StartCoroutine(Reminds(4f)); yield break; }
                black = 1f;
                yield return null;
            }
            if (Who_("hak") == null) yield break;
            feet = Onto(city.TransformPoint(new Vector3(0.2f, 0f, Karribassa.Bridge + 3.2f))).at;
            party?.Gather();
            placed = false;
            black = 1f;
            yield return Comes_round();
        }

        IEnumerator Comes_round()
        {
            var hak = Who_("hak");
            if (hak == null) yield break;
            Attends(true);
            speaks = hak;
            Faces(hak);
            Sound(Sounds.Gasp(false), 0.8f);
            StartCoroutine(Shaken());
            yield return Utters(Siege.Look_, 1);
            if (!skipped_) yield return Picks_(HakTitled, Siege.Look_.text, _ => { }, Siege.Saw);
            for (int i = 0; i < Siege.Woken.Length; i++) yield return Utters(Siege.Woken[i], 1 + i);

            for (int i = 0; i < Siege.Rage.Length; i++)
            {
                if (!attends || hak.actor == null) yield break;
                if (i == Siege.Joined || skipped_) { StartCoroutine(Walks_out("darius", -1.9f)); StartCoroutine(Walks_out("vishara", 1.9f)); }
                if (i == Siege.Bare && !skipped_) yield return Glasses(hak, true);
                Rages(hak, i is 0 or 6 or 7 or 10 ? 1 : i is 5 or 9 ? 2 : 0);
                yield return Utters(Siege.Rage[i], new[] { 6, 1, 5, 1, 1, 0, 6, 2, 5, 1, 1 }[i]);
            }
            if (!attends || hak.actor == null) yield break;
            Rages(hak, 0);
            if (!skipped_) yield return Glasses(hak, false); else Regains(hak);
            // And then he goes down on his knees, in front of everybody
            speaks = hak; angleOf = 7; saidFor = 0f;
            for (float t = 0f; t < 1.3f && !skipped_; t += Time.deltaTime)
            {
                float u = Mathf.SmoothStep(0f, 1f, t / 0.9f);
                if (u > 0.9f && hak.actor.kneel <= 0.9f) Sound(thud, 0.8f, 0.7f);
                hak.actor.kneel = u; hak.actor.headPitch = 24f * u; hak.actor.hunch = 10f * u;
                saidFor = t;
                yield return null;
            }
            foreach (var line in Siege.Prayer) { if (hak.actor != null && !skipped_) hak.actor.kneel = 1f; yield return Utters(line, new[] { 7, 8, 7 }[Array.IndexOf(Siege.Prayer, line)]); }
            for (float t = 0f; t < 0.9f && !skipped_; t += Time.deltaTime) { float u = 1f - Mathf.SmoothStep(0f, 1f, t / 0.9f); hak.actor.kneel = u; hak.actor.headPitch = 24f * u; hak.actor.hunch = 10f * u; yield return null; }
            if (hak.actor != null) hak.actor.kneel = hak.actor.headPitch = hak.actor.hunch = 0f;
            if (!attends) yield break;
            Attends(false);
            save.station.karrVision = save.station.hakPrayed = true;
            Told_("hakBack", 300f);
            Sound(ping, 0.5f, 0.7f);
            ui.Notice("MAIN QUEST COMPLETE", "YOU RETURNED TO HAK CHOMPJAK", 5f, "He is not going to wait for Hawthorne to come to him");
            Snapshot();
            yield return Before_siege(3.6f);
        }

        /// <summary>The player, for as long as it takes to find out where they are.</summary>
        IEnumerator Shaken()
        {
            for (float t = 0f; t < 2.6f && walker != null; t += Time.deltaTime) { walker.kneel = 1f; jolted = Mathf.Max(jolted, 0.25f * (1f - t / 2.6f)); yield return null; }
        }

        /// <summary>What he does with his arms: nothing, at the sky, or with both of them.</summary>
        static void Rages(Figure f, int how)
        {
            var a = f.actor;
            a.leftArm = (new Vector3(-74f, 0f, -20f), new Vector3(-46f, 0f, 0f), how == 2 ? 1f : 0f);
            a.rightArm = how == 1 ? (new Vector3(-58f, 0f, 8f), new Vector3(-26f, 0f, 0f), 1f) : (new Vector3(-74f, 0f, 20f), new Vector3(-46f, 0f, 0f), how == 2 ? 1f : 0f);
            a.hunch = how == 2 ? 9f : 3f;
            a.headPitch = how == 1 ? -8f : 0f;
        }

        /// <summary>Out of the Hall of Oaths, to his side. Neither of them says a word.</summary>
        IEnumerator Walks_out(string id, float side)
        {
            if (city == null || Who_(id) != null) yield break;
            Vector3 from = new Vector3(side * 0.6f, 0f, -17f), to = new Vector3(side, 0f, Karribassa.Bridge - 0.9f);
            if (!Puts(id, city, skipped_ ? to : from, 0f, false, CompanionFile.Get(id)?.Look(catalog))) yield break;
            var f = Who_(id);
            const float Long = 6.4f;
            for (float t = 0f; t < Long && f.actor != null; t += Time.deltaTime)
            {
                if (skipped_) break;
                f.spot = Vector3.Lerp(from, to, t / Long);
                f.actor.pace = (to - from).magnitude / Long;
                yield return null;
            }
            if (f.actor == null) yield break;
            f.spot = to;
            f.actor.pace = 0f;
        }

        // ------------------------------------------------------------ his glasses

        Transform lenses;

        /// <summary>For the first time that anybody has seen he takes them off, or he puts them back on.</summary>
        IEnumerator Glasses(Figure f, bool off)
        {
            speaks = f; angleOf = 3; saidFor = 0f;
            var up = (new Vector3(-66f, -3f, -3f), new Vector3(-105f, -42f, 0f));
            bool done = false;
            for (float t = 0f; t < 1.7f; t += Time.deltaTime)
            {
                if (f.actor == null || !attends) yield break;
                f.actor.leftArm.much = 0f; f.actor.hunch = 3f; f.actor.headPitch = 6f;
                f.actor.rightArm = (up.Item1, up.Item2, Mathf.Clamp01(t < 0.95f ? t / 0.45f : (1.7f - t) / 0.55f));
                if (!done && t > 0.8f) { done = true; Sound(Sounds.Swing(), 0.12f, 2.2f); if (off) Bares(f); else Regains(f); f.actor.rightArm = (up.Item1, up.Item2, 1f); }
                saidFor = t;
                yield return null;
            }
            f.actor.rightArm.much = 0f; f.actor.headPitch = 0f;
        }

        void Bares(Figure f)
        {
            var made = Resources.Load<GameObject>("Siege/HakBare");
            if (made == null || !made.TryGetComponent<WandererBody>(out var body)) return;
            var a = PrologueActor.Cast("hak", body, camp);
            if (a.Body.Painted) a.Body.LetLimbsPart();
            Swaps(f, a);
            lenses = new GameObject("His glasses").transform;
            lenses.SetParent(a.Bone("Hand_R") ?? a.transform, false);
            lenses.localPosition = new Vector3(0f, -0.09f, 0.03f);
            // Drawn a hundred times as large: the sides of something this small have no direction any more, and then it shines white
            lenses.localScale = Vector3.one * 0.01f;
            var pen = new Pen();
            Color gold = Items.Hex(0xC8A050), dark = Items.Hex(0x241A1E);
            foreach (float s in new[] { -1f, 1f }) pen.Paint(dark).Box(s * 3.6f, 0f, 0f, 5.2f, 3.6f, 0.4f, 0.8f).Paint(gold).Box(s * 3.6f, 2.0f, 0f, 5.6f, 0.4f, 0.6f).Tube(new Vector3(s * 6.4f, 1.4f, 0f), new Vector3(s * 6.6f, 1.0f, -12f), 0.22f, 0.22f, 5);
            pen.Paint(gold).Tube(new Vector3(-1.1f, 1.0f, 0.2f), new Vector3(1.1f, 1.0f, 0.2f), 0.2f, 0.2f, 5);
            Shown.Under(lenses, pen, "Glasses", false);
        }

        void Regains(Figure f)
        {
            if (lenses == null || f.actor == null) return;
            Destroy(lenses.gameObject);
            lenses = null;
            if (Of_(Species.Chompy, "HakChompjak") is WandererLook look) Swaps(f, PrologueActor.Cast("hak", look, catalog, camp));
        }

        static void Swaps(Figure f, PrologueActor to)
        {
            to.pace = 0f; to.ground = f.actor.ground; to.yaw = f.actor.yaw; to.headYaw = f.actor.headYaw; to.kneel = f.actor.kneel; to.hunch = f.actor.hunch;
            Destroy(f.actor.gameObject);
            f.actor = to;
            to.Pose(0f);
        }

        // ------------------------------------------------------------ those who are with them

        /// <summary>One of the companions has something to say in the open, like anybody else who stands there.</summary>
        Figure Mated(Companion c)
        {
            var f = new Figure { id = c.file.id, actor = c.who.actor, mate = c };
            c.who.Put(Onto(feet + Quaternion.Euler(0f, facing, 0f) * new Vector3(0f, 0f, 2.3f)).at, facing + 180f);
            c.pack.Jumped();
            figures.Add(f);
            return f;
        }

        /// <summary>He cannot watch it happen again. He waits on board until it is over.</summary>
        IEnumerator Steps_back()
        {
            if (save.station.orionStepped || !(party?.Mate("orion") is Companion o)) yield break;
            Attends(true);
            var f = Mated(o);
            speaks = f;
            Faces(f);
            for (int i = 0; i < Siege.Steps.Length; i++) yield return Utters(Siege.Steps[i], new[] { 0, 1, 3, 1, 2, 1 }[i]);
            int said = 0;
            if (!skipped_) yield return Picks_("Veteran and father", Siege.Steps[Siege.Steps.Length - 1].text, n => said = n, Siege.Partings.Select(p => p.say).ToArray());
            yield return Utters(Siege.Partings[said].back, 1);
            figures.Remove(f);
            if (!attends) yield break;
            Attends(false);
            Beam.Flash(o.who.at);
            party.Staying = o;
            save.station.orionStepped = true;
            ui.Notice("ORION MASCAR", $"WAITS ABOARD THE {Ship.name.ToUpperInvariant()}", 4.6f, "He will be on the comms until this is over");
            Snapshot();
            for (float t = 0f; t < 4.6f; t += Time.deltaTime) yield return null;
        }

        /// <summary>He saw them go down on the bridge. He asks once, and nobody ever tells him who it was that they saw.</summary>
        IEnumerator Worries(float after)
        {
            if (save.station.thomasAsked) yield break;
            yield return Quiet_(after);
            if (leaving || !ToBase || save.station.thomasAsked || doing != Doing.Ashore || !(party?.Mate("orion-thomas") is Companion t) || swims || airborne) yield break;
            save.station.thomasAsked = true;
            Attends(true);
            var f = Mated(t);
            speaks = f;
            Faces(f);
            yield return Utters(Siege.Asks[0], 0);
            yield return Utters(Siege.Asks[1], 1);
            int said = 0;
            if (!skipped_) yield return Picks_("The Apprentice", Siege.Asks[1].text, n => said = n, Siege.Answers.Select(a => a.say).ToArray());
            yield return Utters(Siege.Answers[said].back, 1);
            yield return Utters(Siege.Close, 2);
            figures.Remove(f);
            Attends(false);
            Snapshot();
        }

        // ------------------------------------------------------------ and then they are here

        IEnumerator Before_siege(float after)
        {
            yield return Quiet_(after);
            if (leaving || !ToStart) yield break;
            if (doing == Doing.Ashore) yield return Steps_back();
            yield return Quiet_(1.4f);
            if (leaving || !ToStart) yield break;
            save.station.siegeOn = true;
            Snapshot();
            Sound(Sounds.Alarm(), 0.45f, 0.8f);
            jolted = Mathf.Max(jolted, 0.6f);
            ui.Notice("TERRA IMPERIA", "ATTACKS JANIRA PRIME", 4.6f, "Their ships are over the city, and their base is a kilometre from it");
            Rallies();
            for (float t = 0f; t < 4.9f; t += Time.deltaTime) yield return null;
            ui.Notice("MAIN QUEST", "END THE BLOCKADE OF JANIRA PRIME", 5.6f, on != null && on == Janira ? "Hak, Darius and Vishara fight beside you" : "Hak, Darius and Vishara are waiting for you there");
            Sound(ping, 0.4f, 0.8f);
            patrolIn = 2.4f;
            StartCoroutine(Worries(14f));
        }

        /// <summary>Hak Chompjak, Darius Ancin and Vishara Erisconos, for as long as there is something to be done here. The save does not know them as companions.</summary>
        void Rallies()
        {
            if (!Marshalled || party == null) return;
            int n = 0;
            foreach (string id in Siege.Leaders)
            {
                n++;
                if (party.Mate(id) != null) continue;
                var f = Who_(id);
                Vector3 at = f != null ? f.actor.ground : cave != null ? cave.Inside(feet + new Vector3((n - 2) * 1.3f, 0f, -1.4f), 0.4f) : Onto(feet + Quaternion.Euler(0f, facing, 0f) * new Vector3((n - 2) * 1.4f, 0f, -1.8f)).at;
                float yaw = f?.yaw ?? facing;
                if (f != null) Dismisses(f);
                party.Visit(id, at, yaw);
            }
        }

        // ------------------------------------------------------------ out in the open, for as long as it lasts

        Transform fort, rover_, rover2;
        Streak flare_;
        float patrolIn = 40f;
        bool sallying;
        string anthem;
        int landed_ = 300;

        /// <summary>The base that is near, of those that stand (Bastion.cs).</summary>
        Bastion post;
        double3 FortAt(Heavens.Body b) => PostAt(Bastion.Janira, b);
        float FortNear => fort != null && walker != null ? (fort.position - feet).magnitude : 99999f;
        static readonly Vector3 RoverAt = new Vector3(-7.4f, 0f, 13.2f), RoverBack = new Vector3(6.2f, 0f, 40f), GateAt = new Vector3(0f, 0f, Siege.Ring + 2.4f);

        /// <summary>Every frame, once it is known where the middle of the scene is.</summary>
        void Blockade_(float dt)
        {
            if (wings.Count > 0 && doing is Doing.Ashore or Doing.Delves) Parts_wings();
            var (near, far) = inside == null ? Nearest_() : (null, 1e9f);
            if (near != post || fort != null && far > (post == Bastion.Janira ? 3300f : 9600f)) { if (fort != null) Destroy(fort.gameObject); fort = null; flare_ = null; rover2 = null; post = near; }
            var b = post != null ? World(post) : null;
            if (fort == null && b != null && far < (post == Bastion.Janira ? 2800f : 9000f))
            {
                fort = Fort.Build(transform, post);
                fort.localRotation = Facing(post.way, post.turn);
                flare_ = Streak.Begin(fort, Hue(post), Streak.Kind.Stripe, "Beacon");
                if (post == Bastion.Janira) { rover2 = Fort.Rover(fort); rover2.localPosition = RoverBack; rover2.localRotation = Quaternion.Euler(0f, 24f, 0f); }
            }
            if (fort != null)
            {
                fort.localPosition = (Vector3)(float3)(PostAt(post, b) - here);
                flare_.Between(fort.TransformPoint(new Vector3(0f, 6f, 0f)), fort.TransformPoint(new Vector3(0f, 460f, 0f)), Mathf.Max(1.6f, far * 0.010f), 0.55f + 0.2f * Mathf.Sin(Time.time * 2.2f));
            }
            if (rover_ != null && !ToBase) { Destroy(rover_.gameObject); rover_ = null; }
            if (rover_ == null && ToBase && city != null) { rover_ = Fort.Rover(city); rover_.localPosition = RoverAt; rover_.localRotation = Quaternion.Euler(0f, 160f, 0f); }

            string song = Anthem();
            if (song != anthem)
            {
                var theme = song != null ? Resources.Load<AudioClip>(song) : null;
                anthem = song;
                if (theme != null) AudioDirector.Instance?.Haunt(theme, 0.75f); else AudioDirector.Instance?.Unhaunt();
            }

            bool ashore = !leaving && Hostile(post) && doing == Doing.Ashore && on != null && on == World(post) && cave == null && party != null;
            if (ashore && bout.On != sallying)
            {
                sallying = bout.On;
                lags.Clear();
                foreach (var c in party.All) { var who = c; c.led = sallying ? () => Sallies(who) : (Func<Wish?>)null; }
            }
            else if (!ashore) sallying = false;
            if (!ashore || bout.On || ambush.On || attends || pause.Open || (patrolIn -= dt) > 0f) return;
            // The first of them come for the city itself, and later there are patrols everywhere
            bool first = post == Bastion.Janira && !save.station.siegeWave;
            var men = new List<Stranger>();
            for (int i = first ? 6 : Random.Range(2, 5); i > 0; i--) men.Add(Loyalists.Soldier(landed_++, save.growth.Level, catalog));
            if (!ambush.Lands(men)) { patrolIn = 4f; return; }
            patrolIn = Random.Range(100f, 170f);
            if (first) { save.station.siegeWave = true; Snapshot(); }
        }

        readonly Dictionary<Companion, (Vector3 at, float since)> lags = new Dictionary<Companion, (Vector3, float)>();

        /// <summary>In a fight against a patrol those with them do not stand and watch.</summary>
        Wish? Sallies(Companion c)
        {
            if (attends || !bout.On || bout.Over) return null;
            var body = c.who.actor;
            if (!(bout.Nearest(c.who.at) is Vector3 foe) || (foe - c.who.at).magnitude > 26f) return null;
            body.Wield(c.Weapon);
            var (grip, matter) = Arms.Of(c.Weapon);
            float reach = Arms.Reach(grip), close = 1.75f + reach;
            var gap = Flat(foe) - Flat(c.who.at);
            float far = gap.magnitude, face = Direction(gap);
            var way = far > 0.05f ? gap / far : Vector2.up;
            if (body.Struck && bout.Aid(c.who.at, c.who.heading, reach, 60f, (6f + 0.48f * Arms.Bite(grip, matter)) * (body.Combo == 2 ? 1.35f : 1f) * Levels.Might(c.Gained))) Sound(smash, 0.3f, 1.3f);
            if (body.Attacking)
            {
                float rush = body.Rush;
                return new Wish { face = face, dashing = rush > 0f && far > 1.6f, dash = way * rush };
            }
            var aside = Apart(c.who.at, feet, 1.6f);
            foreach (var o in party.All) if (o != c) aside += Apart(c.who.at, o.who.at, 1.3f);
            // They take turns, and nobody has to count for it
            bool waits = Mathf.Repeat(Time.time * 0.31f + c.side * 0.37f, 1f) < 0.42f;
            if (waits) { float keep = Mathf.Abs(far - 3.9f) < 0.4f ? 0f : Mathf.Clamp(far - 3.9f, -0.6f, 0.6f); return new Wish { way = Vector2.ClampMagnitude(way * keep + aside, 1f), face = face, sprint = far > 8f }; }
            if (far > close)
            {
                // Whoever cannot get there comes back to the player's side
                if (!lags.TryGetValue(c, out var was) || (c.who.at - was.at).magnitude > 0.8f) lags[c] = (c.who.at, Time.time);
                else if (Time.time - was.since > 2.6f) { lags.Remove(c); c.who.Put(Onto(feet + new Vector3(c.side * 1.2f, 0f, -0.8f)).at, face); c.pack.Jumped(); return new Wish(); }
            }
            if (far > close) return new Wish { way = Vector2.ClampMagnitude(way + aside, 1f), sprint = far > 5f, face = far < 4f ? face : (float?)null };
            if (Mathf.Abs(Mathf.DeltaAngle(c.who.heading, face)) < 25f && body.Attack()) Sound(swing, 0.25f);
            return new Wish { face = face };
        }

        /// <summary>Not through the walls of the base, nor through the rovers.</summary>
        Vector3 AroundFort(Vector3 p, float wide)
        {
            Vector3 Out(Transform root, Vector3 spot, float close, Vector3 q)
            {
                if (root == null) return q;
                var local = root.InverseTransformPoint(q);
                float dx = local.x - spot.x, dz = local.z - spot.z, d2 = dx * dx + dz * dz;
                close += wide * 0.5f;
                if (d2 >= close * close || local.y > 12f || local.y < -14f) return q;
                float d = Mathf.Sqrt(Mathf.Max(d2, 1e-6f));
                var to = root.TransformPoint(new Vector3(spot.x + dx / d * close, local.y, spot.z + dz / d * close));
                return new Vector3(to.x, q.y, to.z);
            }
            p = Out(fort, Vector3.zero, Siege.Ring + 0.6f, p);
            if (post != Bastion.Janira) p = Out(fort, Fort.SpireAt, 8.4f, p);
            if (rover2 != null) p = Out(fort, RoverBack, 1.7f, p);
            return rover_ != null ? Out(city, RoverAt, 1.7f, p) : p;
        }

        /// <summary>What there is to do about the base, for somebody on foot.</summary>
        void Fort_(ref string offer, ref Action does)
        {
            if (!ToBase) return;
            float Off(Transform root, Vector3 spot) => root == null ? 999f : Flat(root.TransformPoint(spot) - feet).magnitude;
            if (Off(fort, GateAt) < 5.5f) { offer = "Storm the base"; does = () => StartCoroutine(Raids_in()); }
            else if (Off(fort, RoverBack) < 3.6f) { offer = "Drive back to Karribassa"; does = () => StartCoroutine(Drives(Karribassa.At(17f, 5f), 180f, "KARRIBASSA", "Their base is a kilometre to the south")); }
            else if (rover_ != null && Off(city, RoverAt) < 3.6f) { offer = "Drive to Terra Imperia\u2019s base"; does = () => StartCoroutine(Drives(Siege.At(Siege.Ring + 15f), 180f + Siege.Turn, "TERRA IMPERIA\u2019S BASE", "Behind that gate are Croxian Mascar and Malia de Toro")); }
        }

        void FortMark(Vector3 from)
        {
            if (!ToBase || on == null || on != Janira) return;
            var at = fort != null ? fort.TransformPoint(GateAt + new Vector3(0f, 4f, 0f)) : transform.rotation * (Vector3)(float3)(FortAt(on) - here);
            float far = (at - from).magnitude;
            if (far > 9f) ui.Mark(view, at + new Vector3(0f, far > 150f ? 26f : 3.5f, 0f), "TERRA IMPERIA\u2019S BASE", Metres(far), Gold);
            if (rover_ != null && far > 300f && Flat(rover_.position - from).magnitude < 160f) ui.Mark(view, rover_.position + new Vector3(0f, 3f, 0f), "ROVER", Metres((rover_.position - from).magnitude), Royal);
        }

        /// <summary>Somewhere else on the same world, without the ship.</summary>
        IEnumerator Drives(Vector3 way, float turn, string big, string below)
        {
            var b = on;
            doing = Doing.Delves;
            party?.Hush(true);
            ui.Prompt(null);
            ui.MarksBegin(); ui.MarksEnd();
            Sound(motor, 0.5f, 1.4f);
            for (; black < 1f; black = Mathf.MoveTowards(black, 1f, Time.deltaTime / 0.6f)) { ui.Black = black; yield return null; }
            Unmeet();
            Destroy(walker.gameObject);
            walker = null; pack = null;
            transform.rotation = Quaternion.identity;
            doorstep = way;
            yield return WakeAshore(b);
            facing = orbit = facing + turn;
            ui.Notice("YOU HAVE COME TO", big, 5f, below);
            Snapshot();
        }

        // ------------------------------------------------------------ aboard the Nostra, at the same time

        static bool grieved;

        /// <summary>The comms were open, and he heard every word of it.</summary>
        IEnumerator Grieves(float after)
        {
            for (float t = 0f; t < after; t += Time.deltaTime) yield return null;
            while (!(doing is Doing.Flies or Doing.Walks or Doing.Ashore) || scripted || attends || bout.On || talkingTo != null || ui.SheetOpen || ui.MapOpen || pause.Open || Pocketed || foes.Count > 0) yield return null;
            if (leaving || !real || !ToGrief || !Filmed(NightmareDirector.Grief)) yield break;
            Snapshot();
            leaving = true;
            party?.Hush(true);
            ui.Prompt(null);
            AudioDirector.Instance?.FadeMusic(0f, 1.2f);
            Sound(beep, 0.6f, 0.6f);
            ui.Notice($"THE {Ship.name.ToUpperInvariant()}", "THE COMMS ARE OPEN", 3f, "");
            for (float t = 0f; t < 2.8f; t += Time.deltaTime) yield return null;
            grieved = true;
            NightmareDirector.Showing = NightmareDirector.Grief;
            yield return To(NightmareDirector.Here);
        }

        IEnumerator Gone_()
        {
            grieved = false;
            yield return Quiet_(2.4f);
            Sound(thud, 0.9f, 0.5f);
            ui.Notice("", "ORION MASCAR HAS GONE TO HAWTHORNE", 4.8f, "");
            for (float t = 0f; t < 5.4f; t += Time.deltaTime) yield return null;
            Sound(thud, 0.9f, 0.5f);
            ui.Notice("", "YOUR ACTIONS WILL BE REMEMBERED", 4.6f, "");
            for (float t = 0f; t < 3f; t += Time.deltaTime) yield return null;
            if (ToWar) yield return Rouses_all(3f);
        }
    }
}
