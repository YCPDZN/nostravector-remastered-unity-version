using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// The end of Chapter II. The House of Commons sits over the wanderer and Orion (the trial itself is Resources/Nightmare/Trial.json), and from its
    /// doors on they run for the ship on the square: Thomas Hawthorne walks after them and cannot be stopped, and he has Croxian Mascar and
    /// Malia de Toro brought to him, who can. Once those two are beaten the Nostra takes the wanderer, Orion and Nico away, and Chapter III begins
    /// among the stars. After that she, or whatever they fly by then, stands there whenever they come back to the Earth.
    /// Words and recordings are from the browser game.
    /// </summary>
    public partial class Escape
    {
        public const double LondonLatitude = 51.507, LondonLongitude = -0.128;
        const string Lucky = "NICO", Son = "CROXIAN MASCAR", General = "MALIA DE TORO";
        static readonly string[] Fled =
        {
            "The ship in the square! Go, go, go!", "Croxian! Malia! Bring them to me!", "Hello again, wanderer.", "Croxian\u2026 son, what have they done to you?", "Stay behind me. I\u2019ll handle these two.",
            "Croxian, fall back!", "That\u2019s both of them. Get to the ship!", "Not yet! They\u2019ll shoot us out of the sky!", "Run, then! There is nowhere in this galaxy the Federation cannot reach you!"
        };

        /// <summary>One of the two whom Hawthorne calls.</summary>
        class Foe { public string name; public Explorer who; public float heart, full, wounded, gone; public bool down, away; public Action reels; public float Left => Mathf.Clamp01(heart / full); }

        ShipModel nostra;
        Pursuer hawthorne, malia;
        readonly List<Foe> foes = new List<Foe>();
        readonly Queue<(string who, string text, string file)> shouts = new Queue<(string, string, string)>();
        readonly Dictionary<string, PrologueActor> voices = new Dictionary<string, PrologueActor>();
        float running, shoutUntil, refused, shotAt, nextWay;
        bool ranFrom, came, beatenBoth, cornered;
        Vector3 wayPoint;
        Streak violet, violet2, tracer;
        float violetAt = -9f, tracerAt = -9f;
        Vector3 violetHere, violetThere, tracerFrom, tracerTo;

        /// <summary>They are hunted, and can hit back.</summary>
        bool Cornered => cornered && playing == null && !Mine;

        // ------------------------------------------------------------ what to do next

        string FlightGoal
        {
            get
            {
                if (Storms) return South ? "Go to the door of the research station" : "Fly to the research station in Antarctica. James Brown is waiting";
                if (Told.OrionRampages && Told.fled) return "Board your ship and shoot down Orion Mascar in space" + (South || Afield || Off(london) <= Abroad ? "" : $"  \u00b7  she waits in {(Berthed is Moorage b ? HomeWorld.Named(b.latitude, b.longitude) : "New London")}");
                if (Told.OrionWaits && Told.fled) return "Board your ship, or find Orion Mascar at his house outside Ad-Nostra in South Africa";
                if (South || Afield) return "Board your ship, or explore the seven continents";
                if (Off(london) > Abroad) return Told.fled ? $"Your ship waits in {(Berthed is Moorage m ? HomeWorld.Named(m.latitude, m.longitude) : "New London")}. The world is open" : "Return to New London for your trial";
                if (!Told.tried) return "Enter the Houses of Parliament for your trial";
                if (Told.fled) return "Board your ship in the square, or explore the seven continents";
                return !came ? "Run to the ship in the square" : !beatenBoth ? "Beat Croxian and Malia" : "Get to the ship";
            }
        }

        (Vector3 at, string name)? FlightMark
        {
            get
            {
                if (playing == null && South) return Storms ? (Doorstep, "JAMES BROWN") : (Ramp, "YOUR SHIP");
                if (playing == null && Afield) return (Ramp, "YOUR SHIP");
                if (playing != null || Off(london) > Abroad) return null;
                if (!Told.tried) return (Westminster(Cities.Parliament.x, Cities.Parliament.y), "PARLIAMENT");
                return (Ramp, Told.fled ? "YOUR SHIP" : "THE NOSTRA");
            }
        }

        string FlightOffer
        {
            get
            {
                if (SouthOffer is string knock) return knock;
                if (playing != null || !South && !Afield && !Standing(london)) return null;
                if (!Told.tried) return Near(Steps(0f, 0.8f), 4.2f) ? "Go in to your trial" : null;
                if (nostra == null || descends > 0f || !Near(Ramp, 4.4f)) return null;
                return $"Board the {nostra.design.name}";
            }
        }

        void FlightUse()
        {
            if (FlightOffer == null) return;
            if (SouthOffer != null) playing = StartCoroutine(AtHisDoor());
            else if (!Told.tried) playing = StartCoroutine(Tried());
            else if (Told.fled) playing = StartCoroutine(Boards());
            else if (beatenBoth) playing = StartCoroutine(Departs());
            else if (Time.time > refused) { refused = Time.time + 6f; Shout(Lucky, 7); }
        }

        // ------------------------------------------------------------ where the ship is

        /// <summary>The south half of the square, on its long legs, with her stern towards Parliament.</summary>
        Vector3 Berth => South ? BerthSouth : Afield ? BerthAfield : Westminster(0.5f, -9.6f);
        float Alongside { get { if (Afield) return Berthed.yaw + planet.NorthIn(BerthAfield); if (!South) return london.turn + 90f; _ = BerthSouth; return turnSouth; } }
        Vector3 Ramp => On(Berth + Quaternion.Euler(0f, Alongside, 0f) * new Vector3(6.6f, 0f, -4.4f));

        void Moored()
        {
            bool here = South ? planet.Ready : Afield ? planet.Ready && OffShip < 900.0 : Standing(london) && Told.summoned && Off(london) < 900.0;
            if (!here) { if (nostra != null) { Destroy(nostra.gameObject); nostra = null; } return; }
            if (nostra == null)
            {
                nostra = ShipModel.Begin(transform, Told.fled ? new Hangar(save).Flown.Small : ShipDesign.Of(ShipDesign.Nostra));
                SpaceStation.Legs(nostra.transform, nostra.design);
                var pen = new Pen();
                float up = SpaceStation.Stand;
                Vector3 a = new Vector3(1.0f, 1.9f, -3.2f), b = new Vector3(1.0f, 1.9f, -5.6f), c = new Vector3(5.9f, -up, -5.6f), d = new Vector3(5.9f, -up, -3.2f), thick = new Vector3(0f, 0.16f, 0f);
                pen.Paint(Items.Hex(0x3A4048)).Block(d, a, b, c, d + thick, a + thick, b + thick, c + thick);
                pen.Shine(Items.Hex(0xFFD9A0));
                foreach (float z in new[] { -3.3f, -5.5f }) pen.Tube(new Vector3(1.0f, 2.09f, z), new Vector3(5.9f, 0.19f - up, z), 0.05f, 0.05f, 5);
                var ramp = new GameObject("Ramp").transform;
                ramp.SetParent(nostra.transform, false);
                Shown.Under(ramp, pen, "Ramp");
            }
            if (playing != null && lifting) return;
            var at = On(Berth);
            nostra.transform.SetPositionAndRotation(at + new Vector3(0f, SpaceStation.Stand, 0f), Quaternion.Euler(0f, Alongside, 0f));
            nostra.thrust = Told.tried && !Told.fled ? 0.12f : 0f;
            if (descends > 0f) Descends(at);
        }
        bool lifting;

        // ------------------------------------------------------------ every frame

        void FlightTick(float dt, bool free)
        {
            Moored();
            SouthTick(dt);
            Flashes();
            if (Told.fled)
            {
                if (StepsOut()) return;
                if (!South && !Afield && save.space != null && save.space.landed && playing == null && Standing(london) && planet.Ready)
                {
                    save.space.landed = false;
                    player.Put(Ramp, Alongside + 90f);
                    Face?.Invoke(Alongside + 90f);
                    Friend?.who.Put(On(Ramp + Quaternion.Euler(0f, Alongside, 0f) * new Vector3(1.5f, 0f, -1.6f)), Alongside + 90f);
                    ui.Notice("THE EARTH", "NEW LONDON", 5f);
                    Changed?.Invoke();
                }
                return;
            }
            if (!Told.tried || !planet.Ready) return;
            if (!Standing(london) || Off(london) > 700.0)
            {
                // Saved in the middle of it somewhere else, or carried off: it goes on where it began.
                if (playing == null && free) { Carry(LondonLatitude, LondonLongitude); ranFrom = false; }
                return;
            }
            if (!ranFrom) { if (playing == null) Dark(1f); if (playing == null && free) { ranFrom = true; playing = StartCoroutine(Breaks()); } return; }
            if (Cornered) Run(dt);
            Shouting();
        }

        // ------------------------------------------------------------ in to the House

        IEnumerator Tried()
        {
            Begins();
            sound(thud, 0.6f);
            var w = player.actor;
            var o = Orion();
            Vector3 mine = player.at, his = On(Steps(-1.0f, 2.2f));
            yield return For(1.4f, t => { Pose(mine, Outwards + 180f); Pose(o, Mascar, his, Outwards + 180f); Shot = (Steps(2.4f, 9.6f, 2.0f), Steps(0f, 0f, 2.6f), 42f); Mind(); Dark(Part(t, 0.4f, 1.3f)); });
            Dark(1f);
            yield return ToTheHouse();
        }

        /// <summary>The trial is a film of its own, and it brings them back to this door.</summary>
        IEnumerator ToTheHouse()
        {
            if (!Application.CanStreamedLevelBeLoaded(NightmareDirector.Here) || NightmareFile.Named(NightmareDirector.Trial) == null)
            {
                Told.tried = true;
                Changed?.Invoke();
                Ends(On(Steps(0.9f, 2.6f)), Outwards);
                yield break;
            }
            Release();
            player.Put(On(Steps(0.9f, 2.6f)), Outwards);
            Changed?.Invoke();
            NightmareDirector.Showing = NightmareDirector.Trial;
            yield return SceneManager.LoadSceneAsync(NightmareDirector.Here);
        }

        // ------------------------------------------------------------ out of it, running

        PrologueActor Mother_()
        {
            if (Extra(Lucky) is PrologueActor known && known != null) return known;
            return EnterKnown(Lucky, "Nico") ?? Enter(Lucky, CompanionFile.Get("nico").Look(catalog) ?? new WandererLook { gender = Gender.Female, build = 1 });
        }

        PrologueActor Hawthorne_()
        {
            var m = catalog[Species.Human].maleWardrobe;
            var h = Enter(Hawthorne, new WandererLook
            {
                species = Species.Human, gender = Gender.Male, outfit = Mathf.Max(0, Array.FindIndex(m.outfits, x => x.name == "Hawthorne")), face = Mathf.Max(0, Array.FindIndex(m.faces, x => x.name == "Hawthorne")), hairStyle = Mathf.Max(0, Array.FindIndex(m.hair, x => x.name == "Buzzed"))
            }, null, null, true);
            h.Wield(Arms.Id(Grip.Sword, Array.Find(Items.Blades, b => b.id == "sunstone") ?? Items.Blades[0]));
            return h;
        }

        IEnumerator Breaks()
        {
            Begins();
            Dark(1f);
            PrologueActor w = player.actor, o = Orion(), n = Mother_(), h = Hawthorne_();
            Fresh(n);
            n.gameObject.SetActive(true);
            Vector3 door = On(Steps(0f, -1.2f));
            w.ground = player.at = On(Steps(0.4f, -0.6f)); o.ground = On(Steps(-0.9f, -0.9f)); n.ground = On(Steps(1.4f, -1.2f));
            Theme(true);
            StartCoroutine(Darken(0f, 0.5f));
            sound(thud, 1f); sound(Sounds.Smash(), 0.6f);
            jolt = 0.8f;
            Vector3 mine = On(Steps(1.6f, 11.5f)), his = On(Steps(-0.6f, 11.9f)), hers = On(Steps(3.0f, 12.6f));
            yield return Line(Lucky, Fled[0], "Flight_1", t =>
            {
                Runs(mine, 5.6f);
                Walks(o, Mascar, his, 5.4f, Outwards, true);
                Walks(n, Lucky, hers, 5.8f, Outwards - 40f, true);
                Shot = (Steps(5.6f + t * 0.2f, 16.6f + t * 0.5f, 1.5f + t * 0.1f), Steps(0.8f, 6.5f + t * 1.2f, 1.3f), 44f);
                Mind();
            });
            // And he comes out after them, without any haste
            h.gameObject.SetActive(true);
            h.ground = door; h.yaw = Outwards;
            Vector3 stands = On(Steps(0f, 3.0f));
            sound(thud, 0.8f);
            yield return For(2.6f, t =>
            {
                Runs(mine, 5.6f);
                Walks(o, Mascar, his, 5.4f, Look(his, door), true);
                Walks(n, Lucky, hers, 5.8f, Look(hers, door), true);
                Walks(h, Hawthorne, stands, 1.7f, Outwards, true);
                Shot = (Steps(-1.7f, 7.4f - t * 0.25f, 1.25f), h.Head.position - new Vector3(0f, 0.12f, 0f), 34f);
                Mind();
            });
            ui.Hush();
            var from = h.ground;
            o.gameObject.SetActive(false);
            Leaves(Lucky);
            party.Join("nico", hers, Outwards);
            Friend?.who.Put(his, Outwards);
            Hunt(from, true);
            Ends(mine, Outwards);
            Quiet = true;
            save.chapter = Mathf.Max(save.chapter, 2);
            ui.Notice("THOMAS HAWTHORNE CANNOT BE STOPPED", "RUN TO THE SHIP", 4.5f);
            Changed?.Invoke();
        }

        /// <summary>The body of the player, on the run in a scene.</summary>
        void Runs(Vector3 to, float speed)
        {
            var w = player.actor;
            var gap = to - w.ground;
            gap.y = 0f;
            bool there = gap.magnitude < 0.15f;
            float dt = Time.deltaTime;
            if (!there) w.ground += gap.normalized * Mathf.Min(speed * dt, gap.magnitude);
            w.ground = On(w.ground);
            player.at = w.ground;
            player.heading = w.yaw = Mathf.MoveTowardsAngle(w.yaw, there ? Outwards : Mathf.Atan2(gap.x, gap.z) * Mathf.Rad2Deg, 500f * dt);
            // Act poses it, with the legs of the older poses
            walking = !there;
            w.walk = there ? 0f : 1f;
            w.stepsPerSecond = there ? 1.5f : 2.7f;
        }

        void Theme(bool on)
        {
            if (on)
            {
                score.clip = Resources.Load<AudioClip>("Nightmare/Laniakea");
                if (score.clip != null && !score.isPlaying) score.Play();
            }
            scoreTo = on ? 1f : 0f;
        }

        // ------------------------------------------------------------ the hunt

        /// <param name="first">Not after a fall: then those who are beaten stay beaten.</param>
        void Hunt(Vector3 from, bool first)
        {
            running = 0f;
            cornered = true;
            health = Full;
            hurt = 0f;
            clawed = 0f;
            hawthorne ??= new Pursuer(Hawthorne_(), planet, life, town) { pace = 4.5f, reach = 3.2f, harm = 34f, windup = 0.62f, rest = 2.4f, Sound = sound, Hit = Bitten_ };
            hawthorne.Begin(from, player.at);
            // Somebody who quit after beating those two does not meet them again.
            if (first) { came = beatenBoth = Told.repelled; foes.Clear(); }
            else foreach (var f in foes) if (!f.away) { f.heart = Mathf.Max(f.heart, f.full * 0.6f); f.who.Put(Ahead(f.name == Son ? -3f : 3f, 16f), 0f); if (f.name == Son) crox.Begin(); }
            foreach (var c in party.All) { var mate = Mate_(c); c.led = () => Guards(mate); }
        }

        /// <summary>A spot between the player and the ship, or a little beside it.</summary>
        Vector3 Ahead(float aside, float far)
        {
            var way = Flat(Next_(player.at, Ramp)) - Flat(player.at);
            way = way.magnitude > 1f ? way.normalized : Vector2.up;
            var p = player.at + new Vector3(way.x * far + way.y * aside, 0f, way.y * far - way.x * aside);
            return On(life.Around(town.Around(p, 1.2f), 0.8f));
        }

        void Bitten_(float raw, Vector3 from)
        {
            if (!Cornered || clawed > 0f) return;
            if (player.actor.Untouchable) { ui.Word("DODGED", 0.7f); return; }
            clawed = 0.8f;
            if (Wound(raw, from)) playing = StartCoroutine(Falls());
        }

        void Run(float dt)
        {
            running += dt;
            clawed -= dt;
            health = Mathf.Min(Full, health + 1.4f * dt);
            hawthorne.Tick(dt, player, came && malia != null ? malia.who.at : hawthorne.who.at + new Vector3(9f, 0f, 0f), to => Next_(hawthorne.who.at, to));
            if (!came && (running > 16f || (Flat(player.at) - Flat(Steps(0f, 0f))).magnitude > 34f)) Called_();
            foreach (var f in foes)
            {
                if (f.away) continue;
                f.wounded -= dt;
                if (f.down)
                {
                    f.gone += dt;
                    var body = f.who.actor;
                    body.kneel = Mathf.MoveTowards(body.kneel, 1f, dt * 2.6f);
                    f.who.Tick(new Wish(), dt);
                    if (f.gone > 2.2f) { f.away = true; Glows(f.who.at, f.who.at); sound(Sounds.Warp(), 0.5f); body.gameObject.SetActive(false); }
                    continue;
                }
                if (f.name == Son) crox.Tick(dt, player, to => Next_(f.who.at, to));
                else malia.Tick(dt, player, crox.who.at, to => Next_(f.who.at, to));
            }
            if (came && !beatenBoth && foes.Count == 2 && foes.TrueForAll(f => f.down))
            {
                beatenBoth = true;
                Told.repelled = true;
                shouts.Clear();
                Shout(Lucky, 6);
                ui.Notice("CROXIAN AND MALIA ARE BEATEN", "GET TO THE SHIP", 4.5f);
                Good?.Invoke(2, "Stood by Orion against his own son, and let him live");
            }

            hurt = Mathf.MoveTowards(hurt, health < 35f ? 0.30f : 0f, dt * 0.8f);
            ui.Red = hurt + beat * (health < 35f ? 0.16f : 0f);
            heartRate = health < 35f ? 1.7f : 0f; heartLoud = 0.6f;
            var one = foes.Find(f => !f.down);
            var two = foes.Find(f => !f.down && f != one);
            float mine = Mathf.Clamp01(health / Full);
            // They have shouted all there is to shout about how it begins and how it ends. In between they have words of their own.
            if (Quiet_) party.Battle(came && one != null, mine, dt, false, false);
            if (one == null) ui.Duel(Hawthorne, 1f, 1f, mine, 1f, Vector3.zero, false, false, false, null, 55, save.growth.Level);
            else ui.Duel(one.name, one.Left, 1f, mine, 1f, Vector3.zero, false, false, false, null, 20, save.growth.Level);
            ui.Second(two?.name ?? (one != null ? Hawthorne : null), two != null ? 20 : 55, save.growth.Level);
        }

        /// <summary>Out of a violet light, between them and the ship.</summary>
        void Called_()
        {
            came = true;
            if (crox == null) crox = new Croxian(catalog, planet, life, town, transform) { Sound = sound };
            crox.Hit = (raw, from, _) => Bitten_(raw * 0.55f, from);
            crox.pace = Mathf.Lerp(4.9f, 6.0f, (int)Difficulties.Current / 5f);
            if (malia == null)
            {
                var file = CompanionFile.Get("malia");
                var body = Enter(General, file.Look(catalog));
                body.Wield(file.arms);
                malia = new Pursuer(body, planet, life, town) { pace = crox.pace * 1.02f, reach = 2.9f, harm = 15f, windup = 0.32f, rest = 1.6f, Sound = sound, Hit = Bitten_ };
            }
            float full = 180f * Mathf.Lerp(0.85f, 1.25f, (int)Difficulties.Current / 5f);
            Vector3 a = Ahead(-2.6f, 15f), b = Ahead(2.6f, 15.5f);
            crox.Show(true);
            crox.who.actor.kneel = 0f;
            crox.who.Put(a, Look(a, player.at));
            crox.Begin();
            malia.Begin(b, player.at);
            foes.Clear();
            foes.Add(new Foe { name = Son, who = crox.who, heart = full, full = full, reels = () => { } });
            foes.Add(new Foe { name = General, who = malia.who, heart = full * 0.85f, full = full * 0.85f, reels = () => malia.Reels() });
            Glows(a, b);
            sound(Sounds.Warp(), 0.8f);
            jolt = 0.6f;
            Shout(Hawthorne, 1); Shout(Son, 2); Shout(Mascar, 3); Shout(Lucky, 4);
            ui.Notice("CROXIAN MASCAR  \u00b7  MALIA DE TORO", "BEAT THEM BACK", 4f);
        }

        /// <summary>Where to run to get there. Straight, if there is nothing in between; otherwise along the street to the bridge, and up to the square.</summary>
        Vector3 Next_(Vector3 from, Vector3 to)
        {
            Vector3 up = new Vector3(0f, 1.1f, 0f);
            bool Open(Vector3 a, Vector3 b) => (town.Clear(a + up, b + up) - (b + up)).sqrMagnitude < 0.6f;
            if ((Flat(from) - Flat(to)).magnitude < 5f || Open(from, to)) return to;
            Vector3 best = to;
            float least = float.PositiveInfinity;
            foreach (var (x, z) in Streets)
            {
                var p = Westminster(x, z);
                float far = (Flat(p) - Flat(from)).magnitude;
                if (far < 1.6f) continue;
                float all = far + (Flat(p) - Flat(to)).magnitude * 1.4f;
                if (all < least && Open(from, p)) { least = all; best = p; }
            }
            return best;
        }
        static readonly (float x, float z)[] Streets = { (-70f, -44f), (-52f, -44f), (-36f, -43f), (-30f, -36f), (-30f, -24f), (-26f, -14f), (-18f, -13f), (-30f, 2f), (-14f, 6f), (14f, 4f), (-90f, -44f), (-110f, -44f) };

        // ------------------------------------------------------------ blows

        /// <summary>The player strikes at whoever is there. Hawthorne does not even look down.</summary>
        bool Strikes_(float further)
        {
            var (grip, matter) = Arms.Of(camp.InHand);
            float hurt_ = Difficulties.DamageDealt(8f + Arms.Bite(grip, matter) * (1f + 1.15f * player.actor.Charged) * (player.actor.Combo == 2 ? 1.35f : 1f) * Levels.Might(save.growth.Level - 1));
            var foe = Before(player.at, player.heading, further);
            if (foe != null) { Hits(foe, hurt_, player.actor.Burning); jolt = Mathf.Max(jolt, 0.5f); return true; }
            if (!InReach(player.at, player.heading, further, hawthorne.who.at)) return false;
            sound(Sounds.Clash(), 0.8f);
            player.actor.Reel(0.6f);
            ui.Word("HE DOES NOT EVEN SLOW DOWN", 1.1f);
            jolt = Mathf.Max(jolt, 0.4f);
            return true;
        }

        static bool InReach(Vector3 at, float heading, float further, Vector3 them)
        {
            float a = heading * Mathf.Deg2Rad;
            var reach = at + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * (1.1f + further);
            return Mathf.Abs(them.y - at.y) < 2.2f && (Flat(them) - Flat(reach)).magnitude < 1.7f + further * 0.5f;
        }
        Foe Before(Vector3 at, float heading, float further) => foes.Find(f => !f.down && InReach(at, heading, further, f.who.at));

        /// <summary>Nobody is shouting, and nobody is about to.</summary>
        bool Quiet_ => shouts.Count == 0 && shoutUntil <= 0f && playing == null;

        /// <param name="by">Whose blow it was, if it came from somebody who fights beside the player.</param>
        void Hits(Foe f, float much, bool burning, Companion by = null)
        {
            f.heart -= much;
            f.wounded = 0.3f;
            f.reels();
            f.who.actor.Flinch();
            sound(burning ? sear ??= Sounds.Sear() : thud, 0.9f);
            life.Burst(f.who.at + new Vector3(0f, 1.1f, 0f), 0.25f, 5);
            if (f.heart > 0f) return;
            f.down = true;
            f.gone = 0f;
            f.who.actor.Calm();
            if (f.name == Son) crox.Begin();
            f.who.Put(On(f.who.at), f.who.heading);
            sound(thud, 1f);
            if (f.name == Son && foes.Exists(o => !o.down)) Shout(General, 5);
            // Nobody boasts of Orion's son
            else if (f.name != Son && Quiet_) party.Felled(by);
        }

        /// <summary>How somebody who came along fights beside them.</summary>
        Ally Mate_(Companion c)
        {
            var known = allies.Find(a => a.who == c);
            if (known == null) allies.Add(known = new Ally { who = c });
            return known;
        }

        Wish? Guards(Ally ally)
        {
            if (!Cornered || !came) return null;
            var c = ally.who.who;
            var body = c.actor;
            Foe foe = null;
            float far = 20f;
            foreach (var f in foes) { float d = (Flat(f.who.at) - Flat(c.at)).magnitude; if (!f.down && d < far) { far = d; foe = f; } }
            if (foe == null || c.airborne || c.swimming || (Flat(c.at) - Flat(player.at)).magnitude > 18f) return null;
            body.Wield(ally.who.Weapon);
            if (!ally.drawn) { ally.drawn = true; ally.cuts = 0; ally.next = Random.Range(0.2f, 0.8f); }
            var (grip, matter) = Arms.Of(ally.who.Weapon);
            float reach = Arms.Reach(grip), close = 1.8f + reach;
            if (body.Struck && InReach(c.at, c.heading, reach, foe.who.at)) Hits(foe, 7f + 0.30f * Arms.Bite(grip, matter), body.Burning, ally.who);
            // Nico has a pistol as well, and nothing to say about it
            if (ally.who.file.id == "nico" && far > 4f && far < 18f && Time.time > shotAt)
            {
                shotAt = Time.time + Random.Range(1.6f, 2.6f);
                tracerAt = Time.time; tracerFrom = body.Palm; tracerTo = foe.who.at + new Vector3(0f, 1.2f, 0f);
                sound(bang, 0.35f);
                Hits(foe, 6f, false, ally.who);
                if (foe.down) return new Wish();
            }
            ally.next -= Time.deltaTime;
            var gap = Flat(foe.who.at) - Flat(c.at);
            float face = Look(c.at, foe.who.at);
            var way = far > 0.05f ? gap / far : Vector2.up;
            if (body.Attacking) { float rush = body.Rush; return new Wish { face = face, dashing = rush > 0f && far > 1.5f, dash = way * rush }; }
            var aside = Clear(c.at, player.at, 1.4f) + Clear(c.at, hawthorne.who.at, 3.2f);
            foreach (var a in allies) if (a != ally && a.who.Shown) aside += Clear(c.at, a.who.who.at, 1.2f);
            if (ally.next > 0f) return new Wish { way = Vector2.ClampMagnitude(way * Mathf.Clamp(far - 3.4f, -0.5f, 0.5f) + aside, 1f), face = face };
            if (far > close) return new Wish { way = Vector2.ClampMagnitude(way + aside, 1f), sprint = far > 6f, face = far < 4f ? face : (float?)null };
            if (Mathf.Abs(Mathf.DeltaAngle(c.heading, face)) < 25f && body.Attack()) { ally.next = Random.Range(1.9f, 2.8f); sound(swing ??= Sounds.Swing(), 0.5f); }
            return new Wish { face = face };
        }

        /// <summary>It begins again at the door. Whoever is beaten stays beaten.</summary>
        IEnumerator Falls()
        {
            Mine = true;
            shouts.Clear();
            party.Hush(true);
            ui.EndDuel();
            ui.Second(null);
            heartRate = 0f;
            ui.Letterbox(true);
            var w = player.actor;
            w.Calm();
            var eye = player.at + Quaternion.Euler(0f, player.heading + 28f, 0f) * new Vector3(0f, 1.4f, 3.6f);
            for (float t = 0f; t < 2.4f; t += Time.deltaTime)
            {
                w.collapse = Mathf.Clamp01(t / 1.3f);
                hawthorne.Stands(Time.deltaTime, player.at);
                Film(eye, w.Head.position, 44f);
                Dark(Part(t, 1.1f, 2.3f));
                yield return null;
            }
            ui.Notice("THEY CUT YOU DOWN", "AGAIN", 3f);
            blood.Clean();
            yield return new WaitForSeconds(1.2f);
            Release();
            Shot = null;
            ui.Letterbox(false);
            ui.Red = 0f;
            player.Put(On(Steps(1.6f, 9f)), Outwards);
            Face?.Invoke(player.heading);
            Friend?.who.Put(On(Steps(-0.8f, 9.6f)), Outwards);
            party.Mate("nico")?.who.Put(On(Steps(3.0f, 10f)), Outwards);
            Hunt(On(Steps(0f, 0.4f)), false);
            playing = null;
            yield return Darken(0f, 0.8f);
        }

        // ------------------------------------------------------------ what they shout while they run

        void Shout(string who, int which) => shouts.Enqueue((who, Fled[which], "Flight_" + (which + 1)));

        void Shouting()
        {
            if (Time.time < shoutUntil) return;
            if (shoutUntil > 0f) { shoutUntil = 0f; ui.Hush(); }
            if (shouts.Count == 0 || playing != null || party.Speaking) return;
            var (who, text, file) = shouts.Dequeue();
            var clip = Resources.Load<AudioClip>("Ferry/" + file);
            float length = clip != null ? clip.length : 1.2f + text.Length * 0.055f;
            if (clip != null) { voice.clip = clip; voice.volume = GameSettings.Master; voice.Play(); }
            var body = who == Mascar ? Friend?.who.actor : who == Lucky ? party.Mate("nico")?.who.actor : who == Son ? crox?.Body : who == General ? malia?.Body : hawthorne?.Body;
            if (body != null) body.Body.Speak(voice, text, length);
            ui.Speak(who);
            ui.Type(text, text.Length);
            shoutUntil = Time.time + length + 0.35f;
        }

        void Glows(Vector3 a, Vector3 b) { violetAt = Time.time; violetHere = a; violetThere = b; }

        /// <summary>The violet light, and the line a bullet draws.</summary>
        void Flashes()
        {
            float t = Time.time - violetAt;
            if (t < 0.9f)
            {
                violet ??= Streak.Begin(transform, new Color(0.72f, 0.36f, 1f), Streak.Kind.Ball, "Violet");
                violet2 ??= Streak.Begin(transform, new Color(0.72f, 0.36f, 1f), Streak.Kind.Ball, "Violet");
                float bright = 2.2f * (1f - t / 0.9f), wide = 1.6f + 5f * t;
                violet.Around(violetHere + new Vector3(0f, 1.1f, 0f), wide, bright);
                violet2.Around(violetThere + new Vector3(0f, 1.1f, 0f), wide, bright);
            }
            else { violet?.Hide(); violet2?.Hide(); }
            if (Time.time - tracerAt < 0.07f) { tracer ??= Streak.Begin(transform, new Color(1f, 0.86f, 0.55f), Streak.Kind.Stripe, "Shot"); tracer.Between(tracerFrom, tracerTo, 0.07f, 1.6f); }
            else tracer?.Hide();
        }

        // ------------------------------------------------------------ away

        IEnumerator Departs()
        {
            shouts.Clear();
            shoutUntil = 0f;
            voice.Stop();
            party.Hush(true);
            cornered = false;
            ui.EndDuel();
            ui.Second(null);
            hurt = heartRate = 0f;
            ui.Red = 0f;
            foreach (var c in party.All) c.led = null;
            Begins();
            whole = true;
            ui.Skip(false);
            var w = player.actor;
            var h = hawthorne.Body;
            yield return Darken(1f, 0.35f);
            Orion().gameObject.SetActive(false);
            Vector3 stands = On(Westminster(-20f, -21f)), base_ = On(Berth) + new Vector3(0f, SpaceStation.Stand, 0f);
            player.Put(Ramp, Alongside);
            w.gameObject.SetActive(false);
            crox?.Show(false);
            if (malia != null) malia.Body.gameObject.SetActive(false);
            Fresh(h);
            h.ground = stands;
            lifting = true;
            nostra.transform.Find("Ramp").gameObject.SetActive(false);
            sound(Sounds.Motor(), 0.8f);
            StartCoroutine(Darken(0f, 0.6f));
            var turn = Quaternion.Euler(0f, Alongside, 0f);
            float line = -1f;
            const float Long = 11.5f;
            for (float t = 0f; t < Long; t += Time.deltaTime)
            {
                float dt = Time.deltaTime, up = Part(t, 0.8f, 5.2f), away = Part(t, 5.0f, Long);
                var at = base_ + new Vector3(0f, 26f * Smooth(up) + 220f * away * away, 0f) + turn * new Vector3(0f, 0f, 420f * away * away);
                nostra.thrust = 0.3f + 0.7f * up + 0.9f * away;
                nostra.transform.SetPositionAndRotation(at, turn * Quaternion.Euler(-24f * Smooth(away), 0f, Mathf.Sin(t * 1.7f) * 2f * (1f - away)));
                if (t > 1.6f && nostra.transform.Find("Legs") is Transform legs && legs.gameObject.activeSelf) legs.gameObject.SetActive(false);
                if (t < 3f) jolt = Mathf.Max(jolt, 0.35f);
                Pose(h, Hawthorne, stands, Look(stands, at));
                h.headPitch = -Mathf.Atan2(at.y - h.Head.position.y, (Flat(at) - Flat(stands)).magnitude) * Mathf.Rad2Deg * 0.6f;
                if (t < 3.6f) Shot = (Westminster(-19f + t * 0.4f, -26f, 1.6f), at + new Vector3(0f, 1f, 0f), 58f);
                else if (t < 8.8f)
                {
                    if (line < 0f) { line = t; StartCoroutine(Say(Hawthorne, Fled[8], "Flight_9", 0.3f)); }
                    Shot = (stands + Quaternion.Euler(0f, h.yaw + 24f, 0f) * new Vector3(0f, 1.35f, 2.5f - (t - 3.6f) * 0.10f), h.Head.position + new Vector3(0f, 0.04f, 0f), 38f);
                }
                else Shot = (Westminster(-24f, -27f, 2f), at, 34f);
                Dark(Part(t, Long - 1.3f, Long - 0.1f));
                yield return null;
            }
            Dark(1f);
            ui.Hush();
            Theme(false);
            ui.Card("YOU, ORION AND NICO, AWAY FROM THE FEDERATION", "ESCAPED NEW LONDON");
            for (float t = 0f; t < 4.6f && !(t > 1.8f && Onward()); t += Time.deltaTime) yield return null;
            ui.Card("YOUR SHIP, ORION, NICO, AND THE WHOLE OF THE SOL SYSTEM", "CHAPTER III", "SOL");
            for (float t = 0f; t < 5.4f && !(t > 2.2f && Onward()); t += Time.deltaTime) yield return null;
            Told.fled = Told.repelled = true;
            save.chapter = Mathf.Max(save.chapter, 3);
            save.space ??= new SpaceSave();
            _ = new Hangar(save);
            Changed?.Invoke();
            yield return ToSpace();
        }

        /// <summary>Aboard and up, when nobody is after them.</summary>
        IEnumerator Boards()
        {
            Begins();
            Orion().gameObject.SetActive(false);
            var turn = Quaternion.Euler(0f, Alongside, 0f);
            yield return Darken(1f, 0.4f);
            player.actor.gameObject.SetActive(false);
            lifting = true;
            bool afar = South || Afield;
            nostra.transform.Find("Ramp").gameObject.SetActive(false);
            sound(Sounds.Motor(), 0.7f);
            StartCoroutine(Darken(0f, 0.5f));
            var base_ = On(Berth) + new Vector3(0f, SpaceStation.Stand, 0f);
            yield return For(6.4f, t =>
            {
                float up = Part(t, 0.4f, 3.4f), away = Part(t, 3.2f, 6.4f);
                var at = base_ + new Vector3(0f, 26f * Smooth(up) + 200f * away * away, 0f) + turn * new Vector3(0f, 0f, 380f * away * away);
                nostra.thrust = 0.3f + 0.7f * up + 0.9f * away;
                nostra.transform.SetPositionAndRotation(at, turn * Quaternion.Euler(-24f * Smooth(away), 0f, 0f));
                Shot = (afar ? On(base_ - turn * new Vector3(19f, 0f, 17f)) + new Vector3(0f, 2f, 0f) : Westminster(-19f, -26f, 2f), at + new Vector3(0f, 1f, 0f), Mathf.Lerp(58f, 36f, away));
                Dark(Part(t, 5.2f, 6.3f));
            });
            Dark(1f);
            Changed?.Invoke();
            SpaceDirector.Rose = planet.PlaceOf(base_);
            yield return ToSpace();
        }

        IEnumerator ToSpace()
        {
            // Last, so that nothing writes the old place over the new one.
            save.place = new Place { scene = SpaceDirector.Here };
            save.space.system = "sol";
            save.space.docked = save.space.landed = false;
            save.space.berth = new Moorage();
            save.location = "Sol";
            if (real) SaveSystem.Write(save);
            SpaceDirector.FromEarth = true;
#if UNITY_EDITOR
            // A game that is only looked at never goes on in somebody's own save
            if (!real)
            {
                save.space.taught = true;
                save.space.cells = Mathf.Max(save.space.cells, 25);
                SpaceDirector.Visiting = save;
            }
#endif
            yield return SceneManager.LoadSceneAsync(SpaceDirector.Here);
        }
    }
}
