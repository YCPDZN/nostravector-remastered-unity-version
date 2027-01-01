using System;
using System.Collections;
using UnityEngine;

namespace Nostravector
{
    // How Thomas Hawthorne dies, and what is done to him: pleading and cowering, fists, a hand at a throat, a sword that goes all the way
    // through, and Sevirrus, who looks out of the Emperor's eyes for as long as it takes. See NightmareFile.cs for how a film asks for it.
    public partial class NightmareDirector
    {
        static readonly string[] Holds = { "plead", "cower", "grip", "held", "stab", "impaled", "steeple", "limp" };
        Bunker bunker;
        /// <summary>The blade between two of them, for as long as one holds it and the other is on it.</summary>
        Transform steel;
        Light hellish;
        Streak mantle;

        /// <summary>Where their hands are, for whoever is held or holds. False for everybody else.</summary>
        bool Grips(Part p, float dt)
        {
            int which = Array.IndexOf(Holds, p.place.pose);
            var a = p.actor;
            float up = which is 3 or 7 ? 0.52f : which == 5 ? 0.24f : 0f;
            if (which < 0 && p.lift <= 0f) return false;
            p.lift = Mathf.MoveTowards(p.lift, up, dt * 2.6f);
            a.ground.y = p.place.y + p.lift;
            a.airborne = p.lift > 0.08f;
            if (which < 0) return false;
            a.climb = 0f;
            a.raise = 0f;
            p.gesture = Mathf.MoveTowards(p.gesture, 1f, dt / 0.28f);
            float k = Mathf.SmoothStep(0f, 1f, p.gesture), t = Time.time + p.seed, shake = Mathf.Sin(t * 27f) * Calm;
            switch (which)
            {
                case 0:     // Both palms out, and backwards if he could
                    a.leftArm = (new Vector3(-58f + 4f * Mathf.Sin(t * 3f), 0f, -14f), new Vector3(-34f, 0f, 0f), k);
                    a.rightArm = (new Vector3(-66f - 4f * Mathf.Sin(t * 3.4f), 0f, 14f), new Vector3(-26f, 0f, 0f), k);
                    a.hunch -= 4f * k;
                    break;
                case 1:     // Arms before the face
                    a.leftArm = (new Vector3(-74f + shake * 1.6f, 0f, 12f), new Vector3(-82f, 24f, 0f), k * 0.82f);
                    a.rightArm = (new Vector3(-62f - shake * 1.6f, 0f, -10f), new Vector3(-88f, -24f, 0f), k * 0.82f);
                    a.hunch += (9f + shake * 0.8f) * k;
                    a.headPitch -= 8f * k;
                    break;
                case 2:     // One arm straight up at a throat, and all of his weight behind it
                    a.rightArm = (new Vector3(-112f + shake * 0.5f, 0f, -4f), new Vector3(-6f, 0f, 0f), k);
                    a.leftArm = (new Vector3(-14f, 0f, -12f), new Vector3(-38f, 0f, 0f), k);
                    a.hunch += 7f * k;
                    a.headPitch -= 13f * k;
                    break;
                case 3:     // Off the ground, with both hands at the hand
                    a.leftArm = (new Vector3(-78f + 6f * Mathf.Sin(t * 9f), 8f, 10f), new Vector3(-104f, 40f, 0f), k);
                    a.rightArm = (new Vector3(-84f - 6f * Mathf.Sin(t * 8f), -8f, -10f), new Vector3(-100f, -40f, 0f), k);
                    a.hunch += Mathf.Sin(t * 7f) * 3f * Calm;
                    a.headPitch += (17f + Mathf.Sin(t * 5.3f) * 4f) * k;
                    a.sway = Mathf.Sin(t * 6.1f) * 3f * Calm;
                    a.climb = -1.4f + 1.2f * Mathf.Sin(t * 8f);
                    break;
                case 4:     // The hilt low, and close
                    a.rightArm = (new Vector3(-46f, 0f, -8f), new Vector3(-44f, 0f, 0f), k);
                    a.leftArm = (new Vector3(-74f, 0f, 16f), new Vector3(-30f, 0f, 0f), k);
                    a.hunch += 12f * k;
                    a.headPitch += 2f * k;
                    break;
                case 7:     // Still held, and there is nothing left in those arms
                    a.leftArm = (new Vector3(-7f + 2f * Mathf.Sin(t * 0.9f), 0f, -5f), new Vector3(-10f, 0f, 0f), k);
                    a.rightArm = (new Vector3(-4f - 2f * Mathf.Sin(t * 0.8f), 0f, 5f), new Vector3(-8f, 0f, 0f), k);
                    a.headPitch += 24f * k;
                    a.sway = Mathf.Sin(t * 0.7f) * 2f;
                    a.climb = -0.5f;
                    break;
                case 6:     // The tips of his fingers together, before his chest
                    a.leftArm = (new Vector3(-27f + 1.2f * Mathf.Sin(t * 0.9f), 12f, 0f), new Vector3(-84f, 33f, 0f), k);
                    a.rightArm = (new Vector3(-27f + 1.2f * Mathf.Sin(t * 0.9f), -12f, 0f), new Vector3(-84f, -33f, 0f), k);
                    break;
                default:    // Folded over it
                    a.leftArm = (new Vector3(-28f + shake, 0f, 6f), new Vector3(-70f, 20f, 0f), k);
                    a.rightArm = (new Vector3(-24f - shake, 0f, -6f), new Vector3(-66f, -20f, 0f), k);
                    a.hunch += (15f + 1.2f * Mathf.Sin(t * 2.4f)) * k;
                    a.headPitch += 12f * k;
                    a.climb = -0.6f;
                    break;
            }
            return true;
        }

        /// <summary>After everybody has moved: the blade, the eyes, whoever stands behind the Emperor, and the light.</summary>
        void Grasped(float dt)
        {
            Pales(dt);
            Part holds = null, hangs = null;
            foreach (var p in parts.Values)
            {
                if (p.place == null || !p.actor.gameObject.activeSelf) { p.stare?.Close(); continue; }
                if (p.place.pose == "stab") holds = p; else if (p.place.pose == "impaled") hangs = p;
                if (p.snap > 0f) p.snap = Mathf.Max(0f, p.snap - dt);
                bool lit = p.role.stare.Length > 0 && (p.possessed || p.role.haunts.Length > 0 || p.role.self);
                if (lit && p.stare == null && ColorUtility.TryParseHtmlString(p.role.stare, out var c)) p.stare = new Stare(transform, c);
                if (p.stare == null) continue;
                if (p.role.haunts.Length > 0) continue;
                if (lit) p.stare.Follow(p.actor, 1f, p.role.brow); else p.stare.Close();
            }
            if (holds != null && hangs != null)
            {
                if (steel == null)
                {
                    steel = new GameObject("His sword").transform;
                    steel.SetParent(transform, false);
                    var pen = new Pen();
                    pen.Paint(Items.Hex(0x9A9CA6)).Box(new Vector3(0f, 0f, 0.62f), new Vector3(0.018f, 0.075f, 1.24f), 1f).Paint(Items.Hex(0x7A1420)).Box(new Vector3(0f, 0f, 0.95f), new Vector3(0.021f, 0.078f, 0.56f)).Paint(Items.Hex(0xB98A3A)).Box(new Vector3(0f, 0f, -0.02f), new Vector3(0.05f, 0.26f, 0.06f)).Paint(Items.Hex(0x2A1420)).Box(new Vector3(0f, 0f, -0.14f), new Vector3(0.036f, 0.04f, 0.22f));
                    Shown.Under(steel, pen, "Sword");
                }
                steel.gameObject.SetActive(true);
                Vector3 at = Heart(hangs) - new Vector3(0f, 0.30f, 0f), way = hangs.actor.ground - holds.actor.ground;
                way.y = 0.10f;
                way.Normalize();
                // Out of his back again, by a hand and a half
                steel.SetPositionAndRotation(at - way * 0.78f, Quaternion.LookRotation(way, Vector3.up));
            }
            else if (steel != null) steel.gameObject.SetActive(false);

            Part his = null;
            foreach (var p in parts.Values) if (p.possessed && p.actor.gameObject.activeSelf) his = p;
            foreach (var p in parts.Values)
            {
                if (p.role.haunts.Length == 0) continue;
                // He steps out of the Emperor's back, stands there for as long as it takes, and goes back in
                bool called = his != null && his.role.id == p.role.haunts;
                if (called) p.haunted = his;
                p.beside = Mathf.MoveTowards(p.beside, called ? 1f : 0f, dt / (called ? 1.3f : 0.7f));
                bool there = p.beside > 0f && p.haunted != null && p.haunted.actor.gameObject.activeSelf;
                var o = p.actor;
                if (p.place == null) p.place = new NightmareFile.Place { id = p.role.id };
                if (o.gameObject.activeSelf != there) o.gameObject.SetActive(there);
                if (!there) { p.stare?.Close(); continue; }
                var a = p.haunted.actor;
                var back = -a.transform.forward;
                float out_ = Mathf.SmoothStep(0f, 1f, p.beside);
                o.transform.localScale = Vector3.one * Mathf.Lerp(0.94f, 1.16f, out_);
                o.ground = a.ground + back * (0.42f * out_);
                o.yaw = a.yaw; o.pace = 0f; o.hunch = a.hunch + 5f; o.headPitch = a.headPitch; o.leftArm = a.leftArm; o.rightArm = a.rightArm;
                o.Pose(dt);
                p.stare?.Follow(o, 0.8f * out_, p.role.brow);
            }
            if (hellish != null || his != null)
            {
                if (hellish == null)
                {
                    hellish = VillainMenu.Lamp("Sevirrus", LightType.Point, new Color(1f, 0.10f, 0.05f), false, transform);
                    hellish.range = 7f;
                    mantle = Streak.Begin(transform, new Color(1f, 0.10f, 0.05f), Streak.Kind.Ball, "Around him");
                }
                hellish.intensity = Mathf.MoveTowards(hellish.intensity, his != null ? 13f : 0f, dt * 22f);
                if (his != null)
                {
                    var over = his.actor.ground + new Vector3(0f, 2.0f, 0f) - his.actor.transform.forward * 0.6f;
                    hellish.transform.position = over;
                    mantle.Around(over - new Vector3(0f, 0.5f, 0f), 3.4f, 0.16f + 0.05f * Mathf.Sin(Time.time * 11f) * Calm);
                }
                else mantle.Hide();
            }
            if (bunker != null && mood != null)
            {
                float b = bunker.Bright;
                key.intensity = mood.power * b; rim.intensity *= 0.35f + 0.65f * b; other.intensity *= 0.35f + 0.65f * b;
            }
        }

        IEnumerator After(float seconds, Action what)
        {
            var shot = stage;
            for (float t = 0f; t < seconds; t += Time.deltaTime) yield return null;
            if (stage == shot && stage != null) what();
        }

        void Bleeds(Part p, Vector3 way, int drops, float pool)
        {
            blood.Spray(Heart(p), way, drops);
            blood.Pool(new Vector3(p.actor.ground.x + UnityEngine.Random.Range(-0.5f, 0.5f), 0.012f, p.actor.ground.z + UnityEngine.Random.Range(-0.4f, 0.4f)), pool, 0.4f);
            p.actor.Body.Bleed(p.actor.Bone("Chest").position, 0.10f + 0.10f * pool);
            if (bunker == null || bunker.Open) return;
            // And on the door behind him
            var s = blood.Pool(new Vector3(p.actor.ground.x + UnityEngine.Random.Range(-0.5f, 0.5f), UnityEngine.Random.Range(1.1f, 1.9f), NightmareSets.Inside - 0.02f), pool * 0.7f, 0.25f);
            s.body.rotation = Quaternion.Euler(-90f, 0f, 0f) * Quaternion.Euler(0f, UnityEngine.Random.Range(0f, 360f), 0f);
        }

        /// <summary>What only happens here. False if it is something else.</summary>
        bool Grasps(NightmareFile.Act act)
        {
            switch (act.act)
            {
                case "lights":
                    if (bunker == null) return true;
                    bunker.steady = act.whom != "off";
                    if (bunker.steady) { Sound(smash, 0.55f); Sound(thud, 1f); jolt = Mathf.Max(jolt, 0.5f); }
                    return true;
                case "gate":
                    if (bunker != null) bunker.Open = act.whom != "shut";
                    Sound(thud, 0.9f); Sound(warp, 0.2f);
                    return true;
                case "bang": bunker?.Bang(); Sound(thud, 1f); Sound(smash, 0.25f); jolt = Mathf.Max(jolt, 0.42f); return true;
                case "sting": Sound(smash, 0.9f); Sound(warp, 0.8f); Sound(thud, 1f); jolt = 0.9f; return true;
                case "gasp": Sound(gasp, act.seconds > 0f ? act.seconds : 0.7f); return true;
                case "heart": heartRate = act.seconds; return true;
            }
            if (Fades_(act) || Dims_(act)) return true;
            if (!parts.TryGetValue(act.who, out var one)) return false;
            if (Stands_up(act, one)) return true;
            parts.TryGetValue(act.whom, out var two);
            var a = one.actor;
            switch (act.act)
            {
                case "beat":
                    if (two == null) return true;
                    a.Attack();
                    Sound(swing, 0.7f);
                    StartCoroutine(After(0.19f, () =>
                    {
                        Sound(thud, 1f); Sound(smash, 0.32f);
                        two.actor.Reel(0.34f);
                        jolt = Mathf.Max(jolt, 0.55f);
                        red = Mathf.Max(red, 0.16f * Calm); flash = flare;
                        Bleeds(two, (two.actor.ground - a.ground).normalized * 1.8f + Vector3.up * 0.9f, 14, 0.5f);
                    }));
                    return true;
                case "impale":
                    if (two == null) return true;
                    a.Wield(null);
                    one.place = one.place.Now(p => { p.pose = "stab"; p.bare = true; });
                    two.place = two.place.Now(p => p.pose = "impaled");
                    one.gesture = two.gesture = 0.7f;
                    two.actor.kneel = two.actor.collapse = 0f; two.actor.pace = 0f; two.bowing = two.falling = false;
                    Sound(swing, 1f); Sound(sear, 0.5f); Sound(thud, 1f);
                    jolt = 1f; red = Mathf.Max(red, 0.45f * Calm); flash = flare;
                    Bleeds(two, (two.actor.ground - a.ground).normalized * 2.8f + Vector3.up * 0.6f, 34, 1.5f);
                    StartCoroutine(After(0.4f, () => Sound(gasp, 0.9f)));
                    return true;
                case "draw":
                    if (two == null) return true;
                    one.place = one.place.Now(p => p.pose = "");
                    two.place = two.place.Now(p => p.pose = "");
                    a.leftArm.much = a.rightArm.much = two.actor.leftArm.much = two.actor.rightArm.much = 0f;
                    Bleeds(two, (a.ground - two.actor.ground).normalized * 2.2f + Vector3.up * 0.7f, 30, 1.9f);
                    two.falling = true; two.then = "";
                    Sound(swing, 0.8f); Sound(sear, 0.3f);
                    jolt = Mathf.Max(jolt, 0.5f);
                    return true;
                case "possess":
                    one.possessed = true;
                    a.Body.Possess(0.10f, true);
                    Sound(thunder, 0.7f); Sound(warp, 0.8f); Sound(thud, 1f);
                    jolt = 0.9f; red = Mathf.Max(red, 0.8f * Calm); flash = Falling;
                    return true;
                case "release": one.possessed = false; a.Body.Possess(0f, false); Sound(warp, 0.35f); return true;
                case "snap": one.snap = 0.7f; Sound(clash, 0.12f); Sound(thud, 0.5f); return true;
                case "trip": one.falling = one.unhurt = true; one.then = "knees"; Sound(gasp, 0.8f); return true;
                case "pose": one.place = one.place.Now(p => p.pose = act.whom); one.gesture = 0f; if (act.whom.Length == 0) a.leftArm.much = a.rightArm.much = 0f; return true;
                case "vanish": a.Body.Hush(); a.gameObject.SetActive(false); return true;
            }
            return false;
        }

        /// <summary>Two points of light where the eyes are, or where they would be behind a visor.</summary>
        class Stare
        {
            readonly Streak[] eyes = new Streak[2];
            readonly Streak haze;
            public Stare(Transform parent, Color c)
            {
                for (int i = 0; i < 2; i++) eyes[i] = Streak.Begin(parent, c, Streak.Kind.Ball, "Eye");
                haze = Streak.Begin(parent, c, Streak.Kind.Ball, "Eyes");
            }

            /// <param name="brow">How far over the joint of the head the eyes are, for those whose face nobody has measured.</param>
            public void Follow(PrologueActor who, float bright, float brow)
            {
                var body = who.Body;
                float tall = body.Height * who.transform.localScale.y / 1.85f;
                Vector3 ahead = who.FromHead(Vector3.forward) - who.Head.position, middle = Vector3.zero;
                int n = Mathf.Min(body.EyeCount, 2);
                for (int i = 0; i < 2; i++)
                {
                    var at = n == 2 ? body.Eye(i) : who.FromHead(new Vector3((i == 0 ? -0.040f : 0.040f) * tall, brow * tall, 0.13f * tall));
                    at += ahead * 0.02f;
                    middle += at * 0.5f;
                    eyes[i].Around(at, 0.085f * tall, 2.6f * bright);
                }
                haze.Around(middle, 0.42f * tall, 0.36f * bright);
            }

            public void Close() { foreach (var e in eyes) e.Hide(); haze.Hide(); }
        }
    }
}
