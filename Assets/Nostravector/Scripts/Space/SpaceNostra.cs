using System;
using System.Collections;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// The end of Chapter III and the beginning of Chapter IV, after the browser game's. Sol is free, and there is nothing left to do but to see
    /// the galaxy. On the fifth jump of the Nostra something comes aboard. The crew is cut off below, nothing hurts it, and all one can do is
    /// to hold out until the pod is ready. The Nostra breaks apart. Then Darius Ancin says whose work that was (Betrayal.json), and Chapter IV
    /// begins with a wanderer adrift in an escape pod, who dies where it comes down, and is found (Landfall.json).
    /// </summary>
    public partial class SpaceDirector
    {
        const int Warps = 5;
        bool ToWander => save.station.solFree && !save.station.nostraLost && save.chapter == 3;
        bool Podded => Ship.number == Decks.Pod;

        /// <summary>The bridge is sealed: whoever else is aboard is below, and stays there.</summary>
        bool sealed_;
        PrologueActor intruder;
        Light alarm_;
        float hunted, lunged, lunging, worn, lastWord, sirens;
        int glanced;
        bool struck_, given;

        static readonly string[] Useless = { "It doesn\u2019t even flinch", "Your blow glances off its shell", "Nothing. It isn\u2019t hurt", "It heals as fast as you hit it" };

        /// <summary>What there is to do from here on, or null.</summary>
        string Lost_
        {
            get
            {
                var s = save.station;
                if (sealed_) return intruder == null ? "Something is aboard" : "Survive";
                if (ToWander) return s.warps >= Warps ? "Something is wrong" : Ship.number == ShipDesign.Nostra ? $"Explore the galaxy: jump to other stars  \u00b7  {s.warps} of {Warps}" : $"Explore the galaxy in the Nostra  \u00b7  {s.warps} of {Warps} jumps";
                if (s.Adrift) return s.betrayed ? "Survive: find somewhere to land" : "You are adrift";
                return Awake_;
            }
        }

        /// <summary>What is still to happen of it when the scene begins. False for nothing.</summary>
        bool Loses_()
        {
            var s = save.station;
            if (ToWander && s.warps >= Warps) StartCoroutine(Boarded(5f));
            else if (s.nostraLost && !s.betrayed) StartCoroutine(Rolls(NightmareDirector.Betrayal, 1.2f, () => !s.betrayed));
            else if (s.Adrift && space.ground.Any) Fell();
            else if (s.Adrift) StartCoroutine(Drifts(3f));
            // Saved before the two years were told
            else if (s.landfall && !s.timeSkip) StartCoroutine(Rolls(NightmareDirector.Slept, 1.2f, () => !s.timeSkip));
            else return false;
            return true;
        }

        /// <summary>The war is over, and nobody needs them for once.</summary>
        IEnumerator Sets_out(float after)
        {
            yield return Quiet_(after);
            if (leaving || !ToWander || save.station.warps > 0) yield break;
            Sound(ping, 0.4f, 0.8f);
            ui.Notice("NOTHING LEFT TO WIN", "EXPLORE THE GALAXY", 5.6f, "Take the Nostra to five other stars. M opens the map");
        }

        /// <summary>One more star.</summary>
        void Wanders_()
        {
            if (!ToWander || Ship.number != ShipDesign.Nostra || save.station.warps >= Warps) return;
            save.station.warps++;
            Snapshot();
            if (save.station.warps >= Warps) StartCoroutine(Boarded(7.5f));
        }

        /// <summary>The ship herself, who is the only one who says anything about it.</summary>
        IEnumerator Computer(string line, float lasts)
        {
            Sound(beep, 0.35f, 0.7f);
            ui.Speak("THE NOSTRA", line, lasts);
            for (float t = 0f; t < lasts; t += Time.deltaTime) yield return null;
        }

        // ------------------------------------------------------------ it comes aboard

        IEnumerator Boarded(float after)
        {
            for (float t = 0f; t < after; t += Time.deltaTime) yield return null;
            // Out in space, with nobody shooting, and nothing open
            while (Ship.number != ShipDesign.Nostra || !(doing == Doing.Flies && inside == null || Adrift) || foes.Count > 0 || bout.On || talkingTo != null || dozes || ui.SheetOpen || ui.MapOpen || ui.PlanOpen || pause.Open || Pocketed) { if (leaving || !ToWander) yield break; yield return null; }
            sealed_ = true;
            Sound(thud, 1f, 0.45f);
            shake = 1.2f; jolted = Mathf.Max(jolted, 1.2f);
            AudioDirector.Instance?.FadeMusic(0f, 1.2f);
            ui.Notice("PROXIMITY ALARM", "SOMETHING HIT THE HULL", 2.4f, "");
            for (float t = 0f; t < 2.2f; t += Time.deltaTime) yield return null;
            if (decks == null) yield return Boards(1, "helm");
            else
            {
                doing = Doing.Delves;
                for (; black < 1f; black = Mathf.MoveTowards(black, 1f, Time.deltaTime / 0.4f)) { ui.Black = black; yield return null; }
                Unmeet();
                Musters();
                Onto_(1, "helm");
                yield return null;
                doing = Doing.Walks;
            }
            Disbands();
            Dims();
            var made = Resources.Load<GameObject>("Nightmare/Cast/CatharsisSpawn");
            if (made != null && made.TryGetComponent<WandererBody>(out var model)) intruder = PrologueActor.Cast("It", model, inside);
            else intruder = PrologueActor.Cast("It", new WandererLook { species = Species.Minotaurus, gender = Gender.Male }, catalog, inside);
            var from = decks.landing;
            intruder.ground = decks.Inside(1, new Vector3(from.x, 0f, from.y), 0.5f);
            intruder.yaw = 0f;
            intruder.pace = 0f;
            intruder.Pose(0f);
            vigour = MostVigour;
            if (impacts == null) impacts = Impacts.Begin();
            hunted = worn = lunging = lastWord = 0f; lunged = 1.2f; glanced = 0; given = false;
            ui.Notice("THE NOSTRA", "SOMETHING IS ABOARD", 3.6f, "Your crew is cut off below. You face it alone");
            yield return Computer("Hull breach. Unknown lifeform on the bridge. The crew deck is sealed.", 4.4f);
            if (intruder != null && !given) yield return Computer("Weapons are useless against it. Recommend you run.", 3.6f);
        }

        /// <summary>Emergency light, and what is left of the other.</summary>
        void Dims()
        {
            RenderSettings.ambientSkyColor *= 0.34f; RenderSettings.ambientEquatorColor *= 0.30f; RenderSettings.ambientGroundColor *= 0.30f;
            foreach (var l in rooms.GetComponentsInChildren<Light>()) l.intensity *= 0.28f;
            alarm_ = new GameObject("Alarm").AddComponent<Light>();
            alarm_.transform.SetParent(inside, false);
            alarm_.type = LightType.Point;
            alarm_.color = new Color(1f, 0.10f, 0.07f);
            alarm_.range = 15f;
            alarm_.shadows = LightShadows.None;
        }

        // ------------------------------------------------------------ and it cannot be beaten

        void Stalks(float dt)
        {
            if ((sirens -= dt) <= 0f && !given) { sirens = 2.1f; Sound(siren ??= Sounds.Alarm(), 0.16f); }
            if (alarm_ != null)
            {
                alarm_.transform.localPosition = feet + new Vector3(0f, 2.9f, 0f);
                alarm_.intensity = 9f + 6f * Mathf.Sin(Time.time * 6f) * (GameSettings.ReducedMotion ? 0.3f : 1f);
            }
            impacts?.Tick(dt);
            if (intruder == null) return;
            hunted += dt;
            clawed -= dt;
            worn = Mathf.MoveTowards(worn, 0f, dt * 0.02f);
            Vector2 at = Flat(intruder.ground), to = Flat(feet) - at;
            float far = to.magnitude, speed = 0f, wants = Direction(to);
            bool awake = hunted > 3f && !given;
            intruder.hunch = 7f;
            if (awake)
            {
                lunged -= dt;
                if (lunging > 0f)
                {
                    lunging -= dt;
                    // The claws land in the middle of it
                    if (!struck_ && lunging < 0.32f) { struck_ = true; if (far < 2.7f) Mauled(to); }
                    if (far > 1.5f) at += to / Mathf.Max(far, 0.01f) * (2.4f * dt);
                }
                else if (far < 2.1f)
                {
                    if (lunged <= 0f && intruder.Attack()) { lunged = Random.Range(1.3f, 1.9f); lunging = 0.62f; struck_ = false; Sound(growl ??= Sounds.Roar(0), 0.30f, Random.Range(0.55f, 0.72f)); }
                }
                else
                {
                    // It takes its time at first
                    speed = hunted > 34f ? 4.4f : hunted > 16f ? 3.5f : 2.6f;
                    var way = Flat(decks.Toward(1, intruder.ground, feet)) - at;
                    if (way.sqrMagnitude > 0.0004f) { way.Normalize(); at += way * (speed * dt); wants = Direction(way); }
                }
            }
            // Nobody walks through it
            if (far < 1.1f && far > 0.01f) feet = decks.Inside(1, feet + new Vector3(to.x, 0f, to.y) / far * ((1.1f - far) * Mathf.Min(1f, dt * 14f)), 0.36f);
            var place = decks.Inside(1, new Vector3(at.x, 0f, at.y), 0.5f);
            intruder.ground = place;
            intruder.pace = speed;
            intruder.yaw = Mathf.MoveTowardsAngle(intruder.yaw, wants, 260f * dt);
            intruder.headYaw = Mathf.Clamp(Mathf.DeltaAngle(intruder.yaw, Direction(to)), -50f, 50f);
            intruder.Pose(dt);
            Lashes();
            if (hunted <= 3f || given) return;
            folk.Duel("? ? ?", 1f - worn, 1f, vigour / MostVigour, 1f, intruder.ground + new Vector3(0f, 2.0f, 0f), false, lunging > 0.32f, false, view, 0, 0);
            folk.Phase("UNKNOWN LIFEFORM  \u00b7  YOU ARE ALONE");
            folk.Hold(Weapon_, Mathf.CeilToInt(vigour), Mathf.RoundToInt(MostVigour));
            if (!given && (vigour <= MostVigour * 0.15f || hunted > 75f)) { given = true; StartCoroutine(Abandons()); }
        }
        AudioClip siren, growl;

        /// <summary>The rest of its tail, which hangs on what a body with a tail moves by itself.</summary>
        void Lashes()
        {
            float t = Time.time;
            int i = 0;
            foreach (string name in new[] { "TailB", "TailC", "TailD", "TailE" })
            {
                i++;
                var bone = intruder.Bone(name);
                if (bone == null) continue;
                if (!tails.TryGetValue(name, out var rest) || bone != tailed[name]) { tails[name] = rest = bone.localRotation; tailed[name] = bone; }
                bone.localRotation = rest * Quaternion.Euler(Mathf.Sin(t * 2.2f - i * 0.7f) * 5f, 0f, Mathf.Sin(t * 1.6f - i * 0.8f) * (6f + 2f * i));
            }
        }
        readonly System.Collections.Generic.Dictionary<string, Quaternion> tails = new System.Collections.Generic.Dictionary<string, Quaternion>();
        readonly System.Collections.Generic.Dictionary<string, Transform> tailed = new System.Collections.Generic.Dictionary<string, Transform>();

        /// <summary>About a tenth of what they can take, and never the last of it.</summary>
        void Mauled(Vector2 way)
        {
            if (clawed > 0f) return;
            if (walker.Untouchable) { folk.Word("DODGED", 0.7f, null); return; }
            clawed = 0.35f;
            bool held = walker.Guarded;
            float taken = Difficulties.DamageTaken(MostVigour * Random.Range(0.085f, 0.125f)) * (held ? 0.4f : 1f);
            vigour = Mathf.Max(1f, vigour - taken);
            jolted = Mathf.Max(jolted, held ? 0.6f : 1.2f);
            var chest = walker.ground + new Vector3(0f, 1.15f, 0f);
            var off = new Vector3(way.x, 0f, way.y).normalized;
            if (held) { Sound(Sounds.Clash(), 0.8f); walker.Jar(1f); impacts.Block(chest, off, 0.4f); }
            else { Sound(thud, 0.9f); walker.Flinch(0f, 0.8f); folk.Pain(taken / MostVigour); impacts.Hit(chest, off, Impacts.Red, 0.8f); }
            going += way.normalized * 5f;
        }

        /// <summary>The player has struck at it. It does not matter.</summary>
        void Glances_off()
        {
            var (grip, _) = Arms.Of(camping.InHand);
            Vector2 to = Flat(intruder.ground) - Flat(feet);
            if (hunted <= 3f || to.magnitude > Arms.Reach(grip) + 0.9f || Mathf.Abs(Mathf.DeltaAngle(facing, Direction(to))) > 80f) return;
            worn = Mathf.Min(0.03f, worn + 0.012f);
            impacts.Block(intruder.ground + new Vector3(0f, 1.5f, 0f), new Vector3(-to.x, 0f, -to.y).normalized, 0.6f);
            Sound(Sounds.Clash(), 0.5f, 0.7f);
            jolted = Mathf.Max(jolted, 0.3f);
            if (glanced++ % 4 == 0 && Time.time - lastWord > 2f) { lastWord = Time.time; folk.Word(Useless[glanced / 4 % Useless.Length], 1.4f, new Color(1f, 0.60f, 0.60f)); }
        }

        // ------------------------------------------------------------ abandon ship

        IEnumerator Abandons()
        {
            folk.EndDuel();
            Sound(thud, 1f, 0.5f);
            jolted = Mathf.Max(jolted, 1.4f);
            ui.Notice("YOU CAN\u2019T WIN THIS", "IT HAS YOU", 2.8f, "");
            for (float t = 0f; t < 1.7f; t += Time.deltaTime) yield return null;
            jolted = Mathf.Max(jolted, 1.8f);
            Sound(blast, 0.7f, 0.6f);
            yield return Computer("Reactor containment failing. Abandon ship. Escape pod one is open.", 3.8f);
            doing = Doing.Delves;
            Sound(thud, 1f, 0.5f);
            for (; black < 1f; black = Mathf.MoveTowards(black, 1f, Time.deltaTime / 0.5f)) { ui.Black = black; yield return null; }
            yield return Computer("Pod sealed. Launching.", 1.8f);
            Escapes_out();
            yield return Breaks_apart();
        }

        /// <summary>The bridge is gone, and she is seen from outside.</summary>
        void Escapes_out()
        {
            sealed_ = false;
            intruder = null; alarm_ = null;
            tails.Clear(); tailed.Clear();
            if (impacts != null) Destroy(impacts.gameObject);
            impacts = null;
            folk.EndDuel();
            Unboard();
            moored = Mooring.Space;
            ship.gameObject.SetActive(true);
            speed = push = 0f;
            Settle();
            ui.Letterbox(true);
            ui.Prompt(null);
        }

        /// <summary>The pod gets clear, and the Nostra does not.</summary>
        IEnumerator Breaks_apart()
        {
            doing = Doing.Leaves;
            ui.Letterbox(true);
            ui.Flying(false);
            var pod = ShipModel.Begin(transform, ShipDesign.Of(Decks.Pod));
            pod.thrust = 1f;
            Quaternion turn = heading;
            Vector3 fwd = turn * Vector3.forward, up = turn * Vector3.up, side = turn * Vector3.right;
            var parts = ship.transform.Find("Body").Cast<Transform>().ToArray();
            var home = parts.Select(p => p.position).ToArray();
            var ways = new[] { fwd * 3.5f + up * 1.2f, -fwd * 6f - side * 3f, -fwd * 3f + side * 5f - up * 2f };
            var spins = new[] { new Vector3(5f, 3f, 9f), new Vector3(-16f, 8f, 21f), new Vector3(13f, -19f, -11f) };
            Vector3 podAt = side * 5f - up * 1.5f, heart = ship.Heart.y * up;
            var glow = Streak.Begin(transform, new Color(1f, 0.55f, 0.22f), Streak.Kind.Ball, "The reactor");
            var light = new GameObject("The reactor").AddComponent<Light>();
            light.transform.SetParent(transform, false);
            light.type = LightType.Point; light.color = new Color(1f, 0.56f, 0.26f); light.range = 150f; light.intensity = 0f; light.shadows = LightShadows.None;
            AudioDirector.Instance?.FadeMusic(0f, 0.5f);
            const float Boom = 5.2f, Long = 12.5f;
            float next = 1.1f;
            bool gone = false;
            for (float t = 0f; t < Long; t += Time.deltaTime)
            {
                float dt = Mathf.Min(Time.deltaTime, 0.05f), after = t - Boom;
                podAt += (side * (9f + t * 3.4f) - fwd * 2.2f + up * 0.7f) * dt;
                pod.transform.SetPositionAndRotation(podAt, Quaternion.LookRotation((side - fwd * 0.22f).normalized, up) * Quaternion.Euler(0f, 0f, 24f * t));
                black = Mathf.Clamp01(t < 1f ? 1f - t / 0.8f : (t - Long + 1.1f) / 1f);
                ui.Black = black;
                if (after < 0f)
                {
                    float rough = GameSettings.ReducedMotion ? 0.05f : 0.05f * t;
                    ship.thrust = 0.35f + 0.35f * Mathf.PerlinNoise(t * 8f, 2f);
                    ship.transform.position = Random.insideUnitSphere * rough;
                    ship.transform.rotation = turn * Quaternion.Euler(1.2f * t, 0f, -2.6f * t);
                    if (t > next)
                    {
                        next += Mathf.Lerp(0.75f, 0.22f, t / Boom);
                        var spot = turn * new Vector3(Random.Range(-3f, 3f), Random.Range(1.5f, 4.5f), Random.Range(-10f, 10f));
                        blasts.Boom(here + (double3)(float3)spot, Random.Range(3f, 6f), spot.normalized * 6f, new Color(0.10f, 0.10f, 0.12f), 4);
                        Sound(blast, 0.45f, Random.Range(0.7f, 1f));
                    }
                    glow.Around(heart, 6f + 5f * t, 0.10f * t);
                    light.intensity = 40f * t;
                }
                else
                {
                    if (!gone)
                    {
                        gone = true;
                        home = parts.Select(p => p.position).ToArray();
                        ship.thrust = 0f;
                        for (int i = 0; i < 7; i++) blasts.Boom(here + (double3)(float3)(turn * new Vector3(Random.Range(-4f, 4f), Random.Range(0f, 5f), -12f + 4f * i)), Random.Range(10f, 19f), Random.insideUnitSphere * 14f, new Color(0.08f, 0.08f, 0.10f), 14);
                        Sound(blast, 1f, 0.5f); Sound(thud, 1f, 0.35f); Sound(smash, 0.8f, 0.4f);
                        ui.Notice("", "THE NOSTRA IS GONE", 5f, "");
                    }
                    for (int i = 0; i < parts.Length; i++)
                    {
                        parts[i].position = home[i] + ways[Mathf.Min(i, 2)] * (after * 1.5f);
                        parts[i].rotation = Quaternion.AngleAxis(spins[Mathf.Min(i, 2)].magnitude * after, turn * spins[Mathf.Min(i, 2)].normalized) * turn;
                    }
                    if (t > next && after < 4.5f) { next = t + 0.35f; blasts.Boom(here + (double3)(float3)(Random.insideUnitSphere * (6f + 4f * after)), Random.Range(3f, 7f), Random.insideUnitSphere * 5f, new Color(0.10f, 0.10f, 0.12f), 3); }
                    float flash = Mathf.Exp(-after * 1.5f);
                    glow.Around(heart, 34f + 60f * after, 1.7f * flash + 0.10f);
                    light.intensity = 900f * flash + 30f;
                }
                // Over the pod, and back at her
                var eye = podAt + side * 11f + up * (3.4f + 0.1f * t) + fwd * (5f + 0.25f * t);
                float jolt = GameSettings.ReducedMotion ? 0f : 1.4f * Mathf.Exp(-Mathf.Abs(after - 0.15f) * 2.4f) * (after > 0f ? 1f : 0f);
                eyeAt = eye;
                view.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(Vector3.Lerp(podAt, heart, 0.62f) - eye, up) * Quaternion.Euler(Mathf.Sin(t * 61f) * jolt, Mathf.Sin(t * 49f) * jolt, 0f));
                view.fieldOfView = 50f;
                yield return null;
            }
            black = 1f; ui.Black = 1f;
            Destroy(light.gameObject);
            Destroy(glow.gameObject);
            Destroy(pod.gameObject);
            Begins_four();
            yield return Rolls(NightmareDirector.Betrayal, 0f, () => !save.station.betrayed);
        }

        /// <summary>From here on it is Chapter IV. They have the pod, a little warp, and nobody.</summary>
        void Begins_four()
        {
            var s = save.station;
            hangar.Loses(ShipDesign.Nostra, Decks.Pod);
            s.nostraLost = true;
            save.chapter = Mathf.Max(save.chapter, 4);
            s.parted.AddRange(save.party);
            save.party.Clear();
            foreach (var m in save.guild.members) m.follows = false;
            space.cells = Mathf.Max(space.cells, 3);
            space.aboard = 0;
            space.parcel = new Parcel();
            vigour = MostVigour;
            Bring();
            Settle();
            ui.Letterbox(false);
            ui.Flying(true);
            doing = Doing.Flies;
            diplomacy?.Flies();
            Snapshot();
        }

        // ------------------------------------------------------------ adrift

        IEnumerator Drifts(float after)
        {
            yield return Quiet_(after);
            if (leaving || !save.station.Adrift || space.ground.Any) yield break;
            Sound(ping, 0.4f, 0.6f);
            ui.Notice("ADRIFT IN AN ESCAPE POD", "FIND SOMEWHERE TO LAND", 6f, "It has thrusters, and a little warp left. You are alone");
        }

        /// <summary>The first ground under the pod. The film goes on from there.</summary>
        bool Fell()
        {
            if (!Podded || !save.station.Adrift) return false;
            StartCoroutine(Rolls(NightmareDirector.Landfall, 1.6f, () => save.station.Adrift));
            return true;
        }

        // ------------------------------------------------------------ for whoever only wants to see it

        /// <summary>Tools > Nostravector > The loss of the Nostra: "jump", "aboard", "pod" or "adrift".</summary>
        void Rehearses_loss(string part)
        {
            Rehearses_war("peace");
            save.station.solFree = true;
            save.station.warps = 4;
            foreach (string what in new[] { "war", "eris.free", "nox.rises" }) save.growth.told.Add(what);
            StopAllCoroutines();
            Unmeet();
            space.system = Galaxy.Systems.First(s => s.id != "sol" && s.id != "janira").id;
            space.ground = new Grounded();
            if (inside != null) Destroy(inside.gameObject);
            inside = null; walker = null; pack = null; on = null;
            Arrive(false);
            doing = Doing.Flies;
            ui.Flying(true);
            if (part == "jump") return;
            save.station.warps = Warps;
            if (part == "aboard") { StartCoroutine(Boarded(1.5f)); return; }
            if (part == "pod") { StartCoroutine(Breaks_apart()); return; }
            Begins_four();
            save.station.betrayed = true;
            if (part is "wakes" or "archamus")
            {
                var s = save.station;
                s.landfall = s.timeSkip = true; s.woken = part == "archamus"; s.nameless = s.woken ? 11 : 0;
                Era.Held = ToWake;
                Era.Dress(GetComponent<UnityEngine.UIElements.UIDocument>().rootVisualElement, save);
                StopAllCoroutines();
                Lies();
                Arrive(true);
                if (ToWake) StartCoroutine(Wakes()); else feet = Within(Sanctum.Bench + new Vector3(-4f, 0f, -14f), 0.4f);
                return;
            }
            StartCoroutine(Drifts(1f));
        }
    }
}
