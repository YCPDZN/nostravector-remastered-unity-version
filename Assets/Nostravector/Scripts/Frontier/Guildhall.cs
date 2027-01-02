using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// The player's guild out in the world: who is asked to join, who walks along, and where all of them live. Whoever is told to follow
    /// beams over and keeps up on foot, and beams after the player where that is not enough. When the player likes a place, the whole
    /// guild moves there: see Residents/Guild.cs for what is kept and Residents/Colony.cs for the houses.
    /// </summary>
    public partial class FrontierDirector
    {
        /// <summary>Metres from the lantern in Antarctica in which there is no sense in a base of one's own, and seconds in the air until those on foot are left behind.</summary>
        const double ByTheLantern = 400.0;
        const float Aloft = 1.6f;

        ResidentCrowd band;
        Colony colony;
        /// <summary>Who says something when they have arrived, so that not all of them do.</summary>
        readonly HashSet<string> heralds = new HashSet<string>();
        int bandMost;
        float aloft, beamedAt = -1f, colonyIn;
        bool guilding;

        Guild Ours => save.guild;
        /// <summary>The residents, and those who are only in the guild.</summary>
        IEnumerable<Resident> Everyone => save.residents.Concat(Ours.recruits);
        bool Follows(Resident r) => lives.Follows(r);
        Resident Someone(string id) => Ours.Person(id, save.residents);

        void OpenGuild(bool rich)
        {
            Ours.Tidy(save.residents);
            bandMost = rich ? 6 : 3;
            colony = new Colony(planet, camp.town, Ours, Someone, houses.Says);
            colony.Raise(DateTime.UtcNow);
            band = new GameObject("Guild").AddComponent<ResidentCrowd>();
            band.escort = band.scattered = true;
            band.Present = _ => Marching ? Newcomers.Concat(Ours.People(save.residents)).Distinct().Where(Steps).Take(bandMost).Select(r => (r, Flat(player.at), 5f)).ToList() : new List<(Resident, Vector2, float)>();
            band.Solid = p => camp.town.Around(p);
            band.Open = p => (camp.town.Around(p) - p).sqrMagnitude < 0.0004f;
            band.Landing = () => Flat(player.at);
            band.Others = crowd;
            band.Farewell = a => speech.Say(Ours.Has(a.who.id) ? "guild.stay" : "bye", a.who, a.mind);
            band.Beamed = (a, here) =>
            {
                Beam.Flash(a.actor.ground);
                // Six of them at once are loud enough as one.
                if (Time.time - beamedAt > 0.3f) { beamedAt = Time.time; effects.pitch = 1f; effects.PlayOneShot(warp, 0.24f * GameSettings.Master * GameSettings.Effects); }
                if (here && heralds.Remove(a.who.id)) band.Say(a, speech.Say(IsNew(a.who) ? "greet" : "guild.arrive", a.who, a.mind));
            };
            band.Said += (agent, text) => ui.Log(agent, text);
            // They wade through a ford, and do not walk along the bottom of the sea.
            band.Begin(catalog, (x, z) => { float h = Mathf.Max(planet.Height(x, z), Planet.SeaLevel(x, z) - 0.8f); return Mathf.Max(h, camp.town.Top(x, z, h + 0.6f)); }, speech, bandMost);
            lives.Visiting = IsNew;
            folk.Taken = id => Ours.Has(id) || Town(id) != null;
            folk.Settled = Settled;
            folk.crowd.Must = r => Rents(r) || lodging.Of(r) != null;
        }

        /// <summary>The player goes on foot, and nothing happens that is only between a few.</summary>
        bool Marching => !camp.Driving && !player.swimming && aloft < Aloft && !story.Holds && !escape.Quiet && !escape.Mine && !escape.Chased && !escape.Fights && !jumping && !leaving && !folk.indoors;

        /// <summary>Whether somebody walks with the player now. Whoever was about already steps out of the other crowd.</summary>
        bool Steps(Resident r)
        {
            if (!Follows(r) || Helps(r)) return false;
            if (talkingTo?.who.id == r.id && !band.Around.Contains(talkingTo)) return false;
            foreach (var c in new[] { crowd, folk.crowd })
            {
                if (c.Fights(r.id)) return false;
                // Somebody met in a town is another person there than the one the save knows, with the same id.
                var a = c.Around.Find(o => o.who.id == r.id);
                if (a != null && c.Vanish(a.who) is Vector3 stood) Beam.Flash(stood);
            }
            return true;
        }

        void March(float dt)
        {
            aloft = player.airborne ? aloft + dt : 0f;
            if (!Marching)
                foreach (var a in band.Around.ToList())
                    if (a != band.Listener && !band.Fights(a) && band.Vanish(a.who) is Vector3 stood && !story.Holds && !escape.Mine) Beam.Flash(stood);
            band.PlayerInScene = Flat(player.at);
            band.hurry = player.Pace;
            band.Ring = crowd.Ring;
            band.Tick(dt, DateTime.UtcNow);
            if ((colonyIn -= dt) <= 0f) { colonyIn = 0.2f; colony.Tick(DateTime.UtcNow); }
            guilding &= ui.Sheet.Open;
        }

        // ------------------------------------------------------------ joining

        /// <summary>The player's own residents always do. Of the others most do, and villains only seldom.</summary>
        static bool Joins(Resident r) => !(r is Stranger) || Nature.Has(r, "loyal") || r.alignment == Alignment.Hero || Residents.Hash(r.id + "|guild") < (r.alignment == Alignment.Villain ? 0.35f : 0.68f);

        /// <summary>In a conversation. The first one who is asked makes it a guild.</summary>
        void Recruit()
        {
            var (r, mind) = (talkingTo.who, talkingTo.mind);
            var words = SpeechOf(talkingTo);
            if (Ours.Full) { Offer(words.Say("guild.full", r, mind)); ui.Gain($"{Ours.name} has {Guild.Most} members, and that is as many as there can be", false); return; }
            if (!Joins(r)) { Settle("guild." + r.id, 3600f); Offer(words.Say("guild.no", r, mind)); return; }
            if (!Ours.Formed) FormGuild(Speech.Name(save.look.callsign) + "\u2019s Guild");
            Enter(r);
            AboutGuild(words.Say("guild.yes", r, mind));
        }

        void FormGuild(string name)
        {
            Ours.name = name.Length > Guild.LongestName ? name.Substring(0, Guild.LongestName).TrimEnd() : name;
            tidings.Enqueue(("A GUILD HAS BEEN FORMED", Ours.name));
        }

        void Enter(Resident r)
        {
            bool moving = Ours.Moving;
            if (r is Stranger s ? Ours.Enlist(s, DateTime.UtcNow) == null : !Ours.Join(r.id)) return;
            Ours.Of(r.id).follows = moving;
            ui.Gain($"{Speech.Name(r.look.callsign)} has joined {Ours.name}");
            Rearranged();
        }

        void Expel(string id)
        {
            var r = Someone(id);
            if (r == null) return;
            Ours.Leave(id);
            ui.Gain($"{Speech.Name(r.look.callsign)} has left {Ours.name}", false);
            Rearranged();
        }

        /// <summary>Somebody came, went or moved.</summary>
        void Rearranged()
        {
            contacts = null;
            colony.Raise(DateTime.UtcNow);
            Snapshot();
        }

        // ------------------------------------------------------------ following

        /// <param name="one">Null for all of them.</param>
        void Muster(Resident one, bool follow)
        {
            var told = Ours.members.Where(m => one == null || m.id == one.id).ToList();
            foreach (var m in told) m.follows = follow;
            heralds.Clear();
            if (follow && told.Count > 0) heralds.Add(told[Random.Range(0, told.Count)].id);
            contacts = null;
            Snapshot();
        }

        void MusterAll(bool follow)
        {
            Muster(null, follow);
            ui.CloseSheet();
            ui.Gain(!follow ? $"{Ours.name} goes back to {(Ours.based ? "the base" : "the lantern in Antarctica")}" : folk.indoors ? $"{Ours.name} will join you after the storm" : $"{Ours.name} is coming with you" + (Ours.members.Count > bandMost ? $". {bandMost} walk beside you, the others keep close" : ""));
        }

        // ------------------------------------------------------------ a new base

        /// <summary>Why nobody can settle where the player stands. Null when they can.</summary>
        string Unfit()
        {
            if (camp.Driving) return "Get out of the rover first";
            if (player.airborne || player.swimming) return "Stand on firm ground first";
            if (folk.indoors || Embattled || story.Holds || escape.Quiet || escape.Mine || jumping || leaving) return "This is no time to move house";
            if (planet.FromHome(player.at) < ByTheLantern) return "This close to the lantern everybody lives together already";
            if (Sights.Covers(planet.DirectionAt(player.at))) return "Somebody else lives here already. Go a little further out";
            return null;
        }

        /// <summary>The whole guild moves to where the player stands.</summary>
        void SettleHere()
        {
            ui.CloseSheet();
            string why = Unfit();
            if (why != null) { ui.Gain(why, false); return; }
            var (latitude, longitude) = planet.PlaceOf(player.at);
            var plots = colony.Survey(latitude, longitude);
            if (plots == null) { ui.Gain("There is not enough dry, level ground for everybody\u2019s house here", false); return; }
            Ours.Settle(latitude, longitude, WorldPlaces.Region(latitude, longitude) ?? WorldPlaces.Continent(latitude, longitude), plots, DateTime.UtcNow);
            Moved();
            ui.Notice($"{Ours.name.ToUpperInvariant()} HAS A NEW HOME", Ours.place.ToUpperInvariant(), 6f);
            ui.Gain("They have brought their houses along. Give them a few minutes to put them up");
        }

        void BackToTheLantern()
        {
            ui.CloseSheet();
            Ours.Return();
            Moved();
            ui.Gain($"{Ours.name} moves back to the lantern in Antarctica");
        }

        void Moved()
        {
            // Those who walked along stay where they are, only that this is home now.
            foreach (var a in band.Around.ToList()) if (a != band.Listener && !band.Fights(a)) band.Vanish(a.who);
            Rearranged();
            camp.town.Look(player.at);
            Gather(false);
        }

        // ------------------------------------------------------------ in a conversation

        /// <summary>What there is to say about the guild, to somebody who is in it.</summary>
        void AboutGuild(string line)
        {
            var (r, mind) = (talkingTo.who, talkingTo.mind);
            var words = SpeechOf(talkingTo);
            var choices = new List<(string, Action)>();
            if (Ours.Follows(r.id)) choices.Add(("You can go home now.", () => { Muster(r, false); AboutGuild(words.Say("guild.stay", r, mind)); }));
            else choices.Add(("Follow me.", () => { Muster(r, true); AboutGuild(words.Say("guild.follow", r, mind)); }));
            choices.Add(("How do you like it in the guild?", () => AboutGuild(words.Say("guild.life", r, mind))));
            choices.Add(("It\u2019s better if you leave the guild.", () => { string said = words.Say("guild.out", r, mind); Expel(r.id); Offer(said); }));
            choices.Add(("Let\u2019s talk about something else.", () => Offer(words.Say("toPlayer", r, mind))));
            choices.Add(("Goodbye.", StopTalking));
            talkingTo.actor.Body.Speak(null, line, line.Length * 0.055f);
            ui.Talk(talkingTo, line, choices.ToArray());
        }

        /// <summary>The line about it among all the others. Null when they have said no a moment ago.</summary>
        (string, Action)? GuildChoice()
        {
            var (r, mind) = (talkingTo.who, talkingTo.mind);
            if (Ours.Has(r.id)) return ("About our guild\u2026", () => AboutGuild(SpeechOf(talkingTo).Say("guild.life", r, mind)));
            if (Settled("guild." + r.id)) return null;
            return (Ours.Formed ? $"Do you want to join {Ours.name}?" : "Shall we form a guild?", Recruit);
        }

        // ------------------------------------------------------------ the page of the guild

        /// <summary>U, a line in the pause menu, or the last line of the orders.</summary>
        void ToggleGuild()
        {
            if (guilding && ui.Sheet.Open) { ui.CloseSheet(); return; }
            if (camp.Building) camp.ToggleBuilding();
            ShowGuild();
        }

        void Page(CraftPage page) { ui.Sheet.Show(page); guilding = true; homing = false; }

        void ShowGuild()
        {
            if (!Ours.Formed)
            {
                var none = new CraftPage { title = "GUILD", foot = $"Up to {Guild.Most} members: your residents, and anybody you meet who says yes." };
                none.rows.Add(new CraftRow
                {
                    label = "Form a guild", chosen = () => NameGuild("GUILD", "", name => { FormGuild(name); Snapshot(); }),
                    about = "A guild goes where you go. Tell its members to follow you, look at the world together, and when you find a place you like, move everybody\u2019s home there."
                });
                Page(none);
                return;
            }
            int following = Ours.members.Count(m => m.follows);
            var page = new CraftPage { title = Ours.name.ToUpperInvariant(), foot = $"{Ours.members.Count} of {Guild.Most} members, {following} with you.   Base: {(Ours.based ? Ours.place : "the lantern in Antarctica")}." };
            if (Ours.members.Count > 0)
            {
                page.rows.Add(new CraftRow { heading = true, label = "EVERYBODY" });
                page.rows.Add(new CraftRow { label = "Follow me", note = following == Ours.members.Count ? "now" : "", about = $"They beam over from wherever they are and walk along with you, up to {bandMost} beside you and the others close by. When you drive, swim, fly or take a teleporter they catch up afterwards.", chosen = () => MusterAll(true) });
                page.rows.Add(new CraftRow { label = "Go back to the base", note = following == 0 ? "now" : "", about = "They go home and get on with their own lives.", chosen = () => MusterAll(false) });
            }
            string unfit = Unfit();
            page.rows.Add(new CraftRow { heading = true, label = "WHERE YOU LIVE" });
            page.rows.Add(new CraftRow
            {
                label = "Make this our base", dim = unfit != null, note = unfit == null ? "here" : "", chosen = SettleHere,
                about = (unfit != null ? unfit + ".\n\n" : "") + "Everybody moves to where you stand now. They bring their houses along and put them up around a lantern, and this is where you meet them from now on. You can move again whenever you like.\n\nWhat you have built yourself stays where it is."
            });
            if (Ours.based) page.rows.Add(new CraftRow { label = "Move back to Antarctica", about = "Everybody returns to their old plots around the lantern by the station.", chosen = BackToTheLantern });
            page.rows.Add(new CraftRow { heading = true, label = "MEMBERS" });
            var now = DateTime.UtcNow;
            foreach (var r in Ours.People(save.residents).ToList())
            {
                string id = r.id;
                page.rows.Add(new CraftRow { label = Speech.Name(r.look.callsign), note = Ours.Follows(id) ? "with you" : "", about = $"Level {Residents.Level(r, now)}  \u00b7  {r.look.People}  \u00b7  {r.alignment}\n\n{lives.Words(r, now)}.\n\n{lives.Mind(r).Summary}", chosen = () => ShowMember(id) });
            }
            page.rows.Add(new CraftRow { label = "Invite a resident", note = Ours.Full ? "full" : "", dim = Ours.Full || save.residents.All(r => Ours.Has(r.id)), about = "Your residents join wherever they are. To invite anybody else, talk to them.", chosen = ShowInvitations });
            page.rows.Add(new CraftRow { heading = true, label = "THE GUILD" });
            page.rows.Add(new CraftRow { label = "Change its name", chosen = () => NameGuild("GUILD", Ours.name, name => { Ours.name = name; Rearranged(); }) });
            page.rows.Add(new CraftRow { label = "Disband it", about = "Your residents go back to Antarctica, and everybody you met on the way goes their own way for good.", chosen = AskDisband });
            Page(page);
        }

        void NameGuild(string title, string before, Action<string> then)
        {
            ui.Sheet.Write(title, "What is your guild called?", before, Guild.LongestName, name =>
            {
                if (name.Length > 0) then(name);
                ShowGuild();
            });
            guilding = true;
        }

        void ShowMember(string id)
        {
            var r = Someone(id);
            if (r == null || !Ours.Has(id)) { ShowGuild(); return; }
            string name = Speech.Name(r.look.callsign);
            bool with = Ours.Follows(id);
            var page = new CraftPage { title = name.ToUpperInvariant(), foot = lives.Words(r, DateTime.UtcNow) + "." };
            page.rows.Add(new CraftRow { label = with ? "Go back to the base" : "Follow me", about = with ? $"{name} goes home." : $"{name} beams over and walks along with you.", chosen = () => { Muster(r, !with); ShowMember(id); } });
            page.rows.Add(new CraftRow { label = "Leave the guild", about = Ours.IsRecruit(id) ? $"You met {name} on the way. Without the guild you may never meet again." : $"{name} stays your resident, and lives in Antarctica again.", chosen = () => { Expel(id); ShowGuild(); } });
            page.rows.Add(new CraftRow { label = "Back", chosen = ShowGuild });
            Page(page);
        }

        void ShowInvitations()
        {
            if (Ours.Full) { ui.Gain($"{Ours.name} is full", false); return; }
            var page = new CraftPage { title = "INVITE", foot = $"{Ours.members.Count} of {Guild.Most} members.", empty = "None of your residents is left to invite. Talk to people in the cities and on the road." };
            page.rows.Add(new CraftRow { label = "Back", chosen = ShowGuild });
            var now = DateTime.UtcNow;
            foreach (var r in save.residents.Where(r => !Ours.Has(r.id)))
            {
                var one = r;
                page.rows.Add(new CraftRow { label = Speech.Name(r.look.callsign), note = $"level {Residents.Level(r, now)}", about = $"{r.look.People}  \u00b7  {r.alignment}\n\n{lives.Words(r, now)}.\n\n{lives.Mind(r).Summary}", chosen = () => { Enter(one); if (Ours.Full) ShowGuild(); else ShowInvitations(); } });
            }
            Page(page);
        }

        void AskDisband()
        {
            var page = new CraftPage { title = "DISBAND " + Ours.name.ToUpperInvariant() + "?", foot = "This cannot be undone." };
            page.rows.Add(new CraftRow { label = "Keep it", chosen = ShowGuild });
            page.rows.Add(new CraftRow
            {
                label = "Disband it", about = "Your residents go back to Antarctica, and everybody you met on the way goes their own way for good.",
                chosen = () =>
                {
                    string name = Ours.name;
                    ui.CloseSheet();
                    Ours.Disband();
                    Moved();
                    ui.Gain($"{name} is no more", false);
                }
            });
            Page(page);
        }
    }
}
