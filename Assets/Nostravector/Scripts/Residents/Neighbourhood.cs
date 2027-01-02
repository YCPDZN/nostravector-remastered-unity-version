using System;
using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The houses the residents build around the lantern. Each has a plot of its own, the door towards the middle and a sign that says
    /// whose it is and where they are. The buildings follow from ResidentLives; nothing of them is kept in the save.
    /// </summary>
    public class Neighbourhood
    {
        const float Nearest = 58f, Apart = 19f, Steepest = 1.9f;

        readonly Planet planet;
        readonly Settlement town;
        readonly ResidentLives lives;
        readonly IReadOnlyList<Resident> residents;
        readonly List<Vector2> plots = new List<Vector2>();
        readonly Dictionary<string, (Vector2 at, SiteView view)> houses = new Dictionary<string, (Vector2, SiteView)>();
        int ring, step, turn;

        public Neighbourhood(Planet planet, Settlement town, ResidentLives lives, IReadOnlyList<Resident> residents)
        {
            this.planet = planet; this.town = town; this.lives = lives; this.residents = residents;
            var now = DateTime.UtcNow;
            for (int i = 0; i < residents.Count && i < ResidentLives.MostHouses; i++)
            {
                var at = Plot(i);
                // The player may have built there already. Then they move further out.
                if (Occupied(at)) at = Plot(ResidentLives.MostHouses + i);
                var r = residents[i];
                // The first cell of the house lies half a cell to the side of its middle.
                Vector2 ahead = at.normalized, side = new Vector2(ahead.y, -ahead.x), corner = at - (ahead + side) * ResidentLives.Middle;
                var (latitude, longitude) = planet.HomePlace(corner.x, corner.y);
                var (_, high) = Ground(at);
                var site = new Site { id = "house." + r.id, owner = r.id, latitude = latitude, longitude = longitude, turn = Mathf.Atan2(at.x, at.y) * Mathf.Rad2Deg, height = high + 0.10f + at.sqrMagnitude / (2f * (float)Terra.Radius) };
                Fill(site, r, now);
                houses[r.id] = (at, town.Adopt(site));
            }
        }

        /// <summary>The plots lie in rings, the nearest first. Steep ground, James's tracks and the way to the hut stay free.</summary>
        Vector2 Plot(int index)
        {
            var tracks = JamesMeeting.Spot.normalized;
            while (plots.Count <= index)
            {
                float far = Nearest + ring * Apart;
                int around = Mathf.FloorToInt(Mathf.PI * 2f * far / Apart);
                if (step >= around) { ring++; step = 0; continue; }
                // Alternate sides, so the first few are not all in a row.
                float a = ((step % 2 == 0 ? step / 2 : -(step + 1) / 2) + (ring % 2) * 0.5f + 0.35f) * Mathf.PI * 2f / around;
                step++;
                var p = new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * far;
                if (Vector2.Dot(p, tracks) > 0f && Mathf.Abs(p.x * tracks.y - p.y * tracks.x) < 13f) continue;
                if (ring > 30) { plots.Add(p); continue; }          // a very steep neighbourhood: better a crooked house than none
                var (low, high) = Ground(p);
                if (high - low <= Steepest) plots.Add(p);
            }
            return plots[index];
        }

        /// <summary>The lowest and highest ground under a house and the path to its door.</summary>
        (float low, float high) Ground(Vector2 p)
        {
            Vector2 ahead = p.normalized, side = new Vector2(ahead.y, -ahead.x);
            float low = float.PositiveInfinity, high = float.NegativeInfinity;
            for (int x = -3; x <= 3; x++)
                for (int z = -2; z <= 2; z++)
                {
                    var q = p + side * (x * 2.4f) + ahead * (z * 1.9f);
                    float h = planet.HomeHeight(q.x, q.y);
                    low = Mathf.Min(low, h); high = Mathf.Max(high, h);
                }
            return (low, high);
        }

        bool Occupied(Vector2 at)
        {
            var (latitude, longitude) = planet.HomePlace(at.x, at.y);
            var d = Terra.Direction(latitude, longitude);
            foreach (var s in town.Works.sites) if (Planet.Between(d, Terra.Direction(s.latitude, s.longitude)) < 9.0) return true;
            return false;
        }

        // ------------------------------------------------------------ going on

        /// <summary>Whoever took over a resident's house, by name. Null while it is their own.</summary>
        public Func<Resident, string> Heir = _ => null;

        /// <summary>Whoever is a resident's tenant, by name. Null for nobody.</summary>
        public Func<Resident, string> Lodger = _ => null;

        /// <summary>What is on the sign beside somebody's door.</summary>
        public string Says(Resident r, DateTime utc)
        {
            if (Heir(r) is string heir) return heir + "\nRooms to let";
            var stop = lives.Now(r, utc);
            bool villain = r.alignment == Alignment.Villain, done = ResidentLives.Finished(r, utc);
            string status = lives.Helping(r) ? "Lending a hand elsewhere" : lives.Follows(r) ? "Out with the guild" : stop.kind switch
            {
                Stop.Kind.Going => "Gone to " + stop.landmark.name,
                Stop.Kind.There => "Gone to " + stop.landmark.name,
                Stop.Kind.Returning => "On my way home",
                Stop.Kind.Space => "In space, on " + stop.landmark.name,
                Stop.Kind.House when stop.landmark != null && stop.landmark != lives.Base => "Living with a friend",
                _ when !done => "Still building",
                Stop.Kind.House => villain ? "I am in. Go away" : lives.Mind(r).Is("shy") ? "Please knock softly" : "Come in, I\u2019m home",
                _ => villain ? "Touch nothing" : "I\u2019m at the lantern"
            };
            return Speech.Name(r.look.callsign) + (Lodger(r) is string lodger ? " & " + lodger : "") + "\n" + status;
        }

        /// <summary>True when something about the house has changed.</summary>
        bool Fill(Site site, Resident r, DateTime utc)
        {
            // Whoever moved away with the guild took the house along, and some have none.
            var pieces = lives.Moved(r) || lives.Homeless(r) ? new List<Placed>() : ResidentLives.House(r, utc);
            string says = Says(r, utc);
            var sign = pieces.Find(p => p.kind == "sign");
            if (sign != null) sign.text = says;
            if (site.pieces.Count == pieces.Count && site.pieces.Find(p => p.kind == "sign")?.text == sign?.text) return false;
            site.pieces = pieces;
            return true;
        }

        /// <summary>Looks after one house at a time. Call it a few times a second.</summary>
        public void Tick(DateTime utc)
        {
            if (houses.Count == 0) return;
            var r = residents[turn++ % houses.Count];
            var view = houses[r.id].view;
            if (!Fill(view.site, r, utc)) return;
            if (view.Drawn) town.Redraw(view); else view.Changed();
        }

        /// <summary>At once, for a house the player has just helped with.</summary>
        public void Refresh(Resident r, DateTime utc)
        {
            if (!houses.TryGetValue(r.id, out var h) || !Fill(h.view.site, r, utc)) return;
            if (h.view.Drawn) town.Redraw(h.view); else h.view.Changed();
        }

        /// <summary>Whose house stands within so many metres, counted from its middle. Null for nobody's.</summary>
        public Resident At(Vector3 p, float within)
        {
            Resident best = null;
            foreach (var r in residents)
            {
                if (!houses.TryGetValue(r.id, out var h) || lives.Moved(r)) continue;
                var gap = h.view.Scene(new Vector3(ResidentLives.Middle, 0f, ResidentLives.Middle)) - p;
                float far = new Vector2(gap.x, gap.z).magnitude;
                if (far < within && Mathf.Abs(gap.y) < 9f) { within = far; best = r; }
            }
            return best;
        }

        /// <summary>The middle of their plot, metres east and north of the lantern, built on or not. Null for nobody's.</summary>
        public Vector2? Ground(Resident r) => houses.TryGetValue(r.id, out var h) ? h.at : (Vector2?)null;

        /// <summary>In front of their door, metres east and north of the lantern. Null for nobody's.</summary>
        public Vector2? Porch(Resident r) => houses.TryGetValue(r.id, out var h) && h.view.site.pieces.Count > 0 ? h.at - h.at.normalized * 6.2f : (Vector2?)null;

        public (double latitude, double longitude)? Place(Resident r) => houses.TryGetValue(r.id, out var h) && h.view.site.pieces.Count > 0 ? (h.view.site.latitude, h.view.site.longitude) : ((double, double)?)null;
    }
}
