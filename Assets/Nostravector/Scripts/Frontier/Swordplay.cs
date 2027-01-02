using UnityEngine;
using UnityEngine.InputSystem;

namespace Nostravector
{
    /// <summary>
    /// How the player fights: blows that may be asked for a moment early, dodging, guarding, and the camera that keeps an opponent in
    /// view. The moves work anywhere; only a bout costs breath. Its rules are in Combat/Bout.cs.
    /// </summary>
    public partial class FrontierDirector
    {
        Bout bout;
        AudioClip kindle, quench, sweep;
        bool burns;

        void Sing(AudioClip clip, float loud) { effects.pitch = 1f; effects.PlayOneShot(clip, loud * GameSettings.Master * GameSettings.Effects); }

        /// <summary>An energy sword in the player's own hand is heard when it is lit and when it goes out.</summary>
        void Hear()
        {
            if (player.actor.Burning == burns) return;
            burns = !burns;
            Sing(burns ? kindle : quench, 0.5f);
        }
        /// <summary>Seconds for which a blow or a dodge is still wanted that could not be begun at once.</summary>
        float blowWish, dodgeWish;
        float shoulder = 0.35f;
        /// <summary>Degrees by which the camera looks past an opponent, so they stand beside the player in the picture and not behind.</summary>
        float aslant;
        Vector2 dodging;

        float rolledAt = -1f;
        /// <summary>The gamepad's button for rolling is down, or was a moment ago.</summary>
        bool Rolled => Gamepad.current?.buttonEast.isPressed == true || Time.unscaledTime - rolledAt < 0.25f;

        // ------------------------------------------------------------ asking for a bout

        /// <summary>With a companion, from the sheet with their orders.</summary>
        void SparWith(Companion who)
        {
            if (!who.Close || player.airborne || player.swimming || tale.Storm > 0.3f) { ui.Gain("Not here", false); return; }
            who.Take(Order.Follow);
            Spar(new FoeCompanion(who, camp.InHand, () => !story.Holds && !camp.Driving));
            if (who.who.actor.Burning) Sing(kindle, 0.6f);
        }

        /// <summary>From a conversation: they agree, and step back.</summary>
        void Challenge()
        {
            var who = talkingTo;
            if (player.swimming || tale.Storm > 0.3f) { ui.Gain("Not here", false); return; }
            var me = new Resident { id = "player", look = save.look };
            string line = SpeechOf(who).Exchanged("spar", me, new Personality(me), who.who, who.mind).second;
            talkingTo = null;
            ui.StopTalking();
            CrowdOf(who).Dismiss(line);
            Spar(new FoeInCrowd(CrowdOf(who), who, SpeechOf(who), save.look, false, camp.InHand == null));
            ambush.Sparring(who.who);
        }

        // ------------------------------------------------------------ Terra Imperia

        Ambush ambush;

        void OpenAmbush()
        {
            ambush = new Ambush(bout, save, catalog, speech, (x, z) => { float h = planet.Height(x, z); return Mathf.Max(h, camp.town.Top(x, z, h + 0.6f)); })
            {
                Player = () => player.at,
                Calm = () => talkingTo == null && !leaving && !jumping && !pause.Open && !story.Holds && !ui.MapOpen && !camp.SheetOpen && !camp.Building && !camp.Driving && !chartOf.Open && !mobile.Open && !player.airborne && !player.swimming
                    && !escape.Mine && !escape.Quiet && !escape.Chased && !escape.Fights && !escape.Urgent && !tale.Speaking && tale.Storm <= 0f && fade <= 0.01f,
                Busy = r => Helps(r) || talkingTo?.who == r,
                Find = r =>
                {
                    foreach (var c in new[] { crowd, band })
                        if (c.gameObject.activeInHierarchy && c.Around.Find(a => a.who == r && (a.at - c.Player).magnitude < 60f) is ResidentAgent a) return (c, a);
                    return null;
                },
                Tell = (small, big) => tidings.Enqueue((small, big)),
                Begun = () => { blowWish = dodgeWish = 0f; party.Watching = true; if (ui.Sheet.Open) ui.CloseSheet(); },
                Settled = Beaten
            };
            ambush.pack.Solid = p => camp.town.Around(p);
            ambush.pack.Open = p => (camp.town.Around(p) - p).sqrMagnitude < 0.0004f && planet.Height(p.x, p.z) - Planet.SeaLevel(p.x, p.z) > 0.2f;
            ambush.pack.Others = crowd;
            ambush.pack.Said += (agent, text) => ui.Log(agent, text);
        }

        /// <summary>What it brings to beat them off, and what it costs not to.</summary>
        void Beaten(bool won, int many)
        {
            if (won)
            {
                int scrap = 2 + 2 * many;
                save.belongings.Add("scrap", scrap);
                ui.Gain($"+{scrap} {Items.Called("scrap")}");
                // Whoever answers for a war of the player’s own is no villain
                if (!Loyalists.Realm(ambush.Side)) Deed(1, "Stood up to " + Loyalists.Called(ambush.Side));
            }
            else
            {
                int gone = Mathf.Min(3, save.belongings.Count("scrap"));
                if (gone > 0 && save.belongings.Take("scrap", gone)) ui.Gain($"They took {gone} {Items.Called("scrap")}", false);
            }
            Snapshot();
        }

        void Spar(Foe foe)
        {
            blowWish = dodgeWish = 0f;
            bout.Begin(foe);
            party.Watching = true;
        }

        // ------------------------------------------------------------ every frame

        /// <summary>Turns the camera to whoever they fight.</summary>
        void Watch(Keys keys, float dt)
        {
            if (!bout.On) party.Watching = escape.Fights;
            if (bout.On && keys.look) bout.Toggle();
            float before = aslant;
            aslant = Mathf.Lerp(aslant, bout.Locked ? 25f : 0f, 1f - Mathf.Exp(-dt * 4f));
            if (!bout.Locked) { orbit += before - aslant; return; }
            orbit = Mathf.LerpAngle(orbit, Angle(Flat(player.at), Flat(bout.Target)) - aslant, 1f - Mathf.Exp(-dt * 8f));
            tilt = Mathf.Lerp(tilt, 19f, 1f - Mathf.Exp(-dt * 5f));
        }

        /// <summary>Everything about this frame's movement that has to do with fighting.</summary>
        void Fence(Keys keys, ref Wish wish, float dt)
        {
            var body = player.actor;
            body.style = Style.Get(save.belongings.style);
            bool duel = bout.On, feet = !player.airborne && !player.swimming, able = !duel || bout.Able;
            bool locked = duel && bout.Locked;
            float towards = locked ? Angle(Flat(player.at), Flat(bout.Target)) : orbit + aslant;
            var way = keys.move.sqrMagnitude > 0.04f && wish.way.sqrMagnitude > 0f ? wish.way.normalized : Vector2.zero;
            Readies(towards, feet);
            runsTo = wish.sprint && feet && able ? way : Vector2.zero;
            body.holding = keys.draw && able;
            body.poised = duel ? !bout.Over : escape.Fights;
            body.guarding = keys.guard && feet && able && !camp.Building;
            if (!feet) { dodgeWish = 0f; return; }
            if (bout.Down) wish.way = Vector2.zero;
            if (able && (Lobs(keys) || Folds(keys))) blowWish = 0f;

            dodgeWish = keys.dodge && !camp.Building ? 0.22f : dodgeWish - dt;
            if (dodgeWish > 0f && able && body.Nimble)
            {
                bool roll = way != Vector2.zero;
                if (body.Dodge(roll))
                {
                    dodging = roll ? way : -Ahead(locked ? towards : player.heading);
                    dodgeWish = blowWish = 0f;
                    bout.Spend(roll ? Bout.RollCost : Bout.HopCost);
                    effects.pitch = 0.8f;
                    effects.PlayOneShot(swing, 0.22f * GameSettings.Master * GameSettings.Effects);
                }
            }

            bool running = wish.sprint && way != Vector2.zero && !body.guarding && !body.Attacking && able;
            if (duel)
            {
                wish.sprint = running;
                if (running) bout.Spend(16f * dt);
                else wish.way *= body.guarding ? 0.40f : 0.76f;
            }
            else if (body.guarding) { wish.sprint = false; wish.way *= 0.40f; }

            if (body.Dodging) { Dash(ref wish, dodging * body.Rush); if (body.Rolling) wish.face = Direction(dodging); else if (locked) wish.face = towards; return; }
            if (bout.Leap is Vector2 leap) { Dash(ref wish, leap); wish.face = Direction(leap); return; }
            if (body.Carried) { Dash(ref wish, Ahead(carries) * body.Rush); wish.face = carries; return; }
            if (body.Drill == Drill.Hold) { wish.sprint = false; if (body.Folded) wish.way = Vector2.zero; wish.face = carries; return; }
            if (body.Shaken) { Dash(ref wish, duel ? bout.Back * body.Rush : Vector2.zero); return; }
            if (locked && !running && !bout.Down) wish.face = towards;
            else if (body.guarding || body.Charging) wish.face = towards;
            // A blow carries them forward, but not past whoever it is meant for, and not into a rock they only want to break.
            float rush = body.Rush;
            if (rush <= 0f || !duel && way == Vector2.zero) return;
            if (locked && (Flat(bout.Target) - Flat(player.at)).magnitude < 1.15f) return;
            Dash(ref wish, Ahead(locked ? towards : player.heading) * rush);
        }

        /// <summary>True when a new blow was begun.</summary>
        bool Strikes()
        {
            if (blowWish <= 0f || player.swimming) return false;
            bool duel = bout.On;
            if (duel && bout.TryFlash()) { blowWish = 0f; return false; }
            if (duel && !bout.Able || !Trigger()) return false;
            blowWish = 0f;
            if (duel) bout.Spend(Bout.Cost(player.actor) * (player.actor.Drill == Drill.Charge ? 1.6f : 1f));
            return true;
        }

        /// <summary>Somebody with no part in the bout stands between the camera and the player.</summary>
        bool InTheWay(Vector3 at)
        {
            if (!bout.On || bout.Against(at)) return false;
            Vector2 line = Flat(player.at) - Flat(eye), off = Flat(at) - Flat(eye);
            float along = Vector2.Dot(off, line.normalized);
            return along > -0.5f && along < line.magnitude + 0.3f && Mathf.Abs(off.x * line.normalized.y - off.y * line.normalized.x) < 1.2f;
        }

        static void Dash(ref Wish wish, Vector2 speed) { wish.dashing = true; wish.dash = speed; }
        static Vector2 Ahead(float heading) => new Vector2(Mathf.Sin(heading * Mathf.Deg2Rad), Mathf.Cos(heading * Mathf.Deg2Rad));
        static float Direction(Vector2 way) => Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg;
    }
}
