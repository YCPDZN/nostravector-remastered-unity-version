using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>What the player can do for somebody because of what they are, on every world of space as on Earth (Frontier/Natures.cs).</summary>
    public partial class SpaceDirector
    {
        void OfNature(List<(string, Action)> choices, Resident r, Personality mind)
        {
            if (mind.Is("homeless"))
            {
                if (!Settled("alms." + r.id)) choices.Add(($"Here, take {Nature.Alms} credits.", Alms));
                if (lodging.Of(r) == null && !Ours.IsRecruit(r.id) && (!(r is Stranger) || Whereat != null)) choices.Add(("Come and live with me.", TakeIn));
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
                choices.Add(("How many men is it this week?", () => Offer(own.Own("caught", r, mind))));
                if (Nature.Him && !CrowdOf(talkingTo).escort) choices.Add(("Show me your house, then.", ToHers));
            }
        }

        /// <summary>She goes ahead to her door, and the player can come along.</summary>
        void ToHers()
        {
            var a = talkingTo;
            var from = CrowdOf(a);
            if (!(Door(a) is Vector2 door) || (door - from.Origin - a.at).magnitude > ResidentCrowd.Walkable) { Offer(own.Own("far", a.who, a.mind)); return; }
            string line = own.Own("come", a.who, a.mind);
            Farewell(line);
            from.Lead(a, door);
        }

        /// <summary>In front of their own door, in the scene: at the base of the guild, or their cabin in a station.</summary>
        Vector2? Door(ResidentAgent a)
        {
            if (a.who is Stranger || lives.Follows(a.who)) return null;
            if (doing == Doing.Ashore) return colony?.Porch(a.who) is Vector3 step ? Flat(step) : (Vector2?)null;
            if (inside == null || decks != null || cave != null) return null;
            int i = Tenants.FindIndex(t => t.who.id == a.who.id);
            return i >= 0 && i < ResidentLives.Cabins ? Tenants[i].spot : (Vector2?)null;
        }

        void Alms()
        {
            var (r, mind) = (talkingTo.who, talkingTo.mind);
            if (!Nature.Money(save)) { folk.Gain("You have not got that much", false); return; }
            settled["alms." + r.id] = Time.time + 600f;
            space.credits -= Nature.Alms;
            Offer(own.Own("alms", r, mind));
            Deed(3, $"Gave {Speech.Name(r.look.callsign)} {Nature.Alms} credits");
        }

        void TakeIn()
        {
            var (r, mind) = (talkingTo.who, talkingTo.mind);
            var house = lodging.Room();
            if (house == null)
            {
                Offer(own.Own("wish", r, mind));
                folk.Gain(lodging.All.Count >= Lodging.Most ? "Your house is full" : "A roommate needs a closed room in a building of yours, and a bed besides your own", false);
                return;
            }
            if (r is Stranger s) Remember(s);
            var m = lodging.Take(r, house, DateTime.UtcNow);
            m.town = r is Stranger;
            string name = Speech.Name(r.look.callsign), line = own.Own("takein", r, mind);
            tenantsAt = -99f;
            Housed_(r);
            Offer(line);
            ui.Notice("YOU HAVE A ROOMMATE", name, 5f);
            Bedded(r);
            Deed(5, $"Gave {name} a home");
        }

        void Housed_(Resident r) { if (Nature.Has(r, "homeless")) Becomes(r, "homeless", Nature.Grateful(r)); }

        void Rehab()
        {
            var (r, mind) = (talkingTo.who, talkingTo.mind);
            string name = Speech.Name(r.look.callsign);
            if (save.standing.Side != Alignment.Hero) { Offer(own.Own("rehabno", r, mind)); folk.Gain($"{name} would only go with a hero", false); return; }
            string line = own.Own("rehab", r, mind);
            Becomes(r, "addict", "sober");
            Offer(line);
            folk.Gain($"{name} has been through rehab, and is sober");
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
            foreach (var c in new[] { crowd, hands, band }) if (c != null) { c.Changed(r); if (looks) c.Redressed(r); }
            if (HandOf(r) is Hand hand) hand.name = Speech.Name(r.look.callsign);
            Snapshot();
        }

        // ------------------------------------------------------------ the party in the player's house

        Revels revels;
        void OpenRevels()
        {
            revels = new Revels(() => save.residents.Concat(Ours.recruits), lives)
            {
                Free = r => !Helps(r) && !lives.Follows(r) && !ambush.Has(r) && !lives.Aboard(r) && (lodging.Of(r) is not Roommate m || m.world == Whereat),
                Rides = () => crowd.Around.Exists(ResidentCrowd.Rides),
                Changed = on =>
                {
                    crowd.Look();
                    tenantsAt = -99f;
                    if (on) ui.Notice("YOUR PLACE", "IT\u2019S A PARTY", 4f, revels.Hosts + (revels.Hosts.Contains(" and ") ? " are" : " is") + " turnt up");
                }
            };
            crowd.Party = revels.At;
            crowd.Rover = (p, within) => haunt?.town != null && doing == Doing.Ashore ? haunt.town.NearestRover(p, within) : null;
            // A storm outside is no reason to stop. Those who are turnt up go out into it, and nobody else does
            crowd.Storm = () => doing != Doing.Ashore || !Braving ? null : storm.kind.dire ? "singularity" : stormOn.world.storm == "ember" ? "firestorm" : "tempest";
        }

        void ShowMoves()
        {
            var a = talkingTo;
            var from = CrowdOf(a);
            string line = own.Own("moves", a.who, a.mind);
            Farewell(line);
            from.Shows(a);
        }

        void EndParty()
        {
            string line = own.Own("over", talkingTo.who, talkingTo.mind);
            revels.End();
            Offer(line);
        }

        void CallParty()
        {
            bool has = revels.Begin(doing == Doing.Ashore ? haunt?.town : null, feet);
            Offer(own.Own(has ? "begin" : "noroom", talkingTo.who, talkingTo.mind));
            if (!has) folk.Gain("A party needs a closed room in a building of yours, and you close to it", false);
        }

        void Revel(float dt)
        {
            bool here = doing == Doing.Ashore && haunt?.on != null && cave == null && decks == null && inside == null;
            revels.Tick(here ? haunt.town : null, feet, here ? Whereat : "", !leaving, DateTime.UtcNow, dt);
            revels.Sound(transform, feet, leaving || radio.On ? 0f : mobile.Loud || party != null && party.Speaking || pause.Open ? 0.3f : 1f, dt);
        }

        void Idols()
        {
            Nature.Him = Nature.Man(save.look);
            Vector3? Him() => party?.Mate(Nature.Idol) is Companion c && c.Near ? c.who.at : (Vector3?)null;
            foreach (var c in new[] { crowd, hands, band }) { c.Door = Door; c.Idol = Him; c.Asked = _ => signs_ = Time.time + 4.2f; }
        }
        float signs_ = -1f;
        void Answers_()
        {
            if (signs_ < 0f || Time.time < signs_) return;
            signs_ = -1f;
            party?.Tells(Nature.Idol, Nature.Signed[Random.Range(0, Nature.Signed.Length)], "");
        }
    }
}
