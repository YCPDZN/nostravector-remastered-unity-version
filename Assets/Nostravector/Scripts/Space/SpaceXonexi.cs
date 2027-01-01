using System;
using System.Collections;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// Chapter IV, after the night on Tamez Prime: the wanderer wakes up on Xonexi Station, a galaxy away from everybody, with Javek beside them. There is a corridor
    /// that speaks, a membrane at the end of it, and ten floors behind that (Outpost.cs, Thralls.cs). Taravesh and Tajiri Juko wait on the last of them (SpaceDuo.cs).
    /// Then the outpost is destroyed, or kept: the last of the choices that count. Javek knows the way home, and Tyrotaronus has something to say about all of it.
    /// </summary>
    public partial class SpaceDirector
    {
        /// <summary>They have been carried off, and are not back yet. Nothing of the galaxy is there for them.</summary>
        bool Far_ => Awake4 && save.station.Kidnapped;
        bool ToTaroBack => Awake4 && save.station.xoHome && !save.station.taroBack;
        /// <summary>There is something to do at Tyrotaronus's house.</summary>
        bool ToManor => ToTamez || ToBed || ToTaroBack;
        bool Tamez_World => space.system == Tamez.System_;
        /// <summary>Where the compass points on the deck: to the membrane, and to their ship once it is time to go home.</summary>
        Vector3 Moor_ => save.station.javekHome ? Outpost.Ramp : Outpost.Membrane;

        /// <summary>They have flown through the Gateway, and the scene begins on the other side of it. It is asked once.</summary>
        static bool FromGate;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void NotFromGate() => FromGate = false;

        PrologueActor javek_;
        ShipModel berthed;
        Vector3 javekAt;
        float javekYaw;
        int walked_;
        bool rounding_;

        /// <summary>What there is to do out there.</summary>
        string Xonexi_
        {
            get
            {
                var s = save.station;
                if (cave == null || !cave.nest) return "Xonexi Station";
                if (cave.dock)
                {
                    if (!s.javekMet) return "";
                    if (s.outpost > 0) return s.javekHome ? "Board your ship, and fly home through the Gateway" : "Talk to Javek";
                    if (!s.xoFound) return "Find the Catharsis outpost  \u00b7  through the north door of the hangar";
                    return s.xoFloors == 0 ? "Go in through the membrane" : $"Go back in through the membrane  \u00b7  floor {Mathf.Min(s.xoFloors + 1, Outpost.Floors)} of {Outpost.Floors}";
                }
                if (cave.throne)
                {
                    if (s.outpost > 0) return "Back to the hangar";
                    if (s.xoBeaten) return "Decide what becomes of the outpost";
                    return Fights ? Pair_goal : "Taravesh and the Exalted One are waiting";
                }
                return Cleared < cave.floor ? $"Find the way on, and beat the {cave.look.warden.Replace("The ", "")}" : cave.floor + 1 == Outpost.Heart ? "Go on, to the heart of the outpost" : "Go on to the next floor";
            }
        }

        // ------------------------------------------------------------ where the scene begins

        /// <summary>From the film, or a save: on the deck of the station, or on the floor where they were.</summary>
        void Comes_far()
        {
            var s = save.station;
            var was = space.stood;
            bool known = s.javekMet && was != null && was.at.StartsWith(Below_) && was.floor >= Outpost.Dock && was.floor <= Outpost.Heart;
            int floor = known ? Mathf.Min(was.floor, Outpost.Dock + s.xoFloors + 1) : Outpost.Dock;
            space.ground = new Grounded();
            space.docked = false;
            Arrive(false);
            StopAllCoroutines();
            vigour = MostVigour;
            space.aboard = 0;
            Told_("taken", 300f);
            ui.Flying(false);
            // They have what they need for it with them, whatever they were wearing in bed
            if (s.shellBreaker && save.belongings.Count(Arms.ShellBreaker) == 0) save.belongings.Add(Arms.ShellBreaker, 1);
            if (s.javekMet && !save.party.Exists(c => c.id == "javek")) save.party.Add(new Comrade { id = "javek" });
            Enters_far(floor, false);
            doing = Doing.Walks;
            if (real) { save.place = new Place { scene = Here }; save.chapter = Mathf.Max(save.chapter, 4); }
            if (known && was.floor == floor && was.at == Below_ + "floor")
            {
                feet = cave.Inside(was.Spot, 0.4f);
                Faces(was);
                placed = false;
                foreach (var c in allies) if (c.who.Shown) c.who.who.Put(cave.Inside(feet + Quaternion.Euler(0f, facing, 0f) * new Vector3(c.who.side, 0f, -0.8f), 0.4f), facing);
                Mirror();
            }
            AudioDirector.Instance?.FadeMusic(0.45f, 2f);
            if (!s.javekMet) { StartCoroutine(Wakes_far()); return; }
            Signs_floor();
        }

        /// <summary>One of its floors, or the deck. The picture is black.</summary>
        void Enters_far(int floor, bool above)
        {
            Outpost.Fate_ = save.station.outpost;
            Delves(floor, above);
            if (!cave.dock) return;
            // The station itself: their ship, and Javek until he walks with them
            berthed = ShipModel.Begin(inside, Ship.Small);
            berthed.transform.localPosition = Outpost.Berth + new Vector3(0f, SpaceStation.Stand, 0f);
            berthed.transform.localRotation = Quaternion.Euler(0f, Outpost.BerthTurn + 180f, 0f);
            berthed.thrust = 0f;
            if (berthed.transform.Find("Legs") == null) SpaceStation.Legs(berthed.transform, berthed.design);
            walked_ = 0;
            if (!save.station.javekMet) { if (party != null) party.Absent = true; }
        }

        void Leaves_far() { javek_ = null; berthed = null; brood?.Remove(); brood = null; }

        void Signs_floor()
        {
            if (cave.dock) ui.Notice(Outpost.Place.ToUpperInvariant(), Outpost.Name.ToUpperInvariant(), 5f, save.station.outpost == 2 ? $"It flies the name of {diplomacy?.Realm ?? "your realm"}" : save.station.outpost == 1 ? "It is quiet at the end of the corridor" : "");
            else ui.Notice(cave.floor == Outpost.Heart ? "THE TENTH FLOOR" : $"FLOOR {Outpost.Depth(cave.floor)} OF {Outpost.Floors}", cave.look.name.ToUpperInvariant(), 5f, cave.floor == Outpost.First && save.station.xoFloors == 0 ? "Things that the Catharsis have grown are in here" : cave.floor == Outpost.Heart && !save.station.xoBeaten ? "Somebody is praying in there. Backwards" : "");
        }

        /// <summary>From one floor to another, or back to the deck.</summary>
        IEnumerator Passes(int floor, bool above)
        {
            doing = Doing.Delves;
            party?.Hush(true);
            ui.Prompt(null);
            ui.MarksBegin(); ui.MarksEnd();
            Sound(thud, 0.4f, 0.5f);
            for (; black < 1f; black = Mathf.MoveTowards(black, 1f, Time.deltaTime / 0.5f)) { ui.Black = black; yield return null; }
            bool up_ = cave != null && !cave.dock && floor == Outpost.Dock;
            Crumble();
            yield return null;
            Enters_far(floor, above);
            // Out of the membrane again, and not where they once woke up
            if (up_) { feet = cave.Inside(Outpost.Membrane + new Vector3(0f, 0f, -3.2f), 0.4f); facing = orbit = 180f; placed = false; Musters_beside(); }
            Snapshot();
            Signs_floor();
            yield return null;
            doing = Doing.Walks;
        }
        void Musters_beside() { foreach (var a in allies) { a.down = 0f; a.who.who.Put(cave.Inside(feet + Quaternion.Euler(0f, facing, 0f) * new Vector3(a.who.side, 0f, -0.8f), 0.4f), facing); a.who.pack.Jumped(); } }

        // ------------------------------------------------------------ they come round

        /// <summary>On a pallet beside a ship, under a red light. The hood is back, and he is sorry.</summary>
        IEnumerator Wakes_far()
        {
            if (rounding_) yield break;
            rounding_ = true;
            var look = CompanionFile.Get("javek").Look(catalog);
            if (party != null) party.Absent = true;
            javek_ = PrologueActor.Cast("Javek", look, catalog, inside);
            javek_.pace = 0f;
            javekAt = Outpost.His; javekYaw = Direction(Flat(Outpost.Pallet) - Flat(Outpost.His));
            Quiets();
            black = 1f; ui.Black = 1f;
            Vector3 bed = Outpost.Pallet, up_ = Outpost.Pallet + new Vector3(-1.5f, 0f, 0.4f);
            feet = up_; regards = javekAt;
            facing = Direction(Flat(javekAt) - Flat(up_));
            Sound(Sounds.Gasp(false), 0.5f, 0.9f);
            void Rests(float dt)
            {
                Holds(dt);
                walker.supine = 1f; walker.ground = bed + new Vector3(0f, 0.40f, walker.Body.Height * 0.52f); walker.yaw = 0f; walker.headPitch = 0f;
                walker.Pose(0f);
                Stands_javek(dt);
            }
            var lines = Outpost.Sorry;
            // What the lamp over them looks like from down there, and then who stands in front of it
            for (float t = 0f; t < 3.4f && !skipped_; t += Time.deltaTime)
            {
                if (Skips_()) skipped_ = true;
                Rests(Mathf.Min(Time.deltaTime, 0.05f));
                shade_ = Mathf.Max(1f - Mathf.Clamp01((t - 0.5f) / 1.1f), t is > 1.9f and < 2.3f ? Mathf.Sin((t - 1.9f) / 0.4f * Mathf.PI) : 0f);
                Shoots(bed + new Vector3(-0.1f, 0.95f, -0.9f), Vector3.Lerp(bed + new Vector3(-0.4f, 6f, 2.2f), javekAt + new Vector3(0f, 1.7f, 0f), Mathf.SmoothStep(0f, 1f, (t - 1.3f) / 1.6f)), 58f);
                yield return null;
                if (cave == null) yield break;
            }
            shade_ = null; black = 0f; ui.Black = 0f;
            folk.Skip(true);
            Action<float, float> Film(int i)
            {
                Vector3 his = javekAt, mine = up_;
                return i switch
                {
                    0 => (t, _) => { Rests(0f); Shoots(bed + new Vector3(-0.2f, 0.98f, -0.8f), his + new Vector3(0f, 1.62f - 0.02f * t, 0f), 46f - 0.6f * t); },
                    1 or 6 => (t, _) => Shoots(his + new Vector3(-1.25f + 0.03f * t, 1.72f, -0.85f), his + new Vector3(0f, 1.66f, 0f), 32f),
                    2 or 8 => (t, _) => Shoots(mine + new Vector3(-0.9f, 1.85f, -1.1f + 0.02f * t), his + new Vector3(0f, 1.52f, 0f), 40f),
                    3 => (t, _) => Shoots(his + new Vector3(0.9f, 1.8f, 0.7f), mine + new Vector3(0f, 1.42f, 0f), 40f),
                    // The hangar around them, and the window
                    4 => (t, _) => Shoots(mine + new Vector3(-7.5f + 0.35f * t, 3.4f, -9f), Outpost.Middle + new Vector3(16f, 6.5f, 2f), 62f),
                    5 => (t, _) => Shoots(mine + new Vector3(1.0f, 2.1f, -5.2f + 0.10f * t), new Vector3(0f, 3.4f, Outpost.From), 42f - 0.7f * t),
                    _ => (t, _) => Shoots(his + new Vector3(-0.6f, 1.75f, -1.45f), his + new Vector3(0f, 1.66f, 0f), 34f)
                };
            }
            for (int i = 0; i < lines.Length && !skipped_; i++)
            {
                if (i == 1) { feet = up_; walker.supine = 0f; facing = Direction(Flat(javekAt) - Flat(feet)); Sound(thud, 0.3f, 1.3f); }
                var film = Film(i);
                yield return Growls(lines[i], (t, l) => { if (i > 0) Stands_javek(Mathf.Min(Time.deltaTime, 0.05f)); film(t, l); }, "JAVEK", javek_);
                if (cave == null) yield break;
            }
            walker.supine = 0f;
            feet = cave.Inside(up_, 0.4f);
            // From here on he walks beside them
            save.station.javekMet = true;
            if (!save.party.Exists(c => c.id == "javek")) save.party.Add(new Comrade { id = "javek" });
            var stood = javekAt; float yaw = javekYaw;
            if (javek_ != null) Destroy(javek_.gameObject);
            javek_ = null;
            if (party != null) { party.Absent = false; party.Join("javek", stood, yaw); party.Mate("javek")?.who.Put(stood, yaw); }
            Allies();
            foreach (var a in allies) a.who.who.Put(stood, yaw);
            Stirs();
            Told_("javek", 500f);
            Snapshot();
            Sound(ping, 0.5f, 0.6f);
            ui.Notice("JAVEK", "JOINS YOUR CREW", 5f, "The others are a galaxy away. On this station there is only him");
            rounding_ = false;
            for (float t = 0f; t < 6.4f; t += Time.deltaTime) yield return null;
            if (cave != null && cave.dock && !save.station.xoFound) ui.Notice("MAIN QUEST", "REACH THE CATHARSIS OUTPOST", 5.5f, "Through the north door of the hangar, and down the corridor");
        }

        void Stands_javek(float dt)
        {
            if (javek_ == null) return;
            var a = javek_;
            a.ground = javekAt; a.yaw = javekYaw; a.pace = 0f;
            a.headPitch = walker.supine > 0f ? 22f : 0f;
            a.Pose(dt);
        }

        // ------------------------------------------------------------ on the deck, every frame

        void Moored_(float dt)
        {
            if (scripted || !save.station.javekMet) return;
            var s = save.station;
            if (s.outpost > 0)
            {
                if (!s.javekHome && !rounding_ && (party?.Mate("javek") != null || !real)) StartCoroutine(Points_home());
                return;
            }
            float into = feet.z - Outpost.From;
            if (!s.xoFound && walked_ < Outpost.Walk.Length && into > Outpost.WalkAt[walked_] && Mathf.Abs(feet.x) < Outpost.Half && voice_?.isPlaying != true) Speaks_wall(Outpost.Walk[walked_++]);
            if (s.xoFound || feet.z < Outpost.To + 5f) return;
            s.xoFound = true;
            Sound(thud, 1f, 0.45f); jolted = Mathf.Max(jolted, 0.9f);
            Told_("xonexi", 300f);
            ui.Notice(Outpost.Name.ToUpperInvariant(), "THE CATHARSIS OUTPOST", 5.5f, "Ten floors, behind the membrane");
            Snapshot();
        }

        /// <summary>Out of the walls, in the wanderer's own language: they are meant to understand it.</summary>
        void Speaks_wall(Crypt.Line line)
        {
            var clip = Resources.Load<AudioClip>(line.Recording);
            party?.Hush();
            if (clip != null) { voice_.clip = clip; voice_.volume = GameSettings.Master; voice_.Play(); }
            ui.Speak("THE CATHARSIS", line.text, clip != null ? clip.length : 0f);
            jolted = Mathf.Max(jolted, 0.22f);
        }

        /// <summary>It is decided, and he knows a way back.</summary>
        IEnumerator Points_home()
        {
            rounding_ = true;
            for (float t = 0f; t < 2.6f; t += Time.deltaTime) yield return null;
            if (cave == null || !cave.dock || scripted) { rounding_ = false; yield break; }
            Quiets();
            folk.Skip(true);
            var mate = party?.Mate("javek");
            Vector3 mine = feet, his = cave.Inside(feet + Quaternion.Euler(0f, facing, 0f) * new Vector3(0.5f, 0f, 2.0f), 0.4f);
            mate?.who.Put(his, Direction(Flat(mine) - Flat(his)));
            regards = his;
            var way = Flat(mine - his).normalized; var to = new Vector3(way.x, 0f, way.y); var side = Vector3.Cross(Vector3.up, to);
            for (int i = 0; i < Outpost.Home.Length && !skipped_; i++)
            {
                int n = i;
                yield return Growls(Outpost.Home[i], (t, _) =>
                {
                    if (n % 2 == 0) Shoots(his + to * (1.55f - 0.02f * t) + side * 0.5f + new Vector3(0f, 1.74f, 0f), his + new Vector3(0f, 1.66f, 0f), 33f);
                    else Shoots(mine + to * 1.1f - side * 0.9f + new Vector3(0f, 1.8f, 0f), his + new Vector3(0f, 1.52f, 0f), 41f);
                }, "JAVEK", mate?.who.actor);
                if (cave == null) yield break;
            }
            Stirs();
            save.station.javekHome = true;
            rounding_ = false;
            Snapshot();
            Sound(ping, 0.5f, 0.6f);
            ui.Notice("MAIN QUEST", "RETURN TO THE MILKY WAY", 6f, "Board your ship. She stands in the hangar, and the Gateway is open");
        }

        // ------------------------------------------------------------ on the floors

        /// <summary>Whatever walks its rounds on this floor, in a shell. Only the carapace rifle goes through that.</summary>
        void Nests()
        {
            if (voice_ == null) { voice_ = gameObject.AddComponent<AudioSource>(); voice_.playOnAwake = false; }
            if (cave.dock) return;
            if (cave.throne) { Forges_pair(); return; }
            brood = null;
            int many = Outpost.Shells(cave.floor);
            if (many == 0 || Cleared >= cave.floor) return;
            brood = new Brood(inside, catalog, impacts)
            {
                Inside = (p, wide) => cave.Inside(p, Mathf.Min(wide, 0.45f)), Toward = (a, b) => cave.Toward(a, b), Ray = (a, b) => cave.Sees(a, b) ? 1f : 0f, Mauls = Claws_, Breaks = Broken_, Sound = (clip, loud, pitch) => Sound(clip, loud, pitch),
                Spots = o => { brood.Wakes(o); Sound(Sounds.Roar(0), 0.5f, 0.7f); }
            };
            // Each in a room of its own, never the first and never the keeper's
            var rooms = cave.path.Skip(2).Take(cave.path.Count - 3).ToList();
            for (int i = 0; i < many && rooms.Count > 0; i++)
            {
                var r = rooms[(i * 2 + cave.floor) % rooms.Count];
                rooms.Remove(r);
                const float Out = 5.6f;
                var round = new[] { new Vector3(-Out, 0f, -Out), new Vector3(-Out, 1f, Out), new Vector3(Out, 0f, Out), new Vector3(Out, 1f, -Out) }.Select(c => { var p = cave.Inside(r.Middle + new Vector3(c.x, 0f, c.z), 0.6f); p.y = c.y; return p; }).ToArray();
                var at = round[i % 4]; at.y = 0f;
                brood.Add(at, 90f * i, 3.6f, false, round, (i + 1) % 4);
            }
        }

        /// <summary>Every frame, on a floor with some of them.</summary>
        void Prowls_brood(float dt)
        {
            if (brood == null) return;
            brood.Tick(feet, vigour > 0f && !scripted, going.magnitude > 5f, dt);
        }

        /// <summary>What the player strikes at is one of them, and not something that they have grown.</summary>
        bool Shell_first()
        {
            float reach = 1.9f + walker.Reaches, aim = aims.HasValue && walker.Shoots ? aims.Value : facing;
            if (!(brood?.Aimed(feet, aim, reach, 40f) is Brood.One o)) return false;
            float far = (Flat(o.at) - Flat(feet)).magnitude;
            foreach (var one in beasts.all)
            {
                if (!MarsBeasts.Awake(one)) continue;
                var to = Flat(one.body.at) - Flat(feet);
                if (to.magnitude < far && Mathf.Abs(Mathf.DeltaAngle(aim, Direction(to))) < 30f) return false;
            }
            return true;
        }

        /// <summary>One of them is after the player, and nearer than anything else.</summary>
        Brood.One Shelled(float within)
        {
            if (brood == null) return null;
            Brood.One best = null;
            foreach (var o in brood.all) { if (!o.Up || o.does is Brood.Does.Walks or Brood.Does.Looks) continue; float far = (Flat(o.at) - Flat(feet)).magnitude; if (far < within && cave.Sees(feet, o.at)) { within = far; best = o; } }
            return best;
        }

        void Nest_(ref string offer, ref Action does, Func<Vector3, float> off, bool awake)
        {
            var s = save.station;
            if (cave.dock)
            {
                if (!s.javekMet) return;
                if (off(Outpost.Membrane) < 3.6f)
                {
                    if (s.outpost == 1) return;
                    if (s.outpost == 2) { offer = "The outpost is yours"; does = () => ui.Notice("THE OUTPOST", "IS YOURS", 3.6f, "The pods still glow. Whatever is in them listens to you now"); return; }
                    offer = s.xoFloors == 0 ? "Go in through the membrane" : "Go back in through the membrane";
                    does = () => { if (s.xoFloors == 0) StartCoroutine(Passes(Outpost.First, false)); else MembraneSheet(); };
                }
                else if (off(Outpost.Ramp) < 4.2f)
                {
                    if (s.javekHome) { offer = "Fly home through the Gateway"; does = () => StartCoroutine(Flies_home()); }
                    else { offer = $"Board the {Ship.name}"; does = () => ui.Notice("NOT YET", "THE WAY HOME IS SHUT", 3.6f, s.outpost > 0 ? "Hear Javek out first" : "Javek will take you home once the outpost is dealt with"); }
                }
                return;
            }
            if (cave.throne)
            {
                if (Fights) return;
                if (s.xoBeaten && s.outpost == 0 && off(Cavern.Seat) < 9f) { offer = "Decide what becomes of the outpost"; does = () => StartCoroutine(Decides_outpost()); }
                else if (off(cave.down + cave.downWay) < 2.6f) { offer = "Back to the ninth floor"; does = () => StartCoroutine(Passes(Outpost.Heart - 1, true)); }
                return;
            }
            if (off(cave.up + cave.upWay) < 2.4f)
            {
                if (Cleared >= cave.floor) { int to = cave.floor + 1; offer = $"Go on  \u00b7  {Outpost.Of(to).name}"; does = () => StartCoroutine(Passes(to, false)); }
                else { offer = "The way on is closed"; does = () => ui.Notice("THE WAY ON IS CLOSED", cave.look.warden.ToUpperInvariant(), 3f, "It has to fall before anybody goes on"); }
            }
            else if (off(cave.down + cave.downWay) < 2.4f && !awake)
            {
                if (cave.floor == Outpost.First) { offer = "Back to the hangar"; does = () => StartCoroutine(Passes(Outpost.Dock, false)); }
                else { int to = cave.floor - 1; offer = $"Back to {Outpost.Of(to).name.Replace("The ", "the ")}"; does = () => StartCoroutine(Passes(to, true)); }
            }
            else if (cave.spring is Vector3 well && off(well) < 2.9f)
            {
                if (Time.time - drunk >= 15f && vigour < MostVigour - 0.5f) { offer = "Drink what the station still has"; does = Drinks; }
            }
            else if (bundle != null && off(bundle.localPosition) < 2f) { offer = "Open the station\u2019s crate"; does = Opens_; }
            else if (!awake) Offers(ref offer, ref does, true);
        }

        void MembraneSheet()
        {
            int most = Mathf.Min(save.station.xoFloors + 1, Outpost.Floors);
            var p = new SheetPage { title = Outpost.Den.ToUpperInvariant(), sub = "Which floor?", foot = "Esc to stay outside" };
            for (int f = most; f >= 1; f--)
            {
                int to = Outpost.Dock + f;
                p.rows.Add(new SheetRow
                {
                    label = f == most ? $"On to floor {f}" : $"Floor {f}", side = Outpost.Of(to).name, title = Outpost.Of(to).name.ToUpperInvariant(),
                    about = to == Outpost.Heart ? save.station.xoBeaten ? "It is beating, and nobody is there to stop you." : $"Taravesh and the Exalted One are waiting, both of them. Level {Outpost.Level}." : save.station.xoFloors >= f ? "The way on is open. Something new has grown there by now." : $"Around level {Outpost.LevelOf(to)}, and a keeper before the way on.",
                    chosen = () => { ui.CloseSheet(); StartCoroutine(Passes(to, false)); }
                });
            }
            ui.Open(p);
        }

        // ------------------------------------------------------------ the last of the choices

        /// <summary>The heart of it, with nobody left to stand in front.</summary>
        IEnumerator Decides_outpost()
        {
            Quiets();
            var heart = Cavern.Seat + new Vector3(0f, 4.2f, 1.4f);
            var stand = cave.Inside(Cavern.Seat + new Vector3(0f, 0f, -7.4f), 0.4f);
            feet = stand; regards = heart; facing = 0f;
            Musters_beside();
            int chosen = 0;
            string realm = diplomacy?.Realm ?? "your realm";
            folk.Ask("The heart of the outpost", new Color(1f, 0.26f, 0.22f), "Xonexi Station  \u00b7  the door of the Catharsis", "It is still beating. What will you do with it?",
                ("Destroy it. Tear out its heart, so that the Catharsis never use this door again.", () => chosen = 1), ($"Keep it. Xonexi Station flies the name of {realm}.", () => chosen = 2));
            float next = 0f;
            for (float t = 0f; chosen == 0; t += Time.deltaTime)
            {
                Holds(Mathf.Min(Time.deltaTime, 0.05f));
                if ((next -= Time.deltaTime) <= 0f) { next = 1.1f; Sound(beatClip ??= Sounds.Heart(), 0.8f, 0.7f); cavern.flash = Mathf.Max(cavern.flash, 0.22f); }
                Shoots(stand + new Vector3(2.2f, 1.5f, -3.4f + 0.05f * Mathf.Min(t, 14f)), heart - new Vector3(0f, 0.6f, 0f), 50f);
                yield return null;
                if (cave == null) yield break;
            }
            folk.StopTalking();
            yield return null;
            save.station.outpost = chosen;
            bool counts = Fate.Choose(save.station, Fate.Outpost, chosen == 1);
            Told_("outpost", 1200f);
            save.station.xoFloors = Outpost.Floors;
            Snapshot();
            if (chosen == 1) yield return Bursts(heart, stand); else yield return Bows(heart, stand, realm);
            if (cave == null) yield break;
            // Out of there, whichever it was
            for (float t = 0f; t < 0.7f; t += Time.deltaTime) { shade_ = t / 0.7f; ui.Black = black = shade_.Value; yield return null; }
            shade_ = null; black = 1f; ui.Black = 1f;
            Stirs();
            yield return Passes(Outpost.Dock, false);
            if (counts) StartCoroutine(Counts_choice());
        }
        IEnumerator Counts_choice() { while (cave != null && cave.dock && (!save.station.javekHome || scripted)) yield return null; yield return Remembers(7f); }

        IEnumerator Bursts(Vector3 heart, Vector3 stand)
        {
            walker.Wield(camping?.InHand);
            bool struck = false, burst = false;
            for (float t = 0f; t < 6.6f; t += Time.deltaTime)
            {
                float dt = Mathf.Min(Time.deltaTime, 0.05f);
                if (t > 0.5f && !struck) { struck = true; walker.Attack(); Sound(swing, 0.8f, 0.8f); }
                Holds(dt);
                // It swells first
                if (t > 0.6f && !burst) cavern.Swells(1f + 0.12f * (t - 0.6f) / 0.5f + 0.02f * Mathf.Sin(t * 60f));
                if (t > 1.1f && !burst)
                {
                    burst = true;
                    Sound(blast, 1f, 0.5f); Sound(smash, 0.9f, 0.5f); Sound(Sounds.Roar(0), 0.8f, 0.4f);
                    cavern.flash = 2.2f; jolted = 1.6f; folk.Flare(); if (cavern.heart != null) cavern.heart.gameObject.SetActive(false);
                    for (int i = 0; i < 5; i++) impacts.Break(heart + new Vector3(Random.Range(-2f, 2f), Random.Range(-2f, 2f), -1.5f));
                    ui.Notice("THE CATHARSIS OUTPOST", "DESTROYED", 5f, "The pods burst, and the spires come down. Nobody uses this door again");
                }
                if (burst)
                {
                    cavern.hush = Mathf.Clamp01((t - 1.6f) / 3f);
                    jolted = Mathf.Max(jolted, 0.5f);
                    if (Random.value < dt * 5f) { var at = Cavern.Centre + Quaternion.Euler(0f, Random.Range(0f, 360f), 0f) * new Vector3(0f, 6f, Random.Range(6f, 20f)); impacts.Break(at); Sound(smash, 0.4f, Random.Range(0.6f, 0.9f)); }
                }
                if (t < 2.4f) Shoots(stand + new Vector3(-2.6f, 1.2f, -2.4f), heart - new Vector3(0f, 1.4f, 0f), 52f);
                else Shoots(stand + new Vector3(3.5f, 2.2f + 0.3f * t, -8f - 0.8f * t), Cavern.Centre + new Vector3(0f, 4f, 6f), 58f);
                yield return null;
                if (cave == null) yield break;
            }
        }

        IEnumerator Bows(Vector3 heart, Vector3 stand, string realm)
        {
            bool said = false;
            float next = 0f;
            for (float t = 0f; t < 6.4f; t += Time.deltaTime)
            {
                Holds(Mathf.Min(Time.deltaTime, 0.05f));
                // It finds the beat of whoever stands before it
                if ((next -= Time.deltaTime) <= 0f) { next = Mathf.Lerp(1.1f, 0.62f, t / 4f); Sound(beatClip ??= Sounds.Heart(), 1f, 0.8f); cavern.flash = Mathf.Max(cavern.flash, 0.5f); }
                if (t > 1.4f && !said)
                {
                    said = true;
                    Sound(warp, 0.8f, 0.5f); Sound(Sounds.Alarm(), 0.25f, 0.6f); cavern.anger = 1f; jolted = 0.7f;
                    ui.Notice(realm.ToUpperInvariant(), "XONEXI STATION IS YOURS", 5f, "The pods still glow and the spires still hum. So is what it was built for");
                }
                if (t < 2.2f) Shoots(stand + new Vector3(0.8f, 1.7f, 2.0f), stand + new Vector3(0f, 1.55f, 0f), 38f - t);
                else Shoots(stand + new Vector3(0f, 1.3f, -5f + 0.35f * t), heart, 54f);
                yield return null;
                if (cave == null) yield break;
            }
            cavern.anger = 0f;
        }

        // ------------------------------------------------------------ home

        IEnumerator Flies_home()
        {
            Quiets();
            var from = feet;
            Sound(motor, 0.6f, 0.8f);
            for (float t = 0f; t < 3.4f; t += Time.deltaTime)
            {
                float u = Mathf.SmoothStep(0f, 1f, (t - 0.7f) / 2.6f);
                if (t > 0.5f) walker.Body.gameObject.SetActive(false);
                if (berthed != null) { berthed.thrust = Mathf.Clamp01(t); berthed.transform.localPosition = Outpost.Berth + new Vector3(0f, SpaceStation.Stand + 7f * u, 0f); }
                jolted = Mathf.Max(jolted, 0.25f);
                black = Mathf.Clamp01((t - 2.5f) / 0.8f); ui.Black = black;
                Shoots(from + new Vector3(11f, 2.4f, -9f), Outpost.Berth + new Vector3(0f, 3f + 7f * u, 0f), 54f);
                if (t > 0.5f) walker.Body.gameObject.SetActive(false);
                yield return null;
                if (cave == null) yield break;
            }
            black = 1f; ui.Black = 1f;
            Sound(warp, 0.9f, 0.6f);
            save.station.xoHome = true;
            space.system = Tamez.System_;
            space.docked = false; space.ground = new Grounded(); space.parcel ??= new Parcel();
            FromGate = true;
            Told_("xonexi.home", 600f);
            yield return To(Here);
        }

        Transform gate_;
        /// <summary>1 while one sees her from in front, with the ring behind her, and then down to 0 as the camera goes back to where it belongs.</summary>
        float gated_;

        void Through_gate(float size)
        {
            float k = Mathf.SmoothStep(0f, 1f, gated_);
            var at = heading * (Quaternion.Euler(0f, 156f * k, 0f) * new Vector3(0f, Mathf.Lerp(8.6f, 15f, k), Mathf.Lerp(-43f, -62f, k)) * size);
            view.transform.SetPositionAndRotation(at, Quaternion.LookRotation(heading * new Vector3(0f, 7f, 90f * (1f - k)) - at, heading * Vector3.up));
        }

        Streak gateLight, gateGlow;

        /// <summary>Out of a ring of black metal, over Tamez Prime. It closes behind them.</summary>
        void Emerges()
        {
            var b = Tamez_;
            var out_ = ((Vector3)(float3)math.normalize(b.at)).normalized;
            var way = (Tamez.Way + 0.25f * out_).normalized;
            here = b.at + (double3)(float3)way * (double)(b.radius * 1.55f);
            heading = Quaternion.LookRotation(Vector3.ProjectOnPlane(-way, Vector3.Cross(way, Vector3.up)).normalized * 0.8f + Vector3.Cross(way, Vector3.up).normalized * 0.6f, way);
            speed = 34f; push = 0.2f; gated_ = 1f;
            StartCoroutine(Closes_gate(here, heading));
        }

        IEnumerator Closes_gate(double3 at, Quaternion turn)
        {
            gate_ = new GameObject("The Gateway").transform;
            gate_.SetParent(transform, false);
            var pen = new Pen().Seed(9);
            const float R = 84f;
            Color black_ = Items.Hex(0x15121A), violet = new Color(0.62f, 0.34f, 1f), rose = new Color(1f, 0.30f, 0.48f);
            pen.On(Vector3.zero, Vector3.right, Vector3.forward, Vector3.down).Paint(black_).Ring(Vector3.zero, R, R + 9f, 8f, 64).Shine(Pen.Shade(violet, 0.8f)).Ring(new Vector3(0f, 4.2f, 0f), R + 1.4f, R + 2.4f, 0.3f, 64).Ring(new Vector3(0f, -4.2f, 0f), R + 1.4f, R + 2.4f, 0.3f, 64);
            for (int i = 0; i < 8; i++) { float a = i / 8f * Mathf.PI * 2f; pen.Shine(rose).Box(new Vector3(Mathf.Sin(a) * (R + 10f), 0f, Mathf.Cos(a) * (R + 10f)), new Vector3(7f, 10f, 7f), 0.7f); }
            Shown.Under(gate_, pen, "Gateway", false);
            gateLight = Streak.Begin(gate_, violet, Streak.Kind.Ball, "Portal");
            gateGlow = Streak.Begin(gate_, new Color(0.86f, 0.70f, 1f), Streak.Kind.Ball, "Portal");
            Sound(warp, 0.9f, 0.7f); Sound(thud, 0.7f, 0.5f);
            bool said = false;
            for (float t = 0f; t < 13f && !leaving; t += Time.deltaTime)
            {
                float shut = Mathf.Clamp01((t - 6.5f) / 2.4f);
                gate_.SetPositionAndRotation((Vector3)(float3)(at - here), turn);
                gate_.localScale = Vector3.one * Mathf.Max(0.02f, 1f - Mathf.SmoothStep(0f, 1f, (t - 10f) / 2f));
                float near = 1f - shut;
                gateLight.Around(gate_.position, R * 2.1f * near * (1f + 0.03f * Mathf.Sin(Time.time * 7f)), 0.55f * near);
                gateGlow.Around(gate_.position, R * 1.0f * near, 0.35f * near);
                if (shut >= 1f && !said) { said = true; Sound(thud, 0.8f, 0.45f); ui.Notice("THE GATEWAY", "CLOSES BEHIND YOU", 4f, ""); }
                if (t < 3.4f) speed = Mathf.Min(speed, 46f);
                gated_ = Mathf.Clamp01(1f - (t - 3.2f) / 2.4f);
                yield return null;
            }
            gated_ = 0f;
            if (gate_ != null) Destroy(gate_.gameObject);
            gate_ = null;
        }

        /// <summary>They are home, and somebody has been worried.</summary>
        IEnumerator Greets_home(float after)
        {
            if (!ToTaroBack || save.growth.told.Contains("xonexi.back")) yield break;
            yield return Quiet_(after);
            if (leaving || !ToTaroBack) yield break;
            Told_("xonexi.back", 50f);
            ui.Notice("THE MILKY WAY", "OVER TAMEZ PRIME", 5f, "Your crew is back with you, and Javek has come along");
            for (float t = 0f; t < 6.4f; t += Time.deltaTime) yield return null;
            yield return Quiet_(0.2f);
            if (leaving || !ToTaroBack) yield break;
            Sound(ping, 0.4f, 0.8f);
            ui.Notice("MAIN QUEST", "GO TO TYROTARONUS", 5.5f, "He will be wondering where you went. His house is on Tamez Prime");
        }

        /// <summary>What he makes of it. Five versions, and in one of them he does not only speak to the wanderer.</summary>
        IEnumerator Weighs_()
        {
            var (lines, watched) = Outpost.Back(save.station);
            Attends(true);
            speaks = Who_(Tamez.Him);
            Faces(speaks);
            for (int i = 0; i < lines.Length; i++)
            {
                // He looks past them, into the camera
                bool you = watched && i >= 3;
                if (you && i == 3) { AudioDirector.Instance?.FadeMusic(0f, 0.4f); Sound(thud, 0.6f, 0.4f); }
                yield return Utters(lines[i], you ? 1 : new[] { 0, 1, 0, 1, 0, 1 }[i]);
            }
            if (!attends) yield break;
            var him = Who_(Tamez.Him);
            Attends(false);
            AudioDirector.Instance?.FadeMusic(0.72f, 2f);
            save.station.taroBack = true;
            Told_("taroBack", 600f);
            Vector3 at = him != null ? him.actor.ground : feet;
            float yaw = him?.yaw ?? facing;
            if (him != null) Dismisses(him);
            Comes_(Tamez.Him, at, yaw, "The Vector of Neutrality. He walks beside you, and he keeps no side");
            Snapshot();
            if (watched) { for (float t = 0f; t < 6.5f; t += Time.deltaTime) yield return null; Sound(thud, 0.9f, 0.4f); ui.Notice("", "SOMEONE WILL REMEMBER", 3.6f, ""); }
            for (float t = 0f; t < 7f; t += Time.deltaTime) yield return null;
            if (!leaving) ui.Notice("MAIN QUEST COMPLETE", "YOU ARE BACK FROM XONEXI", 6f, "Tyrotaronus walks with you now");
            summoned_ = false;
            StartCoroutine(Summons_(9f));
        }

#if UNITY_EDITOR || REHEARSAL
        /// <summary>The same menu: Chapter III, in the Spire of Archiostal, a few steps from Taravesh in white. Nothing of it has been heard yet.</summary>
        IEnumerator Rehearses_spire()
        {
            save.chapter = 3;
            save.station.timeSkip = save.station.woken = save.station.nostraLost = save.station.betrayed = save.station.landfall = false;
            space.told.RemoveAll(t => t.StartsWith("taravesh."));
            space.system = "malana"; space.docked = true; space.port = ""; space.ground = new Grounded();
            Arrive(true);
            while (doing != Doing.Walks) yield return null;
            var him = hosts.Find(h => h.id == "taravesh");
            if (him == null) yield break;
            feet = Within(him.at + new Vector3(1.2f, 0f, 3.4f), 0.4f);
            facing = orbit = Direction(Flat(him.at - feet));
            placed = false;
        }

        /// <summary>For Tools > Nostravector > MC Irie's plan: from the pallet, from one of the floors, before the two of them, with the outpost undecided, or on the way home.</summary>
        void Rehearses_far(string part)
        {
            var s = save.station;
            s.javekMet = part != "xonexi";
            s.xoFound = s.javekMet;
            s.xoFloors = part switch { "xofloor" => 6, "xoheart" => 9, "xodecide" or "xohome" => 10, _ => 0 };
            s.xoBeaten = part is "xodecide" or "xohome";
            s.outpost = part == "xohome" ? 1 : 0; s.javekHome = part == "xohome"; s.xoHome = part == "xohome"; s.taroBack = false;
            foreach (string what in new[] { "xonexi.back", "taroBack" }) save.growth.told.Remove(what);
            if (part == "xohome") { if (!save.party.Exists(c => c.id == "javek")) save.party.Add(new Comrade { id = "javek" }); Emerges(); StartCoroutine(Greets_home(3f)); return; }
            space.stood = part == "xonexi" ? null : new Stood { at = Below_ + "door", floor = Outpost.Dock + (part == "xofloor" ? 7 : 10) };
            Comes_far();
        }
#endif
    }
}
