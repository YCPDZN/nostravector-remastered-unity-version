using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// What the player does to others, good and evil, and who saw it. How it moves everybody on the chart is in Companions/Morals.cs;
    /// how much each deed counts is the browser game's.
    /// </summary>
    public partial class FrontierDirector
    {
        /// <summary>Seconds before the same thing counts again: for a companion, for somebody met on the way, for a blow at an animal.</summary>
        const float Soon = 90f, Later = 600f, Again = 12f;

        /// <summary>What warms somebody on the ice, and how much of it makes a gift.</summary>
        static readonly (string item, int count)[] Gifts = { ("cloth", 2), ("coal", 2), ("wood", 4) };
        static readonly (string item, int count)[] Pockets = { ("scrap", 2), ("coal", 2), ("cloth", 1) };
        static readonly string[] Thanks = { "Thank you, friend.", "That\u2019s kind of you. Really.", "I don\u2019t know what to say. Archamus bless you.", "\u2026You mean it? Thank you. Thank you so much." };
        static readonly string[] Robbed = { "Take it, then. Just leave me be.", "Fine. Fine! Take it.", "I\u2019ll remember your face." };

        AlignmentView chartOf;
        readonly Dictionary<string, float> settled = new Dictionary<string, float>();

        void BeginConscience(UnityEngine.UIElements.VisualElement root)
        {
            save.standing ??= new Standing();
            chartOf = new AlignmentView(root, ui.Refocus);
            party.Shared = Share;
            party.Threatened = Threaten;
            party.Charted = OpenChart;
            party.Guild = ToggleGuild;
            party.Home = ToggleHome;
            Darken();
        }

        /// <summary>The line in the pause menu.</summary>
        void OpenOrders()
        {
            if (Embattled || escape.Mine) { ui.Gain("Not now", false); return; }
            party.Toggle();
        }

        // ------------------------------------------------------------ the chart

        void OpenChart()
        {
            if (ui.Sheet.Open) ui.CloseSheet();
            var people = new List<Charted>
            {
                new Charted
                {
                    id = "you", you = true, name = save.look.callsign, title = "You", at = save.standing.at,
                    dress = parent => { var a = PrologueActor.Cast("You", save.look, catalog, parent); Armoury.Dress(a, save.look, catalog, save.belongings); return a; }
                }
            };
            foreach (var c in party.All)
            {
                var file = c.file;
                var bond = save.standing.Known(file.id) ?? new Bond();
                people.Add(new Charted
                {
                    id = file.id, name = file.name.ToUpperInvariant(), title = file.title, at = bond.at, influence = bond.influence, unread = file.unread,
                    dress = parent =>
                    {
                        var a = PrologueActor.Cast(file.name, file.Look(catalog) ?? PrologueDirector.JamesLook(catalog), catalog, parent);
                        if (file.imported) a.Body.WearCape(false);
                        return a;
                    }
                });
            }
            chartOf.Show(people);
        }

        // ------------------------------------------------------------ deeds

        /// <param name="points">Above 0 for good, below for evil.</param>
        void Deed(int points, string what)
        {
            var before = save.standing.Side;
            // Whoever waits at the base, or is out of sight, has not seen it.
            var said = save.standing.Deed(points, party.All.Where(c => c.aboard || c.Near).Select(c => c.file));
            ui.Gain($"{(points > 0 ? "Heroic +" : "Villainous \u2212")}{Mathf.Abs(points)}  \u00b7  {what}", points > 0);
            foreach (var (text, good) in said) ui.Gain(text, good);
            if (save.standing.Side != before) ui.Notice("YOUR ALIGNMENT", Morals.Rank(save.standing.at), 5f);
            Darken();
            Snapshot();
        }

        /// <summary>Everybody's clothes follow what they have become.</summary>
        void Darken()
        {
            player.actor.Body.Darken(Morals.Dusk(save.standing.at));
            foreach (var c in party.Imported) c.who.actor.Body.Darken(c.Dusk);
        }

        /// <summary>False when it is too soon to do this to the same one again. Otherwise it counts from now.</summary>
        bool Settle(string what, float seconds)
        {
            if (settled.TryGetValue(what, out float until) && Time.time < until) return false;
            settled[what] = Time.time + seconds;
            return true;
        }

        bool Settled(string what) => settled.TryGetValue(what, out float until) && Time.time < until;

        /// <summary>What the player can give away. Null without anything of use.</summary>
        (string item, int count)? Gift()
        {
            foreach (var (item, count) in Gifts) if (save.belongings.Count(item) >= count) return (item, count);
            ui.Gain("Nothing to share. Cloth, coal or wood would do", false);
            return null;
        }

        void Share(Companion who)
        {
            if (Settled("share." + who.file.id)) { ui.Gain($"{who.file.First} has all {who.file.He.ToLowerInvariant()} needs for now"); return; }
            if (!(Gift() is (string item, int count) gift)) return;
            Settle("share." + who.file.id, Soon);
            save.belongings.Take(gift.item, gift.count);
            Deed(4, $"Shared your {Items.Called(gift.item)} with {who.file.First}");
        }

        void Threaten(Companion who)
        {
            if (!Settle("threat." + who.file.id, Soon)) { ui.Gain($"{who.file.First} is already wary of you"); return; }
            shake = Mathf.Max(shake, 0.35f);
            Deed(-4, $"Intimidated {who.file.First}");
        }

        /// <summary>The keys 6 and 7, for whoever stands closest.</summary>
        void QuickDeed(bool kind)
        {
            var who = party.Beside;
            if (who == null) { ui.Gain("None of your companions stands beside you", false); return; }
            if (party.Open) ui.CloseSheet();
            if (kind) Share(who); else Threaten(who);
        }

        /// <summary>In a conversation: they will not be asked twice.</summary>
        bool Undecided => !Settled("met." + talkingTo.who.id);

        void GiveThem()
        {
            if (!(Gift() is (string item, int count) gift)) return;
            Settle("met." + talkingTo.who.id, Later);
            save.belongings.Take(gift.item, gift.count);
            string name = Speech.Name(talkingTo.who.look.callsign);
            Offer(Thanks[Random.Range(0, Thanks.Length)]);
            Deed(2, $"Gave {name} {Items.List(new[] { gift })}");
        }

        void RobThem()
        {
            var who = talkingTo;
            Settle("met." + who.who.id, Later);
            var (item, count) = Pockets[Random.Range(0, Pockets.Length)];
            string name = Speech.Name(who.who.look.callsign);
            talkingTo = null;
            ui.StopTalking();
            CrowdOf(who).Dismiss(who.who.alignment == Alignment.Villain ? "You\u2019ll regret that." : Robbed[Random.Range(0, Robbed.Length)]);
            save.belongings.Add(item, count);
            ui.Gain($"+{count} {Items.Called(item)}");
            Deed(-3, $"Robbed {name}");
        }

        /// <summary>A blow landed on an animal. Nothing is ever hurt by it, but it runs for its life.</summary>
        void Hit(Kind animal)
        {
            if (animal.temper == Temper.Hunter)
            {
                if (party.All.Any(c => c.Near) && Settle("hunter", Soon)) Deed(1, "Protected your companions");
                return;
            }
            if (!Settle("animal", Again)) return;
            bool herd = animal.temper == Temper.Calm && animal.moves == Moves.Walks;
            Deed(herd ? -3 : -2, herd ? "Attacked a peaceful herd" : "Cruelty to a harmless animal");
        }

        /// <summary>Something new stands in the camp.</summary>
        void PutUp(string kind)
        {
            if (kind != "lantern" && kind != "teleporter" || save.standing.lights >= 10) return;
            save.standing.lights++;
            Deed(1, kind == "lantern" ? "Left a light for anyone passing" : "Marked the way for others");
        }
    }
}
