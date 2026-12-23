using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Nostravector
{
    /// <summary>
    /// James Brown left while the wanderer slept. His tracks lead out over the ice to a meeting with Silas Brennan, Hawthorne's right
    /// hand, that nobody was supposed to see. Words and voices are from the browser game. Afterwards he can be spoken to, and comes along.
    /// </summary>
    public class JamesMeeting : MonoBehaviour
    {
        public enum Stage { Meeting, Talking, Waiting, Together }

        /// <summary>Metres east and north of the station.</summary>
        public static readonly Vector2 Spot = new Vector2(214f, 318f);
        const float Notices = 17f, Beside = 1.05f;
        /// <summary>Silas Brennan's armour and its edge. He wears the same in the Nostrapedia.</summary>
        public static readonly Color SilasArmour = new Color(0.030f, 0.034f, 0.045f), SilasEdge = new Color(0.10f, 0.70f, 0.95f);

        static readonly (bool james, string text)[] Lines =
        {
            (false, "You\u2019re late, Brown."),
            (true, "Storm\u2019s worse than they said. And I\u2019m not alone out here. There\u2019s a survivor from the drop."),
            (false, "A survivor. That was never part of the arrangement."),
            (true, "Neither was that signal. Whatever\u2019s under this ice, it\u2019s waking up."),
            (false, "Then keep your guest warm, and close. Our people will want a look at them."),
            (true, "\u2026Understood.")
        };
        static readonly string[] Found =
        {
            "You followed my tracks all the way out here? In this?",
            "I heard something on the radio last night. A signal, coming from out here, under the ice.",
            "I didn\u2019t want to drag you into it. But you\u2019re here now \u2014 so stay close, and keep your eyes open."
        };

        public Stage Now { get; private set; }
        /// <summary>While this is set the story holds the camera: where it is, what it looks at, and its angle.</summary>
        public (Vector3 eye, Vector3 focus, float angle)? Shot { get; private set; }
        public bool Holds => Shot.HasValue;
        public Explorer James { get; private set; }
        /// <summary>He sits in the rover beside the player.</summary>
        public bool Aboard;
        /// <summary>He has a bout with the player, and Foe.cs moves him.</summary>
        public bool Sparring;
        /// <summary>The player has a bout with somebody else, and he stays where he is and watches.</summary>
        public bool Watching;
        /// <summary>Walls and roofs. He walks around the first and does not fly under the second.</summary>
        public Settlement town;
        public event Action Changed;

        Planet planet;
        PlanetSky sky;
        FrontierView ui;
        StationProgress progress;
        PrologueActor officer;
        Footprints tracks;
        Light lamp;
        AudioSource voice;
        Jetpack pack;
        Explorer player;
        Coroutine playing;
        bool skipped, speaking, jamesSpeaks;
        Vector2 along, across;
        float officerGone, lost;

        public static JamesMeeting Begin(Planet planet, PlanetLife life, SpeciesCatalog catalog, FrontierView ui, StationProgress progress, Explorer player)
        {
            var m = new GameObject("James and the Officer").AddComponent<JamesMeeting>();
            m.planet = planet; m.ui = ui; m.progress = progress; m.player = player;
            m.along = Spot.normalized;
            m.across = new Vector2(m.along.y, -m.along.x);
            m.voice = m.gameObject.AddComponent<AudioSource>();
            m.voice.playOnAwake = false;

            var look = PrologueDirector.JamesLook(catalog);
            m.James = new Explorer(PrologueActor.Cast("James Brown", look, catalog, m.transform), planet, life);
            m.pack = Jetpack.Wear(m.James.actor, look.species);
            m.lamp = new GameObject("James's Lamp").AddComponent<Light>();
            m.lamp.type = LightType.Point;
            m.lamp.color = new Color(1f, 0.62f, 0.32f);
            m.lamp.range = 10f;
            m.lamp.intensity = 2.6f;
            m.lamp.transform.SetParent(m.transform, false);

            m.Now = progress.found ? Stage.Together : progress.sawMeeting ? Stage.Waiting : Stage.Meeting;
            m.James.homebound = m.Now != Stage.Together;
            if (m.Now == Stage.Meeting)
            {
                m.PlaceAt(m.James, Spot + m.across * Beside, -m.across);
                m.officer = m.Officer(catalog);
            }
            else if (m.Now == Stage.Waiting) m.PlaceAt(m.James, Spot + m.along * 24f, -m.along);
            else m.Join();
            if (m.Now != Stage.Together) m.Track();
            planet.Moved += move =>
            {
                if (m.Now == Stage.Together) m.James.Shift(move);
            };
            return m;
        }

        void PlaceAt(Explorer who, Vector2 at, Vector2 facing) => who.Put(new Vector3(at.x, 0f, at.y), Mathf.Atan2(facing.x, facing.y) * Mathf.Rad2Deg);

        /// <summary>Silas Brennan's helmet, closed, on somebody's head. Size is how much larger than the model they stand.</summary>
        public static Transform SilasHelmet(Transform head, Quaternion facing, float size = 1f)
        {
            var helmet = new GameObject("Helmet").transform;
            helmet.SetPositionAndRotation(head.position + facing * new Vector3(0f, 0.125f, 0.012f) * size, facing);
            helmet.localScale = Vector3.one * size;
            Jetpack.Gear("Helmet", helmet, "Gear");
            Jetpack.Gear("Visor", helmet, "Visor");
            helmet.SetParent(head, true);
            return helmet;
        }

        /// <summary>Silas Brennan: black armour with a cold blue edge, and a helmet that shows nothing. The player does not know his name yet, so nothing on screen gives it.</summary>
        PrologueActor Officer(SpeciesCatalog catalog)
        {
            var outfits = catalog[Species.Human].maleWardrobe.outfits;
            var look = new WandererLook { callsign = "SILAS", species = Species.Human, outfit = Mathf.Max(0, Array.FindIndex(outfits, o => o.name == "Croxian")) };
            var who = PrologueActor.Cast("Silas Brennan", look, catalog, transform);
            who.Body.Dye(SilasArmour, SilasEdge);
            who.Body.Bareheaded();
            SilasHelmet(who.Head, who.transform.rotation);
            who.transform.localScale = Vector3.one * 1.09f;
            who.pace = 0f;
            who.terrain = planet.HomeHeight;
            var at = Spot - across * Beside;
            who.ground = new Vector3(at.x, planet.HomeHeight(at.x, at.y), at.y);
            who.yaw = Mathf.Atan2(across.x, across.y) * Mathf.Rad2Deg;
            return who;
        }

        void Track()
        {
            var from = new Vector2(3.2f, -3.0f);
            var to = Now == Stage.Waiting ? Spot + along * 24f : Spot + across * Beside;
            int n = (int)((to - from).magnitude / 0.74f);
            tracks = Footprints.Begin(null, n, true);
            tracks.transform.SetParent(transform, false);
            var ahead = (to - from).normalized;
            var side = new Vector2(ahead.y, -ahead.x);
            Vector2 last = from;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)n, d = t * (to - from).magnitude;
                var p = from + ahead * d + side * (Mathf.Sin(d * 0.045f) * 3.2f + Mathf.Sin(d * 0.013f + 1f) * 6f) * Mathf.Sin(t * Mathf.PI);
                var way = i == 0 ? ahead : p - last;
                tracks.Add(new Vector3(p.x, 0f, p.y), Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg, (i & 1) == 0, 0.95f, planet.HomeHeight);
                last = p;
            }
        }

        void Join()
        {
            Now = Stage.Together;
            James.homebound = false;
            var beside = Quaternion.Euler(0f, player.heading, 0f) * new Vector3(1.7f, 0f, -1.4f);
            if (James.at == Vector3.zero || (James.at - player.at).magnitude > 60f) James.Put(player.at + beside, player.heading);
        }

        // ------------------------------------------------------------ every frame

        /// <summary>The nearest thing to say to James, or null.</summary>
        public string Offer => Now == Stage.Waiting && planet.AtHome && Near(player.at, James.at) < 3.1f ? "Speak to James Brown" : null;

        public void Use() { if (Offer != null && playing == null) playing = StartCoroutine(Tell()); }

        static float Near(Vector3 a, Vector3 b) => new Vector2(a.x - b.x, a.z - b.z).magnitude;

        public void Tick(float dt, bool free)
        {
            bool shown = (Now == Stage.Together || planet.AtHome) && !Aboard;
            if (Aboard) James.at = player.at;
            if (James.actor.gameObject.activeSelf != shown) James.actor.gameObject.SetActive(shown);
            if (tracks != null) tracks.gameObject.SetActive(planet.AtHome);
            if (officer != null) officer.gameObject.SetActive(planet.AtHome);
            lamp.enabled = shown;
            if (!shown) return;

            if (Now == Stage.Meeting && playing == null && free && !player.airborne && Near(player.at, new Vector3(Spot.x, 0f, Spot.y)) < Notices) playing = StartCoroutine(Meet());
            if (Now == Stage.Meeting || Now == Stage.Waiting || Now == Stage.Talking && playing == null) Idle(dt);
            if (Now == Stage.Together && playing == null && !Sparring) { if (Watching && Near(player.at, James.at) < 18f) StandBack(dt); else Follow(dt); }
            pack.Tick(dt);
            lamp.transform.position = James.actor.ground + Quaternion.Euler(0f, James.heading, 0f) * new Vector3(0.45f, 1.05f, 0.5f);
        }

        /// <summary>Standing about: a little weight from foot to foot, and a nod with every other word.</summary>
        void Idle(float dt)
        {
            float t = Time.time;
            void Breathe(PrologueActor who, bool talks, float phase)
            {
                who.headPitch = talks ? Mathf.Sin(t * 6.2f) * 3f + 1f : 1.5f;
                who.headYaw = Mathf.Sin(t * 0.6f + phase) * (talks ? 4f : 7f);
                who.hunch = 1.5f + Mathf.Sin(t * 0.8f + phase);
            }
            if ((Now == Stage.Waiting && planet.AtHome || Now == Stage.Together) && Near(player.at, James.at) < 9f)
            {
                var way = player.at - James.at;
                James.heading = Mathf.MoveTowardsAngle(James.heading, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg, 140f * dt);
            }
            Breathe(James.actor, speaking && jamesSpeaks, 0f);
            James.Tick(default, dt);
            if (officer == null) return;
            Breathe(officer, speaking && !jamesSpeaks, 2f);
            officer.Pose(dt);
        }

        /// <summary>Out of the way of a bout, with his eyes on it.</summary>
        void StandBack(float dt)
        {
            var away = new Vector2(James.at.x - player.at.x, James.at.z - player.at.z);
            var wish = new Wish { face = Mathf.Atan2(-away.x, -away.y) * Mathf.Rad2Deg };
            if (away.magnitude < (James.Pace > 0.3f ? 7f : 5.5f)) wish.way = (away.sqrMagnitude > 0.01f ? away.normalized : Vector2.right) * 0.6f;
            James.actor.headPitch = James.actor.headYaw = 0f;
            James.Tick(wish, dt);
        }

        void Follow(float dt)
        {
            // Beside the player rather than behind, where he would stand in front of the camera.
            bool inside = town != null && town.Covered(player.at);
            var beside = player.at + Quaternion.Euler(0f, player.heading, 0f) * new Vector3(inside ? 1.35f : 2.1f, 0f, inside ? 0.3f : 0.5f);
            if (town != null)
            {
                var up = new Vector3(0f, 1f, 0f);
                beside = town.Clear(player.at + up, beside + up) - up;
            }
            var gap = beside - James.at;
            float far = new Vector2(gap.x, gap.z).magnitude;
            if (far > 170f || Mathf.Abs(gap.y) > 220f)
            {
                James.Put(player.at - Quaternion.Euler(0f, player.heading, 0f) * new Vector3(-3f, 0f, 9f), player.heading);
                return;
            }
            var wish = new Wish();
            float keep = James.Pace > 0.5f ? 0.5f : player.Pace > 0.5f ? 0.9f : 2.2f;
            if (far > keep)
            {
                wish.way = new Vector2(gap.x, gap.z) / far;
                wish.stroll = far < 4f && player.Pace < 2.2f;
                wish.sprint = far > 11f;
                if (far < 3f && !wish.sprint && !wish.stroll) wish.way *= Mathf.Clamp(player.Pace / Explorer.Run + 0.2f, 0.4f, 1f);
                if (player.Pace > 6f && far > 2f) wish.sprint = true;
            }
            // He flies when the player flies, when he falls far behind, and when he is stuck.
            bool stuck = far > (inside ? 2.6f : 7f) && James.Pace < 0.6f && !James.swimming;
            lost = stuck ? lost + dt : 0f;
            if (inside && lost > 2.5f && !player.airborne)
            {
                // The door was round the corner. He is quick about it when nobody looks.
                lost = 0f;
                James.Put(new Vector3(beside.x, player.at.y, beside.z), player.heading);
                return;
            }
            bool fly = !inside && (gap.y > 3.5f || player.airborne && player.Above > 5f || far > 26f || stuck);
            wish.jump = fly && !James.airborne;
            wish.holdJump = fly && James.airborne && (gap.y > -1f || James.Above < 3f);
            James.actor.headPitch = 0f;
            James.actor.headYaw = James.Pace < 0.3f ? Mathf.Clamp(Mathf.DeltaAngle(James.heading, Mathf.Atan2(player.at.x - James.at.x, player.at.z - James.at.z) * Mathf.Rad2Deg), -55f, 55f) : 0f;
            if (James.fuel < 0.05f && fly) James.fuel = 0.4f;           // he brought a bigger tank
            James.Tick(wish, dt);
        }

        // ------------------------------------------------------------ the scenes

        IEnumerator Meet()
        {
            Now = Stage.Talking;
            skipped = false;
            Vector3 centre = new Vector3(Spot.x, planet.HomeHeight(Spot.x, Spot.y), Spot.y), ahead = new Vector3(along.x, 0f, along.y), side = new Vector3(across.x, 0f, across.y);
            Vector3 High(Vector3 p, float up) { p.y = Mathf.Max(planet.HomeHeight(p.x, p.z) + up, centre.y + up * 0.6f); return p; }
            ui.Letterbox(true);
            ui.Skip(true);

            Vector3 a = High(centre - ahead * 8.5f + side * 2.6f, 2.3f), b = High(centre - ahead * 6.4f - side * 0.6f, 1.75f), middle = centre + new Vector3(0f, 1.25f, 0f);
            for (float t = 0f; t < 3f && !Skipping(); t += Time.deltaTime)
            {
                Idle(Time.deltaTime);
                float k = Mathf.SmoothStep(0f, 1f, t / 3f);
                Shot = (Vector3.Lerp(a, b, k), middle, 34f);
                yield return null;
            }
            for (int i = 0; i < Lines.Length && !skipped; i++)
            {
                var (his, text) = Lines[i];
                jamesSpeaks = his;
                Over(his ? James.actor : officer, his ? officer : James.actor, i % 4 < 2 ? 1f : -1f);
                yield return Say(his ? "JAMES BROWN" : "ARMOURED OFFICER", text, $"Meeting/Meeting_{i + 1}", !his);
            }

            // They part: the officer into the dark, James a little way on, alone.
            Vector3 last = High(centre - ahead * 5.2f + side * 1.8f, 1.9f);
            for (float t = 0f; t < 4.6f; t += Time.deltaTime)
            {
                if (Skipping()) break;
                Leave(Time.deltaTime);
                Shot = (last, Vector3.Lerp(middle, centre + ahead * 7f + new Vector3(0f, 1.2f, 0f), t / 4.6f), 36f);
                yield return null;
            }
            Shot = null;
            ui.Hush();
            ui.Letterbox(false);
            ui.Skip(false);
            PlaceAt(James, Spot + along * 24f, -along);
            Destroy(officer.gameObject);
            officer = null;
            progress.sawMeeting = true;
            Now = Stage.Waiting;
            playing = null;
            ui.Notice("WHO IS THAT OFFICER,", "AND WHAT DOES JAMES WANT WITH THEM?", 5.5f);
            Changed?.Invoke();
        }

        void Leave(float dt)
        {
            officerGone += dt;
            var way = (along - across * 0.55f).normalized;
            float goal = Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg;
            officer.yaw = Mathf.MoveTowardsAngle(officer.yaw, goal, 210f * dt);
            officer.pace = Mathf.MoveTowards(officer.pace, 1.75f, dt * 2.5f);
            officer.headPitch = officer.headYaw = 0f;
            float r = officer.yaw * Mathf.Deg2Rad;
            var p = officer.ground + new Vector3(Mathf.Sin(r), 0f, Mathf.Cos(r)) * (officer.pace * dt);
            p.y = planet.HomeHeight(p.x, p.z);
            officer.ground = p;
            officer.Pose(dt);
            James.actor.headPitch = 6f; James.actor.headYaw = 0f;
            James.Tick(new Wish { way = officerGone > 1.1f ? (along + across * 0.12f).normalized : Vector2.zero, stroll = true }, dt);
        }

        IEnumerator Tell()
        {
            Now = Stage.Talking;
            skipped = false;
            jamesSpeaks = true;
            ui.Letterbox(true);
            ui.Skip(true);
            for (int i = 0; i < Found.Length && !skipped; i++)
            {
                Over(James.actor, player.actor, i == 1 ? -1f : 1f);
                yield return Say("JAMES BROWN", Found[i], $"Meeting/Found_{i + 1}", false);
            }
            Shot = null;
            ui.Hush();
            ui.Letterbox(false);
            ui.Skip(false);
            progress.found = true;
            Join();
            playing = null;
            ui.Notice("JAMES BROWN IS WITH YOU", "THE WHOLE WORLD IS OUT THERE", 5f);
            Changed?.Invoke();
        }

        /// <summary>He is close enough to be spoken to.</summary>
        public bool Close => Now == Stage.Together && playing == null && !Aboard && Near(player.at, James.at) < 3.6f && Mathf.Abs(player.at.y - James.at.y) < 1.5f && !James.airborne;

        /// <summary>Later in the story: he says these lines, each with its voice, and then something happens.</summary>
        public void Tell(string[] lines, string voices, Action then)
        {
            if (playing == null) playing = StartCoroutine(Speech(lines, voices, then));
        }

        IEnumerator Speech(string[] lines, string voices, Action then)
        {
            skipped = false;
            jamesSpeaks = true;
            ui.Letterbox(true);
            ui.Skip(true);
            for (int i = 0; i < lines.Length && !skipped; i++)
            {
                Over(James.actor, player.actor, i == 1 ? -1f : 1f);
                yield return Say("JAMES BROWN", lines[i], voices + (i + 1), false);
            }
            Shot = null;
            ui.Hush();
            ui.Letterbox(false);
            ui.Skip(false);
            playing = null;
            then?.Invoke();
            Changed?.Invoke();
        }

        /// <summary>Over the listener's shoulder, with the speaker's face in the light.</summary>
        void Over(PrologueActor speaker, PrologueActor listener, float side)
        {
            Vector3 s = speaker.ground + new Vector3(0f, 1.56f, 0f), l = listener.ground + new Vector3(0f, 1.60f, 0f), line = (s - l).normalized, right = Vector3.Cross(Vector3.up, line) * side;
            var eye = l - line * 0.95f + right * 0.62f + new Vector3(0f, 0.14f, 0f);
            eye.y = Mathf.Max(eye.y, (Now == Stage.Together ? planet.Height(eye.x, eye.z) : planet.HomeHeight(eye.x, eye.z)) + 0.5f);
            if (town != null) eye = town.Clear(l, eye);
            Shot = (eye, s - right * 0.12f, 33f);
        }

        IEnumerator Say(string who, string text, string file, bool cold)
        {
            var clip = Resources.Load<AudioClip>(file);
            float length = clip != null ? clip.length : text.Length * 0.055f + 1f, rate = Mathf.Clamp(length * 0.82f / text.Length, 0.012f, 0.055f);
            if (clip != null) { voice.clip = clip; voice.volume = GameSettings.Master; voice.Play(); }
            speaking = true;
            ui.Speak(who, cold);
            yield return null;
            for (float t = 0f; t < length + 0.7f; t += Time.deltaTime)
            {
                Idle(Time.deltaTime);
                if (Skipping()) break;
                if (Onward()) { if (t >= text.Length * rate) break; t = text.Length * rate; }
                ui.Type(text, (int)(t / rate));
                yield return null;
            }
            voice.Stop();
            speaking = false;
            yield return null;
        }

        static bool Onward()
        {
            var keys = Keyboard.current; var mouse = Mouse.current; var pad = Gamepad.current;
            return keys != null && (keys.eKey.wasPressedThisFrame || keys.spaceKey.wasPressedThisFrame || keys.enterKey.wasPressedThisFrame)
                || mouse != null && mouse.leftButton.wasPressedThisFrame || pad != null && pad.buttonSouth.wasPressedThisFrame || Mobile.Tapped;
        }

        bool Skipping()
        {
            var keys = Keyboard.current; var pad = Gamepad.current;
            if (keys != null && keys.escapeKey.wasPressedThisFrame || pad != null && pad.buttonEast.wasPressedThisFrame || ui.SkipTapped) skipped = true;
            return skipped;
        }
    }
}
