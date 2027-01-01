using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Unity.Mathematics;
using UnityEngine;

namespace Nostravector
{
    /// <summary>The great cities and the wanderer: when they stand there, who lives in them, their markets, and their teleporters (Metropolis.cs).</summary>
    public partial class SpaceDirector
    {
        const float CitySeen = 9000f;
        const string OfCity = "city:";
        /// <summary>The one that is nearest, if it is drawn by Metropolis.</summary>
        Metropolis metro;
        Transform metroRoot;
        Heavens.Body metroOn;
        Task<Pen> metroDrawn;
        bool metroFallen;
        Streak metroBeam;
        readonly List<Transform> metroCars = new List<Transform>();

        static double3 MiddleOf(Metropolis m, Heavens.Body b) => b.at + (double3)(float3)m.way * (double)(b.radius + (m.own ? m.level : b.relief.Height(m.way)));
        Transform RootOf(Metropolis m) => m == null ? null : m.own ? m == metro ? metroRoot : null : m.id == "karribassa" ? city : court;

        /// <summary>The great city of this system that is nearest, the world it stands on and how far its middle is. No system has two.</summary>
        (Metropolis m, Heavens.Body b, float far) GreatCity()
        {
            if (inside != null || heavens == null) return (null, null, 1e9f);
            foreach (var m in Metropolis.All)
            {
                if (m.system != heavens.system.id) continue;
                var b = heavens.bodies.Find(q => q.world.id == m.world);
                if (b != null) return (m, b, (float)math.length(MiddleOf(m, b) - here));
            }
            return (null, null, 1e9f);
        }
        /// <summary>On foot in one of them.</summary>
        Metropolis Strolls_in { get { var (m, b, far) = GreatCity(); return m != null && b == on && doing == Doing.Ashore && far < m.reach + 130f ? m : null; } }
        /// <summary>Whether somebody else has taken it since: Carax, once the Catharsis is there.</summary>
        bool Fallen(Metropolis m, Heavens.Body b) => m.style == Metropolis.Style.Grek && (b.world.Flag(Galaxy.Now) ?? "").Contains("Catharsis");

        /// <summary>Every frame, once it is known where the middle of the scene is.</summary>
        void Cities(float dt)
        {
            var (m, b, far) = GreatCity();
            if (metro != null && (m != metro || far > CitySeen * 1.1f))
            {
                if (metroRoot != null) Destroy(metroRoot.gameObject);
                mouth = null;
                metro = null; metroRoot = null; metroDrawn = null; metroOn = null; metroBeam = null;
                metroCars.Clear();
            }
            if (m == null || !m.own || far > CitySeen && metro == null) return;
            if (metro == null)
            {
                metro = m; metroOn = b;
                bool fallen = metroFallen = Fallen(m, b);
                metroDrawn = Task.Run(() => m.Draw(fallen));
            }
            if (metroRoot == null)
            {
                if (metroDrawn == null || !metroDrawn.IsCompleted) return;
                if (metroDrawn.IsFaulted) { Debug.LogException(metroDrawn.Exception); metroDrawn = null; return; }
                metroRoot = m.Stand(transform, metroDrawn.Result);
                metroDrawn = null;
                metroRoot.localRotation = Facing(m.way, 0f);
                metroBeam = Streak.Begin(metroRoot, metroFallen ? new Color(1f, 0.2f, 0.14f) : m.edge, Streak.Kind.Stripe, "Beacon");
                for (int i = 0; i < 3; i++) metroCars.Add(m.Traffic(metroRoot, i, metroFallen));
            }
            Opens_mouth();
            Opens_keep();
            // From far away its streets would flicker through the ground: they are held a little higher there
            metroRoot.localPosition = (Vector3)(float3)(MiddleOf(m, b) - here) + m.way * (doing == Doing.Ashore ? 0f : Mathf.Max(0f, far - m.reach - 120f) * 0.0016f);
            metroBeam.Between(metroRoot.TransformPoint(new Vector3(0f, m.spire, 0f)), metroRoot.TransformPoint(new Vector3(0f, m.spire + 2200f, 0f)), Mathf.Max(2.4f, far * 0.004f), 0.22f);
            if (far < 3000f) for (int i = 0; i < metroCars.Count; i++) metroCars[i].Rotate(0f, (i % 2 == 0 ? 1f : -1f) * dt * 14f / (i == 0 ? m.plaza : m.reach) * Mathf.Rad2Deg, 0f, Space.Self);
        }

        /// <summary>Low over one she can come down at its spaceport.</summary>
        Metropolis OverMetro(Heavens.Body near)
        {
            if (near == null || metro == null || metroOn != near) return null;
            return (float)math.length(MiddleOf(metro, near) - here) < metro.reach + 1300f ? metro : null;
        }

        /// <summary>A tower is as solid in the air as it is on the ground.</summary>
        void MeetsTowers()
        {
            if (metroRoot == null || doing != Doing.Flies) return;
            var q = Quaternion.Inverse(metroRoot.localRotation) * (Vector3)(float3)(here - MiddleOf(metro, metroOn));
            if (q.y > 900f || q.x * q.x + q.z * q.z > (metro.reach + 80f) * (metro.reach + 80f) || !metro.Around(ref q, 11f, 8f)) return;
            here = MiddleOf(metro, metroOn) + (double3)(float3)(metroRoot.localRotation * q);
            if (speed > 60f) { Hurt(Mathf.Min(speed, Hardest) * 0.10f, true); speed = 20f; push = 0f; }
        }

        Vector3 AroundTowers(Vector3 p, float wide)
        {
            if (metroRoot == null) return p;
            var q = metroRoot.InverseTransformPoint(p);
            if (q.x * q.x + q.z * q.z > (metro.reach + 40f) * (metro.reach + 40f) || !metro.Around(ref q, wide * 0.5f + 0.1f)) return p;
            q = metroRoot.TransformPoint(q);
            return new Vector3(q.x, p.y, q.z);
        }

        // ------------------------------------------------------------ their teleporters

        static Gate GateOf(Metropolis m, Heavens.Body b)
        {
            var way = m.At(m.gate.y, m.gate.x);
            var (latitude, longitude) = Terra.Place((double3)(float3)way);
            return new Gate { system = m.system, world = m.world, name = m.name, latitude = latitude, longitude = longitude, height = b.relief.Height(way) + 0.07f };
        }
        static bool OfACity(Gate g) => !g.hall && Metropolis.All.Any(m => m.system == g.system && m.world == g.world && m.name == g.name);

        /// <summary>The one of the great city around them stands there like those of the towns.</summary>
        void CityPad()
        {
            var (m, b, far) = GreatCity();
            var sites = haunt.town.Sites;
            var had = sites.Find(v => v.site.id.StartsWith(OfCity));
            bool wants = m != null && b == haunt.on && far < m.reach + 900f;
            if (!wants) { if (had != null) haunt.town.Abandon(had); return; }
            if (had != null) return;
            var g = GateOf(m, b);
            Adopt(OfCity + m.id, g.name, g.latitude, g.longitude, g.height, 0f);
        }
        /// <summary>Where the ship stands for somebody who steps out there: at the spaceport.</summary>
        Vector3? PortOf(Gate g)
        {
            var m = OfACity(g) ? Array.Find(Metropolis.All, q => q.name == g.name) : null;
            return m == null ? (Vector3?)null : m.own ? m.At(m.Pad) : m.id == "karribassa" ? Karribassa.At(Karribassa.Pad) : Erisconos.At(Erisconos.Pad);
        }

        /// <summary>The first time they walk into one.</summary>
        void CityGreets()
        {
            if (!(Strolls_in is Metropolis m)) return;
            var g = GateOf(m, on);
            if (space.gates.Exists(o => o.Same(g))) return;
            Finds(g);
            Sound(ping, 0.4f, 0.8f);
            ui.Notice("YOU HAVE COME TO", m.name.ToUpperInvariant(), 5.5f, Fallen(m, on) ? "The fortress city, in the hands of the Catharsis" : m.note);
        }

        // ------------------------------------------------------------ who lives there

        static readonly string[] RedSays =
        {
            "The green banners burned well. We kept one, for the floor.", "The Bastion is ours. Look at the light in its windows.", "Lord Zark walks in the throne room at night. You can hear it down here.",
            "The Grek who stayed work in the harbour. The Grek who did not stay did not stay.", "You are far from home, and you smell of it."
        };

        /// <summary>Those who belong to the city: on the plaza, along the avenue, behind the stalls and at the gate. Called every other second.</summary>
        void Citizenry()
        {
            var m = Strolls_in;
            locals.RemoveAll(l => l.metro != null && l.metro != m);
            crowd.Most = m != null ? Mobile.On || PhoneGraphics.Sparing ? 9 : 24 : busy_;
            if (m == null || locals.Exists(l => l.metro == m)) return;
            var root = RootOf(m);
            if (root == null) return;
            bool fallen = Fallen(m, on);
            string realm = fallen ? "The Catharsis" : m.people;
            var says = fallen ? RedSays : m.says;
            void One(int n, float x, float z, float roam, float? face, string trade, bool guard = false)
            {
                string id = $"{OfCity}{m.id}{(fallen ? ".red" : "")}.{n}";
                var at = root.TransformPoint(new Vector3(x, 0f, z));
                // Two in three are of the people whose city it is
                bool native = guard || trade != null || n % 3 != 2;
                var who = m.style == Metropolis.Style.Catharsis || fallen ? Stranger.Made(id, native ? n % 2 == 0 ? Species.Oilkoumene : Species.Hamadalian : Species.Minotaurus, false, words.Words, catalog, n)
                    : native ? Stranger.Made(id, m.species, false, words.Words, catalog, n) : Populace.Somebody(realm, id, n, words, catalog);
                if (trade != null) who.trade = trade;
                if (native) { float h = Residents.Hash(id + "|cloth"); who.look.plate = Color.Lerp(fallen ? new Color(0.12f, 0.04f, 0.06f) : m.plate, Color.HSVToRGB(h, 0.4f, 0.5f), guard ? 0f : 0.35f * h); who.look.edge = fallen ? new Color(0.89f, 0.14f, 0.18f) : m.edge; }
                if (guard) who.held = "weapon.spear.iron";
                locals.Add(new Dweller { who = who, at = new Vector2(at.x, at.z), roam = roam, post = face.HasValue ? Base(root, face.Value) : (float?)null, lines = guard ? new[] { "Keep to the avenue, and keep your weapon where it is.", "Welcome. Behave.", $"{m.name} is open to everybody who comes in peace." } : n % 2 == 0 || trade != null ? says : null, metro = m });
            }
            if (!m.own)
            {
                // Those two have squares of their own: the rest stands there already
                bool k = m.id == "karribassa";
                var spots = k ? new[] { (4f, 52f), (-5f, 44f), (3f, 30f), (-4f, 66f), (7f, 20f), (-7f, 16f), (12f, 74f), (-14f, 80f), (5f, 60f) } : new[] { (6f, 36f), (-7f, 40f), (10f, 52f), (-11f, 56f), (8f, 8f), (-9f, 6f), (3f, 46f) };
                for (int i = 0; i < spots.Length; i++) One(i, spots[i].Item1, spots[i].Item2, 5.5f, null, i < m.trades.Length ? m.trades[i] : null);
                return;
            }
            float a = m.avenue * 0.5f;
            int number = 0;
            // Guards at the gate and where the avenue meets the plaza, looking north
            foreach (float s in new[] { -1f, 1f }) { One(number++, s * (a - 3.4f), m.reach + 6f, 0.05f, 0f, "a guard of the gate", true); One(number++, s * (a - 3f), m.plaza + 6f, 0.05f, 0f, "a guard of the plaza", true); }
            int stall = 0;
            foreach (var p in m.Stalls()) { One(number++, p.x + Mathf.Sign(p.x) * 1.9f, p.y, 0.05f, p.x < 0f ? 90f : -90f, m.trades[stall % m.trades.Length]); stall++; }
            // Along the whole avenue, and round the plaza
            float free = m.style == Metropolis.Style.Imperial ? 6.6f : 2f;
            int along = Mathf.RoundToInt((m.reach - m.plaza) / 12f);
            for (int i = 0; i < along; i++) One(number++, (i % 2 == 0 ? -1f : 1f) * Mathf.Lerp(free, a - 5f, Residents.Hash(m.id + i)), m.plaza + 8f + i * 12f, 5f, null, null);
            // Before the gate of the palace there is only who belongs there
            for (int i = m.style == Metropolis.Style.Imperial ? 1 : 0; i < 14; i++) { float t = i / 14f * Mathf.PI * 2f, r = m.plaza - 8f; One(number++, Mathf.Sin(t) * r, Mathf.Cos(t) * r, 6f, null, null); }
            for (int i = 0; i < 5; i++) One(number++, (i - 2) * 6f, m.reach + 22f + i % 2 * 7f, 5f, null, i == 2 ? "the master of the spaceport" : null);
        }

        // ------------------------------------------------------------ the market

        static readonly Dictionary<string, (string name, int price, string about, string takes)[]> Fare = new Dictionary<string, (string, int, string, string)[]>
        {
            ["alphinos"] = new[] { ("Honeyed marrow", 34, "Eaten with a small gold hammer.", ""), ("Imperial black tea", 22, "Served in amethyst. You give the cup back.", ""), ("A thermal cell", 110, "Gives your suit back half of its protection.", "thermal") },
            ["carax"] = new[] { ("Temple bread", 8, "Baked before dawn, and there is no dawn here. So: always warm.", ""), ("Green honey wine", 26, "For after the prayer. Not before.", ""), ("A thermal cell", 100, "Gives your suit back half of its protection.", "thermal") },
            ["timpur"] = new[] { ("Senate biscuits", 11, "Very dry. They were invented to shorten speeches.", ""), ("Tidewater soup", 19, "From the quarter by the shore.", ""), ("A thermal cell", 95, "Gives your suit back half of its protection.", "thermal") },
            ["obra"] = new[] { ("Garden nectar", 30, "Poured once a year. They were waiting for somebody to pour it for.", ""), ("Seed bread", 12, "From grain older than your star.", ""), ("A thermal cell", 120, "Gives your suit back half of its protection.", "thermal") },
            ["ulmira"] = new[] { ("Something red", 15, "Nobody says what it is. It is delicious, which is worse.", ""), ("Glass water", 40, "Water that was glass this morning.", ""), ("A thermal cell", 140, "Gives your suit back half of its protection. It hums a tune.", "thermal") }
        };

        void CityMarket(Metropolis m, int stall)
        {
            var list = Fare[m.id];
            var page = new SheetPage { title = "THE MARKET OF " + m.name.ToUpperInvariant(), sub = m.trades[stall % m.trades.Length], foot = $"{hangar.Credits:N0} credits" };
            foreach (var (name, price, about, takes) in list)
            {
                bool dear = price > hangar.Credits;
                page.rows.Add(new SheetRow
                {
                    label = name, side = $"{price:N0} credits", dim = dear, title = name.ToUpperInvariant(), about = about + (takes.Length > 0 ? "" : " Warms you up: your suit recovers a little."),
                    chosen = () =>
                    {
                        if (dear || !hangar.Pay(price)) return;
                        if (takes.Length > 0) save.belongings.Add(takes, 1); else save.belongings.heat = Mathf.Min(Belongings.FullHeat, save.belongings.heat + 12f);
                        Sound(ping, 0.35f, 1.3f);
                        folk.Gain(takes.Length > 0 ? $"+1  {Items.Called(takes)}" : name, true);
                        Snapshot();
                        CityMarket(m, stall);
                    }
                });
            }
            page.rows.Add(new SheetRow { label = "Trade goods and warp cells", about = "What the rocks out there are full of, at the price of the station above.", chosen = Market });
            ui.Open(page);
        }

        void City_(ref string offer, ref Action does)
        {
            if (Strolls_in != null && (Mouth_(ref offer, ref does) || Keep_(ref offer, ref does) || Palace_offers(ref offer, ref does))) return;
            if (offer != null || !(Strolls_in is Metropolis m) || !m.own || metroRoot == null || airborne) return;
            int n = 0;
            foreach (var p in m.Stalls())
            {
                int stall = n++;
                if (Flat(metroRoot.TransformPoint(new Vector3(p.x - Mathf.Sign(p.x) * 1.8f, 0f, p.y)) - feet).magnitude > 2.6f) continue;
                offer = "See what the stall has";
                does = () => CityMarket(m, stall);
                return;
            }
        }

        // ------------------------------------------------------------ on the glass

        void CityMark(Vector3 from)
        {
            var (m, b, far_) = GreatCity();
            if (m == null || b != on || !m.own || far_ > 6000f || far_ < m.reach + 40f || ToPalace && m.id == Alphinos.City) return;
            var at = transform.rotation * (Vector3)(float3)(MiddleOf(m, b) - here);
            ui.Mark(view, at + transform.rotation * m.way * 60f, m.name.ToUpperInvariant(), Metres((at - from).magnitude), m.edge);
        }
        void CityMark(Action<double3, float, string, Color> mark)
        {
            var (m, b, far) = GreatCity();
            // Where the story leads its mark says so, and one is enough
            if (m == null || !m.own || ToPalace && m.id == Alphinos.City) return;
            bool seen = Vector3.Dot((Vector3)(float3)math.normalize(here - b.at), m.way) > b.radius / (float)math.length(here - b.at) * 0.96f;
            if (seen && far < 40000f) mark(MiddleOf(m, b), 0f, m.name, m.edge); else mark(b.at, b.radius, $"{b.world.name}  \u00b7  {m.name}", m.edge);
        }
    }
}
