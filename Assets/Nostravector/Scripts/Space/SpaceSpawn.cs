using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>What is said about the Spawn under Ulmira I, and by the one that the player makes. In their tongue, with what it means behind it.</summary>
    public static class Hatchery
    {
        /// <summary>Its companion file (Resources/CompanionLines.json), and what it is called once somebody has given it a name.</summary>
        public const string Id = "spawn";
        public static string Name => CompanionFile.Get(Id)?.name ?? "Orun-thar";
        static readonly string[] Sounds_ = { "Vekh", "Naal", "Orun", "Keth", "Saal", "Thar", "Vorr", "Esh", "Rek", "Khar", "Neth", "Ulth", "Shaar", "Varak" };
        /// <summary>A name in their own tongue, as in the browser game.</summary>
        public static string Christens()
        {
            int a = Random.Range(0, Sounds_.Length), b = (a + Random.Range(1, Sounds_.Length)) % Sounds_.Length;
            return $"{Sounds_[a]}-{Sounds_[b].ToLowerInvariant()}";
        }
        public static readonly Color Light = new Color(1f, 0.16f, 0.24f);
        /// <summary>How many plain rounds one of them takes, and the one that was made; what it gains each time it has won; and its level.</summary>
        public const float Shell = 5f, Made = 15f, Grows = 0.25f;
        public static int Level(int beaten) => 30 + 2 * beaten;

        public const string Waits = "It does not beg. It looks up at you, and waits to be told what it is.";
        /// <summary>It speaks with the words and the voice of the Pontifex, as in the browser game: when it comes, when it comes back stronger, at two points of the fight, and on its knees.</summary>
        public static (string text, string at) Comes => Dark(0);
        public static (string text, string at) Stronger => Dark(4);
        public static (string text, string at) Second => Dark(2);
        public static (string text, string at) Third => Dark(1);
        public static (string text, string at) Kneels => (CompanionFile.Get(Id).hero[0], $"Companions/{CompanionFile.Get(Id).voice}_Hero_1");
        static (string, string) Dark(int i) => (CompanionFile.Get(Id).villain[i], $"Companions/{CompanionFile.Get(Id).voice}_Villain_{i + 1}");
    }

    /// <summary>
    /// Ulmira I is the player's, but not everything under it knows that. In the hold below the needle, where Darius Ancin sat, the Spawn of the Catharsis have
    /// stayed behind. Whoever beats one of them may anoint it, as the browser game has it aboard the Jewel: it gets up, slips away into the dark and hunts
    /// whoever made it, stronger each time that it wins. Beaten again it kneels, and comes along (the user's wish, on Ulmira I).
    /// </summary>
    public partial class SpaceDirector
    {
        /// <summary>The door at the foot of the needle leads down to them.</summary>
        bool Beneath_ => Awake4 && save.station.ulmiraFallen;
        bool Hatching => cave != null && cave.hold && save.station.ulmiraFallen;
        bool SpawnServes => save.station.company.Contains(Hatchery.Id) || party?.Mate(Hatchery.Id) != null;
        float creeps_;
        int spoke_;
        void Spawn_says((string text, string at) line, PrologueActor body)
        {
            if (voice_ == null) { voice_ = gameObject.AddComponent<AudioSource>(); voice_.playOnAwake = false; }
            Shouts(Hatchery.Name.ToUpperInvariant(), line.text, line.at, body);
        }
        Brood.One Mine_ => brood?.all.Find(o => o.hunter && o.does != Brood.Does.Falls);

        string Hatching_goal => Mine_ is Brood.One it ? it.Up ? $"{it.Name} has come for you" : $"Decide what becomes of {it.Name}"
            : brood != null && brood.all.Exists(o => o.does == Brood.Does.Kneels && !o.left) ? "Decide what becomes of it, before it crumbles"
            : save.station.spawnHunts > 0 ? $"{Hatchery.Name} is somewhere down here, and will come for you" : SpawnServes ? "The Spawn are still down here. Out by the gate" : "Beat one of the Spawn with the carapace rifle, and anoint it";

        /// <summary>The hold has been put up: there are four of them, on the rounds that the guards had.</summary>
        void Hatches()
        {
            brood.Yields = true;
            brood.Spots = o => { brood.Wakes(o); Sound(Sounds.Roar(0), 0.5f, 0.7f); };
            int many = PhoneGraphics.Sparing ? 3 : 4;
            for (int i = 0; i < many; i++)
            {
                var r = Gaol.Rounds[i % 2];
                int from = i == 0 ? 4 : i == 1 ? 4 : i == 2 ? 2 : 0;
                var at = r[from]; at.y = 0f;
                brood.Add(at, i % 2 == 0 ? -90f : 200f, Hatchery.Shell, false, r, (from + 1) % r.Length);
            }
            creeps_ = Random.Range(16f, 30f);
        }

        /// <summary>Whoever was made is somewhere down there, and picks the moment.</summary>
        void Creeps_up(float dt)
        {
            int won = save.station.spawnHunts - 1;
            if (Mine_ is Brood.One it && it.Up && (voice_ == null || !voice_.isPlaying))
            {
                float left = it.health / it.most;
                if (spoke_ == 0 && left < 0.62f) { spoke_ = 1; Spawn_says(Hatchery.Second, it.actor); }
                else if (spoke_ == 1 && left < 0.30f) { spoke_ = 2; Spawn_says(Hatchery.Third, it.actor); }
            }
            if (won < 0 || Mine_ != null || (creeps_ -= dt) > 0f) return;
            if (vigour < MostVigour * 0.5f || brood.all.Exists(o => o.Up && o.does is Brood.Does.Hunts or Brood.Does.Claws) || brood.Beaten(feet, 6f) != null) { creeps_ = 4f; return; }
            creeps_ = 60f;
            // Out of the dark, where nobody is looking
            var spots = Gaol.Rounds.SelectMany(r => r).Select(p => Gaol.Inside(new Vector3(p.x, 0f, p.z), 0.6f, false)).Where(p => (p - feet).magnitude > 13f).ToList();
            var hidden = spots.Where(p => Gaol.Ray(feet, p) < 0.98f).ToList();
            if (hidden.Count > 0) spots = hidden;
            if (spots.Count == 0) return;
            var at = spots[Random.Range(0, spots.Count)];
            var one = brood.Add(at, Direction(Flat(feet) - Flat(at)), Hatchery.Made * (1f + Hatchery.Grows * won), false);
            one.hunter = true; one.called = Hatchery.Name; one.level = Hatchery.Level(won); one.fierce = 1.25f + 0.15f * won;
            one.size = 1.08f; one.actor.transform.localScale *= one.size;
            one.wakes = 1.2f;
            Sound(warp, 0.6f, 0.4f); Sound(Sounds.Roar(0), 0.7f, 0.5f);
            jolted = Mathf.Max(jolted, 0.5f);
            ui.Notice("SOMETHING YOU MADE", $"{Hatchery.Name.ToUpperInvariant()}  \u00b7  LV {one.level}", 4.4f, won > 0 ? "Stronger than the last time" : "It has come for you");
            spoke_ = 0;
            Spawn_says(won > 0 ? Hatchery.Stronger : Hatchery.Comes, one.actor);
        }

        /// <summary>The player has gone down in there. If it was there, it takes something from that.</summary>
        void Outgrown()
        {
            if (!Hatching || !(Mine_ is Brood.One it)) return;
            if (it.Up) { save.station.spawnHunts++; ui.Gain($"{it.Name} has grown stronger"); }
            brood.Vanish(it);
            creeps_ = 45f;
            Snapshot();
        }

        /// <summary>Anointed, finished or let be; and the one that was anointed before comes along, dies or goes.</summary>
        IEnumerator Judges_spawn(Brood.One one)
        {
            scripted = staged = true;
            doing = Doing.Delves;
            ui.Prompt(null);
            ui.Letterbox(true);
            folk.EndDuel(); barred = false;
            Vector3 at = one.at;
            regards = at;
            var way = new Vector3(feet.x - at.x, 0f, feet.z - at.z);
            way = way.sqrMagnitude > 0.01f ? way.normalized : Vector3.back;
            var side = Vector3.Cross(Vector3.up, way);
            bool mine = one.hunter, can = save.station.spawnHunts == 0 && !SpawnServes;
            int chosen = -1;
            if (mine)
            {
                Spawn_says(Hatchery.Kneels, one.actor);
                folk.Ask("Decide its fate", Hatchery.Light, $"{one.Name}  \u00b7  Level {one.level}", Hatchery.Kneels.text, ("Rise, and come with me.", () => chosen = 0), ("Kill it.", () => chosen = 1), ("Let it go.", () => chosen = 2));
            }
            else if (can) folk.Ask("Decide what becomes of it", Hatchery.Light, "Catharsis Spawn", Hatchery.Waits, ("Anoint it.", () => chosen = 0), ("Finish it.", () => chosen = 1), ("Leave it there.", () => chosen = 2));
            else folk.Ask("Decide what becomes of it", Hatchery.Light, "Catharsis Spawn", $"{Hatchery.Waits} ({(SpawnServes ? $"{Hatchery.Name} serves you already" : $"{Hatchery.Name} is still after you")}.)", ("Finish it.", () => chosen = 1), ("Leave it there.", () => chosen = 2));
            for (float t = 0f; chosen < 0; t += Time.deltaTime)
            {
                Holds(Mathf.Min(Time.deltaTime, 0.05f));
                one.time = Mathf.Min(one.time, 2f);
                Shoots(at + way * (3.5f - 0.04f * Mathf.Min(t, 12f)) + side * 1.7f + new Vector3(0f, 1.6f, 0f), at + new Vector3(0f, 1.25f, 0f), 42f);
                yield return null;
                if (cave == null || brood == null) yield break;
            }
            folk.StopTalking();
            yield return null;
            if (chosen == 0)
            {
                Sound(warp, 0.8f, 0.5f); Sound(Sounds.Roar(0), 0.5f, 0.45f);
                var glow = Streak.Begin(inside, Hatchery.Light, Streak.Kind.Ball, "Anointed");
                for (float t = 0f; t < 1.6f; t += Time.deltaTime)
                {
                    float u = t / 1.6f;
                    Holds(Mathf.Min(Time.deltaTime, 0.05f));
                    one.time = Mathf.Min(one.time, 2f);
                    glow.Around(inside.TransformPoint(at + new Vector3(0f, 1.2f, 0f)), 0.7f + 3.8f * u * u, 0.4f + 1.3f * u);
                    Shoots(at + way * 3.4f + side * 1.7f + new Vector3(0f, 1.5f, 0f), at + new Vector3(0f, 1.2f, 0f), 42f - 6f * u);
                    yield return null;
                    if (cave == null || brood == null) { Destroy(glow.gameObject); yield break; }
                }
                Destroy(glow.gameObject);
                float yaw = one.yaw;
                brood.Vanish(one);
                folk.Flare();
                if (mine)
                {
                    save.station.spawnHunts = 0;
                    party?.Join(Hatchery.Id, at, yaw);
                    if (!save.station.company.Contains(Hatchery.Id)) save.station.company.Add(Hatchery.Id);
                    Told_("spawn.joined", 1400f);
                    ui.Notice(Hatchery.Name.ToUpperInvariant(), "JOINS YOUR CREW", 6f, "It waits for you outside, at the door");
                }
                else
                {
                    save.station.spawnHunts = 1;
                    save.station.Names(Hatchery.Id, Hatchery.Christens());
                    creeps_ = Random.Range(28f, 48f);
                    Told_("spawn.made", 500f);
                    ui.Notice("YOU HAVE GIVEN IT A NAME", Hatchery.Name.ToUpperInvariant(), 6f, "It has slipped away into the dark. It will come for you down here, until you beat it again");
                }
            }
            else if (chosen == 1)
            {
                if (mine) save.station.spawnHunts = 0;
                walker.Wield(camping?.InHand);
                walker.Attack();
                Sound(swing, 0.8f, 0.8f);
                brood.Finish(one);
            }
            else if (mine) { save.station.spawnHunts = 0; Sound(warp, 0.5f, 1.2f); brood.Vanish(one); ui.Notice(Hatchery.Name.ToUpperInvariant(), "GOES ITS OWN WAY", 4.5f, "Nobody has ever let one of them go"); }
            else one.left = true;
            staged = scripted = false;
            ui.Letterbox(false);
            doing = Doing.Walks;
            placed = false;
            Snapshot();
        }

#if UNITY_EDITOR || REHEARSAL
        /// <summary>Tools > Nostravector > Path of No Return: "siegespawn" with nobody made yet, "siegespawnhunt" with one that is about to come.</summary>
        void Rehearses_spawn(bool made)
        {
            var s = save.station;
            s.hakWar = s.noReturn = s.ulmiraSeen = s.croxianLaid = s.dravenBeaten = s.ulmiraFallen = s.caraxReached = true;
            s.company.Remove(Hatchery.Id);
            s.spawnHunts = made ? 1 : 0;
            if (made) s.Names(Hatchery.Id, Hatchery.Christens());
            diplomacy.Takes(Pinnacle.Prize);
            if (save.belongings.Count(Arms.ShellBreaker) == 0) save.belongings.Add(Arms.ShellBreaker, 1);
            Takes_rifle();
            var m = Metropolis.All.First(q => q.id == Gaol.City);
            var pad = m.At(m.Pad);
            space.ground = new Grounded { world = Gaol.World, x = pad.x, y = pad.y, z = pad.z, yaw = 180f };
            StopAllCoroutines();
            vigour = MostVigour;
            ui.Flying(false);
            Goes_down();
            doing = Doing.Walks;
            black = 1f; ui.Black = 1f;
            StartCoroutine(Shades_in());
            Says_below();
            if (made) creeps_ = 6f;
        }
#endif

        /// <summary>Those who were made before anybody had a name of their own get one now.</summary>
        void Christens_()
        {
            var s = save.station;
            s.named ??= new System.Collections.Generic.List<StationProgress.Given>();
            bool There(string id, int hunts) => (hunts > 0 || s.company.Contains(id)) && s.Called(id).Length == 0;
            if (There(Hatchery.Id, s.spawnHunts)) s.Names(Hatchery.Id, "Orun-thar");
            foreach (var (id, hunts, woman) in new[] { ("pontifex", s.pontifexHunts, false), ("sister", s.sisterHunts, true) })
            {
                if (!There(id, hunts)) continue;
                for (int i = 0, n = Random.Range(300, 900); i < 40; i++)
                {
                    var look = Loyalists.Soldier(n + i, 20, catalog).look;
                    if (look.gender == Gender.Female != woman) continue;
                    s.Names(id, Speech.Name(look.callsign));
                    break;
                }
            }
        }

        void Says_below() => ui.Notice("UNDER ULMIRA", "THE SPAWN ARE STILL HERE", 6f, save.station.spawnHunts > 0 ? $"{Hatchery.Name} is waiting for you somewhere in the dark" : SpawnServes ? "Your companions wait outside" : "Only the carapace rifle hurts them. Beat one, and it kneels. Your companions wait outside");
    }
}
