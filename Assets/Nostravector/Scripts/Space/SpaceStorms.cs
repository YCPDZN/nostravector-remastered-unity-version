using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// Storms, for whoever stands on a world that has them: what one sees and hears of them, what they do to the suit, and where one is
    /// safe: under the ship, in a room somebody built, in a rover, and in the water. On Carax burning rocks fall out of the sky as well.
    /// </summary>
    public partial class SpaceDirector
    {
        /// <summary>Metres around the middle of the ship that lie under its hull.</summary>
        const float Hull = 11f;
        /// <summary>The suit says so below this, and this is what is in it after it has brought them back.</summary>
        const float SuitLow = 30f, SuitSaved = 60f;

        Storm storm;
        Heavens.Body stormOn;
        StormShow stormShow;
        AudioSource gale;
        AudioClip thunder, alarm;
        float boltIn = 2f, thunderAt = -1f, flash, rockIn = 3f, surgeIn = 8f, rumbleIn, burnt, saidLow = -99f, saidBurnt = -99f, lookAt;
        bool safe, underHull, indoors, inTown;

        class Falling { public double3 at; public float age; public Vector3 from; public Streak ring, glow; public Transform rock; }
        readonly List<Falling> falling = new List<Falling>();
        const float RockWarns = 1.1f, RockFalls = 0.55f, RockReach = 5.5f;

        /// <summary>0 for none, 1 for the worst there is.</summary>
        float Stormy => storm?.Strength ?? 0f;
        bool Braving => storm != null && storm.Dangerous && Stormy > 0.3f;

        /// <summary>Every frame, after everybody has moved.</summary>
        void Weathers(float dt)
        {
            bool there = doing == Doing.Ashore && on != null && walker != null;
            if (!there)
            {
                // Aboard nothing of it is left
                if (stormOn != null) Clears();
                if (doing is Doing.Walks or Doing.Flies) save.belongings.heat = Mathf.MoveTowards(save.belongings.heat, Belongings.FullHeat, dt * 9f);
                folk.Suit(Belongings.FullHeat, null, false);
                return;
            }
            if (stormOn != on) { Clears(); stormOn = on; storm = Storm.Of(on.world); }
            bool holds = paused_ || attends || talkingTo != null || Pocketed || ui.SheetOpen || ui.MapOpen || dozes || leaving;
#if UNITY_EDITOR || REHEARSAL
            holds |= films;
#endif
            Shelters(dt);
            if (storm != null)
            {
                if (!holds && storm.Tick(dt)) Turns_();
                Bolts(holds ? 0f : dt);
                if (storm.kind.dire) Rains(dt, holds);
            }
            if (!holds) Wears(dt);
            Shows(dt);
        }
        bool paused_ => pause.Open;

        /// <summary>Something new has begun.</summary>
        void Turns_()
        {
            var k = storm.kind;
            if (storm.phase == Storm.Phase.Warns)
            {
                alarm ??= Sounds.Alarm();
                Sound(alarm, 0.5f, k.dire ? 1.12f : 1f);
                ui.Notice(k.dire ? "CATASTROPHIC WEATHER WARNING" : "WEATHER WARNING", k.dire ? "GET UNDER YOUR SHIP" : $"{k.name} incoming".ToUpperInvariant(), k.dire ? 5f : 4f, k.dire ? "Radiation and debris from Sagittarius A*" : k.hazard > 0f ? "Find shelter: your ship, a room or a rover" : "");
            }
            else if (storm.phase == Storm.Phase.Blows)
            {
                ui.Notice(k.dire ? "EXOSUIT  \u00b7  EXTREME HAZARD" : storm.faux ? "THIS PARADISE HAS A TEMPER" : "WEATHER ALERT", k.name.ToUpperInvariant(), 3.5f);
                rockIn = 3f; surgeIn = 8f; boltIn = 2f; rumbleIn = 1f;
                if (k.dire) { Sound(blast, 0.8f, 0.6f); jolted = Mathf.Max(jolted, 0.8f); }
            }
            else ui.Gain(k.dire ? "The singularity storm has passed, for now" : "The storm has passed");
        }

        /// <summary>Where they are safe from it. Looked up a few times a second.</summary>
        void Shelters(float dt)
        {
            if ((lookAt -= dt) > 0f) return;
            lookAt = 0.25f;
            underHull = (Flat(feet) - Flat(ship.transform.position)).magnitude < Hull && Mathf.Abs(feet.y - ship.transform.position.y) < 30f;
            indoors = haunt != null && haunt.town.ShelterAt(walker.ground) != null;
            safe = underHull || indoors || Driving || swims;
            inTown = false;
            foreach (var t in towns) if (t.on == on && math.length(Middle(on, t.plan) - (here + (double3)(float3)(Quaternion.Inverse(transform.rotation) * feet))) < Hamlet.Wide + 8f) inTown = true;
        }

        /// <summary>How warm it is where they stand, and what that takes from the suit in a second.</summary>
        float? airNow;
        float Harsh => airNow is float t ? Exposed.Drain(t) : 0f;
        int feels;
        bool halfSaid;

        /// <summary>What the storm, the heat and the cold do to the suit, and what follows when there is nothing left of it.</summary>
        void Wears(float dt)
        {
            var bag = save.belongings;
            var k = storm?.kind;
            bool open = !safe && !bout.On, bites = storm != null && storm.Dangerous && Stormy > 0.35f * storm.power && open;
            // A town keeps the air around it bearable, but it does not keep a storm out
            float harsh = open && !inTown ? Harsh : 0f, takes = (bites ? k.hazard * storm.power : 0f) + harsh, had = bag.heat;
            if (takes > 0f) bag.heat -= Difficulties.Exposure(takes * (1f - bag.Warmth)) * dt;
            else if (!bout.On) bag.heat += (safe || inTown ? 9f : 3f) * dt;
            bag.heat = Mathf.Clamp(bag.heat, 0f, Belongings.FullHeat);
            int now = harsh <= 0f ? 0 : airNow > 0f ? 1 : -1;
            if (now != 0 && now != feels) ui.Gain($"{(now > 0 ? "Extreme heat" : "Extreme cold")}  \u00b7  {StarWorld.Whole(airNow.Value)} \u00b0C  \u00b7  your suit is wearing down");
            // Only once for every time they go out into it
            if (now != 0 || safe) feels = now;
            if (bag.heat > 60f) halfSaid = false;
            if (takes <= 0f) { burnt = Mathf.MoveTowards(burnt, 0f, dt * 0.2f); return; }
            if (!halfSaid && had >= 50f && bag.heat < 50f) { halfSaid = true; ui.Gain("Suit protection at 50%"); }
            bool dire = bites && k.dire;
            if (bag.heat < SuitLow && bag.heat > 0f && Time.time - saidLow > (dire ? 12f : 30f))
            {
                saidLow = Time.time;
                ui.Notice("EXOSUIT  \u00b7  PROTECTION CRITICAL", dire ? "GET UNDER YOUR SHIP" : bag.Count("thermal") > 0 ? "GET TO SHELTER, OR USE A THERMAL CELL" : "GET TO SHELTER", 3.5f);
                Sound(alarm ??= Sounds.Alarm(), 0.4f, 1.2f);
            }
            if (bag.heat > 0f) return;
            if (bites && !dire) { StartCoroutine(Saved("EXOSUIT  \u00b7  EMERGENCY RECOVERY", "YOUR SUIT BROUGHT YOU BACK TO YOUR SHIP")); return; }
            // Nothing brings them back from that: it goes straight through to them
            burnt += Difficulties.Exposure(dire ? 0.09f : 0.02f + 0.016f * harsh) * dt;
            ui.Hurt(0.45f + 0.45f * burnt);
            if (Time.time - saidBurnt > 12f)
            {
                saidBurnt = Time.time;
                ui.Notice(dire ? "EXOSUIT FAILED  \u00b7  RADIATION BURNING THROUGH" : now < 0 ? "EXOSUIT EMPTY  \u00b7  YOU ARE FREEZING" : "EXOSUIT EMPTY  \u00b7  YOU ARE BURNING", dire ? "GET UNDER YOUR SHIP NOW" : "GET TO SHELTER NOW", 3.5f);
            }
            if (burnt >= 1f) StartCoroutine(Saved("YOU BLACKED OUT", "YOU COME TO BY YOUR SHIP"));
        }

        /// <summary>Everything goes dark, and they wake up beside the ship.</summary>
        IEnumerator Saved(string small, string big)
        {
            if (dozes || doing != Doing.Ashore) yield break;
            var b = on;
            var kept = storm;
            dozes = true;
            ui.Prompt(null);
            for (; black < 1f; black = Mathf.MoveTowards(black, 1f, Time.deltaTime / 0.9f)) { ui.Black = black; yield return null; }
            doing = Doing.Lands;
            NoRocks();
            Unmeet();
            Destroy(walker.gameObject);
            walker = null;
            pack = null;
            transform.rotation = Quaternion.identity;
            save.belongings.heat = SuitSaved;
            burnt = 0f;
            dozes = false;
            yield return WakeAshore(b);
            // The storm has not gone anywhere meanwhile
            storm = kept; stormOn = b;
            ui.Notice(small, big, 5f);
            Snapshot();
        }

        // ------------------------------------------------------------ lightning

        void Bolts(float dt)
        {
            flash = Mathf.MoveTowards(flash, 0f, Time.deltaTime * 4.5f);
            if (storm.kind.bolts && dt > 0f && storm.phase == Storm.Phase.Blows && Stormy > 0.5f * storm.power && (boltIn -= dt) <= 0f)
            {
                boltIn = Random.Range(1.4f, 5.4f);
                flash = 1f;
                thunderAt = Time.time + Random.Range(0.25f, 1.35f);
            }
            if (thunderAt > 0f && Time.time > thunderAt) { thunderAt = -1f; Sound(thunder ??= Sounds.Thunder(), Random.Range(0.35f, 0.75f), Random.Range(0.8f, 1.1f)); }
        }

        // ------------------------------------------------------------ Carax: rocks out of the sky, and a tide that lifts whoever stands in the open

        void Rains(float dt, bool holds)
        {
            var back = Quaternion.Inverse(transform.rotation);
            Vector3 Scene(double3 at) => transform.rotation * (Vector3)(float3)(at - here);
            for (int i = falling.Count - 1; i >= 0; i--)
            {
                var f = falling[i];
                if (!holds) f.age += dt;
                var at = Scene(f.at);
                float down = Mathf.Clamp01((f.age - RockWarns) / RockFalls);
                f.ring.Flat(at + new Vector3(0f, 0.12f, 0f), 6.8f * (1f + 0.8f * (1f - Mathf.Min(1f, f.age / RockWarns))), f.age * 60f, 0.7f + 1.5f * Mathf.Abs(Mathf.Sin(f.age * 9f)));
                bool seen = f.age > RockWarns;
                f.rock.gameObject.SetActive(seen);
                if (seen)
                {
                    var p = at + f.from * (1f - down);
                    f.rock.position = p;
                    f.rock.Rotate(new Vector3(260f, 190f, 40f) * dt, Space.Self);
                    f.glow.Around(p, 8f, 1.6f);
                }
                if (down < 1f) continue;
                Lands_(f, at);
                Destroy(f.ring.gameObject); Destroy(f.glow.gameObject); Destroy(f.rock.gameObject);
                falling.RemoveAt(i);
            }
            if (holds || storm.phase != Storm.Phase.Blows || Stormy < 0.4f || bout.On) return;
            if ((rockIn -= dt) <= 0f)
            {
                rockIn = Random.Range(0.9f, 2.7f);
                for (int n = Random.value < 0.3f ? 3 : 1; n > 0; n--)
                {
                    // Sometimes right on them, more often close by, and a little ahead of somebody who runs
                    float a = Random.value * Mathf.PI * 2f, far = Random.value < 0.4f ? Random.value * 3.5f : Random.Range(4f, 22f);
                    var spot = Flat(feet) + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * far + Vector2.ClampMagnitude(going * 0.8f, 4f);
                    if ((spot - Flat(ship.transform.position)).magnitude < Hull && Random.value < 0.5f) continue;
                    if (falling.Count < 10) Throws(spot);
                }
            }
            if ((surgeIn -= dt) <= 0f)
            {
                surgeIn = Random.Range(6f, 13f);
                if (!safe && !airborne)
                {
                    airborne = true; swims = false; soars = 0f; rising = Random.Range(6f, 10f); height = 0.05f;
                    going += new Vector2(-Random.Range(7f, 12f), Random.Range(3f, 6f));
                    jolted = Mathf.Max(jolted, 0.5f);
                    Sound(swing, 0.7f, 0.5f);
                    ui.Gain("Gravity surge");
                }
            }
            if ((rumbleIn -= dt) <= 0f) { rumbleIn = Random.Range(2.5f, 5.5f); Sound(thunder ??= Sounds.Thunder(), 0.22f, 0.6f); jolted = Mathf.Max(jolted, 0.12f); }
        }

        void Throws(Vector2 spot)
        {
            var at = Onto(new Vector3(spot.x, 0f, spot.y)).at;
            var o = new GameObject("Debris", typeof(MeshFilter), typeof(MeshRenderer));
            o.transform.SetParent(transform, false);
            o.GetComponent<MeshFilter>().sharedMesh = debris ??= SpaceSkins.Lump(77, new Color(0.30f, 0.17f, 0.12f), new Color(1f, 0.46f, 0.18f));
            o.GetComponent<MeshRenderer>().sharedMaterial = SpaceSkins.Stone;
            o.transform.localScale = Vector3.one * Random.Range(0.7f, 1.2f);
            o.SetActive(false);
            falling.Add(new Falling
            {
                at = here + (double3)(float3)(Quaternion.Inverse(transform.rotation) * at), from = new Vector3(Random.Range(-40f, -30f), 120f, Random.Range(18f, 26f)), rock = o.transform,
                ring = Streak.Begin(transform, new Color(1f, 0.23f, 0.10f), Streak.Kind.Wave, "Debris mark"), glow = Streak.Begin(transform, new Color(1f, 0.48f, 0.16f), Streak.Kind.Ball, "Debris glow")
            });
        }
        Mesh debris;

        /// <summary>One of them hits the ground.</summary>
        void Lands_(Falling f, Vector3 at)
        {
            float far = (Flat(at) - Flat(feet)).magnitude;
            bool hull = (Flat(at) - Flat(ship.transform.position)).magnitude < Hull;
            blasts.Chips(f.at, hull ? 0.8f : 1.5f, hull ? 8 : 16, new Color(1f, 0.42f, 0.14f));
            blasts.Glint(f.at, hull ? 9f : 16f, new Color(1f, 0.6f, 0.3f), 2f, 0.35f);
            blasts.Puff(f.at, hull ? 0.9f : 1.7f, Quaternion.Inverse(transform.rotation) * new Vector3(0f, 2.2f, 0f), new Color(0.28f, 0.20f, 0.17f));
            Sound(blast, hull ? 0.35f : Mathf.Clamp(0.8f - far / 45f, 0.15f, 0.8f), 1.15f);
            jolted = Mathf.Max(jolted, Mathf.Clamp(0.8f - far / 30f, 0.10f, 0.8f));
            flash = Mathf.Max(flash, 0.6f - far / 40f);
            crowd.Missed(at);
            if (hull || safe || far > RockReach || height > 3f) return;
            // The nearer, the worse. What the suit cannot take goes through to them
            float hard = 1f - far / RockReach, much = Difficulties.Exposure(10f + 34f * hard) * (1f - 0.5f * save.belongings.Warmth);
            float over = Mathf.Max(0f, much - save.belongings.heat);
            save.belongings.heat = Mathf.Max(0f, save.belongings.heat - much);
            burnt += over / 100f;
            ui.Hurt(0.5f + 0.5f * hard);
            Sound(thud, 0.8f, 0.7f);
            if (bout.On) return;
            walker.Flinch(0f, hard);
            var away = (Flat(feet) - Flat(at)).normalized;
            going = away * (4f + 7f * hard);
            if (!airborne && !swims) { airborne = true; soars = 0f; rising = 3f + 4f * hard; height = 0.05f; }
        }

        // ------------------------------------------------------------ what one sees and hears

        void Shows(float dt)
        {
            float s = Stormy;
            if (s > 0.001f || stormShow != null)
            {
                stormShow ??= StormShow.Begin(transform.parent);
                float light = 1f;
                if (heavens.Within != null) light = Mathf.Lerp(0.10f, 1f, Mathf.InverseLerp(-0.10f, 0.25f, Vector3.Dot(Vector3.up, -key.transform.forward)));
                // It does not rain under the hull or in a room
                var roof = indoors ? new Vector4(feet.x, feet.y, feet.z, 4.5f) : underHull ? new Vector4(ship.transform.position.x, feet.y, ship.transform.position.z, 9.5f) : Vector4.zero;
                stormShow.Tick(storm, on.world, s, light, roof, indoors, flash, dt);
            }
            if (gale == null && s > 0.001f)
            {
                gale = gameObject.AddComponent<AudioSource>();
                gale.loop = true; gale.clip = Sounds.Gale(); gale.volume = 0f; gale.spatialBlend = 0f;
                gale.Play();
            }
            if (gale != null)
            {
                float loud = s <= 0f ? 0f : s * Mathf.Lerp(0.16f, 0.42f, Mathf.InverseLerp(4f, 20f, storm.kind.wind)) * (indoors || Driving ? 0.4f : underHull ? 0.7f : 1f);
                gale.volume = Mathf.MoveTowards(gale.volume, pause.Open ? 0f : loud * GameSettings.Master * GameSettings.Effects, dt * 0.4f);
                gale.pitch = 0.85f + 0.35f * s + 0.05f * Mathf.Sin(Time.time * 0.7f);
            }
            ui.Lightning(flash, storm != null ? Galaxy.Colour(storm.kind.flash, Color.white) : Color.white);
            // The same bar as in the blizzard on Earth, and it says the same things
            string how = airNow is float t ? Exposed.Says(t) : null, says = null;
            bool blows = storm != null && storm.phase == Storm.Phase.Blows, bad = blows && storm.kind.hazard > 0f;
            if (blows) { int left = Mathf.CeilToInt(Mathf.Max(0f, storm.left)); says = $"{storm.kind.name}  {left / 60}:{left % 60:00}"; }
            else if (storm != null && storm.phase == Storm.Phase.Warns) says = $"{storm.kind.name} incoming";
            else if (how != null) says = char.ToUpperInvariant(how[0]) + how.Substring(1).ToLowerInvariant();
            if (bad || !blows && how != null) says += safe || inTown && !bad ? "  \u00b7  sheltered" : "";
            folk.Suit(save.belongings.heat, says, airNow < Exposed.Cold);
        }

        /// <summary>What has not come down yet never will.</summary>
        void NoRocks()
        {
            foreach (var f in falling) { Destroy(f.ring.gameObject); Destroy(f.glow.gameObject); Destroy(f.rock.gameObject); }
            falling.Clear();
        }

        void Clears()
        {
            storm = null;
            stormOn = null;
            NoRocks();
            flash = burnt = 0f;
            thunderAt = -1f;
            safe = underHull = indoors = inTown = false;
            airNow = null;
            feels = 0;
            lookAt = airAt = 0f;
            if (stormShow != null) stormShow.Hide();
            if (gale != null) gale.volume = 0f;
            ui.Lightning(0f, Color.white);
        }
    }

    /// <summary>The haze of a storm, and all that flies about in it.</summary>
    public sealed class StormShow
    {
        static readonly int Tint = Shader.PropertyToID("_Tint"), Thick = Shader.PropertyToID("_Thick"), Offset = Shader.PropertyToID("_Offset"), Speed = Shader.PropertyToID("_Speed"), Shape = Shader.PropertyToID("_Shape"),
            Roof = Shader.PropertyToID("_Roof"), Strength = Shader.PropertyToID("_Strength");
        GameObject root;
        MeshRenderer air, fall;
        Material haze, flakes;
        AudioSource patter;
        Vector3 blown;

        public static StormShow Begin(Transform parent)
        {
            var s = new StormShow { root = new GameObject("Storm") };
            s.root.transform.SetParent(parent, false);
            MeshRenderer Put(string name, Mesh mesh, Material skin)
            {
                var o = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
                o.transform.SetParent(s.root.transform, false);
                o.GetComponent<MeshFilter>().sharedMesh = mesh;
                var r = o.GetComponent<MeshRenderer>();
                r.sharedMaterial = skin;
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                r.receiveShadows = false;
                return r;
            }
            s.haze = new Material(Resources.Load<Material>("Space/StormAir")) { name = "StormAir" };
            s.flakes = new Material(Resources.Load<Material>("Space/StormFall")) { name = "StormFall" };
            s.patter = s.root.AddComponent<AudioSource>();
            s.patter.loop = true; s.patter.clip = Sounds.Rain(); s.patter.volume = 0f; s.patter.spatialBlend = 0f;
            s.air = Put("Haze", PrologueMeshes.Veils(1f), s.haze);
            s.fall = Put("Fall", PrologueMeshes.Flakes(PhoneGraphics.Sparing ? 4000 : 14000), s.flakes);
            return s;
        }

        public void Hide() => root.SetActive(false);

        /// <param name="light">How much daylight there is, 0 to 1.</param>
        /// <param name="roof">Nothing falls so near to that place.</param>
        public void Tick(Storm storm, StarWorld w, float strength, float light, Vector4 roof, bool indoors, float flash, float dt)
        {
            bool shown = storm != null && strength > 0.004f;
            if (root.activeSelf != shown) { root.SetActive(shown); blown = Vector3.zero; }
            if (!shown) return;
            var k = storm.kind;
            // Whatever falls in drops is heard as well. No time goes by while the game is paused
            if (!patter.isPlaying) patter.Play();
            patter.volume = Mathf.MoveTowards(patter.volume, k.falls > 8f && dt > 0f ? Mathf.Sqrt(strength) * (indoors ? 0.22f : 0.42f) * GameSettings.Master * GameSettings.Effects : 0f, Time.unscaledDeltaTime * 0.5f);
            float gust = 1f + 0.22f * Mathf.Sin(Time.time * 0.9f) + 0.13f * Mathf.Sin(Time.time * 2.3f + 1f), way = w.seed * 0.7f;
            var speed = new Vector3(Mathf.Cos(way) * k.wind * gust, -k.falls, Mathf.Sin(way) * k.wind * gust);
            blown += speed * dt;
            // What burns lights its own haze, also at night
            Color c = storm.Haze(w).linear * ((k.glows ? Mathf.Lerp(0.7f, 1f, light) : light) * k.lit * (1f + 1.6f * flash));
            haze.SetVector(Tint, new Vector4(c.r, c.g, c.b, 1f));
            // Inside one still sees it through the door
            haze.SetFloat(Thick, strength / k.sight * (indoors ? 0.35f : 1f));
            haze.SetVector(Offset, blown);
            Color t = storm.Tint(w).linear * (k.glows ? 2.1f : Mathf.Lerp(0.25f, 1f, light) * (1f + flash));
            flakes.SetVector(Tint, new Vector4(t.r, t.g, t.b, k.cover));
            flakes.SetVector(Offset, blown);
            flakes.SetVector(Speed, speed);
            flakes.SetVector(Shape, new Vector4(k.size, k.streak, k.falls > 8f ? 0f : 0.35f, 0f));
            flakes.SetVector(Roof, roof);
            flakes.SetFloat(Strength, k.amount * Mathf.SmoothStep(0f, 1f, strength * 1.15f));
        }
    }
}
