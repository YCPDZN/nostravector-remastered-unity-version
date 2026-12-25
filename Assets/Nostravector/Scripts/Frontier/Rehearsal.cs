using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// A bout to try out, from Tools > Nostravector > Preview a bout in the editor: on the ice by the station, with somebody new after every
    /// bout, and without a save. Either you fight, or the wanderer fights by themselves and you watch. A built game knows nothing of it.
    /// </summary>
    public partial class FrontierDirector
    {
        partial void Trying(ref bool trial);
        partial void Try(ref Keys keys, float dt);

#if UNITY_EDITOR
        /// <summary>For the editor's session: 0 for no trial, 1 to fight, 2 to watch; and how many there have been.</summary>
        public const string Trial = "Nostravector.Trial", Trials = "Nostravector.Trials";
        static readonly Species[] Folk = { Species.Taredesiban, Species.Erisian, Species.Human, Species.Conqrix, Species.Grek, Species.Chompy, Species.Oilkoumene, Species.Hamadalian, Species.Grob, Species.Minotaurus };
        static readonly string[] Kit = { "weapon.sword.sapphire", "weapon.naginata.diamond", "weapon.axe.metal", "weapon.scythe.ruby", "weapon.spear.emerald", "weapon.sword.metal", "hands" };
        int trying, trials;
        float idle, chance;
        FoeOnTrial rival;

        partial void Trying(ref bool trial)
        {
            trying = UnityEditor.SessionState.GetInt(Trial, 0);
            trials = UnityEditor.SessionState.GetInt(Trials, 0);
            trial = trying > 0;
        }

        partial void Try(ref Keys keys, float dt)
        {
            if (trying == 0 || !planet.Ready || fade > 0.2f) return;
            if (!bout.On)
            {
                // Not behind a map or a menu.
                if (ui.MapOpen || pause.Open || camp.SheetOpen || chartOf.Open || mobile.Open || talkingTo != null) { idle = 0f; return; }
                if ((idle += dt) < 0.8f) return;
                idle = 0f;
                if (rival != null) Destroy(rival.Body.gameObject);
                var with = Kit[trials % Kit.Length];
                save.belongings.Add(with, 1);
                save.belongings.Hold(with == "hands" ? null : with);
                var species = Folk[trials % Folk.Length];
                var look = new WandererLook { callsign = species.ToString(), species = species, gender = trials % 3 == 1 ? Gender.Female : Gender.Male, armour = trials % 5, beard = trials % 2 == 0 };
                rival = new FoeOnTrial(look, Kit[(trials + 2) % (Kit.Length - 1)], catalog, planet, transform, player.at + new Vector3(Mathf.Sin(player.heading * Mathf.Deg2Rad), 0f, Mathf.Cos(player.heading * Mathf.Deg2Rad)) * 3.6f);
                UnityEditor.SessionState.SetInt(Trials, ++trials);
                Spar(rival);
                return;
            }
            rival.Breathe(dt);
            if (trying < 2) return;
            keys = default;
            if (!bout.Fighting) return;
            // Nobody at the keys: somebody who fights well, but not too well.
            float far = (Flat(player.at) - Flat(bout.Target)).magnitude;
            var them = rival.Body;
            bool comes = them.Attacking && them.ToHit < 0.34f && far < 3f;
            if (!them.Attacking) chance = Random.value;
            if (comes && chance < 0.45f) { keys.guard = true; return; }
            if (comes && chance < 0.70f) { keys.dodge = true; keys.move = new Vector2(chance < 0.57f ? 1f : -1f, 0.2f); return; }
            if (comes && chance < 0.85f) { keys.attack = true; return; }
            if (far > 2.1f) keys.move = new Vector2(0.25f * Mathf.Sin(Time.time), 1f);
            else if (bout.Able && Mathf.Repeat(Time.time, 3.4f) < 2.0f) { keys.attack = Mathf.Repeat(Time.time, 0.34f) < 0.05f; keys.draw = Mathf.Repeat(Time.time, 6.8f) > 5.2f; }
            else keys.move = new Vector2(Mathf.Sin(Time.time * 0.7f) > 0f ? 1f : -1f, 0f);
        }

        class FoeOnTrial : Foe
        {
            readonly PrologueActor body;
            readonly Planet planet;
            Vector3 at;
            float pace;

            public FoeOnTrial(WandererLook look, string arms, SpeciesCatalog catalog, Planet planet, Transform under, Vector3 where)
            {
                this.planet = planet;
                name = look.callsign; weapon = arms; level = 12; might = 0.8f; wit = 0.05f; fire = 0.1f;
                body = PrologueActor.Cast(name, look, catalog, under);
                body.terrain = planet.Height;
                body.pace = 0f;
                body.yaw = 180f;
                body.Wield(arms);
                at = where;
                Breathe(0f);
            }

            public override PrologueActor Body => body;
            public override bool Here => body != null;

            public override void Go(Vector2 speed, bool dashing, float face, float dt)
            {
                at += new Vector3(speed.x, 0f, speed.y) * dt;
                body.yaw = Mathf.MoveTowardsAngle(body.yaw, face, 620f * dt);
                pace = dashing ? 0f : Mathf.MoveTowards(pace, speed.magnitude, dt * 22f);
                body.pace = pace;
                body.stray = !dashing && speed.sqrMagnitude > 0.09f ? Mathf.DeltaAngle(body.yaw, Mathf.Atan2(speed.x, speed.y) * Mathf.Rad2Deg) : 0f;
            }

            public void Breathe(float dt)
            {
                at.y = planet.Height(at.x, at.z);
                body.ground = at;
                body.Pose(dt);
            }

            public override void End(bool? won) { body.Calm(); body.kneel = body.cheer = 0f; body.pace = 0f; body.stray = 0f; }
        }
#endif
    }
}
