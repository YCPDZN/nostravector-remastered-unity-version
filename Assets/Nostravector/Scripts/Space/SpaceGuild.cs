using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// The player's guild among the stars: the same as on Earth (Frontier/Guildhall.cs). Whoever is told to follow beams over on every
    /// world and in every station, people of space can be asked to join, and the whole guild can move its houses to another world.
    /// </summary>
    public partial class SpaceDirector
    {
        /// <summary>Seconds in the air until those on foot are left behind.</summary>
        const float Winged = 1.6f;

        ResidentCrowd band;
        /// <summary>Their houses, on the world they live on.</summary>
        Colony colony;
        /// <summary>Who says something when they have arrived, so that not all of them do.</summary>
        readonly HashSet<string> heralds = new HashSet<string>();
        int bandMost;
        float aloft, beamedAt = -1f, colonyIn;
        bool welcomed;

        Guild Ours => save.guild;
        Resident Someone(string id) => Ours.Person(id, save.residents);
        ResidentCrowd CrowdOf(ResidentAgent who) => band.Around.Contains(who) ? band : hands.Around.Contains(who) ? hands : crowd;
        Speech SpeechOf(ResidentAgent who) => who.who is Stranger ? words : own;

        void OpenBand()
        {
            Ours.Tidy(save.residents);
            bandMost = Living > 4 ? 6 : 3;
            band = new GameObject("Guild").AddComponent<ResidentCrowd>();
            band.escort = band.scattered = true;
            band.digs = false;
            band.Present = _ => Marching ? Newcomers.Concat(Ours.People(save.residents)).Distinct().Where(Comes).Take(bandMost).Select(r => (r, Flat(feet), 5f)).ToList() : new List<(Resident, Vector2, float)>();
            band.Solid = p => Clear(p, true);
            band.Open = p => (Clear(p, true) - p).sqrMagnitude < 0.01f;
            band.Landing = () => Flat(feet);
            band.Others = crowd;
            band.Led = Guards;
            band.Way = (from, to) => cave != null ? cave.Toward(from, to) : decks != null ? decks.Toward(deck, from, to) : to;
            band.Farewell = a => own.Say(Ours.Has(a.who.id) ? "guild.stay" : "bye", a.who, a.mind);
            band.Beamed = (a, here) =>
            {
                Beam.Flash(a.actor.ground);
                // Six of them at once are loud enough as one.
                if (Time.time - beamedAt > 0.3f) { beamedAt = Time.time; Sound(warp, 0.24f); }
                if (here && heralds.Remove(a.who.id)) band.Say(a, own.Say(IsNew(a.who) ? "greet" : "guild.arrive", a.who, a.mind));
            };
            band.Said += (a, text) => folk.Log(a, text);
            // They wade, and do not walk along the bottom of the sea.
            band.Begin(catalog, (x, z) => haunt?.on == null ? Footing(x, z) : Mathf.Max(Floor_(x, z), haunt.world.Sea(x, z) - 0.8f), own, bandMost);
            band.gameObject.SetActive(false);
            lives.Visiting = IsNew;
        }

        /// <summary>The player goes on foot, or stands in a scene below the ground, where nobody leaves in the middle of it.</summary>
        bool Marching => (doing is Doing.Walks or Doing.Ashore || doing == Doing.Delves && staged && cave != null) && walker != null && !Driving && !swims && aloft < Winged && !leaving && !dozes;

        /// <summary>Whether somebody walks with the player now. Whoever was about already steps out of the other crowd.</summary>
        bool Comes(Resident r)
        {
            // A galaxy away there is nobody but Javek
            if (Far_) return false;
            if (!lives.Follows(r) || ambush.Has(r) || Helps(r)) return false;
            if (talkingTo?.who.id == r.id && !band.Around.Contains(talkingTo)) return false;
            // Somebody met in a town is another person there than the one the save knows, with the same id.
            var a = crowd.Around.Find(o => o.who.id == r.id);
            if (a == null) return true;
            if (crowd.Fights(a)) return false;
            if (crowd.Vanish(a.who) is Vector3 stood) Beam.Flash(stood);
            return true;
        }

        void March(float dt)
        {
            aloft = airborne ? aloft + dt : 0f;
            if (!Marching)
                foreach (var a in band.Around.ToList())
                    if (a != band.Listener && !band.Fights(a) && band.Vanish(a.who) is Vector3 stood) Beam.Flash(stood);
            band.PlayerInScene = Flat(feet);
            band.hurry = going.magnitude;
            band.Ring = crowd.Ring;
            band.Tick(dt, DateTime.UtcNow);
            if (colony == null) return;
            if ((colonyIn -= dt) <= 0f) { colonyIn = 0.2f; colony.Tick(DateTime.UtcNow); }
            if (!welcomed && colony.Hearth is Vector3 hearth && (hearth - feet).magnitude < 45f) { welcomed = true; ui.Notice("WELCOME HOME", Ours.name.ToUpperInvariant(), 4f); }
        }

        /// <summary>Whom one can speak to: one of the guild, or somebody else who stands closer.</summary>
        ResidentAgent Nearest()
        {
            var ours = band.Nearest(Reach);
            var helper = hands.Nearest(ours != null ? (ours.at - band.Player).magnitude : Reach) ?? ours;
            return crowd.Nearest(helper != null ? (helper.at - crowd.Player).magnitude : Reach) ?? helper;
        }

        // ------------------------------------------------------------ joining

        /// <summary>The player's own residents always do. Of the others most do, and villains only seldom.</summary>
        static bool Joins(Resident r) => !(r is Stranger) || Nature.Has(r, "loyal") || r.alignment == Alignment.Hero || Residents.Hash(r.id + "|guild") < (r.alignment == Alignment.Villain ? 0.35f : 0.68f);

        /// <summary>In a conversation. The first one who is asked makes it a guild.</summary>
        void Recruit()
        {
            var (r, mind) = (talkingTo.who, talkingTo.mind);
            var speech = SpeechOf(talkingTo);
            if (Ours.Full) { Offer(speech.Say("guild.full", r, mind)); folk.Gain($"{Ours.name} has {Guild.Most} members, and that is as many as there can be", false); return; }
            if (!Joins(r)) { settled["guild." + r.id] = Time.time + 3600f; Offer(speech.Say("guild.no", r, mind)); return; }
            if (!Ours.Formed) FormGuild(Speech.Name(save.look.callsign) + "\u2019s Guild");
            Enrol(r);
            AboutGuild(speech.Say("guild.yes", r, mind));
        }

        void FormGuild(string name)
        {
            Ours.name = name.Length > Guild.LongestName ? name.Substring(0, Guild.LongestName).TrimEnd() : name;
            ui.Notice("A GUILD HAS BEEN FORMED", Ours.name.ToUpperInvariant(), 5f);
        }

        void Enrol(Resident r)
        {
            bool moving = Ours.Moving;
            if (r is Stranger s ? Ours.Enlist(s, DateTime.UtcNow) == null : !Ours.Join(r.id)) return;
            Ours.Of(r.id).follows = moving;
            folk.Gain($"{Speech.Name(r.look.callsign)} has joined {Ours.name}");
            Rearranged();
        }

        void Expel(string id)
        {
            var r = Someone(id);
            if (r == null) return;
            Ours.Leave(id);
            folk.Gain($"{Speech.Name(r.look.callsign)} has left {Ours.name}", false);
            Rearranged();
        }

        /// <summary>Somebody came, went or moved.</summary>
        void Rearranged()
        {
            contacts = null;
            colony?.Raise(DateTime.UtcNow);
            if (colony?.Hearth != null) Opened(150f);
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
            folk.CloseSheet();
            page = Page.None;
            folk.Gain(!follow ? $"{Ours.name} goes back to {(Ours.based ? "the base" : "the lantern in Antarctica")}"
                : walker == null ? $"{Ours.name} will step out with you wherever you land"
                : $"{Ours.name} is coming with you" + (Ours.members.Count > bandMost ? $". {bandMost} walk beside you, the others keep close" : ""));
        }

        // ------------------------------------------------------------ a base on another world

        void OpenColony(Heavens.Body b)
        {
            bool Taken(double3 d)
            {
                var way = (Vector3)(float3)d;
                if (doing is Doing.Ashore or Doing.Lands && (way * b.radius - (Vector3)(float3)(math.normalize(shipAt - b.at) * (double)b.radius)).magnitude < 24f) return true;
                return Hamlet.Near(heavens.system.id, b.world, b.relief, way, Hamlet.Wide + 14f).Count > 0;
            }
            colony = new Colony(haunt.world, haunt.town, Ours, Someone, Says, heavens.system.id, b.world.id, Taken, b.relief.wet ? 1f : float.NegativeInfinity);
            colony.Raise(DateTime.UtcNow);
            welcomed = false;
        }

        /// <summary>What is on the sign beside somebody's door.</summary>
        string Says(Resident r, DateTime utc)
        {
            var stop = lives.Now(r, utc);
            return Speech.Name(r.look.callsign) + "\n" + (lives.Follows(r) ? "Out with the guild" : stop.Away && stop.landmark != null ? "Gone to " + stop.landmark.name : !ResidentLives.Finished(r, utc) ? "Still building"
                : stop.kind == Stop.Kind.House ? r.alignment == Alignment.Villain ? "I am in. Go away" : "Come in, I\u2019m home" : "I\u2019m at the lantern");
        }

        /// <summary>Those who are at home there, by the lantern or at their doors.</summary>
        IEnumerable<(Resident, Vector2, float)> AtBase()
        {
            if (!(colony?.Hearth is Vector3 hearth) || (hearth - feet).magnitude > 170f) yield break;
            var now = DateTime.UtcNow;
            foreach (var r in Ours.People(save.residents))
            {
                if (Ours.Follows(r.id) || ambush.Has(r)) continue;
                var stop = lives.Now(r, now);
                if (stop.Away || stop.landmark == null || stop.landmark != lives.Base) continue;
                if (stop.kind == Stop.Kind.House && colony.Porch(r) is Vector3 porch) yield return (r, Flat(porch), 3.2f);
                else yield return (r, Flat(hearth), 11f);
            }
        }

        /// <summary>Why nobody can settle where the player stands. Null when they can.</summary>
        string Unfit()
        {
            if (inside != null) return cave != null ? "Nobody settles in there" : decks != null ? "Nobody settles in a ship. Tell them to stay aboard instead" : "Nobody settles in a station. Land on a world first";
            if (doing != Doing.Ashore) return "Land on a world first";
            if (Driving) return "Get out of the rover first";
            if (airborne || swims) return "Stand on firm ground first";
            if (bout.On || dozes || leaving) return "This is no time to move house";
            foreach (var t in towns) if (Away(t) < Hamlet.Wide + 30f) return "Somebody else lives here already. Go a little further out";
            return null;
        }

        /// <summary>The whole guild moves to where the player stands.</summary>
        void SettleHere()
        {
            folk.CloseSheet();
            page = Page.None;
            string why = Unfit();
            if (why != null) { folk.Gain(why, false); return; }
            var (latitude, longitude) = haunt.world.PlaceOf(feet);
            var plots = colony.Survey(latitude, longitude);
            if (plots == null) { folk.Gain("There is not enough dry, level ground for everybody\u2019s house here", false); return; }
            Ours.Settle(latitude, longitude, on.world.name, plots, DateTime.UtcNow, heavens.system.id, on.world.id);
            foreach (var a in band.Around.ToList()) if (a != band.Listener && !band.Fights(a)) band.Vanish(a.who);
            welcomed = true;
            Rearranged();
            haunt.town.Look(feet);
            ui.Notice($"{Ours.name.ToUpperInvariant()} HAS A NEW HOME", Ours.place.ToUpperInvariant(), 6f);
            folk.Gain("They have brought their houses along. Give them a few minutes to put them up");
        }

        /// <summary>Their houses are gone from here, and they are back in Antarctica.</summary>
        void BackToTheLantern()
        {
            folk.CloseSheet();
            page = Page.None;
            Ours.Return();
            Rearranged();
            folk.Gain($"{Ours.name} moves back to the lantern in Antarctica");
        }

        // ------------------------------------------------------------ in a conversation

        /// <summary>What there is to say about the guild, to somebody who is in it.</summary>
        void AboutGuild(string line)
        {
            var (r, mind) = (talkingTo.who, talkingTo.mind);
            var speech = SpeechOf(talkingTo);
            var choices = new List<(string, Action)>();
            if (Ours.Follows(r.id)) choices.Add(("You can go home now.", () => { Muster(r, false); AboutGuild(speech.Say("guild.stay", r, mind)); }));
            else choices.Add(("Follow me.", () => { Muster(r, true); AboutGuild(speech.Say("guild.follow", r, mind)); }));
            choices.Add(("How do you like it in the guild?", () => AboutGuild(speech.Say("guild.life", r, mind))));
            choices.Add(("It\u2019s better if you leave the guild.", () => { string said = speech.Say("guild.out", r, mind); Expel(r.id); Offer(said); }));
            choices.Add(("Let\u2019s talk about something else.", () => Offer(speech.Say("toPlayer", r, mind))));
            choices.Add(("Goodbye.", StopTalking));
            talkingTo.actor.Body.Speak(null, line, line.Length * 0.055f);
            folk.Talk(talkingTo, line, choices.ToArray());
        }

        /// <summary>The line about it among all the others. Null when they have said no a moment ago, and for companions, who come along anyway.</summary>
        (string, Action)? GuildChoice()
        {
            var (r, mind) = (talkingTo.who, talkingTo.mind);
            if (Ours.Has(r.id)) return ("About our guild\u2026", () => AboutGuild(SpeechOf(talkingTo).Say("guild.life", r, mind)));
            if (Settled("guild." + r.id) || CompanionFile.Get(r.id) != null) return null;
            return (Ours.Formed ? $"Do you want to join {Ours.name}?" : "Shall we form a guild?", Recruit);
        }

        // ------------------------------------------------------------ the page of the guild

        void OpenGuild()
        {
            if (Busy) return;
            if (Building) camping.ToggleBuilding();
            var now = DateTime.UtcNow;
            if (!Ours.Formed)
            {
                var none = new CraftPage { title = "GUILD", foot = $"Up to {Guild.Most} members: your residents, and anybody you meet who says yes." };
                none.rows.Add(new CraftRow
                {
                    label = "Form a guild", chosen = () => NameGuild(""),
                    about = "A guild goes where you go, on Earth and on every other world. Tell its members to follow you, and when you find a place you like, move everybody\u2019s home there."
                });
                Sheet(Page.Guild, none);
                return;
            }
            int following = Ours.members.Count(m => m.follows);
            var p = new CraftPage { title = Ours.name.ToUpperInvariant(), foot = $"{Ours.members.Count} of {Guild.Most} members, {following} with you.   Base: {(Ours.based ? Ours.place : "the lantern in Antarctica")}." };
            if (Ours.members.Count > 0)
            {
                p.rows.Add(new CraftRow { heading = true, label = "EVERYBODY" });
                p.rows.Add(new CraftRow { label = "Follow me", note = following == Ours.members.Count ? "now" : "", about = $"They beam over from wherever they are and walk along with you, on every world and in every station, up to {bandMost} beside you and the others close by. When you drive, swim, fly or take a teleporter they catch up afterwards.", chosen = () => MusterAll(true) });
                p.rows.Add(new CraftRow { label = "Go back to the base", note = following == 0 ? "now" : "", about = "They go home and get on with their own lives.", chosen = () => MusterAll(false) });
            }
            string unfit = Unfit();
            p.rows.Add(new CraftRow { heading = true, label = "WHERE YOU LIVE" });
            p.rows.Add(new CraftRow
            {
                label = "Make this our base", dim = unfit != null, note = unfit == null ? "here" : "", chosen = SettleHere,
                about = (unfit != null ? unfit + ".\n\n" : "") + "Everybody moves to where you stand now. They bring their houses along and put them up around a lantern, and this is where you meet them from now on. You can move again whenever you like.\n\nWhat you have built yourself stays where it is."
            });
            if (Ours.based) p.rows.Add(new CraftRow { label = "Move back to Antarctica", about = "Everybody returns to their old plots around the lantern by the station.", chosen = BackToTheLantern });
            p.rows.Add(new CraftRow { heading = true, label = "MEMBERS" });
            foreach (var r in Ours.People(save.residents).ToList())
            {
                string id = r.id;
                p.rows.Add(new CraftRow { label = Speech.Name(r.look.callsign), note = Ours.Follows(id) ? "with you" : "", about = $"Level {Residents.Level(r, now)}  \u00b7  {r.look.People}  \u00b7  {r.alignment}\n\n{lives.Words(r, now)}.\n\n{lives.Mind(r).Summary}", chosen = () => ShowMember(id) });
            }
            p.rows.Add(new CraftRow { label = "Invite a resident", note = Ours.Full ? "full" : "", dim = Ours.Full || save.residents.All(r => Ours.Has(r.id)), about = "Your residents join wherever they are. To invite anybody else, talk to them.", chosen = ShowInvitations });
            p.rows.Add(new CraftRow { heading = true, label = "THE GUILD" });
            p.rows.Add(new CraftRow { label = "Change its name", chosen = () => NameGuild(Ours.name) });
            p.rows.Add(new CraftRow { label = "Disband it", about = "Your residents go back to Antarctica, and everybody you met on the way goes their own way for good.", chosen = AskDisband });
            Sheet(Page.Guild, p);
        }

        void NameGuild(string before)
        {
            page = Page.Guild;
            folk.Sheet.Write("GUILD", "What is your guild called?", before, Guild.LongestName, name =>
            {
                if (name.Length > 0) { if (Ours.Formed) Ours.name = name; else FormGuild(name); Rearranged(); }
                OpenGuild();
            });
        }

        void ShowMember(string id)
        {
            var r = Someone(id);
            if (r == null || !Ours.Has(id)) { OpenGuild(); return; }
            string name = Speech.Name(r.look.callsign);
            bool with = Ours.Follows(id);
            var p = new CraftPage { title = name.ToUpperInvariant(), foot = lives.Words(r, DateTime.UtcNow) + "." };
            p.rows.Add(new CraftRow { label = with ? "Go back to the base" : "Follow me", about = with ? $"{name} goes home." : $"{name} beams over and walks along with you.", chosen = () => { Muster(r, !with); ShowMember(id); } });
            p.rows.Add(new CraftRow { label = "Leave the guild", about = Ours.IsRecruit(id) ? $"You met {name} on the way. Without the guild you may never meet again." : $"{name} stays your resident, and lives in Antarctica again.", chosen = () => { Expel(id); OpenGuild(); } });
            p.rows.Add(new CraftRow { label = "Back", chosen = OpenGuild });
            Sheet(Page.Guild, p);
        }

        void ShowInvitations()
        {
            if (Ours.Full) { folk.Gain($"{Ours.name} is full", false); return; }
            var p = new CraftPage { title = "INVITE", foot = $"{Ours.members.Count} of {Guild.Most} members.", empty = "None of your residents is left to invite. Talk to people in the stations and towns." };
            p.rows.Add(new CraftRow { label = "Back", chosen = OpenGuild });
            var now = DateTime.UtcNow;
            foreach (var r in save.residents.Where(r => !Ours.Has(r.id)).ToList())
            {
                var one = r;
                p.rows.Add(new CraftRow { label = Speech.Name(r.look.callsign), note = $"level {Residents.Level(r, now)}", about = $"{r.look.People}  \u00b7  {r.alignment}\n\n{lives.Words(r, now)}.\n\n{lives.Mind(r).Summary}", chosen = () => { Enrol(one); if (Ours.Full) OpenGuild(); else ShowInvitations(); } });
            }
            Sheet(Page.Guild, p);
        }

        void AskDisband()
        {
            var p = new CraftPage { title = "DISBAND " + Ours.name.ToUpperInvariant() + "?", foot = "This cannot be undone." };
            p.rows.Add(new CraftRow { label = "Keep it", chosen = OpenGuild });
            p.rows.Add(new CraftRow
            {
                label = "Disband it", about = "Your residents go back to Antarctica, and everybody you met on the way goes their own way for good.",
                chosen = () =>
                {
                    string name = Ours.name;
                    folk.CloseSheet();
                    page = Page.None;
                    Ours.Disband();
                    Rearranged();
                    folk.Gain($"{name} is no more", false);
                }
            });
            Sheet(Page.Guild, p);
        }
    }
}
