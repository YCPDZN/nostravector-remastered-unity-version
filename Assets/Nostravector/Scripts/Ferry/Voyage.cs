using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// From the deck of the ferry to the day the wanderer wakes at Orion's. The night after the pier and the day before the coast are new: the
    /// captain's words were written for this game; their recordings are Ship_1.mp3 and so on, and Coast_1.mp3 and so on, in Resources/Ferry.
    /// The road out of Ad-Nostra, Orion and the narrator are from the browser game's second chapter.
    /// </summary>
    public partial class Escape
    {
        const string Captain = "FERRY CAPTAIN", Suit = "EXOSUIT";

        static readonly (string who, string text)[] Night =
        {
            (Suit, "Suit breach, left side. Blood loss severe. Apply pressure to the wound."),
            (Captain, "Stay down. Don\u2019t you dare try to stand up."),
            (Captain, "That blade went in under your ribs, and it came out again on its way home. Thirty years on this water, and I have never seen a thing like it."),
            (Suit, "Seal failed. Blood loss critical."),
            (Captain, "You heard your suit. Your hand, here. Push. Harder than that. Good."),
            (Captain, "I can tie it off. I can\u2019t mend it. There is no doctor on this boat, and I am not turning her round. Not with him standing on my pier."),
            (Captain, "The man you put in the water. He booked one passage. One. I did wonder who the second pair of boots belonged to."),
            (Captain, "So it\u2019s yours now. We run north, for Africa. It is weeks, if the engine holds. Stay awake, stranger. Somebody ought to use that ticket.")
        };
        static readonly (string who, string text)[] Noon =
        {
            (Captain, "Drink. Small sips. You couldn\u2019t keep the last one down either."),
            (Captain, "It closed, and then it opened again. That\u2019s the heat. It won\u2019t let anything heal out here."),
            (Suit, "Core temperature forty point one. Cooling offline."),
            (Captain, "Look up. That smudge is Africa. There is one road out of the harbour, and there are people at the end of it."),
            (Captain, "Whoever you find first, you let them help you. That\u2019s an order, from the only captain you\u2019ve got.")
        };
        static readonly string[] Found =
        {
            "Hey! Hey, are you alright? Somebody get water!",
            "Oh God. Oh God, don\u2019t move. Don\u2019t you move.",
            "You\u2019re burning up. How long have you been walking in this heat in that thing?",
            "Look at me. Look at me. Breathe with me. In\u2026 and out.",
            "You came off the southern ferry? Nobody walks off that boat looking like this.",
            "Stay with me, friend. I\u2019ve watched too many people close their eyes for the last time. You are not going to be one of them."
        };
        static readonly string[] Narrator =
        {
            "The wanderer had escaped Antarctica from Croxian Mascar, a member of the Human Federation of Sol\u2019s Terra Imperia military.",
            "Weeks at sea, on a ferry deck baking under the equatorial sun, finished what the ice had started. Their body gave out on the first road they found.",
            "The man who found them asked no questions. He carried them to his home on the edge of the harbour town, and he kept them alive.",
            "For fourteen days the wanderer drifted in and out of fever, hearing a voice that talked to them as though they could answer.",
            "His name was Orion. And when the wanderer finally whispered the name Croxian Mascar, the old man went very quiet.",
            "Now, at last, the wanderer is awake."
        };

        /// <summary>The ship goes somewhere, and Moor leaves it alone.</summary>
        bool sailing;
        Vector3 course;
        PrologueActor captain, orion;
        Transform flask;

        IEnumerator Voyage()
        {
            Quiet = party.Absent = Mine = true;
            Dark(1f);
            Film(true);
            scoreTo = 0f;
            ui.Red = 0f;
            blood.Clean();
            if (camp.Driving) camp.Leave();
            player.actor.gameObject.SetActive(true);
            player.actor.Wield(null);
            yield return null;
            if (!Cutscenes.Is(Cutscenes.Road)) yield return AtSea();
            if (!Cutscenes.Is(Cutscenes.Ferry)) yield return Collapse();
            if (!Cutscenes.On || Cutscenes.Is(Cutscenes.Road) && !stopped) yield return Narration();
            if (Cutscenes.On)
            {
                Dark(1f);
                yield return new WaitForSeconds(0.4f);
                yield return SceneManager.LoadSceneAsync(Cutscenes.Menu);
                yield break;
            }
            yield return Awake_();
            playing = null;
        }

        // ------------------------------------------------------------ on the ferry

        /// <summary>Lays the ferry on open water, on its way in some direction, with the light of an hour of its choice.</summary>
        IEnumerator Sea(double latitude, double longitude, float heading, float height, bool morning)
        {
            Dark(1f);
            Carry(latitude, longitude);
            PlanetSky.Seconds = PlanetSky.SecondsFor(Terra.Direction(latitude, longitude), height, morning);
            sailing = true;
            course = new Vector3(0f, 0f, 0f);
            bow = heading;
            ship.gameObject.SetActive(true);
            ship.Tied = false;
            ship.pace = 6f;
            ship.swell = 0.85f;
            Under(0f);
            for (float t = 0f; t < 8f && !(planet.Ready && t > 0.5f); t += Time.unscaledDeltaTime) { Shot = (course + new Vector3(0f, 8f, -20f), course, 50f); yield return null; }
            skipped = false;
            hum.volume = 0f;
            hum.Play();
        }
        float bow;

        /// <summary>One step further north.</summary>
        void Under(float dt)
        {
            course += Quaternion.Euler(0f, bow, 0f) * new Vector3(0f, 0f, ship.pace * dt);
            ship.Put(course, bow);
            hum.volume = 0.30f * (1f - 0.6f * dark) * GameSettings.Master * GameSettings.Effects;
        }

        /// <summary>How fast the ferry goes, less the bit of it that is felt as wind.</summary>
        Vector3 Way => Quaternion.Euler(0f, ship.turn, 0f) * new Vector3(0f, 0f, ship.pace * 0.8f);

        static readonly Vector3 Bed = new Vector3(0.9f, Ship.Deck, -12.6f);

        /// <summary>Flat on the deck, with their feet to the stern.</summary>
        void Lay(float up)
        {
            var w = player.actor;
            Stand(Bed, 180f);
            w.collapse = 0f; w.supine = 1f; w.clutch = 0f;
            w.headPitch = up + Mathf.Sin(Time.time * 0.7f) * 2f;
            w.headYaw = Mathf.Sin(Time.time * 0.43f) * 9f;
            w.hunch = 0f; w.sway = 0f;
        }

        /// <summary>The captain at a spot on the deck. True once she is there.</summary>
        bool Walks(Vector3 to, float pace, Vector3 at)
        {
            var gap = to - her;
            gap.y = 0f;
            bool there = gap.magnitude < 0.12f;
            captain.pace = Mathf.MoveTowards(captain.pace, there ? 0f : pace, Time.deltaTime * 14f);
            if (!there) her += gap.normalized * Mathf.Min(captain.pace * Time.deltaTime, gap.magnitude);
            var look = there ? at - her : gap;
            float goal = Mathf.Atan2(look.x, look.z) * Mathf.Rad2Deg;
            hers = Mathf.MoveTowardsAngle(hers, goal, 420f * Time.deltaTime);
            captain.deckway = Way;
            captain.ground = ship.Rocked(her);
            captain.yaw = ship.turn + hers;
            bool talks = speaking && speaker == Captain;
            captain.headPitch = (captain.kneel > 0.5f ? 13f : 12f) + (talks ? Mathf.Sin(Time.time * 6f) * 2.6f : 0f);
            captain.headYaw = Mathf.Sin(Time.time * 0.8f) * 3f;
            captain.hunch = captain.kneel * 17f;
            captain.lunge = captain.kneel * 0.55f;
            captain.Pose(Time.deltaTime);
            if (flask != null) flask.SetPositionAndRotation(captain.Palm + captain.transform.forward * 0.05f, captain.transform.rotation * Quaternion.Euler(20f, 0f, 12f));
            return there;
        }
        Vector3 her;
        float hers;

        IEnumerator AtSea()
        {
            var w = player.actor;
            w.supine = 0f; w.collapse = 0f; w.pace = 0f; w.clutch = 0f; w.hunch = 0f; w.sway = 0f; w.headPitch = 0f;
            w.gameObject.SetActive(true);
            w.Pose(0f);
            Wounded();
            if (captain == null)
            {
                // A long dark coat and a grey braid.
                var f = catalog[Species.Human].femaleWardrobe;
                captain = PrologueActor.Cast("Ferry captain", new WandererLook
                {
                    callsign = "CAPTAIN", species = Species.Human, gender = Gender.Female, armour = 8, skin = 2, hair = 6,
                    outfit = Mathf.Max(0, Array.FindIndex(f.outfits, o => o.name == "In\u00e9s")), face = Mathf.Max(0, Array.FindIndex(f.faces, o => o.name == "Malia")), hairStyle = Mathf.Max(0, Array.FindIndex(f.hair, o => o.name == "Braid"))
                }, catalog, transform);
                captain.pace = 0f;
                captain.Body.WearCape(false);
            }

            // ---- the first night
            yield return Sea(-56.5, 168.2, 0f, 4.5f, true);
            Blood.Stain[] trail = null;
            void Spill()
            {
                // From the rail where it happened to where they were laid down.
                trail = new Blood.Stain[7];
                for (int i = 0; i < 6; i++) trail[i] = blood.Pool(ship.Rocked(Vector3.Lerp(new Vector3(-1.4f, Ship.Deck + 0.012f, -19.6f), Bed + new Vector3(-0.1f, 0.012f, 0.2f), i / 5f) + new Vector3(Mathf.Sin(i * 2.3f) * 0.22f, 0f, 0f)), i == 0 ? 1.7f : Random.Range(0.35f, 0.7f), 0.1f, ship.Body);
                trail[6] = blood.Pool(ship.Rocked(Bed + new Vector3(0.32f, 0.02f, 1.05f)), 1.9f, 34f, ship.Body);
            }
            Lay(4f);
            bleeding = 0.21f;
            Spill();
            captain.gameObject.SetActive(true);
            captain.kneel = 0f;
            her = new Vector3(1.6f, Ship.Deck, -0.7f); hers = 180f;
            heartRate = 1.25f; heartLoud = 0.5f;
            var beside = Bed + new Vector3(-0.72f, 0f, 1.0f);
            var middle = Bed + new Vector3(0f, 0f, 1.05f);
            float lying = 0f;
            bool come = false;
            void All()
            {
                Under(Time.deltaTime);
                lying += Time.deltaTime;
                Lay(come ? 14f : 4f);
                bool there = Walks(come ? beside : her, 3.6f, middle);
                captain.kneel = Mathf.MoveTowards(captain.kneel, come && there ? 1f : 0f, Time.deltaTime * 2.6f);
                float pain = 0.18f + 0.07f * Mathf.Sin(lying * 1.3f);
                See(pain + beat * 0.16f, 0.35f, 0f, 0.22f, 0f);
            }
            var fadeIn = StartCoroutine(Darken(0f, 2.6f));
            yield return For(6.2f, t =>
            {
                All();
                float k = Smooth(t / 6.2f);
                Shot = (ship.Scene(new Vector3(Mathf.Lerp(15f, 11f, k), Mathf.Lerp(12f, 8.2f, k), Mathf.Lerp(-40f, -29f, k))), ship.Scene(new Vector3(0f, 4.2f, -3f)), 46f);
            });
            for (int i = 0; i < Night.Length && !skipped; i++)
            {
                if (i == 1) come = true;
                var (who, text) = Night[i];
                var line = StartCoroutine(Say(who, text, "Ship_" + (i + 1), who == Suit));
                for (float t = 0f; t == 0f || speaking; t += Time.deltaTime)
                {
                    All();
                    Vector3 head = w.Head.position, face = captain.Head.position;
                    switch (i)
                    {
                        case 0: Shot = (ship.Rocked(Bed + new Vector3(0.7f, 2.5f - t * 0.05f, 0.2f)), ship.Rocked(Bed + new Vector3(0f, 0.1f, 1.1f)), 48f); Roll = 12f + t * 1.2f; break;
                        case 1: Shot = (ship.Rocked(Bed + new Vector3(1.15f, 0.30f, 0.1f)), Vector3.Lerp(ship.Rocked(Bed + new Vector3(0f, 0.6f, 4f)), face, 0.75f), 50f); Roll = -7f; break;
                        case 2: Shot = (ship.Rocked(Bed + new Vector3(1.75f, 1.05f, 0.45f)), face + new Vector3(0f, -0.10f, 0f), 34f); Roll = 0f; break;
                        case 3: Shot = (WoundAt + ship.Body.rotation * new Vector3(0.95f, 0.75f, -0.55f), WoundAt, 40f); Roll = 6f; break;
                        case 4: Shot = (ship.Rocked(Bed + new Vector3(1.5f, 0.98f, 2.8f)), Vector3.Lerp(face, WoundAt, 0.5f), 42f); Roll = 0f; break;
                        case 5: Shot = (ship.Rocked(Bed + new Vector3(0.78f, 0.92f, 2.15f)), face, 40f); Roll = -9f; break;
                        case 6: Shot = (ship.Rocked(Bed + new Vector3(-4.0f, 0.9f, -4.4f + t * 0.08f)), ship.Rocked(Bed + new Vector3(0.2f, 0.75f, 1.2f)), 38f); Roll = 0f; break;
                        default: Shot = (ship.Rocked(Bed + new Vector3(1.5f, 0.8f + t * 0.09f, 0.5f - t * 0.1f)), Vector3.Lerp(face, ship.Rocked(new Vector3(-2f, 5.4f, 0f)), Smooth(Part(t, 5f, 10f)) * 0.02f), 36f); break;
                    }
                    yield return null;
                }
                yield return line;
            }
            ui.Hush();
            StopCoroutine(fadeIn);
            var fadeOut = StartCoroutine(Darken(1f, 2.4f));
            for (float t = 0f; dark < 1f; t += Time.deltaTime) { All(); Shot = (ship.Scene(new Vector3(-16f, 7f, -34f - t)), ship.Scene(new Vector3(0f, 5f, 0f)), 44f); Roll = 0f; See(0f, 0f, 0f, 0f, 0f); yield return null; }
            yield return fadeOut;
            if (Cutscenes.On && stopped) yield break;

            // ---- the last day
            blood.Clean();
            ui.Card("AT SEA", "SIXTEEN DAYS LATER");
            hum.Stop();
            yield return Sea(harbour.sight.latitude, harbour.sight.longitude - 0.82, 90f, 58f, false);
            skipped = false;
            yield return For(2.4f, t => { Under(Time.deltaTime); Lay(0f); });
            ui.Card(null);
            Lay(2f);
            bleeding = 0.24f;
            Spill();
            foreach (var s in trail) { s.now = 0.95f; s.speed = 1f; }
            heartRate = 1.7f; heartLoud = 0.45f;
            captain.kneel = 1f; come = true;
            her = beside; hers = 90f;
            flask = Flask();
            fadeIn = StartCoroutine(Darken(0f, 2f));
            void Heat() { All(); See(0.16f + beat * 0.12f, 0.42f, Mathf.Max(0f, Mathf.Sin(lying * 0.9f) - 0.80f) * 3.2f, 0.30f, 0f); }
            yield return For(4.4f, t => { Heat(); Shot = (ship.Rocked(Bed + new Vector3(2.4f, 5.6f - t * 0.25f, -2.6f + t * 0.2f)), ship.Rocked(Bed + new Vector3(0f, 0f, 1.2f)), 44f); Roll = t * 1.5f; });
            for (int i = 0; i < Noon.Length && !skipped; i++)
            {
                var (who, text) = Noon[i];
                var line = StartCoroutine(Say(who, text, "Coast_" + (i + 1), who == Suit));
                for (float t = 0f; t == 0f || speaking; t += Time.deltaTime)
                {
                    Heat();
                    Vector3 head = w.Head.position, face = captain.Head.position;
                    Roll = 0f;
                    switch (i)
                    {
                        case 0: Shot = (ship.Rocked(Bed + new Vector3(1.55f, 0.75f, 0.7f)), Vector3.Lerp(face, head, 0.35f), 40f); break;
                        case 1: Shot = (WoundAt + ship.Body.rotation * new Vector3(0.9f, 0.8f, -0.5f), Vector3.Lerp(WoundAt, face, Smooth(Part(t, 2.2f, 4.2f)) * 0.8f), 42f); break;
                        case 2: Shot = (head + ship.Body.rotation * new Vector3(0.75f, 0.42f, 0.35f), head, 34f); Roll = 8f; break;
                        case 3: Shot = (ship.Rocked(Bed + new Vector3(3.6f, 1.6f, -6.4f)), Vector3.Lerp(face, ship.Scene(new Vector3(-3f, 7f, 400f)), Smooth(Part(t, 1.0f, 3.2f)) * 0.06f), 42f); break;
                        default: Shot = (ship.Rocked(Bed + new Vector3(0.78f, 0.92f, 2.15f)), face, 40f); Roll = -8f; break;
                    }
                    yield return null;
                }
                yield return line;
            }
            ui.Hush();
            StopCoroutine(fadeIn);
            Dark(0f);
            Destroy(flask.gameObject);
            flask = null;
            yield return For(9.5f, t =>
            {
                All();
                See(0f, 0.42f, 0f, 0f, 0f);
                Roll = 0f;
                Shot = (ship.Scene(new Vector3(-19f + t * 0.5f, 9.5f + t * 0.45f, -50f)), ship.Scene(new Vector3(-2f, 17f, 70f)), 42f);
                if (t > 2.6f && !titled) { titled = true; ui.Card("THE FERRY FROM THE SOUTH", "ARRIVING IN SOUTH AFRICA"); }
                Dark(Mathf.Max(0.34f * Part(t, 1.6f, 3f), Part(t, 7.8f, 9.4f)));
            });
            titled = false;
            ui.Card(null);
            Dark(1f);
            heartRate = 0f;
            SeeClearly();
            captain.gameObject.SetActive(false);
            sailing = false;
            w.deckway = Vector3.zero;
            hum.Stop();
            blood.Clean();
            w.supine = 0f;
        }
        bool titled;

        Transform Flask()
        {
            var o = new GameObject("Flask").transform;
            o.SetParent(transform, false);
            var pen = new Pen();
            pen.Paint(new Color(0.42f, 0.46f, 0.36f)).Tube(new Vector3(0f, -0.09f, 0f), new Vector3(0f, 0.07f, 0f), 0.050f, 0.050f, 12).Tube(new Vector3(0f, 0.07f, 0f), new Vector3(0f, 0.095f, 0f), 0.050f, 0.024f, 12);
            pen.Paint(new Color(0.72f, 0.74f, 0.76f)).Tube(new Vector3(0f, 0.095f, 0f), new Vector3(0f, 0.125f, 0f), 0.021f, 0.021f, 10);
            Shown.Under(o, pen, "Flask");
            return o;
        }

        // ------------------------------------------------------------ the road out of Ad-Nostra

        /// <summary>A spot on the main road of Ad-Nostra: x to the south of it, z along it from the quay inland. The gate is at 88, and Orion's porch at 145.</summary>
        Vector3 Road(float x, float y, float z) => AdNostra.Scene(harbour, z - Milestone, y, x);
        /// <summary>The heading of somebody who looks along this way on the road.</summary>
        float Along(float x, float z) => AdNostra.Heading(harbour, z, x);
        /// <summary>From the browser game's middle, where Orion's house stands there, to the point from which the road is counted.</summary>
        const float Milestone = 121f;
        static float Wob(float t, float seed) => Mathf.Sin(t * 1.31f + seed) * 0.5f + Mathf.Sin(t * 2.71f + seed * 2.3f) * 0.3f + Mathf.Sin(t * 5.9f + seed * 4.1f) * 0.2f;
        static float Peak(float t, float at, float wide) => Mathf.Max(0f, 1f - Mathf.Abs(t - at) / wide);

        IEnumerator Ashore_(double height, bool morning)
        {
            Dark(1f);
            Carry(harbour.sight.latitude, harbour.sight.longitude);
            PlanetSky.Seconds = PlanetSky.SecondsFor(harbour.sight.Direction, height, morning);
            for (float t = 0f; t < 8f && !(planet.Ready && t > 0.5f); t += Time.unscaledDeltaTime) { Shot = (Road(2f, 2f, 108f), Road(0f, 1f, 100f), 40f); yield return null; }
        }

        PrologueActor Orion()
        {
            if (orion != null) return orion;
            var m = catalog[Species.Human].maleWardrobe;
            var look = new WandererLook
            {
                callsign = "ORION", species = Species.Human, gender = Gender.Male,
                outfit = Mathf.Max(0, Array.FindIndex(m.outfits, o => o.name == "Orion")), face = Mathf.Max(0, Array.FindIndex(m.faces, o => o.name == "Orion")), hairStyle = Mathf.Max(0, Array.FindIndex(m.hair, o => o.name == "Slick"))
            };
            return orion = PrologueActor.Cast("Orion", look, catalog, transform);
        }

        IEnumerator Collapse()
        {
            var w = player.actor;
            Mine = walking = true;
            skipped = false;
            ui.Card("CHAPTER II", "THE LION OF HARBIN", "CAPE TOWN, SOUTH AFRICA");
            sound(thud, 0.7f);
            float card = Time.time;
            yield return Ashore_(52.0, false);
            const float Ground = 0.075f;
            float ahead = Along(0f, 1f), z0 = 97f;
            Vector3 feet = new Vector3(0f, Ground, z0);
            w.supine = w.collapse = 0f; w.pace = 0f;
            player.at = w.ground = Road(feet.x, feet.y, feet.z); w.yaw = player.heading = ahead;
            w.Pose(0f);
            Wounded();
            bleeding = 0.21f;
            var o = Orion();
            o.gameObject.SetActive(true);
            o.pace = 0f; o.kneel = 0f; o.hunch = 0f; o.headPitch = 0f; o.raise = 0f;
            Vector3 his = new Vector3(1.4f, Ground, z0 + 32f);
            while (Time.time - card < 3.6f && !Skipping()) yield return null;
            skipped = false;
            ui.Card(null);
            var open = StartCoroutine(Darken(0f, 1.6f));
            hum.volume = 0f; hum.Play();
            ring.volume = 0f; ring.Play();

            float t = 0f, nextDrop = 0f, nextBreath = 0f, knelt = 0f, over = 0f, jerk = 0f;
            bool l1 = false, c1 = false, c2 = false, c3 = false, dropped = false, fell = false, talked = false, flat = false, first = false;
            Blood.Stain pool = null;
            Coroutine words = null;
            var pulse = new Func<float, float>(now => now < 8f ? 84f + now * 8f : now < 15f ? 150f + Mathf.Sin(now * 3f) * 12f : now < 17.6f ? 0f : Mathf.Max(30f, 64f - (now - 17.6f) * 1.6f));
            void Cough(float strength)
            {
                sound(cough, 0.8f); jolt = 0.4f * strength;
                var mouth = w.Head.position + w.Head.rotation * Vector3.zero + Quaternion.Euler(0f, ahead, 0f) * new Vector3(0f, -0.02f, 0.14f);
                blood.Spray(mouth, Quaternion.Euler(0f, ahead, 0f) * new Vector3(0f, 0.1f, 1.5f), Mathf.RoundToInt(12f * strength), 0.4f);
            }
            while (!skipped)
            {
                float dt = Time.deltaTime * (t > 15f && t < 16.4f ? 0.34f : 1f);
                t += dt;
                if (Skipping()) break;
                float bpm = flat ? 0f : pulse(t);
                heartRate = bpm / 60f; heartLoud = t < 15f ? 0.45f + t * 0.03f : 0.35f;
                hum.volume = 0.10f * GameSettings.Master * GameSettings.Effects;
                float red = 0f, tunnel = 0f, lid = 0f, grey = 0f, blur = 0f;
                float lurch1 = Peak(t, 2.8f, 0.45f), lurch2 = Peak(t, 5.6f, 0.5f);
                if ((nextDrop -= dt) <= 0f && t < 15f && !dropped)
                {
                    // Every step leaves something on the road.
                    nextDrop = Mathf.Lerp(0.75f, 0.28f, t / 12f);
                    blood.Spray(WoundAt, new Vector3(0f, -0.2f, 0f), 2, 0.5f);
                    blood.Pool(Road(feet.x - 0.16f + Random.Range(-0.1f, 0.1f), Ground + 0.035f, feet.z + Random.Range(-0.05f, 0.1f)), Random.Range(0.14f, 0.34f), 0.4f);
                }
                if ((nextBreath -= dt) <= 0f && t < 15f) { nextBreath = t < 8f ? 1.35f - t * 0.06f : 0.8f; sound(gasp, 0.16f + t * 0.012f); }

                Vector3 cam, look;
                float roll, angle = 42f;
                if (t < 8f)
                {
                    // Staggering: dragging their feet, lurching, catching themselves.
                    float k = t / 8f;
                    feet = new Vector3(Mathf.Sin(t * 0.8f) * 0.25f + lurch1 * 0.45f - lurch2 * 0.55f, Ground, z0 + t * 0.7f);
                    w.walk = 0.52f - 0.35f * (lurch1 + lurch2); w.stepsPerSecond = 1.25f;
                    w.sway = Wob(t * 0.8f, 1f) * (4f + k * 7f) + lurch1 * 14f - lurch2 * 17f;
                    w.hunch = 11f + k * 11f + (lurch1 + lurch2) * 12f; w.headPitch = 9f + k * 9f; w.headYaw = Wob(t, 5f) * 9f;
                    w.clutch = 1f - 0.8f * Mathf.Max(lurch1, lurch2);
                    w.yaw = ahead + lurch1 * 12f - lurch2 * 14f;
                    if (t > 2.7f && !l1) { l1 = true; sound(thud, 0.5f); jolt = 0.3f; }
                    if (t > 5.5f && !c1) { c1 = true; Cough(1f); }
                    lid = Peak(t, 4.1f, 0.18f) * 0.6f + Peak(t, 7f, 0.22f) * 0.85f;
                    red = 0.10f + k * 0.25f + beat * 0.15f; grey = k * 0.35f; blur = 0.12f + k * 0.25f + beat * 0.15f; tunnel = k * 0.2f;
                    cam = Road(feet.x + 2.4f + Wob(t, 11f) * 0.25f, 1.45f + Wob(t, 13f) * 0.08f, feet.z + 4.2f - t * 0.15f); look = Road(feet.x, 1.25f, feet.z); roll = Wob(t * 0.6f, 5f) * 4f;
                }
                else if (t < 12f)
                {
                    // Close: they stand, and the world does not.
                    float k = (t - 8f) / 4f;
                    w.walk = Mathf.MoveTowards(w.walk, 0f, dt * 1.5f);
                    w.sway = Wob(t * 1.4f, 4f) * 11f; w.hunch = 22f + Wob(t, 9f) * 5f; w.headPitch = 16f; w.clutch = 1f;
                    if (Random.value < dt * 9f) blood.Spray(WoundAt, new Vector3(0f, -0.3f, 0f), 1, 0.5f);
                    if (!first) { first = true; blood.Pool(Road(feet.x - 0.1f, Ground + 0.03f, feet.z + 0.1f), 0.95f, 5f); }
                    bleeding = 0.21f + 0.06f * k;
                    lid = t > 11.1f && t < 11.55f ? 1f : Mathf.Max(0f, Mathf.Sin(t * 2.2f)) * 0.25f;
                    red = 0.36f + beat * 0.35f; grey = 0.4f; blur = 0.5f + beat * 0.3f; tunnel = 0.3f;
                    var head = w.Head.position;
                    cam = head + (Road(0.75f + Wob(t, 21f) * 0.06f, 0.05f + Wob(t, 23f) * 0.05f, 1.45f - k * 0.35f) - Road(0f, 0f, 0f)); look = head - new Vector3(0f, 0.06f, 0f); roll = 7f + Wob(t, 6f) * 3.5f; angle = 38f;
                }
                else if (t < 15f)
                {
                    // Their knees go. Dropped, not lowered.
                    float d = Part(t, 12f, 12.3f);
                    w.walk = 0f; w.collapse = 0.45f * d * d; w.sway = Wob(t, 2f) * 5f; w.hunch = 24f + Mathf.Max(0f, Mathf.Sin(t * 9f)) * 5f; w.clutch = 1f;
                    if (d >= 1f && !dropped) { dropped = true; sound(thud, 0.9f); jolt = 0.6f; life.Burst(Road(feet.x, Ground + 0.1f, feet.z + 0.3f), 0.18f, 6); pool = blood.Pool(Road(feet.x - 0.05f, Ground + 0.045f, feet.z + 0.55f), 2.3f, 16f); }
                    if (t > 12.9f && !c2) { c2 = true; Cough(1.6f); }
                    if (t > 13.9f && !c3) { c3 = true; Cough(1.2f); }
                    lid = Mathf.Max(0f, Mathf.Sin(t * 3.1f)) * 0.35f;
                    red = 0.45f + beat * 0.3f; grey = 0.5f; blur = 0.55f + beat * 0.25f; tunnel = 0.35f;
                    cam = Road(feet.x - 2.1f + Wob(t, 31f) * 0.2f, 0.62f + Wob(t, 33f) * 0.06f, feet.z + 1.5f); look = Road(feet.x, 0.85f, feet.z + 0.1f); roll = -10f + Wob(t, 8f) * 4f;
                }
                else if (t < 17.6f)
                {
                    // Slowly, and then all at once.
                    float k = Part(t, 15f, 16.25f);
                    w.collapse = 0.45f + 0.55f * k; w.clutch = 1f - k; w.hunch = 24f * (1f - k); w.sway = 0f;
                    if (k >= 1f && !fell) { fell = true; sound(thud, 1f); sound(Sounds.Smash(), 0.35f); jolt = 1.3f; ui.Flare(); life.Burst(Road(feet.x, Ground + 0.15f, feet.z + 1.1f), 0.22f, 9); }
                    lid = fell ? Mathf.Clamp(0.2f + (t - 16.3f) * 0.2f, 0f, 0.5f) : 0f;
                    red = 0.5f; grey = 0.6f; blur = 0.6f; tunnel = Part(t, 16.2f, 17.6f) * 0.45f;
                    cam = Road(feet.x - 2.3f, 0.60f + (1f - k) * 0.25f, feet.z + 2.0f); look = Road(feet.x, 0.45f, feet.z + 0.8f); roll = -14f * k;
                }
                else
                {
                    // Their face in the dust, a ringing, and somebody who runs up the road.
                    w.collapse = 1f;
                    ring.volume = Mathf.Clamp01((t - 17.6f) / 3f) * (talked ? 0.045f : 0.085f) * GameSettings.Master * GameSettings.Effects;
                    Vector3 to = new Vector3(feet.x + 1.0f, Ground, feet.z + 1.75f), gap = to - his;
                    float far = new Vector2(gap.x, gap.z).magnitude;
                    if (knelt <= 0f)
                    {
                        if (t > 18.2f && far > 0.35f)
                        {
                            float run = Mathf.Min(6.5f, far * 3.2f + 1f);
                            o.pace = Mathf.MoveTowards(o.pace, run, dt * 16f);
                            his += new Vector3(gap.x, 0f, gap.z).normalized * (o.pace * dt);
                            o.yaw = Along(gap.x, gap.z);
                            if (o.Stepped) sound(step, 0.25f);
                        }
                        else if (t > 18.2f) { knelt = t; sound(thud, 0.5f); jolt = 0.25f; }
                        else { o.pace = 0f; o.yaw = Along(0f, -1f); }
                        cam = Road(feet.x + 0.62f + Wob(t, 41f) * 0.02f, 0.26f, feet.z + 1.35f); look = Road(feet.x + 1.05f, 0.62f, feet.z + 7f); roll = 62f; angle = 58f;
                    }
                    else
                    {
                        float k = Smooth(Part(t, knelt, knelt + 0.5f));
                        o.pace = Mathf.MoveTowards(o.pace, 0f, dt * 20f);
                        o.kneel = k; o.hunch = 24f * k; o.lunge = 0.55f * k;
                        o.headPitch = 20f + (speaking ? Mathf.Sin(t * 6.4f) * 3f : 0f); o.headYaw = Mathf.Sin(t * 1.1f) * 3f;
                        o.yaw = Mathf.MoveTowardsAngle(o.yaw, Along(feet.x - his.x, feet.z + 1.45f - his.z), 300f * dt);
                        // He shakes them.
                        w.sway = 0f; w.hunch = Mathf.Sin(t * 13f) * 2f * Peak(Mathf.Repeat(t - knelt, 5f), 1f, 0.7f);
                        var face = o.Head.position;
                        cam = Vector3.Lerp(Road(feet.x + 0.62f, 0.26f, feet.z + 1.35f), Road(feet.x - 0.55f + Wob(t, 41f) * 0.03f, 0.42f + Wob(t, 43f) * 0.02f, feet.z + 0.95f), k);
                        look = Vector3.Lerp(Road(feet.x + 1.05f, 0.62f, feet.z + 7f), face - new Vector3(0f, 0.05f, 0f), k); roll = Mathf.Lerp(62f, 24f + Wob(t * 0.5f, 3f) * 3f, k); angle = Mathf.Lerp(58f, 40f, k);
                        if (t > knelt + 0.7f && !talked) { talked = true; words = StartCoroutine(Speaks()); }
                        if (talked && spoke && over <= 0f) over = t;
                    }
                    o.ground = Road(his.x, his.y, his.z);
                    float end = over > 0f ? Part(t, over, over + 3f) : 0f;
                    if (over > 0f && t > over + 0.6f && !flat) { flat = true; hum.Stop(); score.Stop(); hum.clip = Sounds.Flatline(); hum.Play(); }
                    if (flat) hum.volume = 0.10f * GameSettings.Master * GameSettings.Effects;
                    lid = 0.16f + Mathf.Max(0f, Mathf.Sin(t * 1.1f)) * 0.30f + end * 0.85f - (speaking ? 0.12f : 0f);
                    red = 0.30f + beat * 0.25f; grey = 0.62f + end * 0.3f; blur = 0.42f + Wob(t, 3f) * 0.14f - (speaking ? 0.12f : 0f); tunnel = 0.5f + Wob(t, 7f) * 0.08f + end * 0.5f;
                    if (over > 0f && t > over + 3.4f) break;
                }
                w.ground = Road(feet.x, feet.y, feet.z);
                player.at = w.ground;
                if (o.gameObject.activeSelf) o.Pose(dt);
                jerk = Mathf.MoveTowards(jerk, 0f, dt);
                Shot = (cam, look, angle);
                Roll = roll;
                See(red, tunnel, lid, grey, Mathf.Clamp01(blur));
                yield return null;
            }
            if (words != null) StopCoroutine(words);
            StopCoroutine(open);
            voice.Stop();
            speaking = false;
            ui.Hush();
            Dark(1f);
            heartRate = 0f;
            ring.Stop();
            SeeClearly();
            Roll = 0f;
            for (float s = 0f; s < 1.5f && flat; s += Time.deltaTime) { hum.volume *= 1f; yield return null; }
            hum.Stop();
            hum.clip = Sounds.Waves();
            walking = false;
            blood.Clean();
            o.gameObject.SetActive(false);
            o.kneel = o.hunch = o.lunge = o.headPitch = 0f; o.pace = 0f;

            IEnumerator Speaks()
            {
                spoke = false;
                for (int i = 0; i < Found.Length && !skipped; i++) yield return Say("???", Found[i], "Orion_" + (i + 1), false, 0.45f);
                ui.Hush();
                spoke = true;
            }
        }
        bool spoke;

        // ------------------------------------------------------------ two weeks later

        IEnumerator Narration()
        {
            var w = player.actor;
            Dark(1f);
            skipped = false;
            sound(thud, 0.7f);
            ui.Card("SOUTH AFRICA", "2 WEEKS LATER");
            // The house on the edge of the town, at night.
            yield return Ashore_(-16.0, false);
            w.gameObject.SetActive(false);
            var o = Orion();
            Vector3 bench = Road(5.6f, 0f, 145.6f);
            o.gameObject.SetActive(true);
            o.pace = 0f; o.kneel = 0f;
            yield return For(2.6f);
            ui.Card(null);
            float shown = 1f;
            float began = Time.time;
            for (int i = 0; i < Narrator.Length && !skipped; i++)
            {
                var line = StartCoroutine(Say("NARRATOR", Narrator[i], "Narrator_" + (i + 1), true, 0.9f));
                while (true)
                {
                    float t = Time.time - began;
                    // Only what he carried them to can be seen, and not well.
                    shown = Mathf.MoveTowards(shown, i < 1 ? 1f : i < 5 ? 0.34f : 1f, Time.deltaTime * 0.35f);
                    Dark(shown);
                    o.ground = bench; o.yaw = Along(-1f, -0.35f); o.headPitch = i == 4 ? 16f : 4f; o.headYaw = Mathf.Sin(t * 0.4f) * 8f;
                    o.Pose(Time.deltaTime);
                    Shot = i < 3 ? (Road(-3.5f + t * 0.03f, 2.2f, 121f + t * 0.16f), Road(9f, 1.7f, 144f), 40f) : (Road(1.2f, 1.55f, 149.8f - t * 0.03f), o.Head.position, 34f);
                    if (!speaking && t > 0.2f) break;
                    yield return null;
                }
                yield return line;
            }
            ui.Hush();
            Dark(1f);
            o.gameObject.SetActive(false);
        }

        /// <summary>The door of Orion's house, and the whole world outside it.</summary>
        IEnumerator Awake_()
        {
            // Late enough in the day for the sun to go down over what comes next.
            yield return Ashore_(26.0, false);
            yield return new WaitForSeconds(0.9f);
            Release();
            var w = player.actor;
            w.gameObject.SetActive(true);
            player.Put(Road(5.4f, 0.1f, 142.4f), Along(-0.45f, -1f));
            Face?.Invoke(player.heading);
            sail = 0f;
            james.Leave();
            save.belongings.heat = Belongings.FullHeat;
            save.works.rested = PlanetSky.Seconds;
            Told.landed = true;
            save.chapter = Mathf.Max(save.chapter, 2);
            Quiet = false;
            SeeClearly();
            Changed?.Invoke();
            var open = StartCoroutine(Darken(0f, 2.5f));
            yield return Woken();
            StopCoroutine(open);
            Dark(0f);
            Tell?.Invoke("EVERY TELEPORTER ANSWERS NOW", "THE WORLD IS OPEN");
        }
    }
}
