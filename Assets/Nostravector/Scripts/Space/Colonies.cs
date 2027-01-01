using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>What the people of a colony are busy with.</summary>
    public enum Toil { Trade, Mine, Guard }

    /// <summary>Somebody is on the way to take one of the player's worlds, or to rob it.</summary>
    [Serializable]
    public class Assault
    {
        /// <summary>As "system/world". Empty for nobody.</summary>
        public string at = "";
        /// <summary>The realm behind it. Empty for raiders.</summary>
        public string by = "";
        /// <summary>Seconds until it is decided without the player.</summary>
        public float left;
        /// <summary>Somebody has been told that there is not much time.</summary>
        public bool warned;
    }

    /// <summary>
    /// What worlds of one's own are good for. Every five minutes they pay, and bring something in that is made or found there. A governor gets more out of a world, and a world can trade, mine or
    /// guard itself. Now and then somebody comes for one: raiders, a realm that the player is at war with, or a resistance. Whoever lands there in time beats them off; otherwise the world
    /// stands on its own. The first worlds pay the most, so that hundreds of them at once do not make money worthless.
    /// </summary>
    public partial class Diplomacy
    {
        public const float Payday = 300f, Warning = 420f;

        static int Base(int nth) => nth < 10 ? 400 : nth < 50 ? 200 : 40;
        /// <summary>How much more a world yields under whoever governs it.</summary>
        public float Skill(Dominion d) => d.governor.StartsWith("comp:", StringComparison.Ordinal) ? 1.5f
            : d.governor.StartsWith("res:", StringComparison.Ordinal) && save.residents?.Find(r => "res:" + r.id == d.governor) is Resident r ? 1.25f + Mathf.Min(Residents.Level(r, DateTime.UtcNow), 100) * 0.003f : d.governor.Length > 0 ? 1.15f : 1f;

        /// <summary>A bad day for a world: it was robbed, and has nothing to give until then.</summary>
        static bool Hurt(Dominion d) => d.hurt > 0;

        public int Income(Dominion d) => Income(d, State.worlds.IndexOf(d));
        int Income(Dominion d, int nth) => Hurt(d) ? 0 : Mathf.RoundToInt(Base(nth) * Skill(d) * (d.toil == Toil.Trade ? 1f : 0.4f) * (d.at == Carax || d.at == Earth ? 5f : 1f) * (Restless(d) ? 0.5f : 1f) / 5f) * 5;
        public int Income() { int all = 0; for (int i = 0; i < State.worlds.Count; i++) all += Income(State.worlds[i], i); return all; }

        /// <summary>Those who were subjugated still fight for it.</summary>
        public bool Restless(Dominion d) => d.from.Length > 0 && State.treaties.Exists(t => t.with == d.from && t.terms == Terms.Subjugated);

        static readonly string[] Plain = { "iron", "coal" };
        /// <summary>What there is to be had on a world: the common thing and the rare one.</summary>
        public static string[] Goods(StarWorld w) => w == null ? Plain : w.id == "carax" ? new[] { "obsidian", "carax" } : (w.kind, w.sort) switch
        {
            ("earth", "ocean") => new[] { "cloth", "lapis" }, ("earth", _) => new[] { "wood", "emerald" }, ("desert", "lava") => new[] { "obsidian", "ruby" }, ("desert", _) => new[] { "stone", "gold" },
            ("venus", _) => new[] { "coal", "sunstone" }, ("ice", _) or (_, "frozen") => new[] { "crystal", "sapphire" }, _ => w.seed % 5 == 0 ? new[] { "iron", "diamond" } : Plain
        };

        /// <summary>The five minutes are over. Everything comes in at once, and in one line.</summary>
        public bool Yields(float dt)
        {
            if (State.worlds.Count == 0) { State.paid = 0f; return false; }
            if ((State.paid += dt) < Payday) return false;
            State.paid = 0f;
            int credits = 0;
            var found = new Dictionary<string, float>();
            for (int i = 0; i < State.worlds.Count; i++)
            {
                var d = State.worlds[i];
                credits += Income(d, i);
                if (Hurt(d)) { d.hurt--; continue; }
                if (d.toil == Toil.Guard) continue;
                var goods = Goods(At(d.at).world);
                float much = (i < 10 ? 2f : i < 50 ? 0.8f : 0.15f) * Skill(d) * (d.toil == Toil.Mine ? 3f : 0.5f);
                found[goods[0]] = (found.TryGetValue(goods[0], out float had) ? had : 0f) + much;
                found[goods[1]] = (found.TryGetValue(goods[1], out had) ? had : 0f) + much * 0.2f;
            }
            save.space.credits += credits;
            var those = new List<string>();
            foreach (var g in found.OrderByDescending(g => g.Value))
            {
                // What does not make a whole one is a matter of luck
                int whole = Mathf.FloorToInt(g.Value) + (Random.value < g.Value % 1f ? 1 : 0);
                int room = Stored - Belongings.Count(State.stores, g.Key);
                whole = Mathf.Min(whole, room);
                if (whole <= 0) continue;
                Belongings.Add(State.stores, g.Key, whole);
                those.Add($"{whole} {Items.Get(g.Key).name.ToLowerInvariant()}");
            }
            Say($"{(State.worlds.Count == 1 ? "Your colony" : $"Your {State.worlds.Count} worlds")}  \u00b7  +{credits:N0} credits" + (those.Count > 0 ? $"  \u00b7  {string.Join(", ", those.Take(3))}{(those.Count > 3 ? " and more" : "")} in the stores" : ""), true);
            return true;
        }
        /// <summary>No more of one thing than this lies in the stores.</summary>
        const int Stored = 200;

        /// <summary>Everything in the stores goes into the bag.</summary>
        public int Fetches()
        {
            int many = 0;
            foreach (var s in State.stores) { save.belongings.Add(s.id, s.count); many += s.count; }
            State.stores.Clear();
            return many;
        }

        static readonly string[] Names_ =
        {
            "Ada Lindqvist", "Omar Haddad", "Ingrid Solberg", "Tomas Varga", "Mei Tanaka", "Ravi Anand", "Lucia Ferro", "Kofi Mensah", "Elena Petrova", "Sam Okafor", "Noor Rahman", "Jonas Weber", "Aiko Mori", "Pavel Novak", "Zara Malik", "Diego Ruiz",
            "Freya Holm", "Malik Diallo", "Hana Cho", "Oskar Lund", "Priya Nair", "Leo Marchetti", "Amara Nwosu", "Viktor Ilic"
        };
        /// <summary>Somebody for every world that has nobody.</summary>
        public int Fills()
        {
            int many = 0;
            foreach (var d in State.worlds) if (d.governor.Length == 0) { d.governor = "name:" + Names_[(Dice(d.at) + (uint)many) % Names_.Length]; many++; }
            if (many > 0) Fly(save);
            return many;
        }

        // ------------------------------------------------------------ somebody comes for one of them

        public bool Attacked => State.assault.at.Length > 0;
        public bool AttackedAt(StarSystem s, StarWorld w) => Attacked && s != null && w != null && State.assault.at == Key(s, w);
        public Faction Attacker => State.assault.by.Length == 0 ? null : Faction.Get(State.assault.by);
        public string Attackers => Attacker is Faction f ? NameOf(f) : "Raiders";

        /// <summary>How likely a world stands on its own.</summary>
        public float Odds(Dominion d) => Mathf.Clamp(0.35f + (d.governor.Length == 0 ? 0f : d.governor.StartsWith("name:", StringComparison.Ordinal) ? 0.1f : 0.2f) + (d.toil == Toil.Guard ? 0.4f : 0f), 0f, 0.95f);

        /// <summary>The clock of whoever is coming, and of whoever comes next.</summary>
        /// <param name="there">The player stands on that world and sees to it.</param>
        public bool Besieged(float dt, bool there)
        {
            var a = State.assault;
            if (!Attacked)
            {
                if (State.worlds.Count == 0) return false;
                if (State.calm <= 0f) State.calm = Random.Range(540f, 900f);
                if ((State.calm -= dt) > 0f) return false;
                State.calm = 0f;
                // A realm at war with the player comes for what it can get; the restless come for what was theirs; and raiders go where nobody guards anything
                var foes = State.wars.Where(w => !w.won && w.aim != WarAim.Crush).Select(w => Faction.Get(w.with)).Where(f => f != null).ToList();
                var upset = State.worlds.Where(Restless).ToList();
                float dice = Random.value;
                Dominion on;
                string by = "";
                if (foes.Count > 0 && dice < 0.6f) { var f = foes[Random.Range(0, foes.Count)]; by = f.id; var old = State.worlds.Where(d => d.from == f.id).ToList(); on = old.Count > 0 ? old[Random.Range(0, old.Count)] : State.worlds[Random.Range(0, State.worlds.Count)]; }
                else if (upset.Count > 0 && dice < 0.85f) { on = upset[Random.Range(0, upset.Count)]; by = on.from; }
                else on = State.worlds.Where(d => !Hurt(d)).OrderBy(d => (d.toil == Toil.Guard ? 1f : 0f) + Random.value).FirstOrDefault();
                var (s, w) = At(on?.at ?? "");
                // Nobody gets at a station, or through the gates of Carax
                if (w == null || w.kind is "station" or "gas" || on.at is Carax or Earth || Galaxies.Spira == s.id) { State.calm = 60f; return false; }
                State.assault = new Assault { at = on.at, by = by, left = Warning };
                Tell(Attackers, $"{w.name.ToUpperInvariant()} IS UNDER ATTACK", $"{s.name}. Land there within {Mathf.RoundToInt(Warning / 60f)} minutes, or it stands on its own");
                return true;
            }
            var mine = State.worlds.Find(d => d.at == a.at);
            if (mine == null) { State.assault = new Assault(); return true; }
            if (there) return false;
            a.left -= dt;
            if (a.left < 120f && !a.warned) { a.warned = true; Say($"{At(a.at).world?.name} cannot hold out much longer", false); }
            if (a.left > 0f) return false;
            Ends(mine, Random.value < Odds(mine), false);
            return true;
        }

        /// <summary>The attack is over.</summary>
        /// <param name="there">The player was.</param>
        public void Ends(Dominion d, bool held, bool there)
        {
            string who = Attackers, by = State.assault.by;
            var (_, w) = At(d.at);
            string name = (w?.name ?? d.at).ToUpperInvariant();
            State.assault = new Assault();
            State.calm = 0f;
            if (held)
            {
                int thanks = there ? 2500 : 0;
                save.space.credits += thanks;
                Tell(there ? $"{who} will think twice" : Governor(d) is string g ? $"Governor {g} held out" : "Its people held out on their own", $"{name} STANDS", there ? $"+{thanks:N0} credits from its people" : "");
                if (there) Teach(250f);
                if (Faction.Get(by) is Faction beaten && Fights(beaten)) Score(beaten, there ? PerWorld : PerShip, $"{w?.name} held");
                return;
            }
            // A resistance has nowhere to fly a flag: it takes what it can carry
            if (by.Length > 0 && Faction.Get(by) is Faction f && !Gone(f))
            {
                State.worlds.Remove(d);
                Hand(d.at, f.id, "", true);
                Tell(who, $"{name} IS LOST", "It is theirs now. Win the war, and it comes back");
                News($"{who} took {w?.name} from you");
                Names();
                Fly(save);
                return;
            }
            d.hurt = 3;
            int gone = 0;
            foreach (var s in State.stores.ToList()) { int part = s.count / 2; gone += part; Belongings.Take(State.stores, s.id, part); }
            Tell(who, $"{name} WAS ROBBED", $"It has nothing to give for a while{(gone > 0 ? ", and half of the stores is gone" : "")}");
        }
    }
}
