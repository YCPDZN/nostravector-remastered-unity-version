using System.Collections;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// The last of the three fights with Orion Mascar, after the browser game's. In the Mascar Frame, down to its titanium, he takes one system after another for
    /// himself, from Sol outwards, a minute and a quarter for each. He does not shoot. But he does not stop either, unless the wanderer is in the
    /// same system: then he circles over its home world, runs from whoever comes too close, and can be shot down. That frees everything he has taken, and it is
    /// one of the choices that decide how it all ends.
    /// </summary>
    public partial class SpaceDirector
    {
        const float RampageHull = 2600f, RampageScale = 2.6f;
        static readonly Color Vengeful = new Color(1f, 0.20f, 0.22f);

        /// <summary>He himself, if he is in this system: where he is, how he lies, and how fast he goes.</summary>
        MascarFrame orion;
        double3 orionAt;
        Quaternion orionTurn = Quaternion.identity;
        float orionSpeed, orionRound, orionCue, orionTaunt, orionNews;
        bool orionFlees;
        Taunts taunts;
        AudioSource orionVoice, orionSong;
        bool sings;

        Vengeance Mascar_ => save.station.mascar;
        /// <summary>He is in the system they are in.</summary>
        bool OrionHere => save.station.OrionRampages && Mascar_.system == space.system;
        Vector3 OrionMoves => orionTurn * Vector3.forward * orionSpeed;
        /// <summary>What the guns are laid on: whoever is after them, and if nobody is, him.</summary>
        (double3 at, Vector3 moves)? Quarry => target != null ? (target.at, target.Moves) : orion != null ? (orionAt, OrionMoves) : ((double3, Vector3)?)null;

        /// <summary>
        /// What there is to do, with him beneath it in a line of his own. Where he is right in front of them he is all there is to do; and in a mountain,
        /// a base or a ship, or with a fight on their hands, nobody wants to read about him.
        /// </summary>
        string WithHim(string goal)
        {
            if (bout.On || sealed_ || decks != null || cave != null || court != null || reactor != null || !(Revenge is string him)) return goal;
            return goal == null || OrionHere && doing == Doing.Flies ? him : $"{goal}\n{him}";
        }

        /// <summary>The side quest, in a line.</summary>
        string Revenge => ToWake || ToArchamus ? null
            : save.station.OrionWaits ? (save.station.Hunts ? "" : "Side quest  \u00b7  ") + "Defeat Orion Mascar. He waits at his house outside Ad-Nostra, on Earth"
            : !save.station.OrionRampages ? null
            : OrionHere ? $"Shoot down Orion Mascar  \u00b7  he cannot take {heavens.system.name} while you are here  \u00b7  {Mascar_.Tally}"
            : Galaxy.Get(Mascar_.system) is StarSystem next ? $"Stop Orion Mascar  \u00b7  he is taking {next.name}  \u00b7  {Mascar_.Tally}"
            : "The whole galaxy has fallen to Orion Mascar";

        // ------------------------------------------------------------ his house, from above

        static readonly double HouseLatitude = Sights.Get(AdNostra.Id).latitude, HouseLongitude = Sights.Get(AdNostra.Id).longitude;
        /// <summary>On the road past his house, some way short of him.</summary>
        static Vector3 BeforeHisHouse
        {
            get
            {
                var spot = AdNostra.Spot(70f, 0f, 0f);
                double metre = 180.0 / (System.Math.PI * Terra.Radius);
                return HomeWorld.Way(HouseLatitude + spot.z * metre, HouseLongitude + spot.x * metre / System.Math.Cos(HouseLatitude * System.Math.PI / 180.0));
            }
        }

        // ------------------------------------------------------------ every frame, wherever they are

        /// <summary>One system after another, whatever they are doing meanwhile. And his voice, which reaches everywhere.</summary>
        void Rampages(float dt)
        {
            var m = Mascar_;
            // What is aboard the Nostra by now is nearer than he is
            if (sealed_) dt = 0f;
            if (save.station.OrionWaits && !m.told && !ToWake && !ToArchamus && doing == Doing.Flies && !leaving && dt > 0f
                // In Chapter III the news of the war comes first
                && (save.chapter != 3 || save.growth.told.Contains("nox.rises") && (orionNews += dt) > 16f))
            {
                m.told = true;
                ui.Notice("SIDE QUEST  \u00b7  HE WAITS AT HIS HOUSE OUTSIDE AD-NOSTRA, ON EARTH", "ORION MASCAR WANTS REVENGE", 8f, "You killed his son. Land by his house when you are ready for him");
                Snapshot();
            }
            Songs(dt);
            if (doing != Doing.Flies && orion != null) orion.Shown_(false);
            if (!save.station.OrionRampages || leaving || dt <= 0f) return;
            if (!(m.Conquers(dt, space.system) is StarSystem taken)) return;
            if (m.system.Length == 0) ui.Notice("ORION MASCAR HAS TAKEN THEM ALL", "THE GALAXY HAS FALLEN TO HIM", 7f, "There is nothing left to stop him from taking");
            else ui.Gain($"Orion Mascar has taken {taken.name}  \u00b7  {m.Tally}");
            if (Time.time > orionTaunt) { orionTaunt = Time.time + 20f; Taunting.Broadcast(); }
            if (ui.MapOpen) ui.Conquest(m.fallen, m.system, Taunts.LevelFor(save, 3));
            Snapshot();
        }

        Taunts Taunting => taunts ??= new Taunts
        {
            Says = (text, clip, length) =>
            {
                if (orionVoice == null) { orionVoice = gameObject.AddComponent<AudioSource>(); orionVoice.playOnAwake = false; }
                orionVoice.Stop();
                if (clip != null) { orionVoice.clip = clip; orionVoice.volume = GameSettings.Master; orionVoice.Play(); }
                ui.Speak(Taunts.Him, text, length);
            }
        };

        /// <summary>"Have I heard this before", for as long as they share a system with him and are out there with him.</summary>
        void Songs(float dt)
        {
            bool wants = orion != null && doing == Doing.Flies && !leaving && !sealed_ && !radio.On;
            if (wants && !sings)
            {
                sings = true;
                if (orionSong == null)
                {
                    orionSong = gameObject.AddComponent<AudioSource>();
                    orionSong.playOnAwake = false; orionSong.loop = true; orionSong.volume = 0f;
                    orionSong.clip = Taunts.SongInOrbit;
                }
                if (orionSong.clip != null && !orionSong.isPlaying) orionSong.Play();
                AudioDirector.Instance?.FadeMusic(0f, 1.6f);
            }
            // The other music comes back once they have arrived wherever they were going
            else if (sings && !wants && (doing is Doing.Flies or Doing.Walks or Doing.Ashore || leaving))
            {
                sings = false;
                if (!leaving && !radio.On) AudioDirector.Instance?.FadeMusic(0.72f, 2f);
            }
            if (orionSong == null || !orionSong.isPlaying) return;
            orionSong.volume = Mathf.MoveTowards(orionSong.volume, wants ? 0.42f * GameSettings.Master * GameSettings.Music : 0f, dt * 0.35f);
            if (!wants && orionSong.volume <= 0f) orionSong.Stop();
        }

        // ------------------------------------------------------------ in the same sky

        Heavens.Body HisWorld => heavens.bodies.Find(b => b.world.id == heavens.system.home) ?? heavens.bodies.Find(b => b.world.kind == "earth") ?? heavens.bodies.Find(b => !b.world.minor) ?? heavens.bodies[0];

        void OrionGoes() { if (orion != null) Destroy(orion.gameObject); orion = null; }

        void OrionComes()
        {
            var w = HisWorld;
            orion = MascarFrame.Begin(transform, true);
            orion.Play(MascarFrame.Strafe, 4f, true);
            orion.jets = 1f;
            // On the side where they are, so that nobody has to look for him behind a world
            var side = (Vector3)(float3)(here - w.at);
            orionRound = Mathf.Atan2(side.z, side.x) + 0.35f;
            orionAt = Round(w);
            orionTurn = Quaternion.LookRotation(Vector3.Cross(Vector3.up, side).normalized + Vector3.forward * 0.01f);
            orionSpeed = 150f;
            orionFlees = false;
            orionCue = Time.time + 2.8f;
            ui.Notice($"HE CANNOT TAKE {heavens.system.name.ToUpperInvariant()} WHILE YOU ARE HERE", "ORION MASCAR IS HERE", 6f, "Shoot him down before he moves on");
            Sound(warp, 0.6f, 0.6f);
        }

        float HisRing(Heavens.Body w) => w.radius * 1.35f + 900f;
        double3 Round(Heavens.Body w) { float r = HisRing(w); return w.at + new double3(math.cos(orionRound) * r, math.sin(orionRound * 2.3f) * 300f, math.sin(orionRound) * r); }

        /// <summary>He circles over the home world. Whoever comes near him makes him run, and that he does well.</summary>
        void Orion(float dt)
        {
            if (!OrionHere) { OrionGoes(); return; }
            if (orion == null) OrionComes();
            var w = HisWorld;
            var from = (Vector3)(float3)(orionAt - here);
            float far = from.magnitude;
            // A little ahead of him along his ring
            var gone = orionAt - w.at;
            orionRound = Mathf.Atan2((float)gone.z, (float)gone.x) + 700f / HisRing(w);
            var goal = ((Vector3)(float3)(Round(w) - orionAt)).normalized;
            if (far < 900f) orionFlees = true; else if (far > 1500f) orionFlees = false;
            if (orionFlees)
            {
                // Away from them, and across their nose instead of straight ahead of it
                var weave = Vector3.Cross(from, Vector3.up).normalized * Mathf.Sin(Time.time * 0.9f) + Vector3.up * (0.5f * Mathf.Sin(Time.time * 0.63f));
                goal = (from.normalized + weave * 0.75f + goal * 0.35f).normalized;
            }
            foreach (var b in heavens.bodies)
            {
                var off = (Vector3)(float3)(orionAt - b.at);
                float room = off.magnitude - b.radius * 1.06f;
                if (room < 700f) goal = (goal + off.normalized * (1f - room / 700f) * 2f).normalized;
                if (room < 20f) orionAt += (double3)(float3)(off.normalized * (20f - room));
            }
            orionTurn = Quaternion.RotateTowards(orionTurn, Quaternion.LookRotation(goal, Vector3.up), 1.3f * Mathf.Rad2Deg * dt);
            orionSpeed = Mathf.MoveTowards(orionSpeed, far < 600f ? 235f : far < 2500f ? 205f : 150f, 90f * dt);
            orionAt += (double3)(float3)(OrionMoves * dt);

            // Face down, the way he flies
            var lies = orionTurn * Quaternion.Euler(29f, 0f, 0f);
            var (at, small) = Heavens.Drawn(orionAt, here);
            float size = RampageScale * small;
            orion.Shown_(true);
            orion.transform.localScale = Vector3.one * size;
            orion.transform.localRotation = lies;
            orion.transform.localPosition = at - lies * new Vector3(0f, MascarFrame.Chest, 0f) * size;
            orion.Tick(dt, size);

            if (orionCue > 0f && Time.time > orionCue) { orionCue = 0f; Taunting.Cue(3, 6); }
            else if (far < 3000f) Taunting.Tick(3); else Taunting.Waits(2f);
        }

        /// <summary>A bolt of theirs, on its way through him.</summary>
        bool StrikesOrion(Bolt b, Vector3 step, Vector3 way)
        {
            if (orion == null || !Passes((Vector3)(float3)(orionAt - b.at), step, 13f, out float along)) return false;
            WoundOrion(b.bite, b.at + (double3)(float3)(way * along), -way);
            return true;
        }

        void WoundOrion(float bite, double3 at, Vector3 off)
        {
            if (orion == null) return;
            var m = Mascar_;
            float was = (m.hull < 0f ? RampageHull : m.hull) / RampageHull;
            m.hull = Mathf.Max(0f, was * RampageHull - bite);
            float left = m.hull / RampageHull;
            ui.Struck();
            blasts.Hit(at, off, new Color(1f, 0.72f, 0.38f));
            Near(thud, at, 0.24f, 1.4f);
            if (left <= 0f) { OrionDies(); return; }
            foreach (var (below, line) in new[] { (0.7f, 8), (0.4f, 26), (0.15f, 29) }) if (was >= below && left < below) Taunting.Cue(3, line);
        }

        void OrionDies()
        {
            var m = Mascar_;
            int free = m.fallen.Count;
            m.dead = true;
            m.fallen.Clear();
            m.system = "";
            m.hull = -1f;
            blasts.Boom(orionAt, 70f, OrionMoves * 0.4f, Items.Hex(0xAEB9BC), 20);
            blasts.Boom(orionAt + new double3(9.0, 14.0, -6.0), 46f, OrionMoves * 0.3f, Items.Hex(0xAEB9BC), 10);
            Near(blast, orionAt, 1f, 0.5f);
            Sound(blast, 0.7f, 0.7f);
            shake = Mathf.Max(shake, 0.8f);
            OrionGoes();
            Taunting.Dies();
            hangar.Earn(2500);
            ui.Gain("+2,500 credits");
            bool counts = Fate.Choose(save.station, Fate.Orion, true);
            Snapshot();
            StartCoroutine(Avenged(free, counts));
        }

        IEnumerator Avenged(int free, bool counts)
        {
            // His last words first
            for (float t = 0f; t < 7f; t += Time.deltaTime) yield return null;
            ui.Notice("SIDE QUEST COMPLETE", "ORION MASCAR IS DEAD", 5.5f, free == 0 ? "He never took a single system" : free == 1 ? "The system he took is free again" : $"The {free} systems he took are free again");
            Sound(ping, 0.5f, 0.6f);
            Told_("mascar", 5000f);
            if (counts) StartCoroutine(Remembers(6.5f));
            Snapshot();
            // Hak Chompjak has been waiting for that
            if (ToLeaders) { summoned_ = false; StartCoroutine(Summons_(counts ? 20f : 9f)); }
        }

#if UNITY_EDITOR || REHEARSAL
        /// <summary>Tools > Nostravector > The vengeful Mascar: over the Earth in the Jewel of Archamus, just after he has left it.</summary>
        void Rehearses_revenge()
        {
            var story = save.station;
            story.khazglar = story.imperarch = story.charon = story.charonMet = story.nyrexia = story.solFree = story.nostraLost = story.betrayed = story.landfall = story.timeSkip = story.woken = story.archMet = story.archShown = story.jewelGiven = story.orionGone = true;
            story.nameless = 99;
            story.company.Clear();
            if (!story.chosenBadly.Contains(Fate.Croxian)) story.chosenBadly.Add(Fate.Croxian);
            story.mascar = new Vengeance { told = true };
            story.mascar.Lifts();
            save.chapter = 4;
            space.ships.Clear();
            space.ships.Add(new OwnedShip { number = Decks.Jewel });
            space.system = "sol";
            space.docked = false;
            space.ground = new Grounded();
            FromEarth = true;
            Arrive(false);
        }
#endif
    }
}
