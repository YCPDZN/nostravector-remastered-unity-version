using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// What the player can do for somebody because of what they are (Residents/Nature.cs): money and a home for whoever has none, and a way
    /// out for an addict. The same in space is in Space/SpaceNatures.cs.
    /// </summary>
    public partial class FrontierDirector
    {
        void OfNature(List<(string, Action)> choices, Resident r, Personality mind)
        {
            if (mind.Is("homeless"))
            {
                if (!Settled("alms." + r.id)) choices.Add((Nature.Money(save) ? $"Here, take {Nature.Alms} credits." : "Here, take what I can spare.", Alms));
                if (lodging.Of(r) == null && !Ours.IsRecruit(r.id)) choices.Add(("Come and live with me.", TakeIn));
            }
            if (mind.Is("addict")) choices.Add(("Let me take you to rehab.", Rehab));
            if (mind.Is("turnt"))
            {
                choices.Add(("Show me your moves.", ShowMoves));
                if (revels.On && revels.Has(r)) choices.Add(("Party\u2019s over. Everybody out.", EndParty));
                else if (!revels.On) choices.Add(("Party at my place!", CallParty));
            }
            if (mind.Is("hoe"))
            {
                choices.Add(("How many men is it this week?", () => Offer(SpeechOf(talkingTo).Own("caught", r, mind))));
                if (Nature.Him && !CrowdOf(talkingTo).escort) choices.Add(("Show me your house, then.", ToHers));
            }
        }

        /// <summary>She goes ahead to her door, and the player can come along.</summary>
        void ToHers()
        {
            var a = talkingTo;
            var from = CrowdOf(a);
            if (!(Door(a) is Vector2 door) || (door - from.Origin - a.at).magnitude > ResidentCrowd.Walkable) { Offer(SpeechOf(talkingTo).Own("far", a.who, a.mind)); return; }
            string line = SpeechOf(talkingTo).Own("come", a.who, a.mind);
            talkingTo = null;
            ui.StopTalking();
            from.Dismiss(line);
            from.Lead(a, door);
        }

        /// <summary>Where somebody lives, in the scene: in the player's own house, or in front of their own door.</summary>
        Vector2? Door(ResidentAgent a) => Indoors(a.who) ?? (a.who is Stranger || lives.Follows(a.who) ? null : Doorstep(a.who));

        void Alms()
        {
            var (r, mind, words) = (talkingTo.who, talkingTo.mind, SpeechOf(talkingTo));
            string name = Speech.Name(r.look.callsign), what;
            if (Nature.Money(save)) { save.space.credits -= Nature.Alms; what = $"{Nature.Alms} credits"; }
            else
            {
                if (!(Gift() is (string item, int count) gift)) return;
                save.belongings.Take(gift.item, gift.count);
                what = Items.List(new[] { gift });
            }
            Settle("alms." + r.id, Later);
            Offer(words.Own("alms", r, mind));
            Deed(3, $"Gave {name} {what}");
        }

        /// <summary>They never say no. All it takes is a bed.</summary>
        void TakeIn()
        {
            var (r, mind, words) = (talkingTo.who, talkingTo.mind, SpeechOf(talkingTo));
            var house = lodging.Room();
            if (house == null)
            {
                Offer(words.Own("wish", r, mind));
                ui.Gain(lodging.All.Count >= Lodging.Most ? "Your house is full" : "A roommate needs a closed room in a building of yours, and a bed besides your own", false);
                return;
            }
            if (r is Stranger s) Remember(s);
            var m = lodging.Take(r, house, DateTime.UtcNow);
            m.town = r is Stranger;
            string name = Speech.Name(r.look.callsign), line = words.Own("takein", r, mind);
            Housed_(r);
            Offer(line);
            tidings.Enqueue(("YOU HAVE A ROOMMATE", name));
            Deed(5, $"Gave {name} a home");
        }

        /// <summary>Whoever moves in with the player is homeless no more, and does not forget it.</summary>
        void Housed_(Resident r)
        {
            if (!Nature.Has(r, "homeless")) return;
            Becomes(r, "homeless", Nature.Grateful(r));
        }

        void Rehab()
        {
            var (r, mind, words) = (talkingTo.who, talkingTo.mind, SpeechOf(talkingTo));
            string name = Speech.Name(r.look.callsign);
            if (save.standing.Side != Alignment.Hero) { Offer(words.Own("rehabno", r, mind)); ui.Gain($"{name} would only go with a hero", false); return; }
            string line = words.Own("rehab", r, mind);
            Becomes(r, "addict", "sober");
            Offer(line);
            ui.Gain($"{name} has been through rehab, and is sober");
            Deed(5, $"Took {name} to rehab");
        }

        void Becomes(Resident r, string from, string to)
        {
            Nature.Became(save, r, from, to);
            Altered(r, false);
        }

        /// <summary>Somebody who lives here is not who they were, or with true does not look it. Everybody has to know at once.</summary>
        void Altered(Resident r, bool looks)
        {
            Nature.Kept(save, r);
            lives.Changed(r);
            friends.Remove(r.id);
            contacts = null;
            foreach (var c in new[] { crowd, folk.crowd, hands, band }) { c.Changed(r); if (looks) c.Redressed(r); }
            Snapshot();
        }

        // ------------------------------------------------------------ the party in the player's house

        Revels revels;
        void OpenRevels()
        {
            revels = new Revels(() => save.residents.Concat(Ours.recruits), lives)
            {
                Free = r => !Helps(r) && !Follows(r) && !ambush.Has(r) && !lives.Aboard(r) && lives.Afar(r) == null,
                Rides = () => crowd.Around.Exists(ResidentCrowd.Rides),
                Changed = on =>
                {
                    crowd.Look();
                    Gather(false);
                    if (on) ui.Notice("YOUR PLACE", "IT\u2019S A PARTY", 4f, revels.Hosts + (revels.Hosts.Contains(" and ") ? " are" : " is") + " turnt up");
                }
            };
            crowd.Must = revels.Has;
            crowd.Party = revels.At;
            crowd.Rover = (p, within) => camp.town.NearestRover(p, within);
        }

        void ShowMoves()
        {
            var a = talkingTo;
            var from = CrowdOf(a);
            string line = SpeechOf(a).Own("moves", a.who, a.mind);
            Dismissed(line);
            from.Shows(a);
        }

        void EndParty()
        {
            string line = SpeechOf(talkingTo).Own("over", talkingTo.who, talkingTo.mind);
            revels.End();
            Offer(line);
        }

        void CallParty()
        {
            bool has = revels.Begin(camp.town, player.at);
            Offer(SpeechOf(talkingTo).Own(has ? "begin" : "noroom", talkingTo.who, talkingTo.mind));
            if (!has) ui.Gain("A party needs a closed room in a building of yours, and you close to it", false);
        }

        /// <summary>Every frame. The radio is music as well, so the party listens to that while it is on.</summary>
        void Revel(float dt)
        {
            revels.Tick(camp.town, player.at, "", !escape.Quiet && !leaving && !jumping && !story.Holds && tale.Storm <= 0.3f, DateTime.UtcNow, dt);
            bool talks = tale.Speaking || party.Speaking || mobile.Loud || pause.Open;
            revels.Sound(transform, player.at, leaving || jumping || camp.radio.On ? 0f : talks ? 0.3f : 1f, dt);
        }

        /// <summary>The Prime Secretary's Chosen know a Prime Secretary when they see one, even if it is another.</summary>
        void Idols()
        {
            Nature.Him = Nature.Man(save.look);
            Vector3? Him() => party.Mate(Nature.Idol) is Companion c && c.Near ? c.who.at : (Vector3?)null;
            foreach (var c in new[] { crowd, folk.crowd, hands, band }) { c.Door = Door; c.Idol = Him; c.Asked = _ => signs_ = Time.time + 4.2f; }
        }
        float signs_ = -1f;
        /// <summary>He answers once they have asked.</summary>
        void Answers_()
        {
            if (signs_ < 0f || Time.time < signs_) return;
            signs_ = -1f;
            party.Tells(Nature.Idol, Nature.Signed[Random.Range(0, Nature.Signed.Length)], "");
        }
    }
}
