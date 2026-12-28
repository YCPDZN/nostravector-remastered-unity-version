using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// Croxian Mascar on the shore of the Ross Sea. He runs after the player, cuts at whoever is close, leaps at whoever is far away,
    /// and throws his scythe: it flies past its mark and comes back into his hand, and it cuts both ways. Nothing the player does harms
    /// him. Who is hurt, and how badly, is decided in Pier.cs.
    /// </summary>
    public class Croxian
    {
        enum Doing { Stand, Chase, Draw, Swing, Crouch, Leap, Land }

        const float OutPace = 25f, HomePace = 31f, Edge = 1.05f, Wide = 3.2f;
        public static readonly string Scythe = Arms.Id(Grip.Scythe, Arms.Mascar);

        public readonly Explorer who;
        public PrologueActor Body => who.actor;
        /// <summary>The scythe while it is in the air.</summary>
        public readonly Transform blade;
        public bool Loose { get; private set; }
        /// <summary>How hard, from where, and whether it was the scythe in his hand.</summary>
        public Action<float, Vector3, bool> Hit;
        public Action<AudioClip, float> Sound;
        /// <summary>Metres a second on foot.</summary>
        public float pace = 6.2f;

        readonly Planet planet;
        readonly Settlement town;
        readonly Transform ring;
        readonly AudioSource whirl;
        readonly AudioClip swing = Sounds.Swing(), thud = Sounds.Thud(), clash = Sounds.Clash(), smash = Sounds.Smash();
        Doing doing;
        float time, cutAt, throwAt, leapAt, spin, flown;
        bool homeward, cutOut, cutHome, done;
        Vector3 from, goal, mark, start, bladeAt, bow;

        public Croxian(SpeciesCatalog catalog, Planet planet, PlanetLife life, Settlement town, Transform parent)
        {
            this.planet = planet; this.town = town;
            var w = catalog[Species.Human].maleWardrobe;
            int Of(string[] names, string name) => Mathf.Max(0, Array.IndexOf(names, name));
            var look = new WandererLook
            {
                callsign = "CROXIAN MASCAR", cloak = WandererLook.Imperial, species = Species.Human, gender = Gender.Male,
                outfit = Of(Array.ConvertAll(w.outfits, o => o.name), "Croxian"), face = Of(Array.ConvertAll(w.faces, f => f.name), "Croxian"), hairStyle = Of(Array.ConvertAll(w.hair, h => h.name), "Short")
            };
            who = new Explorer(PrologueActor.Cast("Croxian Mascar", look, catalog, parent), planet, life) { town = town };
            Body.transform.localScale = Vector3.one * 1.06f;
            Body.haste = 1.05f;
            Body.Wield(Scythe);

            blade = new GameObject("Thrown scythe").transform;
            blade.SetParent(parent, false);
            blade.localScale = Vector3.one * 1.12f;
            var pen = new Pen();
            Arms.Draw(pen, Grip.Scythe, Arms.Mascar);
            Shown.Under(blade, pen, "Scythe");
            var glow = blade.gameObject.AddComponent<Light>();
            glow.type = LightType.Point; glow.range = 4f; glow.intensity = 1.1f; glow.color = Arms.Mascar.glow;
            whirl = blade.gameObject.AddComponent<AudioSource>();
            whirl.clip = Sounds.Whirl(); whirl.loop = true; whirl.playOnAwake = false;
            blade.gameObject.SetActive(false);

            pen = new Pen();
            pen.Shine(new Color(0.95f, 0.10f, 0.08f)).Ring(Vector3.zero, 0.92f, 1f, 0.03f, 40);
            pen.Ring(Vector3.zero, 0.44f, 0.48f, 0.03f, 28);
            ring = new GameObject("Where he comes down").transform;
            ring.SetParent(parent, false);
            Shown.Under(ring, pen, "Ring", false);
            ring.gameObject.SetActive(false);
        }

        public void Show(bool on)
        {
            if (Body.gameObject.activeSelf != on) Body.gameObject.SetActive(on);
            if (!on) { Catch(false); ring.gameObject.SetActive(false); }
        }

        /// <summary>The scene was laid against another place.</summary>
        public void Shift(Func<Vector3, Vector3> move)
        {
            who.Shift(move);
            from = move(from); goal = move(goal); mark = move(mark); start = move(start); bladeAt = move(bladeAt);
            ring.position = move(ring.position);
        }

        static Vector2 Flat(Vector3 p) => new Vector2(p.x, p.z);
        static float Heading(Vector2 way) => Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg;

        // ------------------------------------------------------------ in a scene

        /// <summary>Walks there, or only stands and looks.</summary>
        public bool Walk(Vector3 to, bool stroll, float? face, float dt)
        {
            doing = Doing.Stand;
            var gap = Flat(to) - Flat(who.at);
            bool there = gap.magnitude < 0.25f;
            who.Tick(new Wish { way = there ? Vector2.zero : gap.normalized * Mathf.Clamp01(gap.magnitude * 1.4f + 0.25f), stroll = stroll, face = there ? face : null }, dt);
            return there;
        }

        // ------------------------------------------------------------ the scythe in the air

        /// <summary>Lets go of it, at something that is where the goal is. It turns round a little way behind.</summary>
        public void Throw(Vector3 at, float past = 5f)
        {
            bladeAt = from = Body.Palm;
            var way = at - from;
            goal = at + new Vector3(way.x, 0f, way.z).normalized * past;
            bow = Vector3.Cross(Vector3.up, way).normalized * (Random.value < 0.5f ? -1f : 1f) * Mathf.Min(3.2f, way.magnitude * 0.13f);
            flown = 0f;
            homeward = cutOut = cutHome = false;
            Loose = true;
            Body.Wield(null);
            blade.position = bladeAt;
            blade.gameObject.SetActive(true);
            whirl.volume = 0f;
            whirl.Play();
            Sound?.Invoke(swing, 0.9f);
        }

        /// <summary>Has it back in his hand.</summary>
        public void Catch(bool heard = true)
        {
            if (Loose && heard) Sound?.Invoke(clash, 0.45f);
            Loose = false;
            whirl.Stop();
            blade.gameObject.SetActive(false);
            Body.Wield(Scythe);
        }

        /// <summary>One step of its flight. True once it is back in his hand.</summary>
        public bool Fly(float dt, Vector3 ear)
        {
            if (!Loose) return true;
            var palm = Body.Palm;
            if (!homeward)
            {
                float far = (goal - from).magnitude;
                flown += OutPace * dt * Mathf.Lerp(1f, 0.35f, Mathf.InverseLerp(0.82f, 1f, flown / far));
                float u = Mathf.Clamp01(flown / far);
                bladeAt = Vector3.Lerp(from, goal, u) + bow * Mathf.Sin(u * Mathf.PI);
                if (u >= 1f) { homeward = true; flown = 0f; }
            }
            else
            {
                flown += dt;
                var way = palm - bladeAt;
                float step = HomePace * Mathf.Clamp01(0.25f + flown * 1.6f) * dt;
                if (way.magnitude <= step + 0.6f) { Catch(); return true; }
                bladeAt += way.normalized * step;
            }
            spin += 1080f * dt;
            var line = homeward ? palm - bladeAt : goal - from;
            var side = Vector3.Cross(Vector3.up, line).normalized;
            // It lies flat in the air and turns about its middle.
            blade.rotation = Quaternion.AngleAxis(spin, Vector3.up) * Quaternion.LookRotation(side, Vector3.Cross(Vector3.up, side)) * Quaternion.Euler(Mathf.Sin(spin * Mathf.Deg2Rad * 0.2f) * 7f, 0f, 0f);
            blade.position = bladeAt - blade.forward * 0.25f;
            float near = 1f - Mathf.Clamp01((bladeAt - ear).magnitude / 30f);
            whirl.volume = (0.12f + 0.75f * near * near) * GameSettings.Master * GameSettings.Effects;
            return false;
        }

        public Vector3 BladeAt => bladeAt;

        // ------------------------------------------------------------ the chase

        public void Begin()
        {
            doing = Doing.Chase;
            time = 0f;
            cutAt = 1.4f; throwAt = 1.9f; leapAt = 7f;
            done = false;
            ring.gameObject.SetActive(false);
            Catch(false);
        }

        /// <param name="next">Where to run to reach the player: around the water.</param>
        public void Tick(float dt, Explorer player, Func<Vector3, Vector3> next)
        {
            time += dt; cutAt -= dt; throwAt -= dt; leapAt -= dt;
            var gap = Flat(player.at) - Flat(who.at);
            float far = gap.magnitude, face = Heading(gap);
            Cut(player, dt);
            switch (doing)
            {
                case Doing.Chase:
                    if (!Loose && far < 3.0f && cutAt <= 0f && Body.Attack(0.30f)) { doing = Doing.Swing; time = 0f; done = false; return; }
                    if (!Loose && throwAt <= 0f && far > 5.5f && far < 46f && Body.Attack(0.42f)) { doing = Doing.Draw; time = 0f; done = false; return; }
                    if (leapAt <= 0f && !Loose && far > 11f && far < 36f && !player.airborne && Firm(player.at + new Vector3(player.speed.x, 0f, player.speed.y) * 0.8f))
                    {
                        doing = Doing.Crouch; time = 0f;
                        mark = player.at + new Vector3(player.speed.x, 0f, player.speed.y) * 0.8f;
                        mark.y = Floor(mark);
                        ring.position = mark + new Vector3(0f, 0.06f, 0f);
                        ring.localScale = Vector3.one * Wide;
                        ring.gameObject.SetActive(true);
                        Sound?.Invoke(swing, 0.5f);
                        return;
                    }
                    var to = Flat(next(player.at)) - Flat(who.at);
                    float speed = (far > 26f ? pace * 1.25f : pace) * (far < 2.2f ? 0.2f : 1f);
                    who.Tick(new Wish { sprint = true, way = to.magnitude > 0.2f ? to.normalized * (speed / Explorer.Sprint) : Vector2.zero, face = far < 6f ? face : (float?)null }, dt);
                    break;
                case Doing.Swing:
                case Doing.Draw:
                    who.Tick(new Wish { face = face, way = doing == Doing.Swing && far > 1.9f ? gap.normalized * 0.45f : Vector2.zero }, dt);
                    if (!done && (Body.Struck || time > 1.6f))
                    {
                        done = true;
                        if (doing == Doing.Draw)
                        {
                            // At where they will be, not where they are.
                            var lead = new Vector3(player.speed.x, 0f, player.speed.y) * Mathf.Min(0.55f, far / OutPace * 0.75f);
                            Throw(player.at + lead + new Vector3(0f, 1.1f, 0f));
                        }
                        else
                        {
                            Sound?.Invoke(swing, 0.9f);
                            if (far < 3.35f && Mathf.Abs(player.at.y - who.at.y) < 1.7f) Hit?.Invoke(36f, who.at, true);
                        }
                    }
                    if (done && !Body.Attacking) { doing = Doing.Chase; cutAt = Random.Range(1.1f, 1.7f); if (Loose) throwAt = Random.Range(4.5f, 6.5f); }
                    break;
                case Doing.Crouch:
                    Body.squash = Mathf.Max(Body.squash, 0.75f);
                    who.Tick(new Wish { face = Heading(Flat(mark) - Flat(who.at)) }, dt);
                    ring.localScale = Vector3.one * (Wide * (1f + 0.05f * Mathf.Sin(time * 26f)));
                    if (time < 0.70f) break;
                    doing = Doing.Leap; time = 0f; start = who.at;
                    Sound?.Invoke(swing, 1f);
                    break;
                case Doing.Leap:
                {
                    float u = Mathf.Clamp01(time / 0.66f), h = 4f * u * (1f - u) * Mathf.Lerp(3.2f, 5.4f, Mathf.InverseLerp(10f, 32f, (mark - start).magnitude));
                    var p = Vector3.Lerp(start, mark, u) + new Vector3(0f, h, 0f);
                    who.at = p;
                    Body.ground = p; Body.airborne = true; Body.pace = 0f; Body.climb = (0.5f - u) * 14f; Body.thrust = 0f;
                    Body.yaw = who.heading = Heading(Flat(mark) - Flat(start));
                    Body.Pose(dt);
                    if (u < 1f) break;
                    who.Put(mark, who.heading);
                    Body.airborne = false; Body.squash = 1f;
                    ring.gameObject.SetActive(false);
                    Sound?.Invoke(smash, 0.8f); Sound?.Invoke(thud, 0.8f);
                    if (far < Wide + 0.2f) Hit?.Invoke(40f, mark, false);
                    doing = Doing.Land; time = 0f; leapAt = Random.Range(8f, 12f); cutAt = 0.7f; throwAt = Mathf.Max(throwAt, 1.6f);
                    break;
                }
                case Doing.Land:
                    who.Tick(new Wish { face = face }, dt);
                    if (time > 0.55f) doing = Doing.Chase;
                    break;
                default:
                    who.Tick(new Wish { face = face }, dt);
                    break;
            }
        }

        /// <summary>The scythe in the air cuts whoever it passes, once on the way out and once on the way back.</summary>
        void Cut(Explorer player, float dt)
        {
            if (!Loose) return;
            bool before = homeward;
            Fly(dt, player.at);
            if (!Loose || (before ? cutHome : cutOut)) return;
            var gap = bladeAt - (player.at + new Vector3(0f, 1.05f, 0f));
            if (Flat(gap).magnitude > Edge || Mathf.Abs(gap.y) > 1.25f) return;
            if (before) cutHome = true; else cutOut = true;
            Hit?.Invoke(28f, bladeAt, false);
        }

        float Floor(Vector3 p)
        {
            float h = planet.Height(p.x, p.z);
            return Mathf.Max(h, town.Top(p.x, p.z, Mathf.Max(h, p.y) + 0.7f));
        }

        bool Firm(Vector3 p) => Floor(p) > Planet.SeaLevel(p.x, p.z) - 0.2f;
    }
}
