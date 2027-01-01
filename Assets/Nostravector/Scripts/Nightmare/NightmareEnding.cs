using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// How Chapter IV ends, once Lord Zark is beaten, as in the browser game: on the good road he is taken in chains, on the neutral one Archamus fights him and he gets away, and on the bad
    /// one Orion Mascar is waiting. The films are written by Tools/Films/ending.py. What the user decided: on the good and the neutral road nobody dies, good or evil; on the bad one everybody
    /// dies who went up there with the wanderer, most of them on the way (Space/SpaceFallen.cs). Whoever is left dies in front of them by Orion's hand, and then the wanderer does. Then it is over, and the save is gone. Residents live.
    /// </summary>
    public partial class NightmareDirector
    {
        public const string EndingGood = "EndingGood", EndingNeutral = "EndingNeutral", EndingBad = "EndingBad";
        /// <summary>The good ending as a villain lives it: the leaders die in the dark, and the last of them gets up again (Space/Crown.cs).</summary>
        public const string EndingDark = "EndingDark", EndingRises = "EndingRises", PreviewCrown = Preview + ".Crown", Brawl_ = "@brawl";
        /// <summary>For a film that is only looked at: the words Archamus has for a villain.</summary>
        public const string PreviewEvil = Preview + ".Evil";
        public static string EndingOf(string road) => road == "good" ? EndingGood : road == "bad" ? EndingBad : EndingNeutral;
        bool Ending_ => showing is EndingGood or EndingNeutral or EndingBad or EndingDark or EndingRises;

        /// <summary>In the file: where the companions stand in a picture, where those lie who are dead by then, and the place of the pictures in which they die.</summary>
        const string Crew_ = "@crew", Dead_ = "@dead", Slain_ = "@slain";
        static readonly string[] Leaders_ = { "kiv", "zhar", "ulma", "timpur", "darius", "vishara", "am-grek", "arixal", "hak", "archamus" };
        /// <summary>That road only exists because three of these were killed and the fourth never came along (Fate.Road).</summary>
        static readonly string[] Never_ = { "james", "james-ti", "croxian", "malia", "nyrexia" };
        bool? evil_;
        string heir_;

        /// <summary>"evil" and "fair" for what is said to whom, and "erased" for what only happens to somebody who really plays.</summary>
        bool Ends_(string id)
        {
            if (evil_ == null)
            {
                evil_ = Morals.Of(save.standing?.at ?? 0f) == Alignment.Villain;
#if UNITY_EDITOR
                if (rehearsal) { evil_ = UnityEditor.SessionState.GetBool(PreviewEvil, false); UnityEditor.SessionState.EraseBool(PreviewEvil); }
#endif
            }
            if (heir_ == null)
            {
                heir_ = Nostravector.Crown.Of(save.look.species).key;
#if UNITY_EDITOR
                string shown = UnityEditor.SessionState.GetString(PreviewCrown, "");
                if (rehearsal && shown.Length > 0) heir_ = shown;
#endif
            }
            if (id.StartsWith("last.")) return id == "last." + heir_;
            if (id.StartsWith("prey.")) return id != "prey." + heir_;
            return id switch { "evil" => evil_.Value, "fair" => !evil_.Value, "erased" => !rehearsal && !Cutscenes.On, _ => true };
        }

        /// <summary>Everybody who travels with the wanderer: first those who are along, and then those who wait aboard.</summary>
        List<string> Company_()
        {
            var s = save.station;
            // To look at it, the people of whatever save there is do not matter: on that road nobody is left
            if (showing == EndingBad && (rehearsal || Cutscenes.On)) return new List<string>();
            var all = new List<string>();
            void Add(string id)
            {
                if (all.Contains(id) || Leaders_.Contains(id) || showing == EndingBad && Never_.Contains(id) || CompanionFile.Get(id) == null || s != null && (s.Ahead(id) || id == "orion" && showing == EndingBad)) return;
                all.Add(id);
            }
            if (save.party != null) foreach (var c in save.party) Add(c.id);
            if (s?.company != null) foreach (string id in s.company) Add(id);
            if (all.Count == 0 && (rehearsal || Cutscenes.On)) foreach (string id in new[] { "nico", "khazglar", "irie", "javek", "kizna", "tyrotaronus" }) Add(id);
            return all;
        }

        /// <summary>The film as it is for this wanderer: with their own companions in it, whoever they are.</summary>
        void Gathers_crew()
        {
            if (!Ending_) return;
            var crew = Company_();
            bool few = PhoneGraphics.Sparing, bad = showing == EndingBad;
            // Hardly anybody is left by then: they have died on the way up (Space/SpaceFallen.cs), and those of the last floor still lie where they fell
            bool shown = rehearsal || Cutscenes.On;
            var past = Fate.Doomed.SelectMany(f => f).SelectMany(d => d).ToList();
            var lie = bad ? Fate.Doomed[Fate.Doomed.Length - 1].SelectMany(d => d).Where(id => shown || save.station.fallen.Contains(id)).ToList() : new List<string>();
            var die = bad ? crew.Concat(Leaders_).Where(id => CompanionFile.Get(id) != null && !(shown ? past.Contains(id) : save.station.Ahead(id))).ToList() : new List<string>();
            var cast = file.cast.ToList();
            // With what they really fight with
            string held = save.belongings?.InHand;
            if (held != null && held.StartsWith("weapon.")) foreach (var role in cast) if (role.self) role.arms = held;
            foreach (string id in bad ? die.Concat(lie).ToList() : crew.Take(few ? 4 : 8).ToList()) cast.Add(new NightmareFile.Role { id = "c_" + id, companion = id, who = CompanionFile.Get(id).name.ToUpperInvariant() });
            file.cast = cast.ToArray();
            var shots = new List<NightmareFile.Shot>();
            foreach (var shot in file.shots)
            {
                if (shot.set == Brawl_) { if (crew.Count > 0) shots.Add(Brawls(crew, few)); continue; }
                if (shot.set == Slain_) { shots.AddRange(Slaughter(die, lie, few)); continue; }
                var places = new List<NightmareFile.Place>();
                foreach (var p in shot.place)
                {
                    if (p.id == Crew_)
                    {
                        bool aside = p.pose == "sides";
                        var who = bad ? die : crew;
                        for (int i = 0; i < Mathf.Min(who.Count, few ? 4 : bad ? 99 : 8); i++)
                        {
                            if (!bad) { places.Add(Stands_at("c_" + who[i], i, aside)); continue; }
                            var at = Spot_(i);
                            places.Add(new NightmareFile.Place { id = "c_" + who[i], x = at.x, z = at.y, yaw = 180f });
                        }
                        for (int i = 0; i < lie.Count; i++) places.Add(Lies_at("c_" + lie[i], die.Count + i));
                    }
                    else if (p.id == Dead_) { int i = 0; foreach (string id in die.Concat(lie)) places.Add(Lies_at("c_" + id, i++)); }
                    else places.Add(p);
                }
                shot.place = places.ToArray();
                shots.Add(shot);
            }
            file.shots = shots.ToArray();
            // Six ways it can end, and nobody stands by for the other five
            if (showing is EndingDark or EndingRises)
            {
                var seen = new HashSet<string>(shots.SelectMany(s => s.place.Select(p => p.id)).Concat(shots.SelectMany(s => s.lines.Select(l => l.who))));
                file.cast = file.cast.Where(r => r.self || seen.Contains(r.id)).ToArray();
            }
        }

        /// <summary>Darius Ancin's guards come through the doors, and whoever travels with the wanderer stands in their way. Nobody of them is hurt.</summary>
        NightmareFile.Shot Brawls(List<string> crew, bool few)
        {
            int n = Mathf.Min(crew.Count, few ? 2 : 4), many = few ? 2 : 4;
            var places = new List<NightmareFile.Place>();
            var acts = new List<NightmareFile.Act> { new NightmareFile.Act { at = 0.1f, act = "boom" }, new NightmareFile.Act { at = 0.05f, act = "heart", seconds = 1.2f } };
            for (int i = 0; i < many; i++)
            {
                float x = (i - (many - 1) * 0.5f) * 2.1f;
                places.Add(new NightmareFile.Place { id = "g" + i, x = x * 0.8f, z = 14.2f + 0.7f * (i % 2), yaw = 180f, toX = x, toZ = 9.9f, speed = 4.6f });
                string one = "c_" + crew[i % n];
                acts.Add(new NightmareFile.Act { at = 1.15f + 0.55f * i, act = "strike", who = one, whom = "g" + i });
            }
            for (int i = 0; i < Mathf.Min(crew.Count, few ? 4 : 8); i++)
            {
                float x = i < n ? (i - (many - 1) * 0.5f) * 2.1f + (n < many ? 1f : 0f) : (i % 2 == 0 ? -1f : 1f) * (4.2f + 0.6f * (i - n));
                places.Add(new NightmareFile.Place { id = "c_" + crew[i], x = x, z = i < n ? 8.5f : 7.6f, yaw = 0f });
            }
            return new NightmareFile.Shot { set = NightmareSets.ZarkThrone, from = new[] { 0.6f, 3.6f, 2.6f }, to = new[] { 0.3f, 2.9f, 4.0f }, at = new[] { 0f, 1.1f, 10f }, angle = 52f, seconds = 4.3f, place = places.ToArray(), acts = acts.ToArray() };
        }

        /// <summary>Behind the wanderer, who stands at z = 6; or along both sides of the hall.</summary>
        static NightmareFile.Place Stands_at(string id, int i, bool aside)
        {
            float s = i % 2 == 0 ? -1f : 1f;
            int k = i / 2;
            var at = aside ? new Vector2(s * (5.4f + 0.5f * (k % 2)), 7.2f - 1.7f * k) : new Vector2(s * (1.7f + 1.35f * (k % 3)), 7.3f + 1.2f * (k / 3) - 0.35f * (k % 3));
            float yaw = Mathf.Atan2(-at.x, (aside ? 2.5f : 0f) - at.y) * Mathf.Rad2Deg;
            return new NightmareFile.Place { id = id, x = at.x, z = at.y, yaw = yaw };
        }

        /// <summary>Where each of them is when it happens: round the wanderer, with room between them.</summary>
        static Vector2 Spot_(int i)
        {
            float s = i % 2 == 0 ? -1f : 1f;
            int k = i / 2, row = k / 3, col = k % 3;
            return new Vector2(s * (2.0f + 1.5f * col + 0.3f * (row % 2)), 7.6f - 2.3f * row - 0.5f * col);
        }
        static NightmareFile.Place Lies_at(string id, int i) { var at = Spot_(i); return new NightmareFile.Place { id = id, x = at.x, z = at.y, yaw = i * 67f % 360f, pose = "down" }; }

        /// <summary>One after the other, and the wanderer on one knee in the middle of it. Those of whom there are many go quickly; Hak Chompjak and Archamus are last.</summary>
        List<NightmareFile.Shot> Slaughter(List<string> die, List<string> lie, bool few)
        {
            var shots = new List<NightmareFile.Shot>();
            // Whoever is along, and the leaders, take longer than those who waited aboard and the three brothers
            int along = Mathf.Min(6, die.Count(id => !Leaders_.Contains(id)));
            for (int i = 0; i < die.Count; i++)
            {
                bool slow = i < along || Array.IndexOf(Leaders_, die[i]) >= 3, last = i == die.Count - 1, huge = die[i] is "tyrotaronus" or "archamus";
                int how = !slow ? 0 : die[i] == "archamus" ? 2 : huge ? 0 : i % 3;
                string victim = "c_" + die[i];
                var spot = Spot_(i);
                float side = spot.x < 0f ? -1f : 1f, tall = huge ? 2.4f : 1.6f;
                var shot = new NightmareFile.Shot { set = NightmareSets.ZarkThrone, angle = 44f };
                var places = new List<NightmareFile.Place> { new NightmareFile.Place { id = "you", z = 6f, yaw = 180f, pose = "kneel", hunch = 9f } };
                var acts = new List<NightmareFile.Act> { Does(0.05f, "heart", "", seconds: 1.3f) };
                // He always comes from the middle of the hall, and they are seen from the side of the throne
                Vector2 way = new Vector2(side * 1.15f, 0.75f).normalized, near = spot - way * (how == 1 ? 0.64f : how == 2 ? 0.95f : 1.35f);
                float his = Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg;
                var look = new Vector3(Mathf.Lerp(spot.x, near.x, 0.5f), tall * 0.74f, Mathf.Lerp(spot.y, near.y, 0.5f));
                var eye = look + new Vector3(i % 2 == 0 ? 1.9f : -1.5f, 0.18f + 0.35f * (i % 3), -(huge ? 3.9f : 2.9f));
                if (!few) for (int k = 0; k < lie.Count; k++) places.Add(Lies_at("c_" + lie[k], die.Count + k));
                // Those before them stay where they fell, and those after them stand, unless they are in the way
                for (int k = 0; k < die.Count; k++)
                {
                    if (k == i || few && Mathf.Abs(k - i) > 3) continue;
                    if (k < i) { places.Add(Lies_at("c_" + die[k], k)); continue; }
                    var at = Spot_(k);
                    Vector2 a = new Vector2(eye.x, eye.z), b = new Vector2(look.x, look.z);
                    if ((a + (b - a) * Mathf.Clamp01(Vector2.Dot(at - a, b - a) / (b - a).sqrMagnitude) - at).magnitude < 0.95f) continue;
                    places.Add(new NightmareFile.Place { id = "c_" + die[k], x = at.x, z = at.y, yaw = 180f });
                }
                places.Add(new NightmareFile.Place { id = victim, x = spot.x, z = spot.y, yaw = his + 180f, pose = how == 1 ? "held" : "" });
                places.Add(new NightmareFile.Place { id = "ori", x = near.x, z = near.y, yaw = his, pose = how == 1 ? "grip" : "", bare = how == 1, haste = how == 0 ? 1.3f : 0f });
                if (how == 1)
                {
                    // By the throat, and it is over
                    acts.Add(Does(0.85f, "snap", victim)); acts.Add(Does(1.15f, "pose", victim)); acts.Add(Does(1.15f, "pose", "ori")); acts.Add(Does(1.25f, "fall", victim));
                    shot.seconds = 2.5f;
                }
                else if (how == 2)
                {
                    acts.Add(Does(0.35f, "impale", "ori", victim)); acts.Add(Does(1.45f, "draw", "ori", victim));
                    shot.seconds = 2.7f;
                }
                else
                {
                    acts.Add(Does(0.2f, "strike", "ori", victim));
                    shot.seconds = slow ? 2.1f : 1.5f;
                }
                // The light goes out of Archamus
                if (last && die[i] == "archamus") { shot.light = victim; acts.Add(Does(1.5f, "boom", "")); shot.seconds += 1.6f; }
                shot.from = Of(eye); shot.to = Of(Vector3.Lerp(eye, look, 0.12f) - new Vector3(side * 0.15f, 0f, 0f)); shot.at = Of(look);
                shot.place = places.ToArray();
                shot.acts = acts.ToArray();
                shots.Add(shot);
            }
            return shots;
            static float[] Of(Vector3 v) => new[] { v.x, v.y, v.z };
            static NightmareFile.Act Does(float at, string act, string who, string whom = "", float seconds = 0f) => new NightmareFile.Act { at = at, act = act, who = who, whom = whom, seconds = seconds };
        }

        /// <summary>How dark it has become round the picture, for somebody who is being choked: 0 to 1, by "dims".</summary>
        float dims, dimsTo;

        /// <summary>"dims", to so many hundredths of darkness. False for anything else.</summary>
        bool Dims_(NightmareFile.Act act)
        {
            if (act.act == "night") { night = act.seconds > 0.5f; if (night) { Sound(warp, 0.4f); jolt = Mathf.Max(jolt, 0.3f); } return true; }
            if (act.act != "dims") return false;
            dimsTo = act.seconds;
            return true;
        }

        /// <summary>The lights have failed: only something red that goes on and off.</summary>
        bool night;
        float strobe;
        readonly Dictionary<Part, (Streak glow, Color of)> auras = new Dictionary<Part, (Streak, Color)>();

        void Dimming(float dt)
        {
            foreach (var p in parts.Values)
            {
                if (p.role.aura.Length == 0) continue;
                if (!auras.TryGetValue(p, out var a)) { ColorUtility.TryParseHtmlString(p.role.aura, out var c); auras[p] = a = (Streak.Begin(transform, c, Streak.Kind.Ball, "Around " + p.role.id), c); }
                if (!p.actor.gameObject.activeSelf || p.place == null) { a.glow.Hide(); continue; }
                float tall = p.actor.Body.Height * p.actor.transform.localScale.y, beat_ = 0.85f + 0.15f * Mathf.Sin(Time.time * 6f + p.seed);
                a.glow.Around(p.actor.ground + Vector3.up * (tall * 0.55f) - p.actor.transform.forward * 0.8f, tall * (p.role.shade ? 2.1f : 1.5f), (p.role.shade ? 1.1f : 0.34f) * beat_);
            }
            if (night && mood != null)
            {
                strobe = Mathf.MoveTowards(strobe, UnityEngine.Random.value < 0.06f ? 0f : 1f, dt * 9f);
                var red_ = new Color(1f, 0.07f, 0.05f);
                key.color = Color.Lerp(mood.key, red_, 0.9f); key.intensity = mood.power * (0.10f + 0.30f * strobe);
                rim.color = other.color = red_;
                fill.color = new Color(1f, 0.30f, 0.24f); fill.intensity *= (0.22f + 0.5f * strobe) * (0.8f + 0.2f * Calm);
                grade.saturation.Override(-28f); grade.contrast.Override(38f);
                edge.intensity.Override(Mathf.Min(1f, edge.intensity.value + 0.14f));
            }
            else if (showing == EndingDark && mood != null && magic == null) { key.color = mood.key; key.intensity = mood.power; rim.color = mood.rim; other.color = mood.other; }
            if (!night && Ending_) { grade.saturation.Override(file.faded); grade.contrast.Override(24f); }
            dims = Mathf.MoveTowards(dims, dimsTo, dt * 0.16f);
            if (dims <= 0f) return;
            edge.intensity.Override(Mathf.Min(1f, edge.intensity.value + 0.6f * dims));
            grade.postExposure.Override(0.35f - 2.6f * dims * dims);
            grade.saturation.Override(Mathf.Lerp(file.faded, -80f, dims));
        }

        /// <summary>Two words on a black screen and nothing else, as the user wants it, until somebody presses a key. The save is gone before they are read.</summary>
        IEnumerator Over()
        {
            if (!rehearsal && !Cutscenes.On) SaveSystem.Perish(save);
            voice.Stop();
            ui.Hush(); ui.Hint(false); ui.Chapter(false);
            Clear();
            Darken(true);
            heartRate = 0f; red = 0f; louder = 0f; camera_ = null;
            yield return Wait(1.4f);
            Sound(thud, 1f);
            ui.Card("", "GAME OVER", new Color(0.78f, 0.08f, 0.11f));
            next = skip = false;
            for (float t = 0f; t < 30f && !(t > 2f && (next || skip)); t += Time.unscaledDeltaTime) { if (t <= 2f) next = skip = false; yield return null; }
            ui.Chapter(false);
            skip = false;
            yield return Wait(1.1f);
            AudioDirector.Instance?.FadeMusic(1f, 2f);
            UnityEngine.SceneManagement.SceneManager.LoadScene(menuScene);
        }

        /// <summary>After it: the galaxy is open, or there is nobody left to whom it could be.</summary>
        bool Ended()
        {
            if (!Ending_) return false;
            if (showing == EndingBad) { StartCoroutine(Over()); return true; }
            if (rehearsal || Cutscenes.On) { Leave(); return true; }
            if (showing is EndingDark or EndingRises)
            {
                // It goes on up there: the last of them is waiting
                var heir = Nostravector.Crown.Of(save.look.species);
                save.station.crown = showing == EndingDark ? 1 : 2;
                foreach (var l in Nostravector.Crown.All) if (l != heir && !save.station.slain.Contains(l.id)) save.station.slain.Add(l.id);
                SaveSystem.Write(save);
                Leave();
                return true;
            }
            save.station.Ends(showing == EndingGood ? "good" : "neutral");
            save.chapter = Mathf.Max(5, save.chapter);
            SaveSystem.Write(save);
            Leave();
            return true;
        }
    }
}
