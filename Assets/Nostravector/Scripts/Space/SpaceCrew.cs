using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Nostravector.Housekeeping;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// Building together, on every world of space as on Earth (Frontier/Crew.cs): residents beam over and put up what the player's house
    /// still lacks, and the player can help with the houses of the guild.
    /// </summary>
    public partial class SpaceDirector
    {
        /// <summary>How many come at once, and how many pieces each of them brings the material for.</summary>
        const int MostHands = 3, Load = 12;
        /// <summary>Metres within which a building counts as the one the player means, and beyond which nobody goes on without them.</summary>
        const float MeansThis = 45f, LeftAlone = 150f;
        /// <summary>Seconds of standing about before somebody goes home, and pieces put up before a neighbour takes notice.</summary>
        const float Bored = 5f;
        const int Noticeable = 5;
        /// <summary>Seconds until something is worth mentioning again.</summary>
        const float Soon = 90f, Later = 600f;

        class Helper { public Resident who; public float comes, idle; public int left = Load; public Chore job; }

        readonly List<Helper> crew = new List<Helper>();
        ResidentCrowd hands;
        SiteView crewSite;
        /// <summary>Where a new house is going to stand, and the first pieces of its floor. Null when they work on what is there.</summary>
        (Vector3 at, float turn)? plot;
        readonly List<Placed> begins = new List<Placed>();
        int noticed;
        float crewIn;
        bool crewShort;

        bool Helps(Resident r) => crew.Exists(h => h.who == r);
        bool Raging => storm != null && stormOn == on && storm.phase == Storm.Phase.Blows && storm.kind.hazard > 0f;

        bool Settle(string what, float seconds)
        {
            if (Settled(what)) return false;
            settled[what] = Time.time + seconds;
            return true;
        }

        void OpenCrew()
        {
            hands = new GameObject("Hands").AddComponent<ResidentCrowd>();
            hands.Present = _ => crew.Where(IsDue).Select(h => (h.who, CrewAt, 5f)).ToList();
            hands.Solid = p => Clear(p, true);
            hands.Open = p => (Clear(p, true) - p).sqrMagnitude < 0.01f;
            hands.Landing = () => Flat(feet);
            hands.Others = crowd;
            hands.scattered = true;
            hands.digs = false;
            hands.lost = LeftAlone;
            hands.Chore = Assign;
            hands.Worked = PutUp;
            hands.Farewell = a => own.Say(crewSite != null && Finished(crewSite) ? "lend.finished" : "bye", a.who, a.mind);
            hands.Hammered = a => { float near = 1f - Mathf.Clamp01((a.at - Flat(feet)).magnitude / 45f); if (near > 0f) Sound(smash, 0.45f * near * near); };
            hands.Beamed = (a, here_) =>
            {
                Beam.Flash(a.actor.ground);
                Sound(warp, 0.32f);
                if (here_ && !a.greeted) { a.greeted = true; hands.Say(a, own.Say("lend.arrive", a.who, a.mind)); }
            };
            hands.Said += (a, text) => folk.Log(a, text);
            hands.Begin(catalog, Footing, own, MostHands);
            hands.gameObject.SetActive(false);
            lives.Helping = Helps;
        }

        Vector2 CrewAt => crewSite != null ? Flat(crewSite.at) : plot.HasValue ? Flat(plot.Value.at) : Flat(feet);

        /// <summary>Their time has come. Whoever was about already steps out of the other crowd.</summary>
        bool IsDue(Helper h)
        {
            if (Time.time < h.comes || talkingTo?.who == h.who && !hands.Around.Contains(talkingTo)) return false;
            foreach (var c in new[] { crowd, band })
            {
                // Nobody vanishes in the middle of a bout.
                if (c.Fights(h.who.id)) return false;
                if (c.Vanish(h.who) is Vector3 stood) Beam.Flash(stood);
            }
            return true;
        }

        // ------------------------------------------------------------ asking

        /// <summary>Whoever got help, lives here or is a hero comes at once. Of the others most do.</summary>
        bool Neighbourly(Resident r) => Nature.Has(r, "loyal") || lodging.Of(r) != null || r.helped + r.jobs > 0 || r.alignment == Alignment.Hero || Residents.Hash(r.id + "|lend") < (r.alignment == Alignment.Villain ? 0.35f : 0.7f);

        /// <summary>Asks somebody to come. What they say to it; Helps tells whether it was a yes.</summary>
        /// <param name="after">Seconds until they are here.</param>
        string Summon(Resident r, Personality mind, Speech speech, float after)
        {
            if (Helps(r)) return speech.Say("lend.here", r, mind);
            if (!Neighbourly(r)) return speech.Say("lend.no", r, mind);
            if (Settled("crew." + r.id)) return speech.Say("lend.tired", r, mind);
            if (crew.Count >= MostHands) return speech.Say("lend.crowded", r, mind);
            var (why, line) = Worksite();
            if (why != null) { folk.Gain(why, false); return speech.Say(line, r, mind); }
            crew.Add(new Helper { who = r, comes = Time.time + after });
            contacts = null;
            return speech.Say("lend.yes", r, mind);
        }

        static bool IsHouse(SiteView v) => v.site.owner.Length == 0 && v.site.pieces.Exists(p => p.kind == "floor");
        static bool Finished(SiteView v) => Finish.Missing(v.site, "wood", Vector2.zero, Array.Empty<Placed>()).Count == 0;

        /// <summary>Finds what there is to do near the player. When there is nothing, why not, and what a resident says to that.</summary>
        (string why, string line) Worksite()
        {
            if (doing != Doing.Ashore || haunt?.on == null || walker == null) return ("Land on a world first, then build", "lend.nowhere");
            if (Raging) return ("Nobody beams anywhere in this storm", "lend.nowhere");
            if (bout.On || dozes || leaving) return ("This is no time to build", "lend.nowhere");
            if (crew.Count > 0) return default;
            crewSite = null; plot = null; begins.Clear();
            crewShort = false;
            var near = haunt.town.Sites.Where(IsHouse).Select(v => (v, far: v.site.pieces.Min(p => (v.Scene(p) - feet).magnitude))).Where(s => s.far < MeansThis).OrderBy(s => s.far).Select(s => s.v).ToList();
            crewSite = near.Find(v => !Finished(v));
            if (crewSite != null) return default;
            if (near.Count > 0) return ("Your house is finished. Begin another room with a floor and a wall, and there is something to do again", "lend.done");
            if (swims || !Hut.Spot(feet, facing, haunt.world, haunt.life, haunt.town, haunt.ore, out var at, out float turn)) return ("There is no flat, open ground for a house near here", "lend.nowhere");
            // Two cells where there is room for them, otherwise one.
            begins.Add(new Placed { kind = "floor" });
            var beside = at + Quaternion.Euler(0f, turn, 0f) * new Vector3(Pieces.Cell, 0f, 0f);
            if (Hut.Fits(ref beside, haunt.world, haunt.life, haunt.town, haunt.ore) && Mathf.Abs(beside.y - at.y) < 1f) { begins.Add(new Placed { kind = "floor", x = Pieces.Cell }); at.y = Mathf.Max(at.y, beside.y); }
            plot = (at, turn);
            return default;
        }

        void AskHand(Resident r, Personality mind)
        {
            string line = Summon(r, mind, own, 0.6f);
            if (Helps(r)) folk.Gain($"{Speech.Name(r.look.callsign)} beams over as soon as you have said goodbye");
            AboutHome(line);
        }

        /// <summary>The same by text. They come once they have written back.</summary>
        void Text(Contact who)
        {
            bool before = Helps(who.who);
            Whereabouts(who);
            Write(who, Summon(who.who, who.mind, texting, 0f));
            var h = crew.Find(o => o.who == who.who);
            if (!before && h != null) h.comes = Time.time + (save.phone.With(who.id).Last - DateTime.UtcNow.Ticks) / (float)TimeSpan.TicksPerSecond + 1.5f;
        }

        /// <summary>In the list of pieces: everybody who has time.</summary>
        void HandRows(CraftPage p)
        {
            if (save.residents.Count == 0) return;
            p.rows.Add(new CraftRow { heading = true, label = "HELPING HANDS" });
            if (crew.Count < MostHands)
                p.rows.Add(new CraftRow
                {
                    label = "Call residents to help", note = "they beam over",
                    about = "Up to three of your residents come to you and put up what your house still lacks: walls, windows, a door and the roof. Where there is no house yet they begin one.\n\nThey bring wood and stone. For anything finer they need your materials.",
                    chosen = CallAll
                });
            if (crew.Count > 0) p.rows.Add(new CraftRow { label = "Send everybody home", note = string.Join(", ", crew.Select(h => Speech.Name(h.who.look.callsign))), about = "What they have put up stays.", chosen = () => { foreach (var h in crew.ToList()) Release(h); folk.CloseSheet(); page = Page.None; } });
        }

        void CallAll()
        {
            var (why, _) = Worksite();
            if (why != null) { folk.Gain(why, false); return; }
            var free = save.residents.Where(r => !Helps(r) && Neighbourly(r) && !Settled("crew." + r.id)).OrderBy(r => lodging.Of(r) != null ? 0 : r.helped + r.jobs > 0 ? 1 : 2).ThenBy(_ => Random.value).Take(MostHands - crew.Count).ToList();
            if (free.Count == 0) { folk.Gain("Nobody has time just now. Help somebody with their own house, and they will come to yours", false); return; }
            for (int i = 0; i < free.Count; i++) Summon(free[i], lives.Mind(free[i]), own, 1f + i * 1.4f);
            folk.CloseSheet();
            page = Page.None;
            folk.Gain($"{string.Join(", ", free.Select(r => Speech.Name(r.look.callsign)))} {(free.Count == 1 ? "is" : "are")} on the way");
        }

        /// <summary>Somebody sees the player building alone, and offers a hand.</summary>
        void Notices(string kind)
        {
            if (Pieces.Get(kind)?.Building != true || crew.Count > 0 || ++noticed < Noticeable) return;
            noticed = 0;
            var kindly = save.residents.Where(r => Neighbourly(r) && !Settled("crew." + r.id)).ToList();
            if (kindly.Count > 0 && Settle("crew.offer", 1200f)) Send(kindly[Random.Range(0, kindly.Count)], "text.lend");
        }

        // ------------------------------------------------------------ at work

        /// <summary>What to build with: whatever most of it is made of. A new house is of what the first of them likes best.</summary>
        string CrewMatter => crewSite != null && Finish.Matter(crewSite.site) is string known ? known : crew.Count > 0 && crew[0].who.alignment == Alignment.Hero ? "wood" : "stone";

        /// <summary>Wood and stone they bring along.</summary>
        static bool Theirs(string matter) => matter == "wood" || matter == "stone";
        bool Paid(Placed p) => Theirs(p.matter) || save.belongings.Count(Items.Wall(p.matter).item) >= Pieces.Get(p.kind).cost;

        List<Chore> ToDo()
        {
            var begun = crew.Where(h => h.job != null).Select(h => h.job.piece).ToList();
            string matter = CrewMatter;
            // First the floor of a new house, one piece after another.
            begins.RemoveAll(p => crewSite != null && Finish.There(crewSite.site, p));
            if (begins.Count > 0)
            {
                var next = begins[0];
                next.matter = matter;
                return begun.Contains(next) ? new List<Chore>() : new List<Chore> { new Chore { piece = next, stand = new Vector2(next.x, -2.5f) } };
            }
            return crewSite == null ? new List<Chore>() : Finish.Missing(crewSite.site, matter, Flat(crewSite.Local(feet)), begun);
        }

        Vector2 OnPlot(Vector2 local)
        {
            if (crewSite != null) return Flat(crewSite.Scene(new Vector3(local.x, 0f, local.y)));
            return Flat(plot.Value.at + Quaternion.Euler(0f, plot.Value.turn, 0f) * new Vector3(local.x, 0f, local.y));
        }

        /// <summary>What somebody does next, and where. Null when there is nothing left for them.</summary>
        (Vector2 stand, Vector2 spot)? Assign(ResidentAgent a)
        {
            var h = crew.Find(o => o.who == a.who);
            if (h == null || h.left <= 0) return null;
            if (h.job != null && crewSite != null && Finish.There(crewSite.site, h.job.piece)) h.job = null;
            if (h.job == null)
            {
                var all = ToDo();
                h.job = all.Find(c => Paid(c.piece));
                if (h.job == null)
                {
                    if (all.Count > 0 && !crewShort) { crewShort = true; folk.Gain($"Your helpers have no {Items.Called(Items.Wall(all[0].piece.matter).item)} left. Put some in your bag and call them again", false); }
                    return null;
                }
            }
            h.idle = 0f;
            return (OnPlot(h.job.stand), OnPlot(new Vector2(h.job.piece.x, h.job.piece.z)));
        }

        void PutUp(ResidentAgent a)
        {
            var h = crew.Find(o => o.who == a.who);
            var piece = h?.job?.piece;
            if (piece == null || haunt?.town == null) return;
            // The player may have taken the whole building down a moment ago. Then everybody goes home in Lend.
            if (crewSite != null && !haunt.town.Sites.Contains(crewSite)) return;
            // Nobody is walled in: they wait until the player steps aside.
            if (Pieces.Get(piece.kind).closes && (OnPlot(new Vector2(piece.x, piece.z)) - Flat(feet)).magnitude < 1.3f && Mathf.Abs(feet.y - (crewSite.at.y + piece.y)) < 2f) return;
            h.job = null;
            if (crewSite != null && Finish.There(crewSite.site, piece) || !Paid(piece)) return;
            if (!Theirs(piece.matter)) save.belongings.Take(Items.Wall(piece.matter).item, Pieces.Get(piece.kind).cost);
            crewSite ??= haunt.town.Found(plot.Value.at, plot.Value.at.y, plot.Value.turn);
            crewSite.site.pieces.Add(piece);
            haunt.town.Redraw(crewSite);
            camping?.Raised();
            h.left--;
            if (begins.All(p => Finish.There(crewSite.site, p)) && Finished(crewSite))
                ui.Notice(string.Join(", ", crew.Select(o => Speech.Name(o.who.look.callsign))).ToUpperInvariant() + (crew.Count == 1 ? " HELPED YOU" : " LENT A HAND"), "YOUR HOUSE IS FINISHED", 5f);
        }

        /// <summary>Somebody goes home, and rests for a while if there was anything to rest from.</summary>
        void Release(Helper h)
        {
            // They may have left on their own while the player was still thinking about what to say.
            if (h == null) return;
            crew.Remove(h);
            if (h.left < Load) Settle("crew." + h.who.id, Later);
            contacts = null;
        }

        void Lend(float dt)
        {
            hands.PlayerInScene = Flat(feet);
            hands.Ring = crowd.Ring;
            hands.Tick(dt, DateTime.UtcNow);
            foreach (var h in crew) if (h.job == null && hands.Around.Exists(a => a.who == h.who && a != talkingTo)) h.idle += dt;
            if ((crewIn -= dt) > 0f || crew.Count == 0) return;
            crewIn = 0.5f;
            bool gone = crewSite != null && !haunt.town.Sites.Contains(crewSite), away = (CrewAt - Flat(feet)).magnitude > LeftAlone;
            if (gone || away || Raging)
            {
                foreach (var h in crew.ToList()) Release(h);
                folk.Gain(Raging ? "Your helpers get out of the storm" : "Your helpers have gone home");
                return;
            }
            foreach (var h in crew.ToList()) if (h.idle > Bored) Release(h);
        }

        /// <summary>The player leaves, and nobody goes on building without them.</summary>
        void Disbands()
        {
            foreach (var h in crew.ToList()) Release(h);
            crewSite = null;
            plot = null;
            begins.Clear();
        }

        // ------------------------------------------------------------ helping with a house of the guild

        /// <summary>What a piece takes: building material, or for furniture the thing itself or whatever it is made of.</summary>
        (string item, int count)[] PriceOf(Placed piece)
        {
            var kind = Pieces.Get(piece.kind);
            if (kind.Building) return new[] { (Items.Wall(piece.matter).item, kind.cost) };
            if (save.belongings.Count(piece.kind) > 0) return new[] { (piece.kind, 1) };
            return Items.Recipes.Find(o => o.makes == piece.kind)?.needs ?? new[] { ("wood", 3) };
        }

        Resident helpable;
        float helpableAt;
        /// <summary>Whose house the player stands at, if there is something to do there.</summary>
        Resident Helpable()
        {
            if (airborne || swims || colony == null) return helpable = null;
            // What stands of a house takes some counting, and it changes slowly.
            if (Time.time < helpableAt) return helpable;
            helpableAt = Time.time + 0.25f;
            helpable = colony.At(feet, AtHouse);
            var now = DateTime.UtcNow;
            return helpable = helpable != null && (NextPiece(helpable, now) != null || JobAt(helpable, now) != null) ? helpable : null;
        }

        void Help(Resident r)
        {
            var now = DateTime.UtcNow;
            string name = Speech.Name(r.look.callsign);
            int up = ResidentLives.House(r, now).Count, all = ResidentLives.Plan(r, 3).Count;
            var p = new CraftPage
            {
                title = (name + "\u2019s house").ToUpperInvariant(), empty = "There is nothing to do here right now. Come back later.",
                foot = up < all ? $"{up} of {all} pieces stand. {name} builds on alone as well, only slower." : "Every piece stands. There will be something else to do in a while."
            };
            if (NextPiece(r, now) is Placed next)
            {
                var kind = Pieces.Get(next.kind);
                var needs = PriceOf(next);
                bool paid = save.belongings.Has(needs);
                p.rows.Add(new CraftRow { heading = true, label = "THE NEXT PIECE" });
                p.rows.Add(new CraftRow
                {
                    item = needs[0].item, label = $"Put up {Article(kind.name)}", note = Items.List(needs), dim = !paid,
                    about = $"{(paid ? "Choose it to put it up." : "Missing: " + save.belongings.Missing(needs) + ".")}\n\nIt is {name}\u2019s house, so nothing comes back.",
                    chosen = () => Build(r, 1)
                });
                p.rows.Add(new CraftRow { item = needs[0].item, label = "Put up all you can", note = "as long as it lasts", dim = !paid, about = "One piece after another, until something is missing.", chosen = () => Build(r, 100) });
            }
            if (JobAt(r, now) is Job job)
            {
                bool paid = save.belongings.Has(job.needs);
                p.rows.Add(new CraftRow { heading = true, label = "ODD JOBS" });
                p.rows.Add(new CraftRow
                {
                    item = job.needs.Length > 0 ? job.needs[0].item : null, label = job.name, note = job.needs.Length > 0 ? Items.List(job.needs) : "free", dim = !paid,
                    about = job.about + (paid ? "" : $"\n\nMissing: {save.belongings.Missing(job.needs)}."), chosen = () => Do(r, job)
                });
            }
            Sheet(Page.None, p);
        }

        void Build(Resident r, int most)
        {
            var now = DateTime.UtcNow;
            string name = Speech.Name(r.look.callsign);
            bool stood = ResidentLives.Finished(r, now);
            int built = 0;
            while (built < most && NextPiece(r, now) is Placed next)
            {
                var needs = PriceOf(next);
                if (!save.belongings.Pay(needs)) { if (built == 0) folk.Gain("Missing: " + save.belongings.Missing(needs), false); break; }
                r.helped++;
                built++;
                Teach(Levels.Piece);
            }
            if (built == 0) return;
            colony?.Refresh(r, now);
            camping?.Raised();
            folk.Gain(built == 1 ? $"One more piece of {name}\u2019s house stands" : $"{built} more pieces of {name}\u2019s house stand");
            bool done = !stood && ResidentLives.Finished(r, now);
            if (done) { ui.Notice($"{name.ToUpperInvariant()} HAS A HOME", "YOU HELPED TO BUILD IT", 5f); Deed(4, $"Gave {name} a roof over their head"); }
            else if (Settle("house." + r.id, Soon)) Deed(2, $"Helped {name} with their house");
            if (done || Settle("helped." + r.id, Later)) Send(r, "text.helped");
            Snapshot();
            Help(r);
        }

        void Do(Resident r, Job job)
        {
            if (!save.belongings.Pay(job.needs)) { folk.Gain("Missing: " + save.belongings.Missing(job.needs), false); return; }
            r.jobAt = JobSlot(DateTime.UtcNow);
            r.jobs++;
            camping?.Raised();
            folk.Gain(job.done);
            Teach(Levels.Craft);
            Deed(2, $"Did an odd job for {Speech.Name(r.look.callsign)}");
            if (Settle("helped." + r.id, Later)) Send(r, "text.helped");
            Help(r);
        }

        /// <summary>A text from a resident about something that has happened at home.</summary>
        void Send(Resident r, string kind, string where = "")
        {
            var who = Contacts().Find(c => c.id == r.id);
            if (who == null) return;
            Whereabouts(who);
            string line = texting.Placed(kind, where, who);
            if (line != null) Write(who, line, Random.Range(3f, 9f));
        }
    }
}
