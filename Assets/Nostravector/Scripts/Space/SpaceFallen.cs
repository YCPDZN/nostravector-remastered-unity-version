using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The road to the bad ending, as the user wants it: whoever goes up the Bastion with the wanderer does not come down again. They die floor by floor, in the middle of the fight, and somebody
    /// shoots them out of the dark whom nobody sees. It is Orion Mascar, who only steps out of it at the end (Nightmare/NightmareEnding.cs). Two of them are different: Alexia Erisconos comes for
    /// her sister, and the young Thomas Hawthorne dies by the hand of what he became. Who dies where is the user's list. Hak Chompjak says nothing. Nobody dies like this on any other road.
    /// </summary>
    public partial class SpaceDirector
    {
        /// <summary>One of them for the length of their scene, and afterwards where they lie.</summary>
        class Lying_
        {
            public string id, name;
            public PrologueActor actor;
            public Vector3 at; public float yaw, pace, kneel, falls, sinks, hunch, pitch;
            /// <summary>How far down they are to go: 0.45 is on their knees, and 1 is the end of it.</summary>
            public float down;
            public bool dead;
            public Vector3 Chest => at + new Vector3(0f, actor.Body.Height * 0.68f, 0f);
        }
        readonly List<Lying_> lying_ = new List<Lying_>();
        Streak tracer_;
        float traced_;
        AudioClip rifle_;
        /// <summary>So that their faces can be seen in there.</summary>
        Light candle_;

        bool Dark_ => Tower && !Open_ && Fate.Road(save.station) == "bad";

        /// <summary>The next ones who are to die on this floor, and how much of his strength the one they fight has left then. Null when it is nobody's turn.</summary>
        (string[] who, float at)? Owed_here()
        {
            if (!Dark_ || cave.tower < 1 || party == null) return null;
            var all = Fate.Doomed[Mathf.Min(cave.tower, Fate.Doomed.Length - 1)];
            for (int i = 0; i < all.Length; i++)
            {
                var there = all[i].Where(id => party.Mate(id) != null).ToArray();
                if (there.Length > 0) return (there, 1f - (i + 1f) / (all.Length + 1f));
            }
            return null;
        }

        /// <summary>Nobody gets past that moment with one good blow.</summary>
        float Owes_(Pont k) => pair == null && Owed_here() is { } next ? k.most * next.at * 0.99f : 0f;

        /// <summary>Every frame of a fight with one of those who have a name.</summary>
        void Falls_due()
        {
            if (pont == null || pair != null || !pont.fights || scripted || vigour <= 0f || pont.up > 0.05f || !(pont.does is Pont.Does.Stalks or Pont.Does.Rests)) return;
            if (Owed_here() is { } next && pont.health <= pont.most * next.at) StartCoroutine(Falls_one(next.who));
        }

        /// <summary>In every frame: they fall, and then they lie there.</summary>
        void Lies_(float dt)
        {
            foreach (var l in lying_)
            {
                var a = l.actor;
                if (a == null) continue;
                if (l.sinks != l.down)
                {
                    l.sinks = Mathf.MoveTowards(l.sinks, l.down, dt / 0.85f);
                    if (l.sinks >= l.down && l.down > 0f) { Sound(thud, l.down >= 1f ? 0.8f : 0.4f, 0.7f); jolted = Mathf.Max(jolted, 0.2f); }
                }
                a.kneel = l.kneel; a.collapse = l.sinks; a.pace = l.sinks > 0f ? -1f : l.pace;
                a.hunch = l.sinks >= 1f ? 0f : l.hunch; a.headPitch = l.sinks >= 1f ? 0f : l.pitch;
                a.ground = l.at;
                a.yaw = l.yaw + (l.down >= 1f ? 70f * Mathf.SmoothStep(0f, 1f, l.sinks) : 0f);
                a.Pose(dt);
            }
            if (candle_ != null && candle_.enabled)
            {
                candle_.transform.position = view.transform.position + view.transform.up * 0.5f - view.transform.right * 0.6f;
                // As bright on them from far away as from close by
                if (lying_.Count > 0) { var gap = inside.TransformPoint(lying_[lying_.Count - 1].at + new Vector3(0f, 1f, 0f)) - candle_.transform.position; candle_.intensity = Mathf.Clamp(gap.sqrMagnitude * 1.05f, 2.4f, 16f); }
            }
            if (traced_ > 0f && (traced_ -= dt) <= 0f) tracer_?.Hide();
        }

        /// <summary>Out of the party and into the scene, with what they carry.</summary>
        Lying_ Steps_in(string id, Vector3 at, float yaw)
        {
            var file = CompanionFile.Get(id);
            string arms = party?.Mate(id)?.Weapon ?? file.arms;
            var l = new Lying_ { id = id, name = file.name.ToUpperInvariant(), at = cave.Inside(at, 0.4f), yaw = yaw, actor = PrologueActor.Cast(file.name, file.Look(catalog), catalog, inside) };
            l.actor.Body.WearCape(false);
            if (!string.IsNullOrEmpty(arms)) l.actor.Wield(arms);
            lying_.Add(l);
            return l;
        }

        /// <summary>From now on there is one fewer of them, and the save knows.</summary>
        void Gone_(string id)
        {
            party?.Falls(id);
            allies.RemoveAll(a => a.who.file.id == id);
            if (!save.station.fallen.Contains(id)) save.station.fallen.Add(id);
        }

        /// <summary>A rifle, a long way up in the dark behind them.</summary>
        void Fires_(Lying_ on, float down = 1f)
        {
            rifle_ ??= Sounds.Gunshot();
            tracer_ ??= Streak.Begin(inside, new Color(1f, 0.86f, 0.62f), Streak.Kind.Stripe, "Out of the dark");
            var from = Cavern.Centre + new Vector3(-7f, 12f, -15f);
            var to = on.Chest;
            tracer_.Between(inside.TransformPoint(to + (from - to) * 0.72f), inside.TransformPoint(to), 0.10f, 1.5f);
            traced_ = 0.10f;
            Sound(rifle_, 1f, 0.82f);
            bool machine = on.id is "charon" or "kizna" or "javek";
            impacts.Hit(to, (to - from).normalized, machine ? Impacts.Hot : Blood_, 1f);
            jolted = Mathf.Max(jolted, 0.5f);
            on.down = Mathf.Max(on.down, down);
            if (down >= 1f) { on.dead = true; on.actor.Body.Hush(); }
        }

        IEnumerator Falls_one(string[] who)
        {
            var here = cave;
            bool fights = pont != null;
            Quiets();
            Clears_air();
            if (fights) { pont.fights = false; Stills(); pont.actor.Calm(); pont.up = 0f; pont.pace = 0f; pont.Set(Pont.Does.Stalks); }
            for (float t = 0f; t < 0.3f; t += Time.deltaTime) { shade_ = t / 0.3f; Holds(Mathf.Min(Time.deltaTime, 0.05f)); yield return null; if (cave != here) yield break; }
            var middle = Cavern.Centre;
            feet = cave.Inside(middle + new Vector3(0f, 0f, -4.6f), 0.4f); facing = 0f;
            if (fights) { pont.at = middle + new Vector3(0f, 0f, 6.6f); pont.yaw = 180f; }
            regards = middle + new Vector3(0f, 0f, 6f);
            Musters_beside();
            StartCoroutine(Shade_off());
            folk.Skip(true);
            if (candle_ == null)
            {
                candle_ = new GameObject("On their faces").AddComponent<Light>();
                candle_.transform.SetParent(inside, false);
                candle_.type = LightType.Point; candle_.color = new Color(1f, 0.90f, 0.80f); candle_.range = 13f; candle_.intensity = 3f; candle_.shadows = LightShadows.None;
            }
            candle_.enabled = true;
            var v = middle + new Vector3(0f, 0f, 3.2f);
            yield return who[0] switch
            {
                "timpur" => Dies_row(v - new Vector3(0f, 0f, 4.2f), who), "nico" => Dies_nico(v), "kiv" or "zhar" or "ulma" or "arixal" => Dies_arixal(v, who), "charon" => Dies_charon(v), "vishara" => Dies_vishara(v), "pbc-gareth" or "josiah2" => Dies_josiah(v, who), "hak" => Dies_hak(v), "orion-thomas" => Dies_thomas(v), "tyrotaronus" => Dies_giant(v), _ => Dies_row(v, who)
            };
            if (cave != here) yield break;
            foreach (string id in who) Gone_(id);
            // Whoever was skipped lies there all the same
            foreach (string id in who) if (!lying_.Exists(l => l.id == id)) Steps_in(id, v + new Vector3(lying_.Count % 2 == 0 ? -1f : 1f, 0f, 0f), 0f);
            foreach (var l in lying_) if (who.Contains(l.id)) { l.down = 1f; l.dead = true; l.kneel = l.hunch = l.pitch = l.pace = 0f; }
            if (party != null) party.Staying = null;
            cavern.hush = 0f;
            if (candle_ != null) candle_.enabled = false;
            for (float t = 0f; t < 0.4f; t += Time.deltaTime) { shade_ = t / 0.4f; Holds(Mathf.Min(Time.deltaTime, 0.05f)); yield return null; if (cave != here) yield break; }
            Stirs();
            if (fights && pont != null)
            {
                pont.fights = true; pont.next = 1.6f; pont.Set(Pont.Does.Stalks);
                orbit = facing = Direction(Flat(pont.at) - Flat(feet)); tilt = 12f;
                vigour = Mathf.Min(MostVigour, vigour + MostVigour * 0.3f); unhurt = 0f;
            }
            StartCoroutine(Shade_off());
            string names = who.Length > 2 ? "ARIXAL AND HIS SONS" : string.Join(" AND ", who.Select(id => CompanionFile.Get(id).name.ToUpperInvariant()));
            ui.Notice(names, who.Length > 1 ? "ARE DEAD" : who[0] == "charon" ? "HAS STOPPED" : "IS DEAD", 4.5f, who[0] switch
            {
                "vishara" => "Alexia Erisconos is gone again. Nobody saw who let her in", "orion-thomas" => "He stood between you and what he would have become", "archamus" => "The light is gone. He saw who it was", "timpur" => "Somebody fired from the dark. It is not over",
                "charon" => save.station.fallen.Contains("kizna") || party?.Mate("kizna") == null ? "Somebody fired from the dark" : "Kizna does not say anything", _ => "Somebody fired from the dark. Nobody saw who"
            });
            Snapshot();
        }

#if UNITY_EDITOR || REHEARSAL
        /// <summary>For the Editor: that road, with everybody on it who could be. With a name it is their scene at once, and without one they fight up to it.</summary>
        void Dooms_(string who)
        {
            var s = save.station;
            s.chosenWell.Clear(); s.chosenBadly.Clear(); s.fallen.Clear();
            foreach (string id in new[] { Fate.James, Fate.Croxian, Fate.Malia }) s.chosenBadly.Add(id);
            s.outpost = 2; s.nyrexia = false; s.duelDead = ""; s.maliaTurned = false; s.orionGone = true;
            s.company.Clear();
            save.party.Clear();
            for (int n = 1; n < s.towerFloor; n++) s.fallen.AddRange(Fate.Doomed[n].SelectMany(d => d));
            for (int n = Mathf.Max(1, s.towerFloor); n < Fate.Doomed.Length; n++)
                foreach (string id in Fate.Doomed[n].SelectMany(d => d).Where(id => !Allied_.Contains(id) && !Sons_.Contains(id)))
                    if (CompanionFile.Get(id)?.imported == true) save.party.Add(new Comrade { id = id }); else s.company.Add(id);
        }

        IEnumerator Shows_fall(string who)
        {
            for (float t = 0f; t < 1.6f; t += Time.deltaTime) yield return null;
            var row = Fate.Doomed[cave.tower].First(d => d.Contains(who));
            yield return Falls_one(row.Where(id => party?.Mate(id) != null).ToArray());
        }
#endif

        /// <summary>So many seconds of it without a word.</summary>
        IEnumerator Sees_(float seconds, Action<float> film)
        {
            for (float t = 0f; t < seconds && !skipped_; t += Time.deltaTime)
            {
                if (cave == null) yield break;
                if (Skips_()) skipped_ = true;
                Holds(Mathf.Min(Time.deltaTime, 0.05f));
                film(t);
                yield return null;
            }
        }

        /// <summary>Somebody says something, and does not get to the end of it if "cut" is true.</summary>
        IEnumerator Says_(Lying_ who, Crypt.Line line, Action<float, float> film, bool cut = false)
        {
            if (skipped_ || cave == null) yield break;
            parley = true;
            bool fired = false;
            yield return Growls(line, (t, l) => { film(t, l); if (cut && !fired && t > l - 0.35f) { fired = true; Fires_(who); } }, who.name, who.actor);
            // Whoever hurries the words along still sees it
            if (cut && !fired && !skipped_) Fires_(who);
            folk.Hush();
        }

        /// <summary>Before them, a little from the side.</summary>
        Action<float, float> Front_(Lying_ l, float side, float far = 1.9f)
        {
            float eye = l.actor.Body.Height * 0.86f;
            return (t, _) => Shoots(l.at + Quaternion.Euler(0f, l.yaw, 0f) * new Vector3(side, eye - 0.1f, far - 0.04f * t), l.at + new Vector3(0f, eye - 0.03f, 0f), 36f);
        }
        /// <summary>From above and behind, for whoever goes down.</summary>
        Action<float> Down_(Lying_ l, float side) => t => Shoots(l.at + new Vector3(side * (2.3f + 0.1f * t), 1.5f + 0.35f * t, -1.9f), l.at + new Vector3(0f, 0.55f, 0.2f), 46f);
        /// <summary>Close, where they lie.</summary>
        Action<float, float> Low_(Lying_ l, float side) => (t, _) => { var head = inside.InverseTransformPoint(l.actor.Head.position); Shoots(head + new Vector3(side * 0.95f, 0.55f + 0.03f * t, -0.75f), head + new Vector3(0f, 0.05f, 0f), 38f); };

        void Strikes_(Lying_ l) { l.actor.Attack(); Sound(swing, 0.5f, 1f); if (pont != null) { pont.actor.guarding = true; } }

        // ------------------------------------------------------------ most of them

        /// <summary>They go for him, and say something while they do, and do not get to the end of it.</summary>
        IEnumerator Dies_row(Vector3 v, string[] who)
        {
            for (int i = 0; i < who.Length && !skipped_; i++)
            {
                float side = who.Length == 1 ? 1f : i == 0 ? 1f : -1f;
                var l = Steps_in(who[i], v + new Vector3(who.Length == 1 ? 0f : i == 0 ? -1.3f : 1.3f, 0f, 0.3f * i), 0f);
                if (party?.Mate(who[i]) is Companion mate) party.Staying = mate;
                var (before, after) = CaraxTower.Falls(who[i], save.station.fallen.Contains("charon"));
                Strikes_(l);
                yield return Sees_(0.9f, t => Shoots(l.at + new Vector3(side * 2.6f, 1.5f, -1.2f), l.at + new Vector3(0f, 1.35f, 0.8f), 48f));
                if (pont != null) pont.actor.guarding = false;
                yield return Says_(l, before, Front_(l, 0.55f * side), true);
                if (who[i] == "archamus") cavern.hush = 1f;
                yield return Sees_(after.text == null ? 2.3f : 1.5f, t => { if (who[i] == "archamus") l.actor.Body.Darken(Mathf.Clamp01(t / 1.8f) * 0.7f); Down_(l, side)(t); });
                if (after.text != null) yield return Says_(l, after, Low_(l, side));
                if (who[i] == "archamus") yield return Sees_(1.6f, t => Shoots(feet + new Vector3(0.9f, 1.7f, 1.9f), feet + new Vector3(0f, 1.5f, 0f), 38f));
            }
        }

        /// <summary>The floor of those who are sworn to him: it was over, and nobody had died. They are all back on their feet when it begins.</summary>
        IEnumerator Falls_sworn()
        {
            var here = cave;
            for (float t = 0f; t < 2.4f; t += Time.deltaTime) { yield return null; if (cave != here || leaving) yield break; }
            while (Owed_here() is { } next)
            {
                yield return Falls_one(next.who);
                if (cave != here) yield break;
                for (float t = 0f; t < 1.3f; t += Time.deltaTime) { yield return null; if (cave != here || leaving) yield break; }
            }
            Clears_(1200f);
            ui.Notice("THE STAIRS ARE OPEN", "SOMEBODY IS UP THERE", 5f, "Whoever fired is gone. Lord Zark is at the top");
        }

        /// <summary>Lady Luck.</summary>
        IEnumerator Dies_nico(Vector3 v)
        {
            var l = Steps_in("nico", feet + new Vector3(0.6f, 0f, 2.6f), 190f);
            party.Staying = party.Mate("nico");
            // She turns her back to them, and looks for whoever it was
            yield return Says_(l, CaraxTower.NicoDies[0], (t, n) => { if (t > 0.5f) { l.yaw = Mathf.MoveTowardsAngle(l.yaw, t < n * 0.6f ? 20f : 190f, 300f * Time.deltaTime); } Front_(l, 0.45f)(t, n); }, true);
            yield return Sees_(1.7f, Down_(l, 1f));
            for (int i = 1; i < CaraxTower.NicoDies.Length; i++) yield return Says_(l, CaraxTower.NicoDies[i], Low_(l, i == 1 ? 1f : -1f));
            l.actor.Body.Hush();
            yield return Sees_(2.2f, t => Shoots(l.at + new Vector3(0f, 2.4f + 0.5f * t, -2.2f), l.at, 46f));
        }

        /// <summary>The emperor says nothing. He has seen where it comes from, and steps into it.</summary>
        IEnumerator Dies_hak(Vector3 v)
        {
            var l = Steps_in("hak", v, 0f);
            party.Staying = party.Mate("hak");
            for (int i = 0; i < 2; i++) { Strikes_(l); yield return Sees_(0.75f, t => Shoots(l.at + new Vector3(2.5f, 1.4f, -1f), l.at + new Vector3(0f, 1.35f, 0.9f), 46f)); }
            if (pont != null) pont.actor.guarding = false;
            // He turns round, and looks up
            yield return Sees_(1.5f, t => { l.yaw = Mathf.MoveTowardsAngle(l.yaw, 190f, 300f * Time.deltaTime); l.pitch = -14f * Mathf.Clamp01(t * 1.6f); Front_(l, 0.5f)(t, 0f); });
            if (!skipped_) Fires_(l, 0.45f);
            yield return Sees_(1.1f, t => Front_(l, 0.5f, 2.3f)(t, 0f));
            if (!skipped_) Fires_(l);
            yield return Sees_(2.6f, Down_(l, -1f));
        }

        /// <summary>Lord Zark's son, who never took a side. One shot is not enough for him.</summary>
        IEnumerator Dies_giant(Vector3 v)
        {
            var l = Steps_in("tyrotaronus", v, 0f);
            party.Staying = party.Mate("tyrotaronus");
            yield return Says_(l, CaraxTower.GiantDies[0], (t, _) => Shoots(l.at + new Vector3(0.9f, 1.5f, 2.7f - 0.05f * t), l.at + new Vector3(0f, 2.15f, 0f), 42f));
            Strikes_(l);
            yield return Sees_(0.8f, t => Shoots(l.at + new Vector3(3.6f, 1.3f, -1.6f), l.at + new Vector3(0f, 1.7f, 1f), 52f));
            for (int i = 0; i < 3 && !skipped_; i++) { Fires_(l, i == 0 ? 0f : i == 1 ? 0.45f : 1f); l.hunch = 10f * (i + 1); yield return Sees_(0.7f, t => Shoots(l.at + new Vector3(-3.2f, 1.2f + 0.1f * t, -1.9f), l.at + new Vector3(0f, 1.3f, 0.2f), 52f)); }
            yield return Sees_(1.1f, t => Shoots(l.at + new Vector3(-3.0f, 1.9f + 0.3f * t, -2.2f), l.at + new Vector3(0f, 0.6f, 0f), 50f));
            yield return Says_(l, CaraxTower.GiantDies[1], Low_(l, -1f));
        }

        /// <summary>Gareth Williams in front of his grandson, and then there is nobody in front of him.</summary>
        IEnumerator Dies_josiah(Vector3 v, string[] who)
        {
            if (who.Length == 1) { yield return Dies_row(v, who); yield break; }
            Lying_ old = Steps_in("pbc-gareth", v + new Vector3(1.9f, 0f, -0.4f), 0f), boy = Steps_in("josiah2", v + new Vector3(-0.3f, 0f, -0.3f), 0f);
            party.Staying = party.Mate("josiah2");
            if (party.Mate("pbc-gareth") is Companion g) g.who.Put(cave.Inside(feet + new Vector3(-7f, 0f, -6f), 0.4f), 0f);
            Strikes_(boy);
            yield return Sees_(1.0f, t => Shoots(boy.at + new Vector3(-2.6f, 1.5f, -1.4f), boy.at + new Vector3(0.6f, 1.3f, 0.6f), 50f));
            // He runs in between
            Vector3 from = old.at, to = boy.at + new Vector3(0.1f, 0f, -1.0f);
            yield return Says_(old, CaraxTower.GarethDies, (t, l) =>
            {
                float k = Mathf.Clamp01(t / 1.0f);
                old.at = Vector3.Lerp(from, to, k); old.pace = k < 1f ? 2.4f : 0f; old.yaw = Mathf.MoveTowardsAngle(old.yaw, 190f, 320f * Time.deltaTime);
                Shoots(old.at + new Vector3(0.7f, 1.5f, -2.1f + 0.05f * t), old.at + new Vector3(-0.1f, 1.5f, 0f), 42f);
            }, true);
            old.pace = 0f;
            yield return Sees_(1.3f, t => { boy.yaw = Mathf.MoveTowardsAngle(boy.yaw, 180f, 260f * Time.deltaTime); Down_(old, 1f)(t); });
            boy.kneel = 1f; boy.pitch = 22f;
            yield return Says_(boy, CaraxTower.JosiahDies[0], (t, _) => Shoots(boy.at + new Vector3(0.8f, 1.1f, -1.9f + 0.03f * t), boy.at + new Vector3(0f, 1.05f, 0f), 38f));
            boy.kneel = 0f; boy.pitch = -12f;
            yield return Says_(boy, CaraxTower.JosiahDies[1], Front_(boy, -0.5f), true);
            yield return Sees_(2.4f, t => Shoots(boy.at + new Vector3(0.3f, 2.3f + 0.5f * t, -2.9f), boy.at + new Vector3(0f, 0.2f, -0.5f), 48f));
        }

        /// <summary>Arixal Chompjak and his three sons. Nobody says a word.</summary>
        IEnumerator Dies_arixal(Vector3 v, string[] who)
        {
            var sons = new List<Lying_>();
            foreach (string id in who) if (id != "arixal") { int k = sons.Count; sons.Add(Steps_in(id, v + new Vector3(k == 0 ? -1.9f : k == 1 ? 1.9f : 0f, 0f, k == 2 ? 1.3f : 0.5f), 0f)); }
            var old = who.Contains("arixal") ? Steps_in("arixal", v + new Vector3(0.5f, 0f, -2.1f), 0f) : null;
            foreach (string id in who) if (party.Mate(id) is Companion c) c.who.Put(cave.Inside(feet + new Vector3(-8f, 0f, -7f), 0.4f), 0f);
            foreach (var l in sons) Strikes_(l);
            yield return Sees_(1.1f, t => Shoots(v + new Vector3(-3.6f, 1.5f, -2.9f), v + new Vector3(0f, 1.3f, 1.2f), 52f));
            if (pont != null) pont.actor.guarding = false;
            for (int i = 0; i < sons.Count && !skipped_; i++)
            {
                var l = sons[i];
                Fires_(l);
                float side = i == 0 ? -1f : 1f;
                yield return Sees_(i == sons.Count - 1 ? 1.5f : 0.85f, t => Shoots(l.at + new Vector3(1.2f * side, 1.5f, 2.3f), l.at + new Vector3(0f, 0.95f, 0f), 46f));
            }
            cavern.hush = 1f;
            if (old == null) yield break;
            if (sons.Count > 0)
            {
                // He puts his sword down, and goes to the youngest
                old.actor.Wield(null);
                var last = sons[sons.Count - 1];
                Vector3 from = old.at, to = last.at + new Vector3(0.35f, 0f, -0.95f);
                yield return Sees_(1.9f, t => { float k = Mathf.Clamp01(t / 1.8f); old.at = Vector3.Lerp(from, to, k); old.pace = k < 1f ? 1.5f : 0f; old.yaw = Direction(Flat(last.at) - Flat(from)); Shoots(last.at + new Vector3(-1.5f, 1.2f, 2.2f), old.at + new Vector3(0f, 1.35f, 0f), 42f); });
                old.at = to; old.pace = 0f; old.yaw = Direction(Flat(last.at) - Flat(to));
                yield return Sees_(3.0f, t => { old.kneel = Mathf.Clamp01(t / 0.7f); old.pitch = 26f * old.kneel; Shoots(old.at + new Vector3(-0.9f, 1.15f, 1.9f - 0.05f * t), old.at + new Vector3(0f, 1.0f, 0f), 38f); });
            }
            // And looks up
            yield return Sees_(1.6f, t => { old.pitch = Mathf.Lerp(26f, -16f, Mathf.Clamp01(t / 0.9f)); old.yaw = Mathf.MoveTowardsAngle(old.yaw, 200f, 260f * Time.deltaTime); Shoots(old.at + new Vector3(-0.5f, 1.2f, -1.9f), old.at + new Vector3(0f, 1.1f, 0f), 36f); });
            if (!skipped_) { old.kneel = 0f; old.sinks = 0.45f; Fires_(old); }
            yield return Sees_(3.4f, t => Shoots(v + new Vector3(0.2f, 3.0f + 0.7f * t, -3.1f - 0.2f * t), v + new Vector3(0f, 0.2f, 0.6f), 50f));
        }

        // ------------------------------------------------------------ Charon, and Kizna has to watch

        IEnumerator Dies_charon(Vector3 v)
        {
            var he = Steps_in("charon", v, 0f);
            bool seen = party.Mate("kizna") != null;
            var she = seen ? Steps_in("kizna", v + new Vector3(3.0f, 0f, -2.6f), -20f) : null;
            if (party.Mate("charon") is Companion c) c.who.Put(cave.Inside(feet + new Vector3(-8f, 0f, -7f), 0.4f), 0f);
            party.Staying = party.Mate(seen ? "kizna" : "charon");
            Strikes_(he);
            yield return Sees_(1.3f, t => Shoots(he.at + new Vector3(-2.9f, 1.3f, -1.5f), he.at + new Vector3(0.3f, 1.4f, 0.8f), 50f));
            if (pont != null) pont.actor.guarding = false;
            for (int i = 0; i < 3 && !skipped_; i++)
            {
                Fires_(he, i == 2 ? 0.45f : 0f);
                he.hunch = 9f * (i + 1);
                yield return Sees_(i == 2 ? 1.2f : 0.55f, t => Shoots(he.at + new Vector3(0.9f, 1.5f, 2.4f), he.at + new Vector3(0f, 1.25f, 0f), 42f));
            }
            cavern.hush = 1f;
            if (!seen)
            {
                yield return Says_(he, CaraxTower.CharonDies[1].line, (t, _) => Shoots(he.at + new Vector3(0.6f, 1.2f, 1.7f), he.at + new Vector3(0f, 1.2f, 0f), 36f));
                he.down = 1f; he.dead = true;
                yield return Sees_(2.4f, Down_(he, 1f));
                yield break;
            }
            // She runs to him, and there is nobody else in the hall
            Vector3 from = she.at, to = he.at + new Vector3(0.62f, 0f, 0.42f);
            float over = Direction(Flat(he.at) - Flat(to));
            yield return Says_(she, CaraxTower.CharonDies[0].line, (t, l) =>
            {
                float k = Mathf.Clamp01(t / 0.95f);
                var was = she.at;
                she.at = Vector3.Lerp(from, to, k);
                she.pace = k < 1f ? 4.2f : 0f;
                she.yaw = k < 0.85f ? Direction(Flat(to) - Flat(from)) : Mathf.MoveTowardsAngle(she.yaw, over, 420f * Time.deltaTime);
                she.kneel = Mathf.Clamp01((t - 1.0f) / 0.5f); she.pitch = 16f * she.kneel;
                if (k < 1f) Shoots(he.at + new Vector3(-1.6f, 1.1f, -1.9f), Vector3.Lerp(she.at, he.at, 0.4f) + new Vector3(0f, 1.2f, 0f), 50f); else Of_her(t);
            });
            she.at = to; she.pace = 0f; she.yaw = over; she.kneel = 1f; she.pitch = 16f;
            for (int i = 1; i < CaraxTower.CharonDies.Length && !skipped_; i++)
            {
                var (his, line) = CaraxTower.CharonDies[i];
                if (i == CaraxTower.CharonDies.Length - 1)
                {
                    // In the middle of it there is nothing left that could answer
                    he.down = 1f; he.dead = true;
                    yield return Sees_(1.5f, t => { he.actor.Body.Darken(Mathf.Clamp01(t) * 0.65f); Of_her(t); });
                }
                if (his) yield return Says_(he, line, (t, _) => { he.pitch = 10f + 2.2f * t; Shoots(he.at + new Vector3(-0.75f, 1.22f, 1.5f - 0.03f * t), he.at + new Vector3(0f, 1.2f, 0f), 34f); });
                else yield return Says_(she, line, (t, _) => Of_her(t));
            }
            // Nobody says anything, and it goes on for too long
            she.pitch = 30f; she.hunch = 14f;
            yield return Sees_(5.2f, t => Shoots(he.at + new Vector3(-0.5f - 0.12f * t, 1.7f + 0.75f * t, -2.3f - 0.2f * t), he.at + new Vector3(0.2f, 0.45f, 0.2f), 46f));
            if (she.actor != null) { lying_.Remove(she); Destroy(she.actor.gameObject); }

            void Of_her(float t) => Shoots(she.at + Quaternion.Euler(0f, over, 0f) * new Vector3(-0.62f, 1.02f, 1.25f - 0.02f * t), she.at + new Vector3(0f, 1.16f, 0f), 36f);
        }

        // ------------------------------------------------------------ Vishara, and her sister

        IEnumerator Dies_vishara(Vector3 v)
        {
            var she = Steps_in("vishara", v, 0f);
            party.Staying = party.Mate("vishara");
            Strikes_(she);
            yield return Says_(she, CaraxTower.VisharaDies[0].line, (t, l) => { if (t < 0.9f) Shoots(she.at + new Vector3(2.5f, 1.4f, -1.2f), she.at + new Vector3(0f, 1.35f, 0.8f), 48f); else Front_(she, 0.5f)(t, l); });
            if (pont != null) pont.actor.guarding = false;
            // She is simply there, out of the smoke behind her
            var other = new Lying_ { id = "alexia", name = "ALEXIA ERISCONOS", at = she.at + new Vector3(0.12f, 0f, -0.95f), yaw = -4f, actor = PrologueActor.Cast("Alexia Erisconos", Of_(Species.Erisian, "Alexia"), catalog, inside) };
            other.actor.Wield("weapon.spear.eris");
            lying_.Add(other);
            Sound(warp, 0.8f, 0.5f);
            impacts.Hit(other.Chest, Vector3.up, Void_, 1f);
            yield return Sees_(1.1f, t => Shoots(she.at + new Vector3(-0.85f, 1.6f, 1.9f), she.at + new Vector3(0.1f, 1.55f, -0.4f), 40f));
            if (!skipped_)
            {
                other.actor.Attack(); Sound(swing, 0.9f, 0.8f); Sound(smash, 0.6f, 1.1f);
                impacts.Hit(she.Chest, Vector3.forward, Blood_, 1f);
                jolted = 0.6f; she.hunch = 16f; she.pitch = -12f;
                cavern.hush = 1f;
            }
            yield return Sees_(1.4f, t => Shoots(she.at + new Vector3(1.7f, 1.35f, 1.5f), she.at + new Vector3(0f, 1.4f, -0.3f), 42f));
            for (int i = 1; i < CaraxTower.VisharaDies.Length && !skipped_; i++)
            {
                var (hers, line) = CaraxTower.VisharaDies[i];
                bool last = i == CaraxTower.VisharaDies.Length - 1;
                if (i == 2) she.down = 0.45f;
                if (last)
                {
                    she.down = 1f; she.dead = true;
                    yield return Sees_(1.8f, t => Down_(she, 1f)(t));
                }
                if (hers) yield return Says_(she, line, (t, _) => Shoots(she.at + new Vector3(-0.7f, 1.15f, 1.5f - 0.03f * t), she.at + new Vector3(0f, 1.18f, 0f), 35f));
                else yield return Says_(other, line, (t, _) => { other.pitch = last ? 20f : 10f; Shoots(other.at + new Vector3(-0.65f, 1.5f, 1.55f - 0.03f * t), other.at + new Vector3(0f, 1.6f, 0f), 35f); });
            }
            Sound(warp, 0.7f, 0.6f);
            impacts.Hit(other.Chest, Vector3.up, Void_, 1f);
            lying_.Remove(other); Destroy(other.actor.gameObject);
            yield return Sees_(1.8f, Down_(she, -1f));
        }

        // ------------------------------------------------------------ Thomas Hawthorne, and Thomas Hawthorne

        IEnumerator Dies_thomas(Vector3 v)
        {
            var l = Steps_in("orion-thomas", v + new Vector3(3.4f, 0f, -2.4f), -60f);
            party.Staying = party.Mate("orion-thomas");
            // The other one comes for the wanderer, and is stopped
            feet = cave.Inside(v + new Vector3(0f, 0f, -2.3f), 0.4f);
            if (pont != null) { pont.at = v + new Vector3(0f, 0f, 2.6f); pont.actor.Attack(1.3f); }
            Vector3 from = l.at, to = v + new Vector3(0f, 0f, 0.4f);
            yield return Sees_(1.3f, t =>
            {
                float k = Mathf.Clamp01((t - 0.15f) / 0.75f);
                l.at = Vector3.Lerp(from, to, k); l.pace = k > 0f && k < 1f ? 5f : 0f; l.yaw = Mathf.MoveTowardsAngle(l.yaw, k < 0.8f ? -50f : 0f, 420f * Time.deltaTime);
                l.actor.guarding = k >= 0.9f;
                Shoots(v + new Vector3(-3.4f, 1.3f, -1.4f), v + new Vector3(0.2f, 1.35f, 0.6f), 54f);
            });
            l.at = to; l.pace = 0f; l.yaw = 0f;
            if (!skipped_) { Sound(smash, 0.8f, 1.5f); impacts.Hit(l.Chest + new Vector3(0f, 0.2f, 0.7f), Vector3.back, Impacts.Hot, 1f); jolted = 0.5f; }
            var him = pont;
            yield return Says_(l, CaraxTower.ThomasDies[0], (t, n) => { if (t < n * 0.55f || him == null) Front_(l, 0.6f)(t, n); else Shoots(l.at + new Vector3(0.65f, 1.75f, -1.3f), him.at + new Vector3(0f, 1.7f, 0f), 36f); });
            yield return Says_(l, CaraxTower.ThomasDies[1], (t, n) => { l.yaw = Mathf.MoveTowardsAngle(l.yaw, 160f, 220f * Time.deltaTime); Front_(l, -0.5f)(t, n); });
            l.yaw = 0f; l.actor.guarding = false;
            // Both of them at once
            if (!skipped_)
            {
                l.at = v + new Vector3(0f, 0f, 1.35f);
                l.actor.Attack(); him?.actor.Attack(0.1f);
                Sound(swing, 0.9f, 0.9f);
                yield return Sees_(0.45f, t => Shoots(v + new Vector3(3.1f, 1.3f, 1.2f), v + new Vector3(0f, 1.4f, 2.0f), 46f));
                Sound(smash, 0.9f, 0.8f); Sound(thud, 1f, 0.6f);
                impacts.Hit(l.Chest, Vector3.back, Blood_, 1f);
                if (him != null) { impacts.Hit(him.Chest, Vector3.forward, Blood_, 1f); him.actor.Flinch(0f, 1f); }
                jolted = 0.8f; l.hunch = 17f; l.down = 0.45f;
                cavern.hush = 1f;
            }
            // It cost the other one as well
            if (him != null) him.health = Mathf.Max(him.most * 0.08f, him.health - him.most * 0.12f);
            yield return Sees_(1.2f, t => Shoots(v + new Vector3(2.7f, 1.1f, 0.6f), l.at + new Vector3(0f, 1.0f, 0.3f), 44f));
            yield return Says_(l, CaraxTower.ThomasDies[2], (t, _) => Shoots(l.at + new Vector3(0.65f, 1.05f, -1.5f + 0.03f * t), l.at + new Vector3(0f, 1.1f, 0f), 36f));
            l.down = 1f; l.dead = true;
            yield return Sees_(2.4f, Down_(l, 1f));
        }
    }
}
