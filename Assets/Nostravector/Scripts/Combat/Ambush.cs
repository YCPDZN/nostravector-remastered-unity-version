using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// Terra Imperia and the Catharsis come for the player: residents who have joined them, because of what was written about them, and
    /// Terra Imperia's soldiers on patrol. The two have no love for each other, so only one of them comes at a time.
    /// They come on their own every few minutes, and a friendly bout with one of them can turn out to be a trap. One steps up first and the
    /// others jump in, one after the other: the more of them live in this world, the more there are, up to ten against one. This decides
    /// who comes and when, and brings them over; the fight itself is a Bout. It works on Earth, in a station and on any other world.
    /// </summary>
    public class Ambush
    {
        /// <summary>At most so many at once, and on a phone.</summary>
        public const int Most = 10, MostSparing = 5;
        /// <summary>Metres from the player at which they appear, and seconds until somebody who was there comes again.</summary>
        const float Away = 15f, Rested = 540f;

        readonly Bout bout;
        readonly ExpeditionSave save;
        readonly SpeciesCatalog catalog;
        readonly Speech speech;
        /// <summary>Those who came for the player, for as long as they are here.</summary>
        public readonly ResidentCrowd pack;

        /// <summary>Nothing else is going on, and nobody minds an attack.</summary>
        public Func<bool> Calm = () => true;
        /// <summary>In the scene.</summary>
        public Func<Vector3> Player;
        /// <summary>Somebody who stands about here already, and the crowd they belong to.</summary>
        public Func<Resident, (ResidentCrowd crowd, ResidentAgent who)?> Find = _ => null;
        /// <summary>They cannot come, because they are with the player or in the middle of something.</summary>
        public Func<Resident, bool> Busy = _ => false;
        public Action<string, string> Tell = (_, __) => { };
        /// <summary>Soldiers patrol here. They only do so in Chapter III.</summary>
        public Func<bool> Patrolled = () => true;
        /// <summary>It begins. Before anything else moves.</summary>
        public Action Begun = () => { };
        /// <summary>It is over: whether the player won, and how many went down.</summary>
        public Action<bool, int> Settled = (_, __) => { };
        /// <summary>Whose people they are who came last.</summary>
        public Cause Side { get; private set; }
        /// <summary>The realm whose garrison came last, for a world of its own. Null for everybody else.</summary>
        public string Holds { get; private set; }

        readonly List<Resident> called = new List<Resident>(), coming = new List<Resident>();
        readonly HashSet<string> joined = new HashSet<string>();
        readonly Dictionary<string, float> seen = new Dictionary<string, float>();
        readonly Dictionary<Resident, Vector2> spots = new Dictionary<Resident, Vector2>();
        float clock, next, nextCall, checkedAt, over = -1f;
        bool mine, spoke;
        int number, beaten;

        public Ambush(Bout bout, ExpeditionSave save, SpeciesCatalog catalog, Speech speech, Func<float, float, float> height)
        {
            this.bout = bout; this.save = save; this.catalog = catalog; this.speech = speech;
            save.sworn ??= new List<string>();
            pack = new GameObject("Ambush").AddComponent<ResidentCrowd>();
            pack.Present = _ => called.Select(r => (r, spots.TryGetValue(r, out var at) ? at : Vector2.zero, 4f)).ToList();
            pack.Must = _ => true;
            pack.scattered = true;
            pack.digs = false;
            pack.lost = 90f;
            pack.Farewell = _ => "";
            pack.Beamed = (a, here) => Beam.Flash(a.actor.ground);
            pack.Begin(catalog, height, speech, Most);
            next = Random.Range(150f, 260f);
            number = Random.Range(0, 60);
        }

        public static int Limit => PhoneGraphics.Sparing || Mobile.On ? MostSparing : Most;
        /// <summary>They are here for the player, so nobody else has to show them.</summary>
        public bool Has(Resident r) => called.Contains(r);
        /// <summary>One of them is on the way or fighting.</summary>
        public bool On => mine;

        IEnumerable<Resident> Loyal => save.residents.Where(r => Loyalists.Hostile(r) && !Busy(r));

        /// <summary>Sends them all at once, for tests and for whoever cannot wait.</summary>
        public void Now() => next = 0f;

        /// <summary>So many who have joined Terra Imperia, for the preview in the editor: these first, and then made-up ones. Nothing happens while somebody is here already.</summary>
        public void Jump(int many, IEnumerable<Resident> first)
        {
            if (mine || bout.On || called.Count > 0) return;
            Side = Cause.Imperia; Holds = null;
            coming.Clear();
            many = Mathf.Min(many, Limit);
            coming.AddRange(first.Take(many));
            while (coming.Count < many) coming.Add(Loyalists.Follower(number++, save.growth.Level, catalog));
            joined.Clear();
            mine = true; spoke = true; beaten = 0;
            nextCall = clock;
        }

        /// <summary>The governor of a world the player is at war with, and the guards after them. Not while somebody else is here.</summary>
        public bool Defend(List<Stranger> garrison, string whose)
        {
            if (mine || bout.On || called.Count > 0 || !Calm()) return false;
            Side = Cause.None;
            Holds = whose;
            coming.Clear();
            coming.AddRange(garrison.Take(Limit));
            joined.Clear();
            mine = true; spoke = true; beaten = 0;
            nextCall = clock;
            next = Mathf.Max(next, clock + 240f);
            return true;
        }

        /// <summary>Soldiers of Terra Imperia, for as long as they hold a world. Not while somebody else is here.</summary>
        public bool Lands(List<Stranger> soldiers)
        {
            if (mine || bout.On || called.Count > 0 || !Calm()) return false;
            Side = Cause.Imperia;
            Holds = null;
            coming.Clear();
            coming.AddRange(soldiers.Take(Limit));
            joined.Clear();
            mine = true; spoke = true; beaten = 0;
            nextCall = clock;
            next = Mathf.Max(next, clock + 240f);
            return true;
        }

        // ------------------------------------------------------------ joining and leaving

        /// <summary>Whoever was written that way joins, and whoever was written anew leaves.</summary>
        void Swear()
        {
            Loyalists.At(save.chapter);
            var fresh = new Dictionary<Cause, List<string>> { [Cause.Imperia] = new List<string>(), [Cause.Catharsis] = new List<string>() };
            var left = new Dictionary<Cause, List<string>> { [Cause.Imperia] = new List<string>(), [Cause.Catharsis] = new List<string>() };
            foreach (var r in save.residents)
            {
                var now = Loyalists.Of(r);
                if (now != Cause.None) r.alignment = Loyalists.Hostile(r) ? Alignment.Villain : Alignment.Neutral;
                foreach (var side in Sides)
                {
                    string mark = Mark(r, side);
                    bool was = save.sworn.Contains(mark);
                    if (now == side == was) continue;
                    if (was) save.sworn.Remove(mark); else save.sworn.Add(mark);
                    (was ? left : fresh)[side].Add(Speech.Name(r.look.callsign).ToUpperInvariant());
                }
            }
            foreach (var side in Sides)
            {
                var (came, went) = (fresh[side], left[side]);
                string whom = Loyalists.Called(side).ToUpperInvariant();
                if (came.Count > 0) Tell(came.Count == 1 ? "A RESIDENT OF YOURS" : "RESIDENTS OF YOURS", $"{(came.Count == 1 ? came[0] + " HAS" : came.Count + " HAVE")} JOINED {whom}");
                else if (went.Count > 0) Tell("THEY HAVE THOUGHT AGAIN", $"{(went.Count == 1 ? went[0] + " HAS" : went.Count + " HAVE")} LEFT {whom}");
            }
            // Those who joined it earlier have done no harm so far
            var his = save.residents.Where(r => Loyalists.Of(r) == Cause.Catharsis).ToList();
            if (!Loyalists.Turned) save.sworn.Remove(Zark);
            else if (his.Count > 0 && !save.sworn.Contains(Zark))
            {
                save.sworn.Add(Zark);
                if (fresh[Cause.Catharsis].Count == 0) Tell("LORD ZARK CALLS HIS OWN", $"{(his.Count == 1 ? Speech.Name(his[0].look.callsign).ToUpperInvariant() + " TURNS" : his.Count + " OF YOUR RESIDENTS TURN")} ON YOU");
            }
            if (save.sworn.Count > 0) save.sworn.RemoveAll(mark => mark != Zark && !save.residents.Exists(r => Mark(r, Cause.Imperia) == mark || Mark(r, Cause.Catharsis) == mark));
        }
        /// <summary>Kept beside the names once the Catharsis has turned.</summary>
        const string Zark = "zark calls";
        static readonly Cause[] Sides = { Cause.Imperia, Cause.Catharsis };
        static string Mark(Resident r, Cause side) => side == Cause.Catharsis ? "catharsis|" + r.id : r.id;

        // ------------------------------------------------------------ who comes

        /// <summary>A friendly bout with one of them has begun. When there are others, it may not stay friendly.</summary>
        public void Sparring(Resident with)
        {
            if (!Loyalists.Hostile(with) || with is Stranger) return;
            Holds = null;
            Side = Loyalists.Of(with);
            var others = Loyal.Where(r => r != with && Loyalists.Of(r) == Side).ToList();
            if (others.Count == 0 || Random.value > 0.85f) return;
            Gather(others, Limit - 1);
            joined.Add(with.id);
            seen[with.id] = clock;
            mine = true; spoke = false; beaten = 0;
            nextCall = clock + Random.Range(4f, 8f);
        }

        /// <summary>Most of those who could come do, the nearest first.</summary>
        void Gather(List<Resident> from, int most)
        {
            coming.Clear();
            var able = from.OrderBy(r => Find(r) != null ? 0 : 1).ThenBy(_ => Random.value).Take(most).ToList();
            coming.AddRange(able.Take(Mathf.Max(1, Mathf.RoundToInt(able.Count * Random.Range(0.6f, 1f)))));
        }

        void Attack()
        {
            Holds = null;
            var rested = Loyal.Where(r => !seen.TryGetValue(r.id, out float at) || clock - at > Rested).ToList();
            bool patrols = save.chapter == Loyalists.From && Patrolled();
            if (rested.Count > 0 && (!patrols || Random.value < 0.7f))
            {
                // One of them has had enough of waiting, and calls their own
                Side = Loyalists.Of(rested[Random.Range(0, rested.Count)]);
                Gather(rested.Where(r => Loyalists.Of(r) == Side).ToList(), Limit);
            }
            else if (patrols)
            {
                Side = Cause.Imperia;
                coming.Clear();
                int count = Mathf.Min(Limit, 1 + Random.Range(0, 2 + save.growth.Level / 15));
                for (int i = 0; i < count; i++) coming.Add(Loyalists.Soldier(number++, save.growth.Level, catalog));
            }
            if (coming.Count == 0) return;
            joined.Clear();
            mine = true; spoke = true; beaten = 0;
            nextCall = clock;
        }

        /// <summary>One more of them steps out: from where they stand, or in a beam of light not far away.</summary>
        void Call()
        {
            var r = coming[0];
            coming.RemoveAt(0);
            seen[r.id] = clock;
            if (Find(r) is (ResidentCrowd crowd, ResidentAgent who) about) { Step(about.crowd, about.who); return; }
            var p = Player();
            // Somewhere from where they can walk straight to the player, or as near as it has to be
            for (int i = 0; i < 26; i++)
            {
                float round = Random.Range(0f, Mathf.PI * 2f), far = Mathf.Max(4f, Away - i * 0.5f);
                var at = p + new Vector3(Mathf.Sin(round) * far, 0f, Mathf.Cos(round) * far);
                if (pack.Solid != null) at = pack.Solid(at);
                spots[r] = new Vector2(at.x, at.z);
                if (pack.Open == null || pack.Open(at) && Straight(at, p)) break;
            }
            called.Add(r);
            pack.Look();
        }

        /// <summary>Nothing stands between two places, a canal or a house for instance.</summary>
        bool Straight(Vector3 from, Vector3 to)
        {
            int steps = Mathf.CeilToInt((to - from).magnitude);
            for (int i = 1; i < steps; i++) if (!pack.Open(Vector3.Lerp(from, to, i / (float)steps))) return false;
            return true;
        }

        void Step(ResidentCrowd crowd, ResidentAgent who)
        {
            joined.Add(who.who.id);
            var foe = new FoeInCrowd(crowd, who, speech, save.look, true);
            if (!bout.On)
            {
                Begun();
                bool soldier = who.who is Stranger;
                bout.Begin(foe, Holds != null ? $"THEY HOLD THIS WORLD FOR {Holds.ToUpperInvariant()}" : soldier ? "TERRA IMPERIA HAS FOUND YOU" : "SWORN TO " + Loyalists.Called(Side).ToUpperInvariant(), $"{foe.name.ToUpperInvariant()} ATTACKS YOU", true);
                crowd.Say(who, Loyalists.Shout(Side));
            }
            else if (bout.Join(foe)) crowd.Say(who, Loyalists.Come(Side));
            else foe.End(null);
        }

        // ------------------------------------------------------------ every frame

        /// <summary>The scene was laid out anew.</summary>
        public void Shift(Func<Vector3, Vector3> move)
        {
            foreach (var r in spots.Keys.ToList()) { var p = move(new Vector3(spots[r].x, 0f, spots[r].y)); spots[r] = new Vector2(p.x, p.z); }
            pack.Shift(move, 200f);
        }

        /// <summary>Before the bout moves, so that it begins and ends in the same frame as here.</summary>
        public void Tick(float dt)
        {
            clock += dt;
            if (clock >= checkedAt) { checkedAt = clock + 2f; Swear(); }
            var p = Player();
            pack.PlayerInScene = new Vector2(p.x, p.z);
            pack.Ring = bout.On ? new Vector2(bout.Target.x, bout.Target.z) : (Vector2?)null;
            pack.Tick(dt, DateTime.UtcNow);
            if (!mine)
            {
                if (called.Count > 0 && over >= 0f && clock > over + 3.5f) { called.Clear(); spots.Clear(); pack.Look(); }
                if (save.chapter < Loyalists.From || clock < next) return;
                if (!Calm() || bout.On || called.Count > 0) { next = clock + 8f; return; }
                next = clock + Random.Range(300f, 560f);
                Attack();
                return;
            }

            // Those who have just appeared go for the player.
            foreach (var a in pack.Around.ToList())
                if (called.Contains(a.who) && !joined.Contains(a.who.id)) Step(pack, a);
            beaten = Mathf.Max(beaten, bout.On ? bout.Many - bout.Standing : 0);
            bool waits = called.Exists(r => !joined.Contains(r.id));
            if (bout.On && !bout.Over)
            {
                if (coming.Count == 0 || clock < nextCall) return;
                if (!spoke) { spoke = true; if (save.residents.Find(r => joined.Contains(r.id)) is Resident first && Find(first) is (ResidentCrowd, ResidentAgent) trap) trap.crowd.Say(trap.who, Loyalists.Spring(Side)); }
                Call();
                // The more there are, the closer they follow each other.
                nextCall = clock + Random.Range(2.2f, 5f) * Mathf.Lerp(1f, 0.55f, coming.Count / 8f);
                return;
            }
            if (bout.Over) { if (over < clock - 5f) { over = clock; Settled(bout.Won, beaten); } coming.Clear(); return; }
            // Nobody is there yet, or it has come to an end.
            if (joined.Count == 0 && (coming.Count > 0 || waits))
            {
                if (!Calm()) { End(); return; }
                if (coming.Count > 0 && !waits) Call();
                return;
            }
            End();
        }

        void End()
        {
            mine = false;
            coming.Clear();
            over = clock;
            next = Mathf.Max(next, clock + Random.Range(300f, 560f));
        }

        /// <summary>The player is somewhere else now, and nobody comes along.</summary>
        public void Leave()
        {
            coming.Clear(); called.Clear(); spots.Clear(); joined.Clear();
            mine = false;
            foreach (var a in pack.Around.ToList()) pack.Vanish(a.who);
        }
    }
}
