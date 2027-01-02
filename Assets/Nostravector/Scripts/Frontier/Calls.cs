using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using static Nostravector.Housekeeping;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// The player's Nostraphone and everybody at the other end of it: who can be written to, what they answer, when they write first, and
    /// what comes of the player's videos. The phone itself is in Phone/PhoneView.cs.
    /// </summary>
    public partial class FrontierDirector
    {
        const string Network = "service";
        /// <summary>Metres within which somebody can be in a video, seconds between two texts nobody asked for, and how many friends a phone keeps.</summary>
        const float InPicture = 14f, Seldom = 260f, Often = 520f;
        const int MostFriends = 60;

        PhoneView mobile;
        Tube tube;
        Texting texting;
        AudioClip buzz, clash;
        readonly Dictionary<string, Stranger> friends = new Dictionary<string, Stranger>();
        readonly HashSet<string> viral = new HashSet<string>();
        List<Contact> contacts;
        float contactsFor, ringIn, prizeIn = 6f, writeIn = 110f, welcomeIn = 9f;
        long heard;

        void BeginCalls(VisualElement root)
        {
            save.phone ??= new Handset();
            var colours = catalog[save.look.species].armour;
            var suit = colours != null && colours.Length > 0 ? colours[Mathf.Clamp(save.look.armour, 0, colours.Length - 1)] : Palette.Ember;
            tube = new Tube(Resources.Load<TextAsset>("TubeLines").text, Resources.Load<TextAsset>("TubeLeaders").text, save.phone.channel, Speech.Name(save.look.callsign), suit, save.residents)
            {
                Travelled = (r, utc) => lives.Travelled(r, utc, 1).FirstOrDefault()?.name
            };
            texting = new Texting(Resources.Load<TextAsset>("ResidentLines").text, Resources.Load<TextAsset>("PhoneLines").text, save.look.callsign);
            mobile = new PhoneView(root, save.phone, tube, ui.Refocus)
            {
                People = Contacts, Send = Answer, Cast = () => InSight().ToList(), Spot = Filming, Posted = React, Sounded = Play, Changed = () => Snapshot(), Whose = save, Claimed = back => { contacts = null; Write(Income.Office(save), back); Snapshot(); }, Chapter = () => save.chapter < 3 ? save.chapter : Galaxy.Now
            };
            mobile.Finder = Viewfinder.Begin(view, () => (player.actor.Head.position + new Vector3(0f, 0.1f, 0f), player.heading));
            FilmStage.Open(catalog, LookOf);
            Album.Sweep();
            buzz = Sounds.Buzz(); clash = Sounds.Clash();
            heard = DateTime.UtcNow.Ticks;
            foreach (var c in save.phone.channel.clips) if (Tube.Views(c, DateTime.UtcNow) > 200) viral.Add(c.id);
            // Nobody answers for somebody who is not in this save any more.
            var known = Contacts();
            foreach (var t in save.phone.threads) if (!known.Exists(c => c.id == t.id)) t.readAt = Math.Max(t.readAt, t.Last);
        }

        void Play(string sound)
        {
            var (clip, loud) = sound switch { "swing" => (swing, 0.5f), "smash" => (smash, 0.5f), "clash" => (clash, 0.4f), "warp" => (warp, 0.4f), "splash" => (splash, 0.5f), _ => (step, 0.7f) };
            effects.pitch = 1.25f;
            effects.PlayOneShot(clip, loud * 0.45f * GameSettings.Master * GameSettings.Effects);
        }

        // ------------------------------------------------------------ who is in it

        List<Contact> Contacts()
        {
            if (contacts != null && Time.unscaledTime < contactsFor) return contacts;
            contactsFor = Time.unscaledTime + 1f;
            contacts = new List<Contact>();
            var now = DateTime.UtcNow;
            foreach (var c in party.All) contacts.Add(new Contact { kind = Contact.Kind.Companion, id = c.file.id, name = c.file.name, about = Tube.Opened(c.Doing), colour = Palette.Ember, mate = c });
            // What James wrote stays in the phone, wherever he is.
            if (!contacts.Exists(c => c.id == "james") && save.phone.threads.Exists(t => t.id == "james" && t.texts.Count > 0))
                contacts.Add(new Contact { kind = Contact.Kind.Companion, id = "james", name = CompanionFile.Get("james").name, about = "No signal", colour = Palette.Slate, gone = true });
            foreach (var f in save.phone.friends)
            {
                if (!friends.TryGetValue(f.id, out var who)) friends[f.id] = who = f.Person;
                if (Town(f.id) is Townsperson known) who = known.Person;
                contacts.Add(new Contact { kind = Contact.Kind.Friend, id = f.id, name = Speech.Name(f.callsign), about = $"{who.Role}  \u00b7  you met in {f.met}", colour = Residents.Colour(f.alignment), who = who, mind = lives.Mind(who) });
            }
            // Tenants and landlords have to be reached, whether or not anybody asked for a number.
            foreach (var t in save.works.townsfolk)
                if (!save.phone.Knows(t.id) && (Rents(t.Person) || lodging.Of(t.Person) != null))
                    contacts.Add(new Contact { kind = Contact.Kind.Friend, id = t.id, name = Speech.Name(t.look.callsign), about = $"{t.Person.Role}  \u00b7  {(Rents(t.Person) ? "your landlord in " + Where(t) : "lives at your place")}", colour = Residents.Colour(t.alignment), who = t.Person, mind = lives.Mind(t.Person) });
            foreach (var r in save.residents)
                contacts.Add(new Contact { kind = Contact.Kind.Resident, id = r.id, name = Speech.Name(r.look.callsign), about = lives.Words(r, now), colour = Residents.Colour(r.alignment), who = r, mind = lives.Mind(r) });
            contacts.Add(new Contact { kind = Contact.Kind.Service, id = Network, name = "Nostracom", about = "Your network. You can\u2019t leave.", colour = Palette.Signal });
            if (Income.Known(save)) contacts.Add(Income.Office(save));
            return contacts;
        }

        /// <summary>What somebody in a video looks like, by their id or their name. Null for whoever nobody remembers.</summary>
        WandererLook LookOf(string who)
        {
            if (who == "you") return save.look;
            bool Is(WandererLook look) => Speech.Name(look.callsign) == who;
            var mate = party.All.FirstOrDefault(c => c.file.name == who);
            if (mate != null) return mate.file.Look(catalog) ?? PrologueDirector.JamesLook(catalog);
            var one = save.residents.Find(r => r.id == who) ?? save.residents.Find(r => Is(r.look)) ?? Ours.recruits.Find(r => r.id == who || Is(r.look)) ?? crowd.Around.Concat(folk.crowd.Around).FirstOrDefault(a => Is(a.who.look))?.who;
            return one?.look;
        }

        /// <summary>Those who stand near enough to be in a video.</summary>
        IEnumerable<string> InSight()
        {
            var names = party.All.Where(c => c.Shown && (c.who.at - player.at).sqrMagnitude < InPicture * InPicture).Select(c => c.file.name).ToList();
            var others = crowd.gameObject.activeSelf ? crowd.Around.Concat(folk.crowd.Around) : folk.crowd.Around;
            others = others.Concat(hands.Around).Concat(band.Around);
            names.AddRange(others.Where(a => (a.actor.ground - player.at).sqrMagnitude < InPicture * InPicture).OrderBy(a => (a.actor.ground - player.at).sqrMagnitude).Select(a => Speech.Name(a.who.look.callsign)));
            return names.Distinct();
        }

        (string place, string spot) Filming()
        {
            var (latitude, longitude) = planet.PlaceOf(player.at);
            string name = camp.town.Sights.At(player.at)?.sight.name ?? WorldPlaces.Region(latitude, longitude) ?? WorldPlaces.Continent(latitude, longitude);
            return (name.StartsWith("The ") ? "the " + name.Substring(4) : name, name);
        }

        // ------------------------------------------------------------ what they answer

        /// <summary>Somebody takes a moment to read, thinks, and types.</summary>
        void Write(Contact who, string words, float after = 0f)
        {
            var thread = save.phone.With(who.id);
            long from = Math.Max(DateTime.UtcNow.Ticks, after > 0f ? 0 : thread.Last);
            thread.Add(false, words, from + (long)((after + Texting.Seconds(words)) * TimeSpan.TicksPerSecond));
        }

        void Answer(Contact who, string words)
        {
            string about = Texting.Subject(words);
            switch (who.kind)
            {
                case Contact.Kind.Service when who.id == Income.Id: Write(who, Income.Reply(save, words)); break;
                case Contact.Kind.Service:
                    Write(who, texting.Line(Network, words.Trim().Equals("stop", StringComparison.OrdinalIgnoreCase) ? "stop" : about == "help" ? "help" : "other"));
                    break;
                case Contact.Kind.Companion:
                    Write(who, Texting.OrderIn(words) is Order order ? party.Texted(who.mate, order) : texting.Line(who.id, about));
                    break;
                case Contact.Kind.Resident when Ours.Has(who.id) && Texting.OrderIn(words) is Order told && (told == Order.Follow || told == Order.Base):
                    Muster(who.who, told == Order.Follow);
                    Write(who, texting.Say(told == Order.Follow ? "guild.follow" : "guild.stay", who.who, who.mind));
                    break;
                // "Help me with my house" brings them here, and "Can I help with your house?" is an offer.
                case Contact.Kind.Resident when about == "build" && words.IndexOf("your ", StringComparison.OrdinalIgnoreCase) < 0: Text(who); break;
                case Contact.Kind.Resident when about == "build": Write(who, texting.Say(NextPiece(who.who, DateTime.UtcNow) != null || JobAt(who.who, DateTime.UtcNow) != null ? "help.yes" : "help.no", who.who, who.mind)); break;
                case Contact.Kind.Friend when about == "lease" && OfRent(who) is string line: Write(who, line); break;
                default: Write(who, Their(who, about)); break;
            }
            Snapshot();
        }

        /// <summary>What a resident or a friend says about something.</summary>
        string Their(Contact who, string about)
        {
            var (where, trip) = Whereabouts(who);
            if (who.kind == Contact.Kind.Resident && about == "friends") return OfFriends(who.who, who.mind);
            if (who.kind == Contact.Kind.Friend && about == "doing" && Random.value < 0.6f) return folk.speech.Work(who.who, who.mind);
            return texting.From(who, about, where, trip);
        }

        (string where, bool trip) Whereabouts(Contact who)
        {
            if (who.kind == Contact.Kind.Friend)
            {
                if (Town(who.id) is Townsperson t)
                {
                    texting.place = t.city;
                    return (lodging.Of(t.Person) != null ? "At your place" : "In " + Where(t), false);
                }
                string met = save.phone.friends.Find(f => f.id == who.id).met;
                texting.place = met;
                return ("Still in " + met, false);
            }
            var now = DateTime.UtcNow;
            if (Helps(who.who) || Follows(who.who)) { texting.place = continent ?? Residents.Antarctica; return ("Right beside you", false); }
            var stop = lives.Now(who.who, now);
            // A roommate is at home wherever the player's house stands.
            texting.place = stop.landmark != null ? WorldPlaces.Continent(stop.landmark.latitude, stop.landmark.longitude) : Residents.Antarctica;
            return (lives.Words(who.who, now), stop.Away);
        }

        /// <summary>A new video is out, and those who know the player have seen it.</summary>
        void React(Clip clip)
        {
            var people = Contacts().Where(c => c.kind != Contact.Kind.Service && !c.gone).ToList();
            var star = clip.with.Length > 0 ? people.Find(c => c.name == clip.with) : null;
            if (star != null) { About(star, "starred", clip, Random.Range(6f, 14f)); people.Remove(star); }
            for (int i = 0; i < 2 && people.Count > 0 && Random.value < 0.8f; i++)
            {
                var who = people[Random.Range(0, people.Count)];
                people.Remove(who);
                About(who, "posted", clip, Random.Range(20f, 60f));
            }
        }

        void About(Contact who, string what, Clip clip, float after)
        {
            if (who.kind != Contact.Kind.Companion) Whereabouts(who);
            string line = who.kind == Contact.Kind.Companion ? texting.Line(who.id, texting.Has(who.id, what) ? what : "posted") : texting.Placed("text." + what, "", who);
            if (line != null) Write(who, Texting.Fill(line, "title", clip.title), after);
        }

        /// <summary>Somebody writes without being asked.</summary>
        void Unasked()
        {
            long now = DateTime.UtcNow.Ticks;
            // Whoever gets no answer stops trying.
            var people = Contacts().Where(c => !c.gone && !(c.who != null && (Helps(c.who) || Follows(c.who))) && save.phone.With(c.id).Unread(now) < 2 && c.id != Income.Id).ToList();
            if (people.Count == 0) return;
            var mates = people.Where(c => c.kind == Contact.Kind.Companion).ToList();
            var others = people.Where(c => c.who != null).ToList();
            float luck = Random.value;
            var from = luck < 0.12f ? people.Find(c => c.kind == Contact.Kind.Service) : luck < 0.42f && mates.Count > 0 || others.Count == 0 ? (mates.Count > 0 ? mates[Random.Range(0, mates.Count)] : null) : others[Random.Range(0, others.Count)];
            if (from == null) return;
            string line;
            if (from.who == null) line = texting.Line(from.id, "out");
            else
            {
                Whereabouts(from);
                var stop = from.kind == Contact.Kind.Resident ? lives.Now(from.who, DateTime.UtcNow) : default;
                line = lodging.Of(from.who) != null && Random.value < 0.6f ? texting.Placed("text.room", "", from) : stop.kind == Stop.Kind.There && Random.value < 0.7f ? texting.Placed("text.trip", stop.landmark.name, from) : texting.Say("text.out", from.who, from.mind);
            }
            // The same thing twice from the same person would be odd.
            if (line != null && !save.phone.With(from.id).texts.Exists(t => t.words == line)) Write(from, line);
        }

        // ------------------------------------------------------------ in a conversation

        /// <summary>Somebody met on the way whose number the player does not have yet.</summary>
        bool Unlisted => talkingTo.who is Stranger s && !save.phone.Knows(s.id);

        void AskNumber()
        {
            var who = (Stranger)talkingTo.who;
            var mind = talkingTo.mind;
            var f = new Friend { id = who.id, callsign = who.look.callsign, trade = who.trade, met = folk.speech.place, species = who.look.species, gender = who.look.gender, alignment = who.alignment, personality = who.personality ?? "" };
            save.phone.friends.Add(f);
            if (save.phone.friends.Count > MostFriends) { var old = save.phone.friends[0]; save.phone.friends.RemoveAt(0); save.phone.threads.RemoveAll(t => t.id == old.id); }
            contacts = null;
            var contact = Contacts().Find(c => c.id == who.id);
            texting.place = f.met;
            Write(contact, Texting.Fill(texting.Say("text.first", who, mind), "met", f.met), 9f);
            ui.Gain($"{contact.name} is in your phone now");
            Offer(texting.Say("text.number", who, mind));
            Snapshot();
        }

        // ------------------------------------------------------------ every frame

        /// <summary>P, the button on the glass, or the line in the pause menu.</summary>
        void OpenPhone()
        {
            if (mobile.Open || mobile.JustChanged) return;
            if (ui.Sheet.Open) ui.CloseSheet();
            mobile.Show();
        }

        /// <summary>On a touch screen the button says how many messages wait.</summary>
        void Badge() { int unread = mobile.Unread; ringer.Text = unread > 0 ? $"PHONE {Mathf.Min(unread, 99)}" : "PHONE"; }

        /// <param name="peace">Nothing keeps the player from looking at a phone.</param>
        void Ring(float dt, bool peace)
        {
            // Nobody films a duel with one hand.
            if (mobile.Open && (bout.On || story.Holds || escape.Mine || escape.Chased || escape.Fights || jumping || leaving || talkingTo != null)) mobile.Close();
            player.actor.onPhone = mobile.Open;
            mobile.Tick(Time.unscaledDeltaTime, peace);
            if (!real) return;
            if (peace && !save.phone.begun && !escape.Quiet && (welcomeIn -= dt) <= 0f)
            {
                save.phone.begun = true;
                var from = Contacts().Find(c => c.id == Network);
                foreach (string line in texting.All("service.first")) Write(from, line);
                tidings.Enqueue(("THERE IS A NOSTRAPHONE IN YOUR SUIT", Mobile.On ? "TAP PHONE" : "PRESS P"));
            }
            if (peace || mobile.Open) Benefits(dt);
            if ((peace || mobile.Open) && !escape.Quiet && (writeIn -= dt) <= 0f) { writeIn = Random.Range(Seldom, Often); if (save.phone.begun) Unasked(); }
            if ((ringIn -= dt) > 0f) return;
            ringIn = 0.3f;
            Arrive();
            if ((prizeIn -= 0.3f) <= 0f) { prizeIn = 3f; Fame(); }
        }

        /// <summary>The universal basic income (Phone/Income.cs).</summary>
        void Benefits(float dt)
        {
            int came = Income.Tick(save, dt, out string letter, out string ancin);
            if (letter != null) { contacts = null; Write(Income.Office(save), letter); }
            if (came > 0) ui.Gain($"Basic income  \u00b7  +{came:N0} credits");
            if (ancin != null && Contacts().Find(c => c.id == "darius" && !c.gone) is Contact him) Write(him, ancin);
            if (came > 0 || letter != null) Snapshot();
        }

        /// <summary>Messages whose time has come.</summary>
        void Arrive()
        {
            long now = DateTime.UtcNow.Ticks;
            bool rang = false;
            foreach (var t in save.phone.threads)
                foreach (var m in t.texts)
                {
                    if (m.mine || m.at <= heard || m.at > now) continue;
                    var who = Contacts().Find(c => c.id == t.id);
                    if (who == null || who.gone) { t.readAt = Math.Max(t.readAt, m.at); continue; }
                    rang = true;
                    if (mobile.Reading == t.id) continue;
                    if (mobile.Open) mobile.Drop(who.name, m.words, who.colour, who.kind == Contact.Kind.Service ? PhoneView.Sign(who.id) : null, t.id);
                    else ui.Gain($"{who.name}: {(m.words.Length > 70 ? m.words.Substring(0, 68).TrimEnd() + "\u2026" : m.words).Replace("<", "")}");
                }
            heard = now;
            if (!rang || escape.Quiet) return;
            effects.pitch = 1f;
            effects.PlayOneShot(buzz, (mobile.Open ? 0.16f : 0.34f) * GameSettings.Master * GameSettings.Effects);
        }

        /// <summary>What comes of the player's videos: a penguin for so many subscribers, and word of anything that everybody watches.</summary>
        void Fame()
        {
            var now = DateTime.UtcNow;
            foreach (var c in save.phone.channel.clips)
                if (c.viral && Tube.Views(c, now) > 200 && viral.Add(c.id))
                {
                    tidings.Enqueue(("YOUR VIDEO IS GOING VIRAL", c.title));
                    mobile.Drop("NostraTube", $"\u201c{c.title}\u201d is going viral!", Palette.Rival, "tube");
                }
            if (!(tube.Award(now) is (int subscribers, string name, (string item, int count)[] parcel) prize)) return;
            string fans = prize.subscribers.ToString("N0", System.Globalization.CultureInfo.InvariantCulture);
            tidings.Enqueue(($"{fans} SUBSCRIBERS ON NOSTRATUBE", prize.name));
            mobile.Drop("NostraTube", $"{fans} subscribers! You\u2019ve won the {prize.name}, and there\u2019s a parcel in your bag.", Palette.Ember, "penguin");
            foreach (var (item, count) in prize.parcel) save.belongings.Add(item, count);
            ui.Gain($"NostraTube sent you {Items.List(prize.parcel)}");
            Snapshot();
        }
    }
}
