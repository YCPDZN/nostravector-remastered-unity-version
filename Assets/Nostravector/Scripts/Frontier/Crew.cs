using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// Residents who help with the player's own house. Whoever is asked, in a conversation, by text or from the list of pieces, beams over
    /// to wherever the player is and puts up what the building lacks: see Crafting/Finish.cs. Where nothing stands yet they begin a small
    /// house. They bring wood and stone with them; anything finer comes out of the player's bag.
    /// </summary>
    public partial class FrontierDirector
    {
        /// <summary>How many come at once, and how many pieces each of them brings the material for.</summary>
        const int MostHands = 3, Load = 12;
        /// <summary>Metres within which a building counts as the one the player means, and beyond which nobody goes on without them.</summary>
        const float MeansThis = 45f, LeftBehind = 150f;
        /// <summary>Seconds of standing about before somebody goes home, and pieces put up before a neighbour takes notice.</summary>
        const float Bored = 5f;
        const int Noticeable = 5;

        class Helper { public Resident who; public float comes, idle; public int left = Load; public Chore job; }

        readonly List<Helper> crew = new List<Helper>();
        ResidentCrowd hands;
        SiteView crewSite;
        /// <summary>Where a new house is going to stand, and the first pieces of its floor. Null when they work on what is there.</summary>
        (Vector3 at, float turn)? plot;
        readonly List<Placed> ground = new List<Placed>();
        int noticed;
        float crewIn;
        bool crewShort;

        bool Helps(Resident r) => crew.Exists(h => h.who == r);

        void OpenCrew()
        {
            hands = new GameObject("Hands").AddComponent<ResidentCrowd>();
            hands.Present = _ => crew.Where(Comes).Select(h => (h.who, CrewAt, 5f)).ToList();
            hands.Solid = p => camp.town.Around(p);
            hands.Open = p => (camp.town.Around(p) - p).sqrMagnitude < 0.0004f;
            hands.Landing = () => Flat(player.at);
            hands.Others = crowd;
            hands.scattered = true;
            hands.lost = LeftBehind;
            hands.Chore = Assign;
            hands.Worked = PutUp;
            hands.Farewell = a => speech.Say(crewSite != null && Finished(crewSite) ? "lend.finished" : "bye", a.who, a.mind);
            hands.Hammered = a => { float near = 1f - Mathf.Clamp01((a.at - Flat(player.at)).magnitude / 45f); if (near > 0f) effects.PlayOneShot(smash, 0.45f * near * near * GameSettings.Master * GameSettings.Effects); };
            hands.Beamed = (a, here) =>
            {
                Beam.Flash(a.actor.ground);
                effects.pitch = 1f;
                effects.PlayOneShot(warp, 0.32f * GameSettings.Master * GameSettings.Effects);
                if (here && !a.greeted) { a.greeted = true; hands.Say(a, speech.Say("lend.arrive", a.who, a.mind)); }
            };
            hands.Said += (agent, text) => ui.Log(agent, text);
            hands.Begin(catalog, (x, z) => { float h = planet.Height(x, z); return Mathf.Max(h, camp.town.Top(x, z, h + 0.6f)); }, speech, MostHands);
            lives.Helping = Helps;
            camp.Hands = Rows;
            camp.Made += Notice;
        }

        Vector2 CrewAt => crewSite != null ? Flat(crewSite.at) : plot.HasValue ? Flat(plot.Value.at) : Flat(player.at);

        /// <summary>Their time has come. Whoever was about already steps out of the other crowd.</summary>
        bool Comes(Helper h)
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
        string Summon(Resident r, Personality mind, Speech words, float after)
        {
            if (Helps(r)) return words.Say("lend.here", r, mind);
            if (!Neighbourly(r)) return words.Say("lend.no", r, mind);
            if (Settled("crew." + r.id)) return words.Say("lend.tired", r, mind);
            if (crew.Count >= MostHands) return words.Say("lend.crowded", r, mind);
            var (why, line) = Worksite();
            if (why != null) { ui.Gain(why, false); return words.Say(line, r, mind); }
            crew.Add(new Helper { who = r, comes = Time.time + after });
            contacts = null;
            return words.Say("lend.yes", r, mind);
        }

        static bool Building(SiteView v) => v.site.owner.Length == 0 && v.site.pieces.Exists(p => p.kind == "floor");
        bool Finished(SiteView v) => Finish.Missing(v.site, "wood", Vector2.zero, Array.Empty<Placed>()).Count == 0;

        /// <summary>Finds what there is to do near the player. When there is nothing, why not, and what a resident says to that.</summary>
        (string why, string line) Worksite()
        {
            if (folk.indoors) return ("Nobody beams anywhere in this storm", "lend.nowhere");
            if (Embattled || story.Holds || escape.Quiet || jumping || leaving) return ("This is no time to build", "lend.nowhere");
            if (crew.Count > 0) return default;
            crewSite = null; plot = null; ground.Clear();
            crewShort = false;
            var near = camp.town.Sites.Where(Building).Select(v => (v, far: v.site.pieces.Min(p => (v.Scene(p) - player.at).magnitude))).Where(s => s.far < MeansThis).OrderBy(s => s.far).Select(s => s.v).ToList();
            crewSite = near.Find(v => !Finished(v));
            if (crewSite != null) return default;
            if (near.Count > 0) return ("Your house is finished. Begin another room with a floor and a wall, and there is something to do again", "lend.done");
            if (player.swimming || !Nostravector.Hut.Spot(player.at, player.heading, planet, life, camp.town, camp.ore, out var at, out float turn)) return ("There is no flat, open ground for a house near here", "lend.nowhere");
            // Two cells where there is room for them, otherwise one.
            ground.Add(new Placed { kind = "floor" });
            var beside = at + Quaternion.Euler(0f, turn, 0f) * new Vector3(Pieces.Cell, 0f, 0f);
            if (Nostravector.Hut.Fits(ref beside, planet, life, camp.town, camp.ore) && Mathf.Abs(beside.y - at.y) < 1f) { ground.Add(new Placed { kind = "floor", x = Pieces.Cell }); at.y = Mathf.Max(at.y, beside.y); }
            plot = (at, turn);
            return default;
        }

        void AskHand(Resident r, Personality mind)
        {
            string line = Summon(r, mind, speech, 0.6f);
            if (Helps(r)) ui.Gain($"{Speech.Name(r.look.callsign)} beams over as soon as you have said goodbye");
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
        void Rows(CraftPage page)
        {
            if (save.residents.Count == 0) return;
            page.rows.Add(new CraftRow { heading = true, label = "HELPING HANDS" });
            if (crew.Count < MostHands)
                page.rows.Add(new CraftRow
                {
                    label = "Call residents to help", note = "they beam over",
                    about = "Up to three of your residents come to you and put up what your house still lacks: walls, windows, a door and the roof. Where there is no house yet they begin one.\n\nThey bring wood and stone. For anything finer they need your materials.",
                    chosen = CallAll
                });
            if (crew.Count > 0) page.rows.Add(new CraftRow { label = "Send everybody home", note = string.Join(", ", crew.Select(h => Speech.Name(h.who.look.callsign))), about = "What they have put up stays.", chosen = () => { foreach (var h in crew.ToList()) Release(h); ui.CloseSheet(); } });
        }

        void CallAll()
        {
            var (why, _) = Worksite();
            if (why != null) { ui.Gain(why, false); return; }
            var free = save.residents.Where(r => !Helps(r) && Neighbourly(r) && !Settled("crew." + r.id)).OrderBy(r => lodging.Of(r) != null ? 0 : r.helped + r.jobs > 0 ? 1 : 2).ThenBy(_ => Random.value).Take(MostHands - crew.Count).ToList();
            if (free.Count == 0) { ui.Gain("Nobody has time just now. Help somebody with their own house, and they will come to yours", false); return; }
            for (int i = 0; i < free.Count; i++) Summon(free[i], lives.Mind(free[i]), speech, 1f + i * 1.4f);
            ui.CloseSheet();
            ui.Gain($"{string.Join(", ", free.Select(r => Speech.Name(r.look.callsign)))} {(free.Count == 1 ? "is" : "are")} on the way");
        }

        /// <summary>Somebody sees the player building alone, and offers a hand.</summary>
        void Notice(string kind)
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
            ground.RemoveAll(p => crewSite != null && Finish.There(crewSite.site, p));
            if (ground.Count > 0)
            {
                var next = ground[0];
                next.matter = matter;
                return begun.Contains(next) ? new List<Chore>() : new List<Chore> { new Chore { piece = next, stand = new Vector2(next.x, -2.5f) } };
            }
            return crewSite == null ? new List<Chore>() : Finish.Missing(crewSite.site, matter, Flat(crewSite.Local(player.at)), begun);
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
                    if (all.Count > 0 && !crewShort) { crewShort = true; ui.Gain($"Your helpers have no {Items.Called(Items.Wall(all[0].piece.matter).item)} left. Put some in your bag and call them again", false); }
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
            if (piece == null) return;
            // The player may have taken the whole building down a moment ago. Then everybody goes home in Lend.
            if (crewSite != null && !camp.town.Sites.Contains(crewSite)) return;
            // Nobody is walled in: they wait until the player steps aside.
            if (Pieces.Get(piece.kind).closes && (OnPlot(new Vector2(piece.x, piece.z)) - Flat(player.at)).magnitude < 1.3f && Mathf.Abs(player.at.y - (crewSite.at.y + piece.y)) < 2f) return;
            h.job = null;
            if (crewSite != null && Finish.There(crewSite.site, piece) || !Paid(piece)) return;
            if (!Theirs(piece.matter)) save.belongings.Take(Items.Wall(piece.matter).item, Pieces.Get(piece.kind).cost);
            crewSite ??= camp.town.Found(plot.Value.at, plot.Value.at.y, plot.Value.turn);
            crewSite.site.pieces.Add(piece);
            camp.town.Redraw(crewSite);
            camp.Raised();
            h.left--;
            if (ground.All(p => Finish.There(crewSite.site, p)) && Finished(crewSite)) Ready();
        }

        /// <summary>The last piece is up.</summary>
        void Ready() =>
            tidings.Enqueue((string.Join(", ", crew.Select(h => Speech.Name(h.who.look.callsign))).ToUpperInvariant() + (crew.Count == 1 ? " HELPED YOU" : " LENT A HAND"), "YOUR HOUSE IS FINISHED"));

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
            hands.PlayerInScene = Flat(player.at);
            hands.Ring = crowd.Ring;
            hands.Tick(dt, DateTime.UtcNow);
            foreach (var h in crew) if (h.job == null && hands.Around.Exists(a => a.who == h.who && a != talkingTo)) h.idle += dt;
            if ((crewIn -= dt) > 0f || crew.Count == 0) return;
            crewIn = 0.5f;
            bool gone = crewSite != null && !camp.town.Sites.Contains(crewSite), away = (CrewAt - Flat(player.at)).magnitude > LeftBehind;
            if (gone || away || folk.indoors)
            {
                foreach (var h in crew.ToList()) Release(h);
                ui.Gain(folk.indoors ? "Your helpers get out of the storm" : "Your helpers have gone home");
                return;
            }
            foreach (var h in crew.ToList()) if (h.idle > Bored) Release(h);
        }
    }
}
