using System;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Whoever spars with the player. Companions, residents and strangers are moved in different ways; this is all that a bout has to know
    /// about any of them.
    /// </summary>
    public abstract class Foe
    {
        public string name, weapon;
        public int level;
        /// <summary>How readily they attack, and how well they read a blow, each added to what the difficulty says.</summary>
        public float fire, wit;
        /// <summary>How much harder they strike than what they hold.</summary>
        public float might = 1f;
        /// <summary>What a bare hand does here, against that of any other bout. It counts for both of them.</summary>
        public float fists = 1f;

        public abstract PrologueActor Body { get; }
        public Vector3 At => Body.ground;
        public float Heading => Body.yaw;
        /// <summary>False once they have left, or the world around them has.</summary>
        public abstract bool Here { get; }

        /// <summary>One step, in metres a second. Dashing means that the move decides the speed and the legs do not walk.</summary>
        public abstract void Go(Vector2 speed, bool dashing, float face, float dt);
        /// <param name="won">Whether they did. Null when nobody did.</param>
        public abstract void End(bool? won);

        /// <summary>Something plain for those who came without a weapon.</summary>
        public static string Lent(string id, float luck) =>
            Arms.Of(id).matter != null ? id : Arms.Id(luck < 0.4f ? Grip.Sword : luck < 0.7f ? Grip.Spear : Grip.Naginata, Array.Find(Items.Blades, m => m.id == "metal"));
    }

    /// <summary>A resident, a townsman or a traveller.</summary>
    public class FoeInCrowd : Foe
    {
        readonly ResidentCrowd crowd;
        readonly ResidentAgent who;
        readonly Speech speech;
        readonly Resident player;
        readonly Personality mind;
        /// <summary>They mean it. What they say when it is over is not friendly.</summary>
        public bool grim;
        /// <summary>What they say when it is over, by whether they won. Null for what everybody says.</summary>
        public Func<bool?, string> after;

        /// <param name="bare">Among friends, nobody draws a blade on somebody who has none.</param>
        public FoeInCrowd(ResidentCrowd crowd, ResidentAgent who, Speech speech, WandererLook player, bool grim = false, bool bare = false)
        {
            this.grim = grim;
            this.crowd = crowd; this.who = who; this.speech = speech;
            this.player = new Resident { id = "player", look = player };
            mind = new Personality(this.player);
            name = Speech.Name(who.who.look.callsign);
            level = who.who is Stranger { rank: > 0 } soldier ? soldier.rank : who.who is Stranger ? 1 + (int)(Residents.Hash(who.who.id + "|rank") * 45f) : who.level;
            weapon = bare ? null : Lent(Arms.For(who.who, who.mind, who.level), Residents.Hash(who.who.id + "|lent"));
            who.actor.style = Style.Of(who.who, who.mind);
            // It has claws, and they are worth a good sword
            if (Reborn.Of(who.who.look) == Hatchery.Id) { weapon = string.IsNullOrEmpty(who.who.held) ? null : who.who.held; fists = Reborn.Claws; }
            if (who.who is Stranger { risen: Risen made }) might = 1f + 0.05f * Mathf.Min(made.kills, 10);
            fire = (who.mind.Loves("fighting") || who.mind.Is("bold") ? 0.15f : 0f) - (who.mind.Is("shy") || who.mind.Is("lazy") ? 0.15f : 0f);
            wit = who.mind.Is("calm") || who.mind.Is("curious") ? 0.08f : 0f;
            crowd.Engage(who);
            who.actor.Wield(weapon);
        }

        public override PrologueActor Body => who.actor;
        public override bool Here => crowd.Fights(who) && crowd.gameObject.activeInHierarchy;
        public override void Go(Vector2 speed, bool dashing, float face, float dt) => crowd.Step(who, speed, dashing, face, dt);

        public override void End(bool? won)
        {
            if (!crowd.Fights(who)) return;
            if (after != null) { crowd.Disengage(who, after(won)); return; }
            // Of the two lines after a spar the first is the loser's, and the second has something to boast about.
            if (grim) { crowd.Disengage(who, Loyalists.After(Loyalists.Of(who.who), won)); return; }
            crowd.Disengage(who, won == null ? speech.Say("farewell", who.who, who.mind)
                : won.Value ? speech.Exchanged("sparEnd", player, mind, who.who, who.mind).second
                : speech.Exchanged("sparEnd", who.who, who.mind, player, mind).first);
        }
    }

    /// <summary>
    /// James, Orion, or somebody who was imported, with the weapon they carry. Among friends it strikes as hard as if it was made of whatever the
    /// player fights with.
    /// </summary>
    public class FoeCompanion : Foe
    {
        readonly Companion friend;
        readonly Func<bool> here;

        public FoeCompanion(Companion friend, string against, Func<bool> here)
        {
            this.friend = friend; this.here = here;
            name = friend.file.name;
            level = friend.Level;
            might = Levels.Might(friend.Gained);
            wit = 0.06f;
            var grip = friend.Weapon != null ? Arms.Of(friend.Weapon).grip : Grip.Sword;
            Body.style = Style.Of(friend.file.id);
            // With their fists, if that is how it is going to be
            weapon = against == null ? null : Arms.Id(grip, Arms.Of(against).matter ?? Array.Find(Items.Blades, m => m.id == "metal"));
            friend.sparring = true;
            Body.kneel = 0f;
            Body.Wield(against == null ? null : friend.Weapon ?? weapon);
        }

        public override PrologueActor Body => friend.who.actor;
        public override bool Here => friend.Shown && here();

        public override void Go(Vector2 speed, bool dashing, float face, float dt)
        {
            var wish = new Wish { face = face };
            if (dashing) { wish.dashing = true; wish.dash = speed; }
            else
            {
                wish.sprint = speed.magnitude > Explorer.Run;
                wish.way = Vector2.ClampMagnitude(speed / (wish.sprint ? Explorer.Sprint : Explorer.Run), 1f);
            }
            friend.who.Tick(wish, dt);
        }

        public override void End(bool? won)
        {
            friend.sparring = false;
            Body.Calm();
            Body.style = Style.Plain;
            Body.kneel = Body.cheer = 0f;
            Body.Wield(null);
        }
    }
}
