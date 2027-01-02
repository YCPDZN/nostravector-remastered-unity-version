using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>One resident who is around right now: their body, what they are doing and what they last said.</summary>
    public class ResidentAgent
    {
        public enum Doing { Idle, Wander, Mine, Greet, Cheer, Dance, Visit, Follow, Together, Listen, Bout, Leave, Work, Sit, Roof, Trick }

        public class Task
        {
            public Doing doing;
            public float length, time, waited;      // how long to stay at it once there
            public Vector2? to;
            public bool run;
            public ResidentAgent with;
            public string kind;                     // for Together: chat, spar, dance, race, walk, argue, and the scenes of Nature.cs
            public Vector2? face;                   // for Work: what they work on, and for Sit: the fire
            public (Vector3 at, float yaw)? seat;   // for Sit: in the scene. Null for somebody who stands by the fire
            public Vector2 leg;                     // where to walk first, when a wall is in the way
            public float legAt;
            public float crowded;                   // how long they have been almost there, with somebody in the way
            public Rover rover;                     // for Roof: whose
            public float side;                      // the side they get up and down on
            public int trick;                       // for Trick: PrologueActor.Trick
        }

        public Resident who;
        public Personality mind;
        public PrologueActor actor;
        public Vector2 at;
        public float yaw, pace;
        public Task task;
        public string saying;
        public float sayingFor;
        public int level;
        /// <summary>They have said why they are here.</summary>
        public bool greeted;
        /// <summary>How far they have sat down, 0 to 1, and where.</summary>
        public float sat;
        public (Vector3 at, float yaw) chair;
        /// <summary>The rover they are on top of, and how far up they are, 0 to 1.</summary>
        public Rover rover;
        public float up, side;
        /// <summary>What they stay around, and how far they stray from it.</summary>
        public Vector2 centre;
        public float roam;
        /// <summary>The crowd they are in. Two of them can be in different ones.</summary>
        public ResidentCrowd crowd;
        /// <summary>When they run out into the storm that has just begun. 0 for not at all.</summary>
        public float storms;
        /// <summary>When they last asked somebody famous for something.</summary>
        public float signed = -999f;
        /// <summary>The men she has fallen for since she came.</summary>
        public readonly HashSet<string> fell = new HashSet<string>();

        public bool Free => task == null || (task.with == null && task.doing <= Doing.Dance);
    }

    /// <summary>
    /// The residents who are about: at the lantern, in front of their houses or wherever on Earth they have gone. Each one weighs what they could do, picks something their personality leans towards and sees
    /// it through; every few seconds two of them may decide on something together. They never touch the player's game.
    /// </summary>
    public class ResidentCrowd : MonoBehaviour
    {
        public const float Roam = 17f;
        /// <summary>Seconds of three good blows, of a wave goodbye, and of walking until somebody beams the rest of the way.</summary>
        const float Job = 3.4f, Wave = 2.4f, Patience = 5f;
        /// <summary>Seconds after which somebody who cannot find the way out is gone anyway, once the player is so many metres away.</summary>
        const float LongGone = 45f, OutOfReach = 15f;
        /// <summary>For an escort: how near the first of them walks, how far apart they are, from where on they come along again, and where they are left behind.</summary>
        const float Heel = 2.2f, Gap = 0.6f, Trail = 7f, LeftBehind = 32f, Swiftest = 10f;
        const float Edge = 34f, Lost = 125f, WalkSpeed = 1.35f, RunSpeed = 3.3f, Personal = 1.0f;

        public readonly List<ResidentAgent> Around = new List<ResidentAgent>();
        /// <summary>Somebody spoke. For the chat in the corner.</summary>
        public event Action<ResidentAgent, string> Said;

        /// <summary>Who is about right now, what they stay around and how far they stray. Positions count from the origin.</summary>
        public Func<DateTime, List<(Resident who, Vector2 centre, float roam)>> Present;
        /// <summary>Keeps them out of walls. In the scene.</summary>
        public Func<Vector3, Vector3> Solid;
        /// <summary>A free spot inside a closed room of the player's. Whoever lives in one stays in it. In the scene.</summary>
        public Func<Vector3, bool> Room;
        /// <summary>Whether somebody can stand at a spot, for those who appear in the middle of a town. In the scene.</summary>
        public Func<Vector3, bool> Open;
        /// <summary>Another crowd to keep apart from.</summary>
        public ResidentCrowd Others;
        /// <summary>They stand somewhere in their own patch when they appear, rather than walking in, and come one at a time.</summary>
        public bool scattered;
        /// <summary>Metres from the player at which somebody is given up.</summary>
        public float lost = Lost;
        /// <summary>They kneel down and dig now and then.</summary>
        public bool digs = true;
        /// <summary>Whoever keeps to one spot, behind a counter say: which way they look there, in degrees. Null for everybody else.</summary>
        public Func<ResidentAgent, float?> Post;
        /// <summary>For a crowd that has come to work: where somebody stands next and what they work on, in the scene, or null for nothing to do.</summary>
        public Func<ResidentAgent, (Vector2 stand, Vector2 spot)?> Chore;
        /// <summary>They go wherever the player goes, and beam after them where their legs are not enough.</summary>
        public bool escort;
        /// <summary>How fast the player is, in metres a second. Whoever goes with them keeps up.</summary>
        public float hurry;
        /// <summary>Somebody else moves them for as long as this says so: in a fight against something that is not in the crowd.</summary>
        public Func<ResidentAgent, float, bool> Led;
        /// <summary>Where to walk first on the way from one place to another, for where walls are between them. In the scene.</summary>
        public Func<Vector3, Vector3, Vector3> Way;
        /// <summary>A lit fire near somebody's own patch, and where one can sit round it. In the scene. Null for none.</summary>
        public Func<Vector3, (Vector3 fire, List<(Vector3 at, float yaw)> seats)?> Fire;
        /// <summary>The same as Way for those who go to the fire and home again.</summary>
        public Func<Vector3, Vector3, Vector3> Route;
        /// <summary>A piece of work is done, and one blow of it.</summary>
        public Action<ResidentAgent> Worked, Hammered;
        /// <summary>They come and go in a beam of light rather than on foot. True for coming.</summary>
        public Action<ResidentAgent, bool> Beamed;
        /// <summary>Somebody has just been given a body.</summary>
        public Action<ResidentAgent> Dressed;
        /// <summary>Where they come down, in the scene.</summary>
        public Func<Vector2> Landing;
        /// <summary>What somebody says before they go, if it is not the usual.</summary>
        public Func<ResidentAgent, string> Farewell;
        /// <summary>Somebody whom the Prime Secretary's Chosen want an autograph from: where they stand, in the scene. Null while they are not here.</summary>
        public Func<Vector3?> Idol;
        /// <summary>The step in front of somebody's own door, in the scene. Null where they have none.</summary>
        public Func<ResidentAgent, Vector2?> Door;
        /// <summary>There is a party at that spot (Revels.cs). In the scene.</summary>
        public Func<Vector3, bool> Party;
        /// <summary>The nearest rover of the player's within so many metres. In the scene.</summary>
        public Func<Vector3, float, Rover> Rover;
        /// <summary>A storm that nobody in their right mind goes out into: "tempest", "firestorm" or "singularity", as NatureLines.json has words for it. Null for none.</summary>
        public Func<string> Storm;
        /// <summary>They have asked for it.</summary>
        public Action<ResidentAgent> Asked;
        /// <summary>Where the crowd's own middle lies in the scene.</summary>
        public Vector2 Origin { get; private set; }

        SpeciesCatalog catalog;
        Func<float, float, float> ground;
        Speech speech;
        readonly List<(float at, ResidentAgent who, string text)> replies = new List<(float, ResidentAgent, string)>();
        int most;
        /// <summary>How many of them there can be at once.</summary>
        public int Most { set => most = value; }
        float nextLook, nextSocial = 5f, clock;
        bool started;

        public ResidentAgent Listener { get; private set; }
        /// <summary>Whoever has a bout with the player, all at once when there are several. Foe.cs moves them for as long as it lasts.</summary>
        readonly List<ResidentAgent> rivals = new List<ResidentAgent>();
        public bool Fights(ResidentAgent a) => rivals.Contains(a);
        public bool Fights(string id) => rivals.Exists(a => a.who.id == id);
        /// <summary>From the origin.</summary>
        public Vector2 Player { get; private set; }
        public Vector2 PlayerInScene { set => Player = value - Origin; }

        /// <summary>The scene moved, or another crowd takes over.</summary>
        public void MoveTo(Vector2 origin, bool others)
        {
            Player += Origin - origin;
            Origin = origin;
            if (!others) { foreach (var a in Around) a.actor.ground = a.rover != null ? Vector3.Lerp(Stand(a.at), a.rover.Roof, a.up) : Stand(a.at); return; }
            Listener = null;
            rivals.Clear();
            replies.Clear();
            foreach (var a in Around) Destroy(a.actor.gameObject);
            Around.Clear();
            nextLook = 0f;
            started = false;
        }

        /// <summary>For a crowd without a middle of its own: the scene was laid against another place. Who is far off now is left behind.</summary>
        public void Shift(Func<Vector3, Vector3> move, float farthest)
        {
            Vector2 Over(Vector2 p, float height = 0f) { var q = move(new Vector3(p.x, height, p.y)); return new Vector2(q.x, q.z); }
            Player = Over(Player);
            for (int i = Around.Count - 1; i >= 0; i--)
            {
                var a = Around[i];
                a.at = Over(a.at, a.actor.ground.y);
                a.centre = Over(a.centre);
                if (a.task?.to != null) a.task.to = Over(a.task.to.Value);
                if (a.task?.face != null) a.task.face = Over(a.task.face.Value);
                if (a.task?.seat != null) a.task = null;
                a.sat = 0f;
                a.actor.seated = 0f;
                a.actor.ground = a.rover != null ? move(a.actor.ground) : Stand(a.at);
                if (a == Listener || Fights(a) || a.at.magnitude < farthest) continue;
                Part(a);
                Around.RemoveAt(i);
                Destroy(a.actor.gameObject);
            }
            Ride();
            nextLook = clock;
        }

        public void Begin(SpeciesCatalog bodies, Func<float, float, float> height, Speech words, int atOnce)
        {
            catalog = bodies;
            ground = height;
            speech = words;
            most = atOnce;
        }

        // ------------------------------------------------------------ who is here

        /// <summary>Looks at once who should be here, rather than in a moment.</summary>
        public void Look() => nextLook = 0f;

        /// <summary>For whom there is always room.</summary>
        public Func<Resident, bool> Must = _ => false;

        void ComeAndGo(DateTime now)
        {
            // Whoever was here first keeps their place, so nobody is swapped out while you watch.
            var here = Present(now);
            for (int i = Around.Count - 1; i >= 0; i--)
            {
                var a = Around[i];
                int known = here.FindIndex(h => h.who == a.who);
                if (known >= 0)
                {
                    // Whoever works goes where the work is. The others go home, or back to the lantern, on foot.
                    if (Chore != null || escort) (_, a.centre, a.roam) = here[known];
                    else if (a.centre != here[known].centre && !Homeward(a) && a != Listener && !Fights(a) && a.task?.doing != ResidentAgent.Doing.Leave)
                    {
                        Part(a);
                        (_, a.centre, a.roam) = here[known];
                        Go(a, ResidentAgent.Doing.Wander, 1f, Spot(a, a.centre, a.roam * 0.5f));
                    }
                }
                else if (a.task?.doing != ResidentAgent.Doing.Leave && !Homeward(a) && a != Listener && !Fights(a)) SendOff(a);
                if (a == Listener || Fights(a) || (a.at - Player).magnitude < lost) continue;
                Part(a);
                Around.RemoveAt(i);
                Destroy(a.actor.gameObject);
            }
            foreach (var h in here.OrderBy(h => (h.centre - Player).sqrMagnitude))
            {
                // There is always room for somebody the story needs.
                if (Around.Count >= most && !(h.who is Stranger { local: Local needed } && needed.Needed) && !Must(h.who)) continue;
                if ((h.centre - Player).magnitude >= lost * 0.8f || Around.Any(a => a.who == h.who)) continue;
                Arrive(h.who, h.centre, h.roam, now, started && !scattered);
                // A body is a lot of work: one now, the next in a moment.
                if (scattered) { nextLook = clock + 0.12f; break; }
            }
            started = true;
            // They rise together with the player. One of them says so for all.
            bool told = false;
            foreach (var a in Around)
            {
                int level = Residents.Level(a.who, now);
                if (level > a.level && !told && !(a.who is Stranger)) { told = true; Speak(a, speech.Say("ding", a.who, a.mind)); }
                a.level = level;
            }
        }

        void Arrive(Resident r, Vector2 centre, float roam, DateTime now, bool walksIn)
        {
            float angle = Residents.Hash(r.id + "|spot" + now.Minute) * Mathf.PI * 2f;
            var agent = new ResidentAgent
            {
                who = r, mind = new Personality(r), crowd = this, centre = centre, roam = roam, level = Residents.Level(r, now),
                at = centre + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (roam < 6f ? roam * 0.7f : walksIn ? Edge : 4f + 8f * Residents.Hash(r.id + "|far")),
                yaw = Random.Range(0f, 360f)
            };
            Embody(agent);
            if (Room != null && roam < 3f && Room(Stand(centre))) agent.at = Spot(agent, centre, roam);
            else if (scattered) Land(agent);
            agent.actor.ground = Stand(agent.at);
            Around.Add(agent);
            if (Beamed != null)
            {
                var back = Player - agent.at;
                agent.yaw = Mathf.Atan2(back.x, back.y) * Mathf.Rad2Deg;
                Go(agent, ResidentAgent.Doing.Greet, 2.2f, null);
                Beamed(agent, true);
                return;
            }
            // Nobody appears in the middle of a room while the player is in it. They come running from outside
            bool late = started && Parties(agent) && (centre - Player).magnitude < 18f;
            var inside = Spot(agent, centre, Mathf.Min(roam, 9f));
            if (late)
            {
                var from = Player + (agent.at - centre).normalized * 20f;
                var clear = Solid != null ? Solid(Stand(from)) : Stand(from);
                agent.at = new Vector2(clear.x, clear.z) - Origin;
                agent.actor.ground = Stand(agent.at);
            }
            Go(agent, ResidentAgent.Doing.Wander, 1f, inside).run = late;
            if (late) Speak(agent, speech.Say("greet", r, agent.mind));
            if (walksIn) Speak(agent, speech.Say("greet", r, agent.mind));
        }

        void SendOff(ResidentAgent a)
        {
            Part(a);
            Speak(a, Farewell?.Invoke(a) ?? speech.Say("bye", a.who, a.mind));
            if (Beamed != null) { Go(a, ResidentAgent.Doing.Leave, float.PositiveInfinity, null); return; }
            var away = a.at - a.centre;
            away = away.sqrMagnitude > 1f ? away.normalized : Vector2.up;
            Go(a, ResidentAgent.Doing.Leave, 0f, a.centre + away * (Edge + 4f));
        }

        /// <summary>Takes somebody out of this crowd at once. Where they stood in the scene, or null if they were not here.</summary>
        public Vector3? Vanish(Resident r)
        {
            var a = Around.Find(o => o.who == r);
            if (a == null || !gameObject.activeInHierarchy) return null;
            Part(a);
            if (Listener == a) Listener = null;
            rivals.Remove(a);
            replies.RemoveAll(o => o.who == a);
            Around.Remove(a);
            var stood = a.actor.ground;
            Destroy(a.actor.gameObject);
            return stood;
        }

        // ------------------------------------------------------------ talking with the player

        public ResidentAgent Nearest(float within)
        {
            ResidentAgent best = null;
            foreach (var a in Around)
            {
                float d = (a.at - Player).magnitude;
                if (a.task?.doing != ResidentAgent.Doing.Leave && d < within) { within = d; best = a; }
            }
            return best;
        }

        public void Attend(ResidentAgent a)
        {
            Part(a);
            Listener = a;
            a.saying = null;
            Go(a, ResidentAgent.Doing.Listen, float.PositiveInfinity, null);
        }

        public void Dismiss(string farewell)
        {
            if (Listener == null) return;
            var a = Listener;
            Listener = null;
            Go(a, ResidentAgent.Doing.Greet, 1.8f, null);
            Speak(a, farewell);
        }

        /// <summary>On the way to her door with somebody. Nothing else comes up until they are there.</summary>
        static bool Homeward(ResidentAgent a) => a.task?.kind is "home" or "lead" or "doorstep" || Rides(a);
        /// <summary>On top of a rover that the player drives.</summary>
        public static bool Rides(ResidentAgent a) => a.up > 0f && a.task?.rover != null && a.task.rover.Driven;
        /// <summary>How far somebody takes another one home, and how far ahead of the player they go before they wait.</summary>
        public const float Walkable = 90f;
        const float Ahead = 9f, GivenUp = 50f;

        /// <summary>Walks ahead to somewhere in the scene, and waits for the player on the way.</summary>
        public void Lead(ResidentAgent a, Vector2 there)
        {
            Part(a);
            Go(a, ResidentAgent.Doing.Together, 5f, there - Origin).kind = "lead";
        }

        // ------------------------------------------------------------ a bout with the player

        public void Engage(ResidentAgent a)
        {
            Part(a);
            if (!Fights(a)) rivals.Add(a);
            Go(a, ResidentAgent.Doing.Bout, float.PositiveInfinity, null);
        }

        /// <summary>Where somebody has a bout with the player, in the scene. Everybody else makes room and watches.</summary>
        public Vector2? Ring { get; set; }

        void MakeRoom()
        {
            var middle = (Ring.Value - Origin + Player) * 0.5f;
            foreach (var o in Around)
            {
                var off = o.at - middle;
                if (Fights(o) || o == Listener || o.task?.doing == ResidentAgent.Doing.Leave || off.magnitude > 5.5f || o.task?.to != null && (o.task.to.Value - middle).magnitude > 6f) continue;
                Part(o);
                Go(o, ResidentAgent.Doing.Idle, Random.Range(8f, 14f), middle + (off.sqrMagnitude > 0.01f ? off.normalized : Vector2.up) * Random.Range(7.5f, 9f)).run = true;
            }
        }

        /// <summary>One step of a bout, in metres a second and degrees.</summary>
        public void Step(ResidentAgent a, Vector2 speed, bool dashing, float face, float dt)
        {
            a.at += speed * dt;
            if (Solid != null) { var clear = Solid(Stand(a.at)); a.at = new Vector2(clear.x, clear.z) - Origin; }
            a.yaw = Mathf.MoveTowardsAngle(a.yaw, face, 620f * dt);
            a.pace = dashing ? 0f : Mathf.MoveTowards(a.pace, speed.magnitude, dt * 22f);
            a.actor.pace = a.pace;
            a.actor.stray = !dashing && speed.sqrMagnitude > 0.09f ? Mathf.DeltaAngle(a.yaw, Mathf.Atan2(speed.x, speed.y) * Mathf.Rad2Deg) : 0f;
        }

        /// <summary>For a scene: over there, at once, looking that way.</summary>
        public void Set(ResidentAgent a, Vector3 where, float yaw)
        {
            a.at = new Vector2(where.x, where.z) - Origin;
            a.yaw = yaw;
            a.pace = 0f;
            var body = a.actor;
            body.Calm();
            body.ground = Stand(a.at);
            body.yaw = yaw;
            body.pace = body.hunch = body.stray = 0f;
            body.Pose(0f);
        }

        /// <summary>It is over, and they have something to say about it.</summary>
        public void Disengage(ResidentAgent a, string text)
        {
            if (!rivals.Remove(a)) return;
            a.actor.Calm();
            a.actor.style = Style.Plain;
            a.pace = 0f;
            a.actor.Wield(Arms.For(a.who, a.mind, a.level));
            Go(a, ResidentAgent.Doing.Idle, 2.5f, null);
            Speak(a, text);
        }

        // ------------------------------------------------------------ choosing

        /// <summary>Where somebody of an escort stops: they come one behind the other rather than all to the same spot.</summary>
        float Place(ResidentAgent a) => Heel + Gap * Mathf.Max(0, Around.IndexOf(a));

        /// <summary>Whoever goes with the player drops everything when they walk on, and beams over when they are out of sight.</summary>
        void KeepUp(ResidentAgent a)
        {
            if (a == Listener || Fights(a) || a.task?.doing == ResidentAgent.Doing.Leave) return;
            float far = (a.at - Player).magnitude;
            if (far > LeftBehind) Rejoin(a);
            else if (far > Trail && a.task != null && a.task.doing != ResidentAgent.Doing.Follow) { Part(a); a.task = null; }
        }
        float nextCatch;

        /// <summary>Beams somebody to the player's side. One at a time.</summary>
        public void Rejoin(ResidentAgent a)
        {
            if (clock < nextCatch) return;
            nextCatch = clock + 0.2f;
            Part(a);
            Beamed?.Invoke(a, false);
            Land(a);
            a.pace = 0f;
            a.actor.ground = Stand(a.at);
            Go(a, ResidentAgent.Doing.Idle, 0.4f, null);
            Beamed?.Invoke(a, true);
        }

        /// <summary>What somebody is has changed, and whoever stands here with that name has to know it.</summary>
        public void Changed(Resident r)
        {
            if (!(Around.Find(o => o.who.id == r.id) is ResidentAgent a)) return;
            a.mind = new Personality(a.who);
            a.actor.Bottle(a.mind.Is("drunk"));
            a.actor.sway = 0f;
        }

        /// <summary>They look different or are called something else: a new body, in the same spot.</summary>
        public void Redressed(Resident r)
        {
            if (!(Around.Find(o => o.who.id == r.id) is ResidentAgent a)) return;
            var old = a.actor;
            Embody(a);
            a.actor.ground = old.ground;
            Destroy(old.gameObject);
        }

        void Embody(ResidentAgent a)
        {
            var r = a.who;
            a.actor = PrologueActor.Cast(Speech.Name(r.look.callsign), r.look, catalog, transform);
            if (r.worn != null && r.worn.Exists(w => !string.IsNullOrEmpty(w))) Armoury.Dress(a.actor, r.look, catalog, r.worn);
            if (r is not Stranger { local: not null }) a.actor.Wield(Arms.For(r, a.mind, a.level));
            if (a.mind.Is("drunk")) a.actor.Bottle(true);
            Dressed?.Invoke(a);
        }

        /// <summary>Somewhere free close to the player, or in their own patch.</summary>
        void Land(ResidentAgent a)
        {
            for (int i = 0; i < 8; i++)
            {
                float round = Random.Range(0f, Mathf.PI * 2f);
                var out_ = new Vector2(Mathf.Cos(round), Mathf.Sin(round));
                a.at = Landing != null ? Landing() - Origin + out_ * (3.4f - i * 0.2f) : a.centre + out_ * (a.roam * Mathf.Sqrt(Random.value) * (1f - i * 0.1f));
                if (Open == null || Open(Stand(a.at))) break;
            }
        }

        void Choose(ResidentAgent a)
        {
            if (escort)
            {
                if ((a.at - Player).magnitude > Place(a) + 1.6f) { Go(a, ResidentAgent.Doing.Follow, 12f, null); return; }
                float whim = Random.value;
                Go(a, whim < 0.04f ? ResidentAgent.Doing.Cheer : whim < 0.10f ? ResidentAgent.Doing.Dance : ResidentAgent.Doing.Idle, Random.Range(1.2f, 3f), null);
                if (whim > 0.93f) Mutter(a);
                return;
            }
            if (Chore != null)
            {
                if (!(Chore(a) is (Vector2 stand, Vector2 spot) job)) { Go(a, ResidentAgent.Doing.Idle, 1.5f, null); return; }
                a.actor.Wield(Items.Picks[2]);
                var work = Go(a, ResidentAgent.Doing.Work, Job, job.stand - Origin);
                work.face = job.spot - Origin;
                work.run = (work.to.Value - a.at).magnitude > 5f;
                return;
            }
            if (Post?.Invoke(a) is float turn)
            {
                if ((a.at - a.centre).magnitude > 0.6f) { Go(a, ResidentAgent.Doing.Wander, 0.2f, a.centre); return; }
                Go(a, ResidentAgent.Doing.Idle, Random.Range(4f, 9f), null).face = a.at + new Vector2(Mathf.Sin(turn * Mathf.Deg2Rad), Mathf.Cos(turn * Mathf.Deg2Rad));
                return;
            }
            var mind = a.mind;
            if (mind.Is("chosen") && clock - a.signed > 150f && !Ring.HasValue && Idol?.Invoke() is Vector3 idol)
            {
                var there = new Vector2(idol.x, idol.z) - Origin;
                var back = a.at - there;
                if (back.magnitude < 20f)
                {
                    a.signed = clock;
                    var ask = Go(a, ResidentAgent.Doing.Greet, 5f, there + (back.sqrMagnitude > 0.01f ? back.normalized : Vector2.up) * 1.5f);
                    ask.kind = Autograph;
                    ask.face = there;
                    ask.run = true;
                    return;
                }
            }
            if (Parties(a)) { Rave(a, true); return; }
            if (storm != null && Turnt(a) && !scattered) { Outside(a, false); return; }
            if (mind.Is("turnt") && !scattered && Random.value < 0.3f || mind.Is("turnt") && scattered && Random.value < 0.15f) { Rave(a, false); return; }
            bool villain = a.who.alignment == Alignment.Villain, near = !Ring.HasValue && (a.at - Player).magnitude < 20f
                && Around.All(o => o.task == null || (o.task.doing != ResidentAgent.Doing.Visit && o.task.doing != ResidentAgent.Doing.Follow)); // one at a time
            var fire = a.who is Stranger ? null : Fire?.Invoke(Stand(a.centre));
            float friendly = mind.Is("shy") ? 0.35f : mind.Is("kind") || mind.Is("charming") || mind.Is("loyal") || mind.Is("homeless") || mind.Is("chosen") ? 1.7f : mind.Is("hoe") && Nature.Him ? 2.4f : mind.Is("drunk") ? 1.4f : 1f;
            bool easy = mind.Is("lazy") || mind.Is("calm") || mind.Is("laidback");
            var options = new (ResidentAgent.Doing doing, float weight)[]
            {
                (ResidentAgent.Doing.Wander, mind.Loves("exploring") || mind.Loves("flying") || mind.Is("police") ? 5.4f : 3f),
                (ResidentAgent.Doing.Idle, easy || mind.Is("drunk") || mind.Is("rich") ? 3.3f : 1.5f),
                (ResidentAgent.Doing.Mine, !digs || mind.Is("rich") || mind.Is("drunk") || mind.Is("politician") ? 0f : mind.Loves("mining") ? 4f : 1.6f),
                (ResidentAgent.Doing.Greet, 0.5f), (ResidentAgent.Doing.Cheer, 0.4f), (ResidentAgent.Doing.Dance, (mind.Loves("dancing") || mind.Is("drunk") ? 1.6f : 0.5f) * (scattered ? 0.35f : 1f)),
                (ResidentAgent.Doing.Visit, near ? friendly * (villain ? 1.6f : 1.2f) * (scattered ? 0.3f : 1f) : 0f),
                (ResidentAgent.Doing.Follow, near && !villain && !mind.Is("rude") ? friendly * (mind.Is("loyal") ? 2f : 1f) * (scattered ? 0.15f : 0.5f) : 0f),
                (ResidentAgent.Doing.Sit, fire == null ? 0f : easy || mind.Is("homeless") || mind.Is("kind") || mind.Is("charming") ? 9f : mind.Is("shy") ? 3f : 6f)
            };
            float r = Random.value * options.Sum(o => o.weight);
            var pick = options[0].doing;
            foreach (var (doing, weight) in options) { if ((r -= weight) <= 0f) { pick = doing; break; } }

            switch (pick)
            {
                case ResidentAgent.Doing.Wander:
                    Go(a, pick, Random.Range(0.5f, 2f), Spot(a, a.centre, a.roam)).run = Random.value < 0.18f;
                    if (Random.value < (Nature.Obsessed(mind) ? 0.7f : 0.35f)) Mutter(a);
                    break;
                case ResidentAgent.Doing.Mine:
                    Go(a, pick, Random.Range(5f, 9f), Spot(a, a.at, 7f));
                    if (Random.value < 0.4f && Quiet) Speak(a, speech.Say("mine", a.who, mind));
                    break;
                case ResidentAgent.Doing.Visit:
                    Go(a, pick, 4.5f, null);
                    break;
                case ResidentAgent.Doing.Sit:
                    ByTheFire(a, fire.Value.fire, fire.Value.seats);
                    break;
                case ResidentAgent.Doing.Follow:
                    Go(a, pick, Random.Range(12f, 20f), null);
                    Speak(a, speech.Say("follow", a.who, mind));
                    break;
                default:
                    Go(a, pick, pick == ResidentAgent.Doing.Idle ? Random.Range(2.5f, 6f) : pick == ResidentAgent.Doing.Dance ? 5f : 2.4f, null);
                    if (pick == ResidentAgent.Doing.Idle && Random.value < 0.25f) Mutter(a);
                    break;
            }
        }

        // ------------------------------------------------------------ whoever is turnt up

        /// <summary>What a task is called for somebody who wants the player to dance as well, and for a dance low in the knees.</summary>
        const string Host = "host", Low = "low";
        /// <summary>How far somebody goes for a rover to dance on, how long it takes to get up there, and the speed in metres a second at which they get off.</summary>
        const float Worth = 35f, Climb = 0.65f, TooFast = 17f;

        bool Parties(ResidentAgent a) => Party != null && a.roam < 3f && Party(Stand(a.centre));
        static bool Turnt(ResidentAgent a) => a.mind.Is("turnt");

        /// <summary>Everybody at a party dances. Whoever is turnt up does what nobody asked for as well, and needs no party for it.</summary>
        void Rave(ResidentAgent a, bool party)
        {
            if (storm != null && Turnt(a)) { Outside(a, false); return; }
            bool turnt = Turnt(a), crowded = Around.Exists(o => o.task?.kind == Host || o.task?.doing == ResidentAgent.Doing.Follow);
            var top = turnt ? Top(a) : null;
            var other = turnt && party ? Around.Where(o => o != a && o != Listener && o.Free && o.rover == null && o.sat <= 0f && !Fights(o) && (o.at - a.at).magnitude < 6f).OrderBy(_ => Random.value).FirstOrDefault() : null;
            var options = new (string what, float weight)[]
            {
                ("dance", 5f), ("cheer", 1.2f), ("rest", turnt ? 0.2f : 1.4f), ("trick", turnt ? 3.4f : 0f), (Low, turnt ? 1f : 0f), ("roof", top != null ? 3.6f : 0f),
                (Host, party && !crowded && !Ring.HasValue && (storm == null || Room?.Invoke(Stand(Player)) == true) && (a.at - Player).magnitude < 14f ? 1.2f : 0f), ("party", other != null ? 1.6f : 0f)
            };
            float r = Random.value * options.Sum(o => o.weight);
            string pick = "dance";
            foreach (var (what, weight) in options) if ((r -= weight) <= 0f) { pick = what; break; }
            // Back in, for whoever has been outside
            bool away = party && (a.at - a.centre).magnitude > a.roam + 1.5f;
            Vector2? to = party && (away || Random.value < 0.4f) ? Spot(a, a.centre, a.roam) : (Vector2?)null;
            switch (pick)
            {
                case "cheer": Go(a, ResidentAgent.Doing.Cheer, Random.Range(2f, 3.5f), to).run = away; break;
                case "rest": Go(a, ResidentAgent.Doing.Idle, Random.Range(2f, 4f), to).run = away; break;
                case "trick": Trick(a, to).run = away; break;
                case "roof": Onto(a, top); return;
                case Host: Go(a, ResidentAgent.Doing.Visit, 4.5f, null).kind = Host; return;
                case "party": if (!Stage(a, other, "party")) Go(a, ResidentAgent.Doing.Dance, 5f, to); return;
                default:
                    var dance = Go(a, ResidentAgent.Doing.Dance, Random.Range(6f, 11f), to);
                    dance.run = away;
                    if (pick == Low) dance.kind = Low;
                    break;
            }
            if (turnt && Random.value < 0.4f && Around.Count(o => o.saying != null) < 2) Speak(a, speech.Own("rave", a.who, a.mind));
        }

        // ------------------------------------------------------------ and in a storm

        string storm;
        float missedAt = -99f;

        /// <summary>A storm is their favourite song. They drop what they are doing and run out into it, one after the other; everybody else stays where they are.</summary>
        void Brews()
        {
            string now = Storm?.Invoke();
            if (now == storm) return;
            bool begins = storm == null;
            storm = now;
            foreach (var a in Around) a.storms = storm == null ? 0f : begins && Turnt(a) && !scattered ? clock + Random.Range(0.3f, 3f) : a.storms;
        }

        /// <summary>Out there: on top of a rover if one is free, and round it if not.</summary>
        void Outside(ResidentAgent a, bool first)
        {
            if (Top(a) is Rover top && (first || Random.value < 0.75f)) Onto(a, top);
            else
            {
                Vector2? to = first || Random.value < 0.5f || Room?.Invoke(Stand(a.at)) == true ? Yard(a) : null;
                float what = Random.value;
                var task = what < 0.35f ? Trick(a, to) : what < 0.5f ? Go(a, ResidentAgent.Doing.Cheer, Random.Range(2f, 3.5f), to) : Go(a, ResidentAgent.Doing.Dance, Random.Range(6f, 11f), to);
                if (what > 0.65f) task.kind = Low;
                task.run = true;
            }
            if (first || Random.value < 0.4f && Around.Count(o => o.saying != null) < 2) Speak(a, speech.Own(storm, a.who, a.mind));
        }

        /// <summary>A spot under the open sky: round the nearest rover, or else before the house.</summary>
        Vector2? Yard(ResidentAgent a)
        {
            var rover = Rover?.Invoke(Stand(a.at), Worth);
            bool round = rover != null && !rover.Driven;
            var middle = round ? Flat(rover.at) - Origin : a.centre;
            for (int i = 0; i < 16; i++)
            {
                float angle = Random.Range(0f, Mathf.PI * 2f);
                var p = middle + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (round ? Random.Range(3.2f, 5.5f) : Random.Range(6f, 11f));
                var at = Stand(p);
                if (Room?.Invoke(at) == true || (p - Player).magnitude < 1.2f || Around.Exists(o => o != a && ((o.at - p).magnitude < 1.3f || o.task?.to is Vector2 q && (q - p).magnitude < 1.3f))) continue;
                if (Solid == null || (Flat(Solid(at)) - Flat(at)).magnitude < 0.3f) return p;
            }
            return null;
        }

        /// <summary>Something fell out of the sky right beside them. In the scene.</summary>
        public void Missed(Vector3 at)
        {
            if (clock - missedAt < 7f) return;
            var near = Around.Where(a => Turnt(a) && a.saying == null && a != Listener && (Flat(a.actor.ground) - Flat(at)).magnitude < 9f && Room?.Invoke(a.actor.ground) != true).OrderBy(a => (a.actor.ground - at).sqrMagnitude).FirstOrDefault();
            if (near == null) return;
            missedAt = clock;
            Speak(near, speech.Own("missed", near.who, near.mind));
        }

        ResidentAgent.Task Trick(ResidentAgent a, Vector2? to)
        {
            int which = Random.Range(0, 3);
            var task = Go(a, ResidentAgent.Doing.Trick, which == 0 ? 1.3f : which == 1 ? 3.7f : 3.1f, to);
            task.trick = which;
            return task;
        }

        /// <summary>A rover near by that stands still and has nobody on it yet.</summary>
        Rover Top(ResidentAgent a)
        {
            var found = a.actor.Rigged ? Rover?.Invoke(Stand(a.at), Worth) : null;
            return found == null || found.Driven || Side(found, a) == null || Taken(Around, found) || Others != null && Taken(Others.Around, found) ? null : found;
            bool Taken(List<ResidentAgent> people, Rover r) => people.Exists(o => o != a && (o.rover == r || o.task?.rover == r));
        }
        /// <summary>The side of it on which somebody can stand, the nearer one first.</summary>
        float? Side(Rover rover, ResidentAgent a)
        {
            foreach (float side in new[] { -1f, 1f }.OrderBy(s => (Flat(rover.Beside(s)) - Origin - a.at).sqrMagnitude))
            {
                var p = rover.Beside(side);
                if (Solid == null || (Flat(Solid(Stand(Flat(p) - Origin))) - Flat(p)).magnitude < 0.3f) return side;
            }
            return null;
        }
        static Vector2 Flat(Vector3 p) => new Vector2(p.x, p.z);

        void Onto(ResidentAgent a, Rover rover)
        {
            float side = Side(rover, a) ?? 1f;
            var task = Go(a, ResidentAgent.Doing.Roof, storm != null ? Random.Range(22f, 38f) : Random.Range(13f, 22f), Flat(rover.Beside(side)) - Origin);
            task.rover = rover;
            task.side = side;
            task.run = true;
        }

        /// <summary>What they can do, for the player who has asked to see it.</summary>
        public void Shows(ResidentAgent a)
        {
            Part(a);
            if (Top(a) is Rover rover) Onto(a, rover); else Trick(a, null);
        }

        /// <summary>They have got to where they wanted to be.</summary>
        void Begins(ResidentAgent a, ResidentAgent.Task task)
        {
            if (task.doing == ResidentAgent.Doing.Trick && !a.actor.Trick(task.trick)) task.doing = ResidentAgent.Doing.Cheer;
            if (task.doing == ResidentAgent.Doing.Roof) Speak(a, speech.Own(storm != null && Random.value < 0.6f ? storm : "roof", a.who, a.mind));
        }

        /// <summary>On top of a rover, or on the way up or down. They get down beside it, wherever it is by then.</summary>
        bool OnTop(ResidentAgent a, float dt)
        {
            bool stays = a.task?.doing == ResidentAgent.Doing.Roof && a.task.waited > 0f && a.task.rover != null && a.sat <= 0f;
            if (stays) { a.rover = a.task.rover; a.side = a.task.side; }
            var body = a.actor;
            if (a.rover == null)
            {
                // It was taken away from under them
                if (a.up > 0f) { a.up = 0f; body.airborne = false; }
                return false;
            }
            a.up = Mathf.MoveTowards(a.up, stays ? 1f : 0f, dt / Climb);
            var beside = a.rover.Beside(a.side);
            var down = Flat(Solid != null ? Solid(beside) : beside) - Origin;
            a.at = (down - a.at).magnitude < 1.5f && !a.rover.Driven ? Vector2.MoveTowards(a.at, down, dt * 2.5f) : down;
            float way = Mathf.SmoothStep(0f, 1f, a.up);
            body.ground = Vector3.Lerp(Stand(a.at), a.rover.Roof, way) + new Vector3(0f, 2.2f * a.up * (1f - a.up), 0f);
            body.airborne = a.up > 0.02f && a.up < 0.98f;
            // Up there they turn round, so that everybody gets to see it
            a.yaw = a.up < 1f ? Mathf.MoveTowardsAngle(a.yaw, a.rover.heading + (stays ? -90f * a.side : 90f * a.side), 300f * dt) : a.yaw + 24f * dt;
            body.yaw = a.yaw;
            body.Pose(dt);
            if (a.up <= 0f) { a.rover = null; body.airborne = false; body.ground = Stand(a.at); }
            return true;
        }

        /// <summary>A rover settles anew when the scene is laid out again, and whoever stands on it goes along.</summary>
        void Ride()
        {
            foreach (var a in Around)
            {
                if (a.rover == null || a.up < 1f) continue;
                var off = a.rover.Roof - a.actor.ground;
                a.actor.ground += off;
                a.actor.transform.position += off;
            }
        }

        /// <summary>To a free seat by the fire, or to a free spot round it when all are taken.</summary>
        void ByTheFire(ResidentAgent a, Vector3 fire, List<(Vector3 at, float yaw)> seats)
        {
            var middle = new Vector2(fire.x, fire.z) - Origin;
            bool Taken(Vector2 p, float room) => (Player - p).magnitude < room || Around.Exists(o => o != a && ((o.at - p).magnitude < room || o.task?.seat is (Vector3 q, _) && (new Vector2(q.x, q.z) - Origin - p).magnitude < room || o.task?.doing == ResidentAgent.Doing.Sit && (o.task.to.Value - p).magnitude < room));
            (Vector3 at, float yaw)? best = null;
            float nearest = float.PositiveInfinity;
            foreach (var seat in seats)
            {
                var p = new Vector2(seat.at.x, seat.at.z) - Origin;
                float d = (p - a.at).magnitude;
                if (d < nearest && !Taken(p, 0.45f)) { nearest = d; best = seat; }
            }
            Vector2 to = middle;
            if (best is (Vector3 at, float yaw))
            {
                // They stop in front of it and sit down from there.
                float r = yaw * Mathf.Deg2Rad;
                to = new Vector2(at.x, at.z) - Origin + new Vector2(Mathf.Sin(r), Mathf.Cos(r)) * 0.72f;
            }
            else
            {
                float start = Random.Range(0f, Mathf.PI * 2f);
                for (int i = 0; i < 9; i++)
                {
                    float r = start + i * 0.7f;
                    to = middle + new Vector2(Mathf.Cos(r), Mathf.Sin(r)) * 1.9f;
                    if (!Taken(to, 0.9f)) break;
                }
            }
            var task = Go(a, ResidentAgent.Doing.Sit, best != null ? Random.Range(35f, 80f) : Random.Range(12f, 25f), to);
            task.seat = best;
            task.face = middle;
            // Somebody who has come for company says something, and whoever sits there already answers.
            var other = Around.Find(o => o != a && o.sat > 0.9f);
            if (other == null || !Quiet || Random.value > 0.5f) return;
            var (first, second) = speech.Exchanged("chat", a.who, a.mind, other.who, other.mind);
            replies.Add((clock + 4f, a, first));
            replies.Add((clock + 7f, other, second));
        }

        /// <summary>They are on their seat, or on the way down to it.</summary>
        static bool Sits(ResidentAgent a) => a.task?.doing == ResidentAgent.Doing.Sit && a.task.seat != null && a.task.waited > 0f;

        ResidentAgent.Task Go(ResidentAgent a, ResidentAgent.Doing doing, float length, Vector2? to) =>
            a.task = new ResidentAgent.Task { doing = doing, length = length, to = to };

        void Socialise()
        {
            // Those in front of their own houses only meet whoever is close by.
            var free = Around.Where(a => a.Free && a.roam >= 6f).OrderBy(_ => Random.value).ToList();
            if (free.Count >= 3 && Random.value < 0.18f)
            {
                var middle = free[0].at;
                Speak(free[0], speech.About("gather", free[0].who, free[0].mind));
                for (int i = 0; i < free.Count; i++)
                {
                    float angle = i * Mathf.PI * 2f / free.Count;
                    var task = Go(free[i], Random.value < 0.5f ? ResidentAgent.Doing.Dance : ResidentAgent.Doing.Cheer, 6f, middle + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * 1.7f);
                    task.run = (task.to.Value - free[i].at).magnitude > 8f;
                }
                return;
            }
            // What somebody is comes before what they might like to do. It can be with somebody of the other crowd as well.
            if (Random.value < 0.75f && Plot(free)) return;
            foreach (var a in free)
                foreach (var b in free)
                {
                    if (a == b || !a.Free || !b.Free || (a.at - b.at).magnitude > 18f || Random.value > 0.5f) continue;
                    Pair(a, b);
                    return;
                }
        }

        // ------------------------------------------------------------ what comes of what they are

        /// <summary>What a task is called that takes somebody to their idol, and how far apart two of them may be for a scene.</summary>
        const string Autograph = "autograph";
        const float Earshot = 18f;

        /// <summary>Where somebody of any crowd is, as this one counts.</summary>
        Vector2 Seen(ResidentAgent o) => o.crowd == this || o.crowd == null ? o.at : o.at + o.crowd.Origin - Origin;
        /// <summary>People behind a counter, and those with a part in the story, are left out of it.</summary>
        static bool Loose(ResidentAgent a) => a.Free && a.sat <= 0f && a.rover == null && a.roam >= 5f && a.who is not Stranger { local: not null } && a.crowd != null && !a.crowd.escort && a.crowd.Chore == null && a.crowd.Listener != a && a.crowd.Post?.Invoke(a) == null;

        bool Plot(List<ResidentAgent> free)
        {
            var near = free.Concat(Others != null && Others.isActiveAndEnabled && !Others.Ring.HasValue ? Others.Around.Where(o => o.Free && o.roam >= 5f) : Enumerable.Empty<ResidentAgent>()).Where(Loose).ToList();
            var options = new List<(ResidentAgent a, ResidentAgent b, string scene, float want)>();
            foreach (var a in near)
                foreach (var b in near)
                {
                    // One of the two is from here. Two of the others are their own business
                    if (a == b || a.mind.natures.Length == 0 || a.crowd != this && b.crowd != this || (Seen(a) - Seen(b)).magnitude > Earshot) continue;
                    foreach (var (scene, want) in Nature.Between(a.who, a.mind, b.who, b.mind)) if (Nature.Plays(scene))
                    {
                        // Somebody new comes first
                        bool again = a.fell.Contains(b.who.id);
                        options.Add((a, b, again && scene == "swoon" ? "again" : scene, want * (scene is "swoon" or "spurned" && !again ? 3f : 1f)));
                    }
                }
            if (options.Count == 0) return false;
            float r = Random.value * options.Sum(o => o.want);
            foreach (var o in options) if ((r -= o.want) <= 0f) return Stage(o.a, o.b, o.scene);
            return false;
        }

        /// <summary>The two of them walk up to each other, and the first of them begins.</summary>
        bool Stage(ResidentAgent a, ResidentAgent b, string scene)
        {
            if (!(speech.Scene(scene, a.who, a.mind, b.who, b.mind) is (string first, string second))) return false;
            bool blows = Nature.Blows(scene);
            if (scene is "swoon" or "spurned") a.fell.Add(b.who.id);
            Vector2 from = Seen(a), to = Seen(b), way = (to - from).sqrMagnitude > 0.01f ? (to - from).normalized : Vector2.up;
            // Whoever wants something goes to the other. Those who fight meet in the middle
            var middle = blows ? (from + to) * 0.5f : to;
            float gap = blows ? Apart(a, b) : 0.65f;
            void Join(ResidentAgent me, ResidentAgent other, Vector2 at)
            {
                var spot = at + Origin - me.crowd.Origin;
                var task = me.crowd.Go(me, ResidentAgent.Doing.Together, blows ? 7.5f : 5.5f, spot);
                task.with = other;
                task.kind = scene;
                task.run = scene is "crime" or "arrest" or "fight";
            }
            Join(a, b, blows ? middle - way * gap : middle - way * gap * 2f);
            Join(b, a, blows ? middle + way * gap : middle);
            float walk = Mathf.Min((to - from).magnitude / (Nature.Blows(scene) ? RunSpeed * 2f : a.task.run ? RunSpeed : WalkSpeed), 9f);
            Later(a, Mathf.Max(0.1f, walk - 1f), first);
            Later(b, Mathf.Max(0.1f, walk - 1f) + Random.Range(2.2f, 3f), second);
            return true;
        }
        /// <summary>Half the way between two who fight. Fists are shorter than blades.</summary>
        static float Apart(ResidentAgent a, ResidentAgent b) => a.actor.Grip == Grip.None && b.actor.Grip == Grip.None ? 0.58f : 0.80f;
        static void Later(ResidentAgent a, float after, string text) => a.crowd.replies.Add((a.crowd.clock + after, a, text));

        /// <summary>A scene is over, and something may come of it.</summary>
        void Aftermath(ResidentAgent a, ResidentAgent b, string scene)
        {
            // Whoever was there first is the first to go, and that can be either of them
            if (scene == "crime" && !a.mind.Is("hood") || scene is "swoon" or "again" or "home" && !a.mind.Is("hoe")) (a, b) = (b, a);
            if (scene is "swoon" or "again") TakesHome(a, b);
            else if (scene == "home") { if ((Seen(a) - Seen(b)).magnitude < 5f && a.Free && b.Free) Stage(a, b, "doorstep"); }
            else if (scene == "party") { if (a.Free && b.Free) foreach (var o in new[] { a, b }) o.crowd.Go(o, ResidentAgent.Doing.Dance, Random.Range(5f, 8f), null); }
            else if (scene == "crime")
            {
                // An officer who was near enough has seen it
                var law = Around.Concat(Others != null ? Others.Around : Enumerable.Empty<ResidentAgent>()).Where(o => o != a && o != b && o.mind.Is("police") && Loose(o) && (Seen(o) - Seen(a)).magnitude < 30f).OrderBy(o => (Seen(o) - Seen(a)).sqrMagnitude).FirstOrDefault();
                if (!Loose(a)) return;
                if (law == null || !Stage(law, a, "arrest")) a.crowd.Flee(a);
            }
            else if (scene is "arrest" or "cops")
            {
                var thief = a.mind.Is("hood") ? a : b;
                var law = thief == a ? b : a;
                if (!Loose(thief)) return;
                if (Random.value < 0.4f && Loose(law)) Stage(thief, law, "fight"); else thief.crowd.Flee(thief);
            }
        }
        /// <summary>To her door, side by side. Where she has none near by they go for a walk.</summary>
        void TakesHome(ResidentAgent her, ResidentAgent him)
        {
            if (!Loose(her) || !Loose(him)) return;
            Vector2 from = Seen(her) + Origin;
            bool near = her.crowd.Door?.Invoke(her) is Vector2 d && (d - from).magnitude < Walkable;
            var door = near ? her.crowd.Door(her).Value : her.crowd.Spot(her, her.centre, her.roam) + her.crowd.Origin;
            var way = door - from;
            var side = (way.sqrMagnitude > 0.01f ? new Vector2(-way.y, way.x).normalized : Vector2.right) * 0.55f;
            foreach (var (me, other, at) in new[] { (her, him, door + side), (him, her, door - side) })
            {
                var task = me.crowd.Go(me, ResidentAgent.Doing.Together, 2.5f, at - me.crowd.Origin);
                task.with = other;
                task.kind = near ? "home" : "walk";
                task.run = way.magnitude > 20f;
            }
        }
        void Flee(ResidentAgent a) => Go(a, ResidentAgent.Doing.Wander, 2f, Spot(a, a.centre, a.roam)).run = true;

        void Pair(ResidentAgent a, ResidentAgent b)
        {
            bool villains = a.who.alignment == Alignment.Villain || b.who.alignment == Alignment.Villain;
            bool rivals = villains && (a.who.alignment == Alignment.Hero || b.who.alignment == Alignment.Hero);
            var options = new[] { ("chat", 2.5f), ("spar", rivals ? 2.5f : villains ? 1.5f : 0.8f), ("dance", rivals ? 0.2f : 1.2f), ("race", 1f), ("walk", rivals ? 0f : 1.2f), ("argue", rivals ? 3f : 0f) };
            float r = Random.value * options.Sum(o => o.Item2);
            string kind = "chat";
            foreach (var (name, weight) in options) { if ((r -= weight) <= 0f) { kind = name; break; } }

            var middle = Inside(a, (a.at + b.at) * 0.5f);
            var apart = (b.at - a.at).normalized * (kind == "spar" ? Apart(a, b) : 0.65f);
            var goal = Spot(a, a.centre, a.roam);
            ResidentAgent.Task Join(ResidentAgent me, ResidentAgent other, Vector2 to)
            {
                var task = Go(me, ResidentAgent.Doing.Together, kind == "dance" || kind == "spar" ? 6.5f : kind == "race" || kind == "walk" ? 1.5f : 5f, to);
                task.with = other;
                task.kind = kind;
                task.run = kind == "race";
                return task;
            }
            Join(a, b, kind == "race" || kind == "walk" ? goal : middle - apart);
            Join(b, a, kind == "race" || kind == "walk" ? goal + Vector2.right * 1.1f : middle + apart);

            var (first, second) = speech.Exchanged(kind, a.who, a.mind, b.who, b.mind);
            Speak(a, first);
            replies.Add((clock + Random.Range(1.8f, 2.8f), b, second));
        }

        /// <summary>Ends whatever two of them were doing. After a spar or a race somebody has the last word.</summary>
        void Part(ResidentAgent a, bool finished = false)
        {
            var other = a.task?.with;
            if (other == null) return;
            string kind = a.task.kind;
            a.task = null;
            if (other.task?.with == a) other.task = null;
            replies.RemoveAll(r => r.who == a || r.who == other);
            if (other.crowd != this && other.crowd != null) other.crowd.replies.RemoveAll(r => r.who == other);
            if (!finished) return;
            if (kind == "fight" && speech.Scene("fightEnd", a.who, a.mind, other.who, other.mind) is (string last, string answer)) { Speak(a, last); Later(other, 1.8f, answer); return; }
            if (kind == "home" || Nature.Plays(kind)) { Aftermath(a, other, kind); return; }
            if (kind != "spar" && kind != "race") return;
            var (first, second) = speech.Exchanged(kind + "End", a.who, a.mind, other.who, other.mind);
            Speak(a, first);
            replies.Add((clock + 1.8f, other, second));
        }

        /// <summary>Thinking aloud waits until nobody else is talking.</summary>
        void Mutter(ResidentAgent a) { if (Quiet) Speak(a, Loyalists.Muse(a.who) ?? speech.Muse(a.who, a.mind)); }
        bool Quiet => Around.All(a => a.saying == null);

        public void Say(ResidentAgent a, string text) => Speak(a, text);

        void Speak(ResidentAgent a, string text)
        {
            if (string.IsNullOrEmpty(text) || Around.Any(o => o.saying == text)) return;
            a.saying = text;
            a.sayingFor = Mathf.Clamp(2.2f + text.Length * 0.055f, 3.5f, 8f);
            a.actor.Body.Speak(null, text, text.Length * 0.055f);
            Said?.Invoke(a, text);
        }

        // ------------------------------------------------------------ every frame

        public void Tick(float dt, DateTime now)
        {
            clock += dt;
            if (clock >= nextLook) { nextLook = clock + 2f; ComeAndGo(now); }
            if (clock >= nextSocial && !Ring.HasValue && !escort) { nextSocial = clock + Random.Range(6f, 11f); Socialise(); }
            for (int i = replies.Count - 1; i >= 0; i--)
                if (clock >= replies[i].at)
                {
                    var (_, who, text) = replies[i];
                    replies.RemoveAt(i);
                    if (Around.Contains(who) && who != Listener) Speak(who, text);
                }

            Brews();
            for (int i = Around.Count - 1; i >= 0; i--)
            {
                var a = Around[i];
                if (a.sayingFor > 0f && (a.sayingFor -= dt) <= 0f) a.saying = null;
                if (Led != null && a != Listener && !Fights(a) && a.task?.doing != ResidentAgent.Doing.Leave && Led(a, dt)) { Part(a); a.task = null; Ready(a.actor, dt); continue; }
                if (escort) KeepUp(a);
                if (a.storms > 0f && clock >= a.storms && (a.Free || a.task.doing == ResidentAgent.Doing.Trick && a.task.waited == 0f) && a.sat <= 0f && !a.actor.Tricks && a != Listener && !Ring.HasValue && !Homeward(a)) { a.storms = 0f; Outside(a, true); }
                if (a.task == null) { if (Ring.HasValue) Go(a, ResidentAgent.Doing.Idle, 4f, null); else Choose(a); }
                if (Act(a, dt)) continue;
                Around.RemoveAt(i);
                Destroy(a.actor.gameObject);
            }
            if (Ring.HasValue) MakeRoom();
            KeepApart();
            foreach (var a in Around)
            {
                if (OnTop(a, dt)) continue;
                var stand = Stand(a.at);
                bool sits = Sits(a);
                if (sits) a.chair = a.task.seat.Value;
                if (sits || a.sat > 0f)
                {
                    a.sat = Mathf.MoveTowards(a.sat, sits ? 1f : 0f, dt / 0.55f);
                    float down = Mathf.SmoothStep(0f, 1f, a.sat);
                    a.actor.seated = down;
                    if (sits) a.yaw = Mathf.MoveTowardsAngle(a.yaw, a.chair.yaw, 260f * dt);
                    a.actor.ground = Vector3.Lerp(stand, a.chair.at - new Vector3(0f, Explorer.SeatHigh, 0f), down);
                    a.actor.yaw = a.yaw;
                    a.actor.Pose(dt);
                    continue;
                }
                a.actor.ground = new Vector3(stand.x, Mathf.Lerp(a.actor.ground.y, stand.y, Mathf.Min(1f, dt * 14f)), stand.z);
                a.actor.yaw = a.yaw;
                a.actor.Pose(dt);
            }
        }

        /// <summary>False once they have left.</summary>
        bool Act(ResidentAgent a, float dt)
        {
            var task = a.task;
            task.time += dt;
            if (task.doing == ResidentAgent.Doing.Bout) return true;
            Vector2? to = task.to;
            // Somebody may stand where they want to get up. An arm's length is near enough for that
            float stop = task.doing == ResidentAgent.Doing.Roof ? 1.1f : 0.35f;
            bool toPlayer = task.doing == ResidentAgent.Doing.Visit || task.doing == ResidentAgent.Doing.Follow;
            if (toPlayer) { to = Player; stop = escort ? Place(a) : task.doing == ResidentAgent.Doing.Visit ? 2.1f : 2.8f; }

            // Walls grow in their way while they build, so whoever does not get through beams over.
            if (task.doing == ResidentAgent.Doing.Work && task.time > Patience && task.waited == 0f && (to.Value - a.at).magnitude > 0.6f)
            {
                Beamed?.Invoke(a, false);
                a.at = to.Value;
                a.pace = 0f;
                a.actor.ground = Stand(a.at);
                Beamed?.Invoke(a, true);
            }

            float left = to.HasValue ? (to.Value - a.at).magnitude : 0f;
            // Once there, they only set off again if the player has really moved on.
            bool going = left > (a.pace > 0.1f ? stop : stop + 0.6f);
            // Somebody else stands right there, and keeps standing there: here will do
            if (going && left < 1.3f && (task.doing is ResidentAgent.Doing.Dance or ResidentAgent.Doing.Cheer or ResidentAgent.Doing.Idle or ResidentAgent.Doing.Trick) && task.with == null && (task.crowded += dt) > 1.2f) { task.to = null; going = false; }
            bool leads = task.kind == "lead";
            float behind = leads ? (a.at - Player).magnitude : 0f;
            if (behind > GivenUp) { a.task = null; return true; }
            bool waits = behind > Ahead;
            if (waits) going = false;
            // Up there the rover takes them along, for as long as it is not too fast
            bool onTop = task.doing == ResidentAgent.Doing.Roof, rides = false;
            if (onTop)
            {
                if (task.rover == null || task.waited == 0f && task.rover.Driven || Mathf.Abs(task.rover.speed) > TooFast) { Go(a, ResidentAgent.Doing.Cheer, 1.6f, null); return true; }
                rides = task.rover.Driven;
                if (task.waited > 0f) going = false;
            }
            bool run = task.run || (toPlayer && left > 8f) || leads && left > 10f;
            bool drunk = a.mind.Is("drunk");
            float speed = going ? (drunk ? WalkSpeed * (run ? 0.95f : 0.55f) : run ? RunSpeed : a.mind.Is("lazy") || a.mind.Is("laidback") ? WalkSpeed * 0.8f : WalkSpeed) : 0f;
            // An escort is as fast as the player, and a little faster while it has some way to make up.
            if (escort && going && task.doing == ResidentAgent.Doing.Follow) speed = Mathf.Clamp(Mathf.Max(hurry, left > stop + 2.5f ? RunSpeed : WalkSpeed) * (left > stop + 1.5f ? 1.3f : 1f), WalkSpeed, Swiftest);
            // Nobody walks off before they have got up.
            if (a.sat > 0f || a.rover != null || a.actor.Felled || a.actor.Tricks) speed = a.pace = 0f;
            a.pace = Mathf.MoveTowards(a.pace, speed, dt * (escort ? 14f : 5f));

            if (going)
            {
                var way = (to.Value - a.at) / left;
                if (toPlayer && Way != null)
                {
                    var next = Way(Stand(a.at), Stand(to.Value));
                    var leg = new Vector2(next.x, next.z) - Origin - a.at;
                    if (leg.sqrMagnitude > 0.0025f) way = leg.normalized;
                }
                if (Route != null && !toPlayer && (a.who is not Stranger || a.roam < 3f))
                {
                    if (task.time >= task.legAt) { task.legAt = task.time + 0.35f; var next = Route(Stand(a.at), Stand(to.Value)); task.leg = new Vector2(next.x, next.z) - Origin; }
                    var leg = task.leg - a.at;
                    if (leg.sqrMagnitude > 0.01f) way = leg.normalized;
                }
                // The ground does not hold still for them
                if (drunk && !escort && left > 1.2f) { float weave = Mathf.Sin(clock * 1.15f + Residents.Hash(a.who.id) * 6f) * 32f * Mathf.Deg2Rad; way = new Vector2(way.x * Mathf.Cos(weave) - way.y * Mathf.Sin(weave), way.x * Mathf.Sin(weave) + way.y * Mathf.Cos(weave)); }
                Face(a, way, dt, 220f);
                var was = a.at;
                float step = Mathf.Min(left, a.pace * dt);
                a.at += way * step;
                if (Solid != null)
                {
                    var clear = Solid(Stand(a.at));
                    a.at = new Vector2(clear.x, clear.z) - Origin;
                    // Right in front of it, and it is in their way itself: near enough
                    if (!toPlayer && left < stop + 0.6f && Vector2.Dot(a.at - was, way) < step * 0.3f) a.pace = 0f;
                }
            }
            else
            {
                if (task.waited == 0f && task.doing == ResidentAgent.Doing.Visit) Speak(a, (task.kind == Host ? speech.Own("host", a.who, a.mind) : null) ?? speech.Say("toPlayer", a.who, a.mind));
                if (task.waited == 0f && task.kind == Autograph) { Speak(a, speech.Own("autograph", a.who, a.mind)); Asked?.Invoke(a); }
                if (task.waited == 0f && leads && !waits) Speak(a, speech.Own("home", a.who, a.mind));
                if (task.waited == 0f) Begins(a, task);
                if (!waits && !(rides && task.waited > 2f)) task.waited += dt;
                if (toPlayer || leads || task.doing == ResidentAgent.Doing.Listen || task.doing == ResidentAgent.Doing.Greet && task.face == null) Face(a, Player - a.at, dt, 240f);
                else if (Ring.HasValue && task.doing == ResidentAgent.Doing.Idle) Face(a, Ring.Value - Origin - a.at, dt, 160f);
                else if (task.with != null) Face(a, Seen(task.with) - a.at, dt, 240f);
                else if (task.face.HasValue && !Sits(a)) Face(a, task.face.Value - a.at, dt, 300f);
                if (task.doing == ResidentAgent.Doing.Sit && a.sayingFor <= 0f && Random.value < dt / 14f) Mutter(a);
            }
            Gesture(a, going, dt);

            bool gone = task.doing == ResidentAgent.Doing.Leave && (!going && (Beamed == null || task.waited > Wave) || task.time > LongGone && (a.at - Player).magnitude > OutOfReach);
            float spent = task.doing == ResidentAgent.Doing.Follow ? task.time : task.waited;
            if (gone) { Beamed?.Invoke(a, false); return false; }
            if (spent > task.length || (task.time > (leads ? 240f : task.kind == "home" ? 90f : 45f) && task.doing != ResidentAgent.Doing.Listen && task.doing != ResidentAgent.Doing.Leave && !(task.doing == ResidentAgent.Doing.Sit && task.waited > 0f) && !rides))
            {
                if (task.with != null) Part(a, true);
                else a.task = null;
                if (task.doing == ResidentAgent.Doing.Work) Worked?.Invoke(a);
            }
            return true;
        }

        /// <summary>Whatever they were doing with their hands, they stop it.</summary>
        static void Ready(PrologueActor body, float dt)
        {
            void Ease(ref float value, float rate) => value = Mathf.MoveTowards(value, 0f, dt * rate);
            Ease(ref body.kneel, 4f); Ease(ref body.greet, 5f); Ease(ref body.cheer, 5f); Ease(ref body.dance, 5f); Ease(ref body.twerk, 5f); Ease(ref body.lunge, 7f);
            Ease(ref body.headPitch, 60f); Ease(ref body.headYaw, 60f);
            body.guarding = false;
        }

        void Gesture(ResidentAgent a, bool going, float dt)
        {
            var body = a.actor;
            var doing = a.task.doing;
            string kind = a.task.kind;
            bool there = !going;
            void Ease(ref float value, float target, float rate) => value = Mathf.MoveTowards(value, target, dt * rate);
            body.pace = a.pace;
            // Whoever has a pickaxe uses it; the others dig with their hands.
            bool mines = there && doing == ResidentAgent.Doing.Mine, picks = mines && body.Grip == Grip.Pick;
            if (picks && !body.Attacking && Mathf.Repeat(a.task.waited, 1.15f) < dt) body.Attack();
            bool works = there && doing == ResidentAgent.Doing.Work;
            if (works && !body.Attacking && Mathf.Repeat(a.task.waited, 1.1f) < dt) body.Attack();
            if (works && body.Struck) Hammered?.Invoke(a);
            Ease(ref body.kneel, mines && !picks ? 1f : 0f, 1.8f);
            Ease(ref body.greet, there && (doing == ResidentAgent.Doing.Greet || doing == ResidentAgent.Doing.Leave && Beamed != null || (doing == ResidentAgent.Doing.Visit && a.task.waited < 1.6f)) ? 1f : 0f, 3.4f);
            Ease(ref body.cheer, there && (doing == ResidentAgent.Doing.Cheer || (kind == "race" && a.task.waited > 0f)) ? 1f : 0f, 3.4f);
            bool low = there && !body.Tricks && (kind == Low || doing == ResidentAgent.Doing.Roof && a.up >= 1f);
            Ease(ref body.twerk, low ? 1f : 0f, 2.6f);
            Ease(ref body.dance, there && !low && (doing == ResidentAgent.Doing.Dance || kind == "dance") ? 1f : 0f, 2.6f);
            bool blows = there && a.task.with != null && Nature.Blows(kind);
            float spar = blows && (Seen(a.task.with) - a.at).magnitude < 3f ? Mathf.Max(0f, Mathf.Sin(a.task.waited * (kind == "fight" ? 5.4f : 4.4f) + (a.at.x > Seen(a.task.with).x ? Mathf.PI : 0f))) : 0f;
            // Whoever is not striking keeps their guard up.
            body.guarding = blows && spar <= 0f && (kind == "spar" || Mathf.Repeat(a.task.waited, 3.1f) < 1.2f);
            if (body.Rigged)
            {
                // With bare hands they go at it, each in their own way; at work and with a weapon they do as before
                bool bare = blows && body.Grip == Grip.None;
                if (!body.Attacking || bare) body.style = bare ? Style.Of(a.who, a.mind) : Style.Plain;
                body.poised = bare;
                if (spar > (bare ? 0.45f : 0.9f) && !body.Shaken) { if (bare && !body.Attacking && Random.value < 0.12f) body.Seizes(); else body.Attack(); }
                // In earnest, a blow that lands is felt
                if (kind == "fight" && blows && body.Struck && a.task.with.task?.with == a && a.task.with.actor is PrologueActor hit && hit != null && (!hit.guarding || body.Technique is Technique { grabs: true }))
                {
                    if (body.Technique is Technique { grabs: true } or Technique { fells: true } && !hit.Felled) hit.Toss(body.Technique.over);
                    else hit.Flinch(body.Technique != null ? body.Slant : Random.value < 0.5f ? 1f : -1f, 0.4f);
                }
                // Among friends they are caught, or at least put down gently
                else if (bare && body.Struck && a.task.with.task?.with == a && a.task.with.actor is PrologueActor friend && friend != null) { if (body.Technique is Technique { grabs: true } && !friend.Felled) friend.Toss(body.Technique.over); else friend.Jar(0.6f); }
            }
            else Ease(ref body.lunge, spar, 7f);
            float lean = blows ? 7f : a.pace > 2f ? 11f : body.kneel * 16f + (a.mind.Is("homeless") || a.mind.Is("addict") ? 9f : a.mind.Is("shy") || a.mind.Is("drunk") ? 5f : a.mind.Is("proud") || a.mind.Is("rich") || a.mind.Is("police") || a.mind.Is("politician") ? -3f : 2f);
            Ease(ref body.hunch, lean, 30f);
            bool speaking = a.sayingFor > 0f && there;
            if (a.mind.Is("drunk")) body.sway = Mathf.Sin(clock * 1.9f + Residents.Hash(a.who.id) * 6f) * (going ? 7f : 4.5f) + Mathf.Sin(clock * 0.8f) * 2f;
            Ease(ref body.headPitch, body.kneel * 14f + (speaking ? Mathf.Sin(clock * 6f) * 4f : 0f), 40f);
            Ease(ref body.headYaw, there && a.task.with == null ? a.mind.Is("addict") ? Mathf.Sin(clock * 2.3f + Mathf.Sin(clock * 0.9f) * 3f) * 18f : Mathf.Sin(clock * 0.45f + a.yaw) * 14f : 0f, a.mind.Is("addict") ? 70f : 26f);
        }

        void Face(ResidentAgent a, Vector2 way, float dt, float rate)
        {
            if (way.sqrMagnitude > 0.0001f) a.yaw = Mathf.MoveTowardsAngle(a.yaw, Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg, rate * dt);
        }

        void KeepApart()
        {
            for (int i = 0; i < Around.Count; i++)
            {
                if (Around[i].sat > 0f || Sits(Around[i]) || Around[i].rover != null) continue;
                for (int j = i + 1; j < Around.Count; j++)
                {
                    if (Around[j].sat > 0f || Sits(Around[j]) || Around[j].rover != null) continue;
                    var push = Push(Around[i].at - Around[j].at);
                    Around[i].at += push * 0.5f;
                    Around[j].at -= push * 0.5f;
                }
                var was = Around[i].at;
                Around[i].at += Push(Around[i].at - Player);
                if (Others != null) foreach (var o in Others.Around) Around[i].at += Push(Around[i].at + Origin - o.at - Others.Origin);
                // Nobody is pushed through a wall
                if (Solid != null && Around[i].at != was) { var clear = Solid(Stand(Around[i].at)); Around[i].at = new Vector2(clear.x, clear.z) - Origin; }
            }
        }

        static Vector2 Push(Vector2 between)
        {
            float d = between.magnitude;
            if (d >= Personal) return Vector2.zero;
            return (d > 0.001f ? between / d : Vector2.right) * (Personal - d);
        }

        /// <summary>In the scene.</summary>
        Vector3 Stand(Vector2 p) { p += Origin; return new Vector3(p.x, ground(p.x, p.y), p.y); }
        static Vector2 Inside(ResidentAgent a, Vector2 p) => a.centre + Vector2.ClampMagnitude(p - a.centre, a.roam + (a.roam < 6f ? 0f : 3f));

        Vector2 Spot(ResidentAgent a, Vector2 centre, float radius)
        {
            if (Room != null && a.roam < 3f && Room(Stand(a.centre)))
                for (int i = 0; i < 16; i++)
                {
                    float round = Random.Range(0f, Mathf.PI * 2f);
                    var p = a.centre + new Vector2(Mathf.Cos(round), Mathf.Sin(round)) * (a.roam * 1.6f * Mathf.Sqrt(Random.Range(0.02f, 1f)));
                    if (Room(Stand(p))) return p;
                }
            float angle = Random.Range(0f, Mathf.PI * 2f);
            return Inside(a, centre + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (radius * Mathf.Sqrt(Random.Range(0.08f, 1f))));
        }
    }
}
