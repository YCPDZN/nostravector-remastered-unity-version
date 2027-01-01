using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Mathematics;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Chapter III, after Hawthorne has come down on Mars: the main quest to Charon, where two robots wait beside the ship, and Nyrexia
    /// Erisconos on Eris, who comes along if somebody asks her. That is the first of the choices which will be remembered.
    /// </summary>
    public partial class SpaceDirector
    {
        static readonly Color Violet = new Color(0.72f, 0.58f, 1f);

        /// <summary>Hawthorne has said what he wants, so there is no time to lose.</summary>
        bool Warned => save.station.imperarch;
        bool ToCharon => Warned && !save.station.charonMet;
        bool ToEris => Warned && !save.station.nyrexia && !save.station.erisFallen && !save.station.chosenBadly.Contains(Fate.Nyrexia);
        Heavens.Body InSol(string id) => heavens.system.id == "sol" ? heavens.bodies.Find(b => b.world.id == id) : null;
        Heavens.Body Moon => InSol("charon");
        Heavens.Body Eris => InSol("eris");

        /// <summary>What to do next at the edge of Sol, or null.</summary>
        string Afar
        {
            get
            {
                if (Claimed) return Mars == null ? "Go back to Sol, and set foot on Mars with Khazglar" : on == Mars ? null : "Set foot on Mars with Khazglar";
                if (!Warned) return null;
                if (Onwards is string next && !(ToEris && on != null && on == Eris)) return next;
                if (ToEris && on != null && on == Eris) return CourtNear < 170f ? "Speak to Nyrexia Erisconos" : "Fly to the Citadel el Erisconos: Nyrexia is there";
                if (ToCharon) return Moon == null ? "Go back to Sol, and head to Charon" : on == Moon ? "Talk to Charon and Kizna, beside your ship" : "Head to Charon, the moon of Pluto";
                return ToEris && Eris != null && lair != Lair.Fights ? "Optional: recruit Nyrexia Erisconos on Eris" : null;
            }
        }

        /// <summary>Both of them, one after the other.</summary>
        IEnumerator Bids(float after)
        {
            IEnumerator Free(float wait)
            {
                for (float t = 0f; t < wait; t += Time.deltaTime) yield return null;
                while (!(doing is Doing.Flies or Doing.Walks or Doing.Ashore) || bout.On || attends || talkingTo != null || ui.SheetOpen || ui.MapOpen) yield return null;
            }
            yield return Free(after);
            if (ToCharon && !save.station.charon) { ui.Notice("MAIN QUEST", "HEAD TO CHARON", 5.5f, "The moon of Pluto, at the edge of Sol. It is marked in gold"); Sound(ping, 0.4f, 0.8f); yield return Free(6.5f); }
            if (ToEris && !save.station.jamesRisen) { ui.Notice("SIDE QUEST  \u00b7  OPTIONAL", "RECRUIT NYREXIA ERISCONOS", 5.5f, "On Eris, in the Citadel el Erisconos. It is marked in violet"); Sound(ping, 0.4f, 1.1f); }
        }

        // ------------------------------------------------------------ the places

        /// <summary>The Citadel on Eris, and the hatch over the reactor of Charon.</summary>
        Transform court, reactor;
        Transform curtains;
        double3 reactorAt;
        Vector3 reactorWay;
        Streak amber;

        double3 CourtAt(Heavens.Body b) => b.at + (double3)(float3)Erisconos.Way * (double)(b.radius + Erisconos.Level);
        /// <summary>Metres from the player to the court in front of the hall, on foot.</summary>
        float CourtNear => court != null && walker != null ? (court.TransformPoint(new Vector3(0f, 0f, -10f)) - feet).magnitude : 99999f;

        /// <summary>Every frame, once it is known where the middle of the scene is.</summary>
        void Courts(float dt)
        {
            var b = inside == null ? Eris : null;
            float far = b == null ? 1e9f : (float)math.length(CourtAt(b) - here);
            if (court != null && far > 2900f) { Destroy(court.gameObject); court = null; curtains = null; }
            if (court == null && far < 2300f) { court = Citadel.Build(transform, b.radius); court.localRotation = Facing(Erisconos.Way, 0f); }
            if (court != null)
            {
                court.localPosition = (Vector3)(float3)(CourtAt(b) - here);
                if (curtains == null && far < 420f)
                {
                    curtains = new GameObject("Northern lights").transform;
                    curtains.SetParent(court, false);
                    Citadel.Northern(curtains);
                }
            }
            if (reactor != null && (on == null || on != Moon || inside != null)) { Destroy(reactor.gameObject); reactor = null; amber = null; }
            if (reactor != null)
            {
                reactor.localPosition = (Vector3)(float3)(reactorAt - here);
                if (ToMoon && !attends) amber.Between(reactor.TransformPoint(new Vector3(1.75f, 5.2f, 0f)), reactor.TransformPoint(new Vector3(1.75f, 260f, 0f)), 0.9f, 0.5f + 0.12f * Mathf.Sin(Time.time * 1.6f));
                else amber.Hide();
            }
            Capital();
            Blockade_(dt);
            Figures(dt);
        }

        /// <summary>They have just stepped out. On Charon somebody has been waiting for that.</summary>
        void Settles(Heavens.Body b)
        {
            if (b != null && b == Janira && ToAudience && !(save.station.hakBack && save.station.karrVision)) StartCoroutine(Welcomes());
            if (b != null && b.world.id == Alphinos.World && ToPalace) StartCoroutine(Awaited_());
            if (b != Moon || !Warned) return;
            // In front of her and off to the side where they come out, wherever it is most level
            var way = Vector3.zero;
            float least = 1e9f, high = b.relief.Height((Vector3)(float3)math.normalize(here - b.at));
            foreach (var (x, z) in new[] { (19f, 15f), (23f, 10f), (24f, 3f), (15f, 21f), (22f, -5f), (20f, 20f), (27f, 8f) })
            {
                var at = ((Vector3)(float3)(shipAt - b.at) + shipTurn * new Vector3(x, 0f, z)).normalized;
                float h = b.relief.Height(at), rough = Mathf.Abs(h - high) * 0.7f;
                for (int i = 0; i < 6; i++) rough += Mathf.Abs(b.relief.Height(((Vector3)(float3)(shipAt - b.at) + shipTurn * new Vector3(x + 3f * Mathf.Cos(i * 1.05f), 0f, z + 3f * Mathf.Sin(i * 1.05f))).normalized) - h);
                if (rough < least) { least = rough; way = at; }
            }
            reactorWay = way;
            reactorAt = Ground(b, way);
            if (reactor != null) Destroy(reactor.gameObject);
            reactor = Citadel.Reactor(transform);
            amber = Streak.Begin(reactor, Gold, Streak.Kind.Stripe, "Beacon");
            // Its front is where they come from
            var to = Vector3.ProjectOnPlane((Vector3)(float3)(here - reactorAt), way).normalized;
            reactor.localRotation = Quaternion.LookRotation(to, way);
            reactor.localPosition = (Vector3)(float3)(reactorAt - here);
            Opened(40f);
            StartCoroutine(Reached());
        }

        IEnumerator Reached()
        {
            if (save.station.charon) yield break;
            save.station.charon = true;
            Snapshot();
            for (float t = 0f; t < 4.4f; t += Time.deltaTime) yield return null;
            if (doing != Doing.Ashore || on != Moon) yield break;
            Sound(ping, 0.45f, 0.7f);
            if (!attends) ui.Notice("MAIN QUEST COMPLETE", "YOU HAVE REACHED CHARON", 5.5f, "Two robots are waiting by your ship");
        }

        /// <summary>Round the crystals of the Citadel, and the hatch on Charon.</summary>
        Vector3 AroundCourt(Vector3 p, float wide)
        {
            bool moved = false;
            Vector3 Out(Transform root, Vector3 local, Vector2 at, float close)
            {
                float dx = local.x - at.x, dz = local.z - at.y, d2 = dx * dx + dz * dz;
                if (d2 >= close * close) return local;
                float d = Mathf.Sqrt(Mathf.Max(d2, 1e-6f));
                moved = true;
                return new Vector3(at.x + dx / d * close, local.y, at.y + dz / d * close);
            }
            var root_ = court != null && (court.position - p).sqrMagnitude < 130f * 130f ? court : city != null ? city : reactor;
            float wide_ = root_ != null && root_ == city ? 180f : 130f;
            if (root_ == null || (root_.position - p).sqrMagnitude > wide_ * wide_) return p;
            var q = root_.InverseTransformPoint(p);
            if (q.y > 14f || q.y < -14f) return p;
            if (root_ == court) foreach (var (at, reach) in Citadel.Solids) q = Out(root_, q, at, reach + wide * 0.5f);
            else if (root_ == city) foreach (var (at, reach) in Karribassa.Solids) q = Out(root_, q, at, reach + wide * 0.5f);
            else { q = Out(root_, q, Vector2.zero, Citadel.Hatch + wide * 0.5f); q = Out(root_, q, new Vector2(-6.4f, -3.6f), 2.7f + wide * 0.5f); }
            foreach (var f in figures) if (f.root == root_) q = Out(root_, q, new Vector2(f.spot.x, f.spot.z), 0.35f + wide * 0.5f);
            if (!moved) return p;
            q = root_.TransformPoint(q);
            return new Vector3(q.x, p.y, q.z);
        }

        // ------------------------------------------------------------ who stands there

        class Figure
        {
            public string id;
            public PrologueActor actor;
            public Transform root;
            public Vector3 spot;
            /// <summary>Which way they look when nobody is there, from the front of the place.</summary>
            public float turn, yaw;
            /// <summary>They turn to whoever comes near.</summary>
            public bool minds;
            /// <summary>One of the companions, who moves as they always do and only has something to say here.</summary>
            public Companion mate;
            public Vector3 Face => actor.Head.position + new Vector3(0f, 0.08f, 0f);
        }
        readonly List<Figure> figures = new List<Figure>();
        Figure Who_(string id) => figures.Find(f => f.id == id);
        bool strikes;

        /// <summary>Puts one of them there, unless they stand there already.</summary>
        bool Puts(string id, Transform root, Vector3 spot, float turn, bool minds, WandererLook look, string holds = null)
        {
            if (look == null || Who_(id) != null || Slain_(id)) return false;
            var actor = PrologueActor.Cast(id, look, catalog, camp);
            actor.pace = 0f;
            if (holds != null) actor.Wield(holds);
            figures.Add(new Figure { id = id, actor = actor, root = root, spot = spot, turn = turn, minds = minds, yaw = Base(root, turn) });
            return true;
        }
        static float Base(Transform root, float turn) => Direction(Flat(root.TransformDirection(Quaternion.Euler(0f, turn, 0f) * Vector3.forward)));
        WandererLook Of_(Species species, string person) => catalog.Person(person) != null ? new WandererLook { callsign = person.ToUpperInvariant(), species = species, person = person } : null;

        void Dismisses(Figure f) { if (f.actor != null) Destroy(f.actor.gameObject); figures.Remove(f); }

        void Figures(float dt)
        {
            bool here_ = doing == Doing.Ashore && walker != null && inside == null;
            figures.RemoveAll(f => f.mate != null && (!here_ || !attends || f.actor == null));
            for (int i = figures.Count - 1; i >= 0; i--) if (figures[i].mate == null) if (!here_ || figures[i].root == null || (figures[i].root.position - feet).sqrMagnitude > 260f * 260f) Dismisses(figures[i]);
            if (!here_) return;
            // One in a frame, so that nobody notices
            if (reactor != null)
            {
                if (!save.station.robotsAlong && !Puts("charon", reactor, new Vector3(-0.9f, 0f, 3.5f), 0f, true, CompanionFile.Get("charon").Look(catalog))) Puts("kizna", reactor, new Vector3(1.5f, 0f, 3.1f), 0f, true, CompanionFile.Get("kizna").Look(catalog));
            }
            else if (bunker != null) { if (ToSilas) Puts("silas", bunker, Caloris.HisPlace, 0f, true, CompanionFile.Get("silas").Look(catalog)); }
            else if (manor != null) At_home();
            else if (city != null) Citizens();
            else if (metroRoot != null) Holds_court();
            else if (court != null && (court.position - feet).sqrMagnitude < 200f * 200f)
            {
                bool put = ToEris && Puts("nyrexia", court, new Vector3(3.4f, 0f, -26f), 0f, true, CompanionFile.Get("nyrexia").Look(catalog), "weapon.spear.eris")
                    // Alexia is banished until she takes the place of her sister
                    || !save.station.hakCalled && !save.station.erisFallen && Puts("vishara", court, new Vector3(0f, 0f, -28.3f), 0f, false, Of_(Species.Erisian, "Vishara"))
                    || save.station.erisFree && Puts("vishara", court, new Vector3(0f, 0f, -28.3f), 0f, false, Of_(Species.Erisian, "Vishara"))
                    // While they lay siege to her she is in her base, and not at court
                    || save.station.erisFallen && !save.station.erisFree && !save.station.robotsAlong && Puts("alexia", court, new Vector3(0f, 0f, -28.3f), 0f, false, Of_(Species.Erisian, "Alexia"));
                for (int i = 0; i < Citadel.Guards.Length && !put; i++)
                {
                    var (at, turn) = Citadel.Guards[i];
                    if (Who_("guard" + i) == null) put = Puts("guard" + i, court, new Vector3(at.x, 0f, at.y), turn, false, Populace.Somebody("Erisian Empire", "eris.citadel." + i, i * 4, words, catalog).look, "weapon.spear.eris");
                }
            }
            foreach (var f in figures)
            {
                if (f.mate != null) { f.yaw = f.actor.yaw; continue; }
                var a = f.actor;
                a.ground = Onto(f.root.TransformPoint(f.spot)).at;
                var to = feet - a.ground;
                float rest = Base(f.root, f.turn), at = Direction(Flat(to)), far = Flat(to).magnitude;
                bool sees = far < 16f;
                f.yaw = Mathf.MoveTowardsAngle(f.yaw, f.minds && sees ? at : rest, 150f * dt);
                a.yaw = f.yaw;
                // Whoever speaks is looked at, and otherwise whoever has come
                if (attends && speaks != null && speaks != f) at = Direction(Flat(speaks.actor.ground - a.ground));
                float head = sees && f.id[0] != 'g' && !f.id.StartsWith("folk") ? Mathf.Clamp(Mathf.DeltaAngle(f.yaw, at), -48f, 48f) : 0f;
                a.headYaw = Mathf.MoveTowards(a.headYaw, head, 120f * dt);
                a.Pose(dt);
            }
        }

        // ------------------------------------------------------------ on the glass

        static string Metres(float far) => far < 1000f ? $"{far:N0} m" : $"{far / 1000f:0.0} km";

        /// <summary>For somebody on the ground.</summary>
        void CourtMark(Vector3 from)
        {
            if (on == null) return;
            CityMark(from);
            BunkerMark(from);
            HoldMark(from);
            KeepMark(from);
            PalaceMark(from);
            ManorMark(from);
            FortMark(from);
            PostMark(from);
            if (on == Eris && Warned)
            {
                var at = transform.rotation * (Vector3)(float3)(CourtAt(on) - here);
                float far = (at - from).magnitude;
                if (Who_("nyrexia") is Figure n && far < 150f) { float to = (n.actor.ground - from).magnitude; if (to > 6f) ui.Mark(view, n.Face + new Vector3(0f, 0.7f, 0f), "NYREXIA ERISCONOS", $"{to:N0} m", Violet); }
                else if (far > 110f && (ToEris || far < 900f)) ui.Mark(view, at + new Vector3(0f, 30f, 0f), "CITADEL EL ERISCONOS", (ToEris ? "Nyrexia  \u00b7  " : "") + Metres(far), Violet);
            }
            else if (on == Janira && ToAudience)
            {
                if (Who_("hak") is Figure h) { float to = (h.actor.ground - from).magnitude; if (to > 6f) ui.Mark(view, h.Face + new Vector3(0f, 0.8f, 0f), "HAK CHOMPJAK", Metres(to), Gold); }
                else { var at = transform.rotation * (Vector3)(float3)(CityAt(on) - here); ui.Mark(view, at + new Vector3(0f, 30f, 0f), "KARRIBASSA", Metres((at - from).magnitude), Gold); }
            }
            else if (on == Moon && ToMoon && Who_("charon") is Figure c)
            {
                float to = (c.actor.ground - from).magnitude;
                if (to > 6f) ui.Mark(view, c.Face + new Vector3(0f, 0.9f, 0f), "CHARON AND KIZNA", Metres(to), Gold);
            }
        }

        /// <summary>In flight.</summary>
        void CourtMark(Action<double3, float, string, Color> mark)
        {
            CityMark(mark);
            PlanMark(mark);
            if ((ToJames || WithJosiah || ToAdNostra) && InSol("earth") is Heavens.Body earth)
            {
                // Low over the Earth HomeMarks has the names of its places
                var way = ToJames ? Known_[1].way : WithJosiah ? Known_[0].way : BeforeThem;
                if (heavens.Within != earth || Vector3.Dot(way, (Vector3)(float3)math.normalize(here - earth.at)) < 0.55f) Leads(mark, earth, way, Ground(earth, way), ToJames ? "James Brown" : WithJosiah ? "New London  \u00b7  Josiah Williams II" : Affair_, Gold);
            }
            if (Janira is Heavens.Body j && (ToAudience || ToBase || math.length(CityAt(j) - here) < 4000.0))
            {
                bool near_ = Vector3.Dot((Vector3)(float3)math.normalize(here - j.at), Karribassa.Way) > j.radius / (float)math.length(here - j.at) * 0.96f;
                if (near_) mark(CityAt(j), 0f, ToAudience ? "Karribassa  \u00b7  Hak Chompjak" : "Karribassa", ToAudience || ToBase ? Gold : Royal); else mark(j.at, j.radius, ToBase ? "Janira Prime  \u00b7  The blockade" : "Janira Prime  \u00b7  Hak Chompjak", Gold);
                if (ToBase && near_) mark(FortAt(j), 0f, "Terra Imperia\u2019s base", Blood_);
            }
            WarMark(mark);
            if ((ToCharon || ToReturn) && Moon is Heavens.Body c) mark(c.at, c.radius, "Charon  \u00b7  Main quest", Gold);
            if (!ToEris || !(Eris is Heavens.Body e)) return;
            Leads(mark, e, Erisconos.Way, CourtAt(e), "Citadel el Erisconos  \u00b7  Nyrexia", Violet);
        }

        /// <summary>Low over the Citadel, she can come down in front of its gate.</summary>
        bool OverCourt(Heavens.Body near) => near != null && near == Eris && math.length(CourtAt(near) - here) < 850.0;

        void Court_(ref string offer, ref Action does, float toShip)
        {
            if (on == null || !Warned || airborne || Mathf.Abs(height) > 1f) return;
            if (Posts_(ref offer, ref does)) return;
            if (on == Moon && Near_("charon", "kizna", 4.2f)) { offer = "Talk to Charon and Kizna"; does = () => StartCoroutine(Robots()); }
            else if (on == Janira)
            {
                if (Near_("hak", "hak", 3.6f)) { offer = "Talk to Hak Chompjak V"; does = () => StartCoroutine(Emperor()); }
                else if (ToBase && (FortNear < 60f || rover_ != null && Flat(rover_.position - feet).magnitude < 5f)) Fort_(ref offer, ref does);
                else if ((ToAudience || ToBase) && toShip < 13f && math.length(CityAt(on) - shipAt) > 400.0) { offer = "Board your ship"; does = Helms; }
            }
            else if (on == Eris)
            {
                if (Near_("nyrexia", "nyrexia", 3.6f)) { offer = "Talk to Nyrexia Erisconos"; does = () => StartCoroutine(Princess()); }
                else if (ToEris && toShip < 13f && math.length(CourtAt(on) - shipAt) > 300.0) { offer = "Board your ship"; does = Helms; }
            }
        }
        bool Near_(string a, string b, float far) => figures.Exists(f => (f.id == a || f.id == b) && Flat(f.actor.ground - feet).magnitude < far);

        IEnumerator Welcomes()
        {
            for (float t = 0f; t < 5f; t += Time.deltaTime) yield return null;
            if (doing == Doing.Ashore && on == Janira && CityNear < 400f && !attends) { ui.Notice("KARRIBASSA", "THE EMPEROR IS WAITING", 5f, "On the bridge, in front of the Hall of Oaths"); Sound(ping, 0.4f, 0.8f); }
        }

        /// <summary>Somewhere else on Eris: straight to her, or up.</summary>
        void Helms()
        {
            var p = new SheetPage { title = Ship.name.ToUpperInvariant(), sub = "Where to?", foot = "Esc to stay here" };
            if (on == Janira) p.rows.Add(new SheetRow { label = "Fly to Karribassa", side = "Hak Chompjak", title = "KARRIBASSA", about = "The capital of Janira Prime. Its spaceport lies at the head of the avenue, and the Emperor is waiting on the bridge.", chosen = () => { ui.CloseSheet(); StartCoroutine(Hop(Karribassa.At(Karribassa.Pad), "KARRIBASSA", "Hak Chompjak is waiting on the bridge in front of the Hall of Oaths")); } });
            else p.rows.Add(new SheetRow { label = "Fly to the Citadel el Erisconos", side = "Nyrexia", title = "CITADEL EL ERISCONOS", about = "The seat of the Matriarch of Eris. In front of its gate there is room for a ship.", chosen = () => { ui.CloseSheet(); StartCoroutine(Hop(Erisconos.At(Erisconos.Pad), "THE CITADEL EL ERISCONOS", "In front of the gate")); } });
            p.rows.Add(new SheetRow { label = "Take off", title = "INTO SPACE", about = $"Up, and away from {on.world.name}.", chosen = () => { ui.CloseSheet(); StartCoroutine(Rise()); } });
            ui.Open(p);
        }

        // ------------------------------------------------------------ what they say

        /// <summary>A scene on the ground: they stand and listen, and the camera is where it wants it.</summary>
        bool attends;
        Figure speaks;
        float saidFor;
        int angleOf;

        void Attends(bool on_)
        {
            attends = on_;
            ui.Letterbox(on_);
            folk.Skip(on_);
            ui.Prompt(null);
            if (on_)
            {
                skipped_ = false;
                going = Vector2.zero;
                party?.Hush(true);
                // Whatever title is still up makes way
                ui.Notice("", "", 0f, "");
                if (voice_ == null) { voice_ = gameObject.AddComponent<AudioSource>(); voice_.playOnAwake = false; }
                return;
            }
            speaks = null;
            folk.Hush();
            if (party != null) foreach (var c in party.All) c.led = null;
            voice_.Stop();
            placed = false;
            orbit = facing;
            tilt = 8f;
            // The key that ended it does not begin it again
            hushed = Time.unscaledTime;
        }

        /// <summary>In front of them, and everybody who came along on the side where the camera is not.</summary>
        void Faces(Figure f)
        {
            var to = Flat(feet - f.actor.ground);
            var way = to.sqrMagnitude > 0.01f ? to.normalized : Flat(f.root.forward).normalized;
            var stand = f.actor.ground + new Vector3(way.x, 0f, way.y) * 2.5f;
            feet = Onto(stand).at;
            facing = Direction(-way);
            if (party == null) return;
            int n = 0;
            var side = new Vector3(way.y, 0f, -way.x);
            foreach (var c in party.All)
            {
                if (!c.Shown || (c.who.at - feet).magnitude > 30f || c == party.Staying) continue;
                if (c == f.mate) { var her = c; c.led = () => attends ? new Wish { face = Direction(Flat(feet) - Flat(her.who.at)) } : (Wish?)null; c.who.actor.Wield(null); continue; }
                n++;
                c.who.Put(Onto(feet + side * (1.1f + 0.9f * n) + new Vector3(way.x, 0f, way.y) * (0.5f + 0.35f * n)).at, facing);
                // They stand there and listen until it is over
                c.who.actor.Wield(null);
                var who = c;
                c.led = () => attends && speaks?.actor != null ? new Wish { face = Direction(Flat(speaks.actor.ground) - Flat(who.who.at)) } : (Wish?)null;
            }
        }

        /// <summary>One line, with its recording. Esc is for all of them.</summary>
        IEnumerator Utters(Erisconos.Line line, int angle)
        {
            var f = Who_(line.who);
            if (f == null || skipped_) yield break;
            var clip = Resources.Load<AudioClip>(line.recording);
            float length = clip != null ? clip.length : line.text.Length * 0.062f + 1.2f, rate = Mathf.Clamp(length * 0.82f / line.text.Length, 0.012f, 0.075f);
            speaks = f; angleOf = angle; saidFor = 0f;
            if (clip != null) { voice_.clip = clip; voice_.volume = GameSettings.Master; voice_.Play(); }
            f.actor.Body.Speak(voice_, line.text, length);
            folk.Speak(Array.Find(Alphinos.Leaders, l => l.id == line.who).caps is string lord ? lord : line.who == "hak" ? "HAK CHOMPJAK V" : line.who == "orion-thomas" ? "YOUNG THOMAS HAWTHORNE" : CompanionFile.Get(line.who).name.ToUpperInvariant());
            yield return null;
            // The first press shows all the words while the voice goes on, and the second goes on to the next line
            bool whole_ = false;
            for (float t = 0f; t < length + 0.4f; t += Time.deltaTime)
            {
                if (!attends || Who_(line.who) != f) yield break;
                if (Skips_()) { skipped_ = true; break; }
                if (Onward_()) { if (whole_ || t >= line.text.Length * rate) break; whole_ = true; }
                folk.Type(line.text, whole_ ? line.text.Length : (int)(t / rate));
                saidFor = t;
                yield return null;
            }
            voice_.Stop();
            f.actor.Body.Hush();
        }

        /// <summary>Where the camera is while somebody speaks: over the shoulder, close, both of them, from behind them, or up at the great spire.</summary>
        void Frames_()
        {
            var f = speaks;
            if (f?.actor == null) return;
            Vector3 face = f.Face, me_ = feet + new Vector3(0f, 1.62f, 0f), dir = me_ - face;
            dir.y = 0f;
            dir.Normalize();
            var side = Vector3.Cross(Vector3.up, dir);
            float t = saidFor;
            (Vector3 from, Vector3 to, float wide) = angleOf switch
            {
                0 => (me_ + dir * (1.7f - 0.04f * t) - side * 0.95f + new Vector3(0f, 0.28f, 0f), face - new Vector3(0f, 0.12f, 0f), 38f),
                1 => (face + dir * (1.75f - 0.03f * t) - side * 0.6f, face, 32f),
                2 => (feet + dir * (1.9f - 0.05f * t) - side * 2.4f + new Vector3(0f, 1.25f, 0f), f.actor.ground + new Vector3(0f, 1.25f, 0f), 46f),
                // Hak Chompjak in his rage, from below and with all the city behind him, and on his knees
                5 => (f.actor.ground + dir * (3.4f - 0.05f * t) + side * 1.5f + new Vector3(0f, 0.85f, 0f), face - new Vector3(0f, 0.35f, 0f), 42f),
                6 => (f.actor.ground + dir * (2.3f + 0.06f * t) - side * 0.9f + new Vector3(0f, 0.95f, 0f), face - new Vector3(0f, 0.05f, 0f), 44f),
                7 => (f.actor.ground + dir * (2.4f - 0.03f * t) - side * 1.0f + new Vector3(0f, 0.75f, 0f), f.actor.ground + new Vector3(0f, 0.95f, 0f), 40f),
                8 => (f.actor.ground + dir * (6.4f + 0.10f * t) + side * 2.6f + new Vector3(0f, 0.8f, 0f), f.actor.ground + new Vector3(0f, 4.4f, 0f), 58f),
                // Before the gate of the palace, small, with all of it over them
                9 => (f.actor.ground + dir * (10.5f - 0.18f * t) - side * 3.1f + new Vector3(0f, 1.1f, 0f), f.actor.ground + new Vector3(0f, 5.2f, 0f), 60f),
                // And with everybody who stands beside him
                10 => (f.actor.ground + dir * (8.2f - 0.16f * t) - side * 1.9f + new Vector3(0f, 1.5f, 0f), f.actor.ground + new Vector3(0f, 1.75f, 0f), 52f),
                3 => (face - dir * 1.5f - side * (0.95f - 0.02f * t) + new Vector3(0f, 0.22f, 0f), me_ - new Vector3(0f, 0.1f, 0f), 40f),
                _ => (feet + dir * (9f - 0.25f * t) - side * 3.2f + new Vector3(0f, 0.9f, 0f), f.actor.ground + new Vector3(0f, 13f, 0f), 66f)
            };
            from.y = Mathf.Max(from.y, Onto(from).at.y + 0.5f);
            if (within_) from = bunker.TransformPoint(Caloris.Seen(bunker.InverseTransformPoint(from)));
            if (Sheltered) from = Before_wall(face, from);
            view.transform.SetPositionAndRotation(from, Quaternion.LookRotation(to - from));
            view.fieldOfView = wide;
            walker.Body.gameObject.SetActive(true);
        }

        /// <summary>Charon and Kizna, who cannot leave yet.</summary>
        IEnumerator Robots()
        {
            if (ToReturn) { yield return Returns(); yield break; }
            if (ToRobots) { yield return Recruits_(); yield break; }
            bool fresh = !save.station.charonMet;
            var lines = fresh ? Erisconos.Robots : Erisconos.Later;
            Attends(true);
            speaks = Who_("charon");
            Faces(speaks);
            for (int i = 0; i < lines.Length; i++) yield return Utters(lines[i], fresh ? new[] { 0, 1, 2, 1, 0 }[i] : 1 - i);
            Attends(false);
            if (!fresh) yield break;
            save.station.charonMet = true;
            Told_("charonMet", 200f);
            Sound(ping, 0.5f, 0.7f);
            ui.Notice("CHARON AND KIZNA", "THEY WILL JOIN YOU LATER", 6f, "When the reactor of Charon can run without them, they will find you");
            Snapshot();
            StartCoroutine(Meanwhile(7f));
        }

        /// <summary>Once for all, wherever the story is told over again.</summary>
        void Told_(string step_, float worth)
        {
            if (save.growth.told.Contains(step_)) return;
            save.growth.told.Add(step_);
            Teach(worth);
        }

        bool? answer;
        bool asked;
        float askedAt;

        /// <summary>Nyrexia, who wants to be anywhere but here.</summary>
        IEnumerator Princess()
        {
            var lines = asked ? Erisconos.Still : Erisconos.Princess;
            Attends(true);
            speaks = Who_("nyrexia");
            Faces(speaks);
            for (int i = 0; i < lines.Length; i++) yield return Utters(lines[i], asked ? 1 : new[] { 0, 4, 1 }[i]);
            asked = true;
            folk.Hush();
            folk.Skip(false);
            answer = null;
            angleOf = 1; saidFor = 0f;
            askedAt = Time.unscaledTime;
            folk.Ask("Nyrexia Erisconos", Violet, $"Princess of the Erisian Empire  \u00b7  Level {CompanionFile.Get("nyrexia").level}", "Take me with you.",
                ("Welcome aboard, Princess.", () => answer = true), ("Not yet.", () => answer = false));
            while (answer == null && attends) yield return null;
            folk.StopTalking();
            skipped_ = false;
            folk.Skip(true);
            // The press that chose is over
            yield return null;
            yield return Utters(answer == true ? Erisconos.Yes : Erisconos.No, answer == true ? 0 : 1);
            var her = Who_("nyrexia");
            Attends(false);
            if (answer != true || her == null) yield break;
            var at = her.actor.ground; float yaw = her.yaw;
            Dismisses(her);
            save.station.nyrexia = true;
            Told_("nyrexia", 300f);
            party.Join("nyrexia", at, yaw);
            Sound(ping, 0.5f, 0.6f);
            ui.Notice("SIDE QUEST COMPLETE", "NYREXIA JOINS YOUR CREW", 5.5f, "She takes the same orders as everybody else. She will only sigh more");
            if (Fate.Choose(save.station, Fate.Nyrexia, true)) StartCoroutine(Remembers(6.2f));
            Snapshot();
        }

        // ------------------------------------------------------------ and that is remembered

        /// <summary>After one of the choices that decide how it ends. Nobody says it aloud.</summary>
        IEnumerator Remembers(float after)
        {
            for (float t = 0f; t < after; t += Time.deltaTime) yield return null;
            while (bout.On || attends || !(doing is Doing.Ashore or Doing.Walks or Doing.Flies)) yield return null;
            Sound(thud, 0.9f, 0.5f);
            AudioDirector.Instance?.FadeMusic(0.25f, 0.8f);
            ui.Notice("", "YOUR ACTIONS WILL BE REMEMBERED", 4.6f, "");
            for (float t = 0f; t < 4.9f; t += Time.deltaTime) yield return null;
            var (small, big, below) = Fate.Verdict(save.station);
            ui.Notice(small, big, 6f, below);
            for (float t = 0f; t < 3f; t += Time.deltaTime) yield return null;
            AudioDirector.Instance?.FadeMusic(0.72f, 3f);
        }
    }
}
