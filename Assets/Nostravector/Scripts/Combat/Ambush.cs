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
        public bool Landed { get; private set; }
        /// <summary>It was soldiers on patrol, who belong to nobody's garrison and to no siege.</summary>
        public bool Patrol { get; private set; }
        /// <summary>Those who came have a reason of their own: somebody whom the player has made, or a resident and their guard. Null for everybody else.</summary>
        public Motive Own { get; private set; }
        public class Motive { public string small, big; public Func<Resident, string> says = _ => ""; public Func<Resident, bool?, string> after = (_, __) => ""; }
        /// <summary>Whoever has stepped up so far this time.</summary>
        public IEnumerable<Resident> Came => came;
        readonly List<Resident> came = new List<Resident>();
        /// <summary>It is over, but nobody leaves yet.</summary>
        public bool Keeps;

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
            Anew(Cause.Imperia, null);
            coming.Clear();
            many = Mathf.Min(many, Limit);
            coming.AddRange(first.Take(many));
            while (coming.Count < many) coming.Add(Loyalists.Follower(number++, save.growth.Level, catalog));
            joined.Clear();
            mine = true; spoke = true; beaten = 0;
            nextCall = clock;
        }

        /// <summary>The governor of a world the player is at war with, and the guards after them. Not while somebody else is here.</summary>
        /// <param name="landed">They want to take it, and the world is the player's.</param>
        public bool Defend(List<Stranger> garrison, string whose, bool landed = false)
        {
            if (mine || bout.On || called.Count > 0 || !Calm()) return false;
            Anew(Cause.None, whose);
            Landed = landed;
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
            Anew(Cause.Imperia, null);
            coming.Clear();
            coming.AddRange(soldiers.Take(Limit));
            joined.Clear();
            mine = true; spoke = true; beaten = 0;
            nextCall = clock;
            next = Mathf.Max(next, clock + 240f);
            return true;
        }

        /// <summary>These, one after the other, for a reason of their own. Not while somebody else is here.</summary>
        public bool Faces(Motive why, IEnumerable<Resident> who)
        {
            if (mine || bout.On || called.Count > 0 || !Calm()) return false;
            Anew(Cause.None, null, why);
            coming.Clear();
            coming.AddRange(who.Take(Limit));
            joined.Clear();
            mine = true; spoke = true; beaten = 0;
            nextCall = clock;
            next = Mathf.Max(next, clock + 240f);
            return true;
        }
        void Anew(Cause side, string holds, Motive why = null, bool patrol = false) { Side = side; Holds = holds; Own = why; Patrol = patrol; came.Clear(); Keeps = false; }

        // ------------------------------------------------------------ joining and leaving

        /// <summary>Whoever was written that way joins, and whoever was written anew leaves.</summary>
        void Swear()
        {
            Loyalists.At(save);
            var fresh = new Dictionary<Cause, List<string>>();
            var left = new Dictionary<Cause, List<string>>();
            void Note(Dictionary<Cause, List<string>> to, Cause side, Resident r) { if (!to.TryGetValue(side, out var names)) to[side] = names = new List<string>(); names.Add(Speech.Name(r.look.callsign).ToUpperInvariant()); }
            // Whose they were when this was looked at last, and what they were like before a war turned them
            var were = new Dictionary<string, Cause>();
            var before = new Dictionary<string, Alignment>();
            foreach (string mark in save.sworn)
            {
                if (mark == Zark || mark == Peace_) continue;
                if (mark.StartsWith(Wars, StringComparison.Ordinal)) { if (mark.Length > Wars.Length + 2 && char.IsDigit(mark[Wars.Length])) before[mark.Substring(Wars.Length + 2)] = (Alignment)(mark[Wars.Length] - '0'); continue; }
                var side = Array.Find(Sides, s => s != Cause.Imperia && mark.StartsWith(Prefix(s), StringComparison.Ordinal));
                if (side == Cause.None) were[mark] = Cause.Imperia; else were[mark.Substring(Prefix(side).Length)] = side;
            }
            var turned = new List<Cause>();
            foreach (var r in save.residents)
            {
                var now = Loyalists.Of(r);
                bool war = Loyalists.Realm(now) && Loyalists.Hostile(r);
                if (now != Cause.None && !Loyalists.Realm(now)) r.alignment = Loyalists.Hostile(r) ? Alignment.Villain : Alignment.Neutral;
                if (before.TryGetValue(r.id, out var was))
                {
                    before.Remove(r.id);
                    // There is peace, and they are who they were
                    if (!war) { save.sworn.Remove(WarMark(r, was)); if (now == Cause.None || Loyalists.Realm(now)) r.alignment = was; }
                }
                else if (war) { save.sworn.Add(WarMark(r, r.alignment)); turned.Add(now); }
                if (war) r.alignment = Alignment.Villain;
                were.TryGetValue(r.id, out var old);
                were.Remove(r.id);
                if (old == now) continue;
                if (old != Cause.None) { save.sworn.Remove(Mark(r.id, old)); Note(left, old, r); }
                if (now != Cause.None) { save.sworn.Add(Mark(r.id, now)); Note(fresh, now, r); }
            }
            // Those who are not in this world any more
            foreach (var gone in were) save.sworn.Remove(Mark(gone.Key, gone.Value));
            foreach (var gone in before) save.sworn.Remove($"{Wars}{(int)gone.Value}|{gone.Key}");
            foreach (var side in Sides)
            {
                if (Loyalists.Realm(side)) continue;
                Tells(side, fresh.TryGetValue(side, out var came) ? came : null, left.TryGetValue(side, out var went) ? went : null);
            }
            // One line for all of the realms, however many of them it is
            var joined_ = fresh.Where(f => Loyalists.Realm(f.Key)).ToList();
            var gone_ = left.Where(f => Loyalists.Realm(f.Key)).ToList();
            if (joined_.Count > 1) Tell("RESIDENTS OF YOURS", $"{joined_.Sum(f => f.Value.Count)} HAVE JOINED {joined_.Count} REALMS");
            else if (joined_.Count == 1) Tells(joined_[0].Key, joined_[0].Value, null);
            else if (gone_.Count > 0) Tells(gone_[0].Key, null, gone_[0].Value);
            if (turned.Count > 0)
            {
                var whose = turned.Distinct().ToList();
                Tell(whose.Count == 1 ? $"FRIENDS OF {Loyalists.Called(whose[0]).ToUpperInvariant()}" : "FRIENDS OF THOSE YOU ARE AT WAR WITH", turned.Count == 1 ? "A RESIDENT TURNS ON YOU" : $"{turned.Count} RESIDENTS TURN ON YOU");
            }
            // Those who joined it earlier have done no harm so far
            var his = save.residents.Where(r => Loyalists.Of(r) == Cause.Catharsis).ToList();
            if (!Loyalists.Turned) save.sworn.Remove(Zark);
            // Once Chapter IV is over nobody gives them orders, and they lay down their arms
            if (!Loyalists.Over) save.sworn.Remove(Peace_);
            else if (!save.sworn.Contains(Peace_))
            {
                save.sworn.Add(Peace_);
                int many = save.residents.Count(r => Loyalists.Of(r) is Cause.Imperia or Cause.Catharsis);
                if (many > 0) Tell("TERRA IMPERIA AND THE CATHARSIS ARE BEATEN", $"{many} OF YOUR RESIDENTS {(many == 1 ? "LAYS" : "LAY")} DOWN THEIR ARMS");
            }
            if (!Loyalists.Turned) { }
            else if (his.Count > 0 && !save.sworn.Contains(Zark))
            {
                save.sworn.Add(Zark);
                if (!fresh.ContainsKey(Cause.Catharsis)) Tell("LORD ZARK CALLS HIS OWN", $"{(his.Count == 1 ? Speech.Name(his[0].look.callsign).ToUpperInvariant() + " TURNS" : his.Count + " OF YOUR RESIDENTS TURN")} ON YOU");
            }
        }
        void Tells(Cause side, List<string> came, List<string> went)
        {
            string whom = Loyalists.Called(side).ToUpperInvariant();
            if (came != null) Tell(came.Count == 1 ? "A RESIDENT OF YOURS" : "RESIDENTS OF YOURS", $"{(came.Count == 1 ? came[0] + " HAS" : came.Count + " HAVE")} JOINED {whom}");
            else if (went != null) Tell("THEY HAVE THOUGHT AGAIN", $"{(went.Count == 1 ? went[0] + " HAS" : went.Count + " HAVE")} LEFT {whom}");
        }
        /// <summary>Kept beside the names once the Catharsis has turned, and before whoever a war with their realm has turned, with what they were.</summary>
        const string Zark = "zark calls", Peace_ = "peace after", Wars = "war|";
        static readonly Cause[] Sides = { Cause.Imperia, Cause.Catharsis, Cause.Sol, Cause.Grek, Cause.Chompy, Cause.Timpur, Cause.Erisian, Cause.Order, Cause.Terran };
        static string Prefix(Cause side) => side switch { Cause.Terran => "terran|", Cause.Catharsis => "catharsis|", Cause.Sol => "sol|", Cause.Grek => "grek|", Cause.Chompy => "chompy|", Cause.Timpur => "timpur|", Cause.Erisian => "erisian|", Cause.Order => "order|", _ => "" };
        static string Mark(string id, Cause side) => Prefix(side) + id;
        static string WarMark(Resident r, Alignment was) => $"{Wars}{(int)was}|{r.id}";

        // ------------------------------------------------------------ who comes

        /// <summary>A friendly bout with one of them has begun. When there are others, it may not stay friendly.</summary>
        public void Sparring(Resident with)
        {
            if (!Loyalists.Hostile(with) || with is Stranger) return;
            Anew(Loyalists.Of(with), null);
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
            Anew(Cause.None, null);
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
                Side = Cause.Imperia; Patrol = true;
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
            came.Add(who.who);
            var foe = new FoeInCrowd(crowd, who, speech, save.look, true);
            if (Own is Motive why)
            {
                foe.after = won => why.after(who.who, won);
                bool first = !bout.On;
                if (first) { Begun(); bout.Begin(foe, why.small, why.big, true); }
                else if (!bout.Join(foe)) { foe.End(null); return; }
                if (why.says(who.who) is string line && line.Length > 0) crowd.Say(who, line);
                return;
            }
            if (!bout.On)
            {
                Begun();
                bool soldier = who.who is Stranger;
                bout.Begin(foe, Holds != null ? Landed ? $"{Holds.ToUpperInvariant()} CAME FOR THIS WORLD" : $"THEY HOLD THIS WORLD FOR {Holds.ToUpperInvariant()}" : soldier ? "TERRA IMPERIA HAS FOUND YOU" : "SWORN TO " + Loyalists.Called(Side).ToUpperInvariant(), $"{foe.name.ToUpperInvariant()} ATTACKS YOU", true);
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
                if (called.Count > 0 && over >= 0f && clock > over + 3.5f && !Keeps) { called.Clear(); spots.Clear(); pack.Look(); }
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
            mine = Keeps = false;
            foreach (var a in pack.Around.ToList()) pack.Vanish(a.who);
        }
    }
}
