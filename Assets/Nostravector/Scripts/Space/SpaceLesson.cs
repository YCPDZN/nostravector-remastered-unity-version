using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Chapter IV, aboard, after Lord Zark's nightmare: Orion Mascar takes the carapace rifle out of their hands and shows them how he uses one. From then on they
    /// have his moves (Characters/Drill.cs). It takes an Orion who is still on their side: whoever killed his son never learns it. The words are new, and recorded.
    /// </summary>
    public partial class SpaceDirector
    {
        /// <summary>One line of his: the number of the recording, what he does before it or meanwhile, and how it is seen.</summary>
        public class Hint_
        {
            public string text, shows;
            public int number;
            public bool wide, nico;
            /// <summary>Seconds into the line at which he does it, so that it falls on the right words.</summary>
            public float at;
            public string Recording => "Mascar/Lesson_" + number;
        }

        public static readonly Hint_[] Lesson_ =
        {
            new Hint_ { number = 1, text = "You look like you\u2019ve seen the devil. Come here. This always helped me." },
            new Hint_ { number = 2, text = "That\u2019s a fine rifle. And you\u2019ve been using it like a broom. Give it here.", shows = "takes", at = 4.35f },
            new Hint_ { number = 3, text = "Two shots to make them flinch. Then four more, while they\u2019re still flinching.", shows = "burst", at = 1.45f, wide = true },
            new Hint_ { number = 4, text = "Nobody tells Nico about that wall.", nico = true },
            new Hint_ { number = 5, text = "Someone gets too close? The other end works just as well.", shows = "butt", at = 2.25f, wide = true },
            new Hint_ { number = 6, text = "In a hurry? Don\u2019t go around them. Go through them. Shoulder first.", shows = "charge", at = 2.5f, wide = true },
            new Hint_ { number = 7, text = "And when they think they\u2019ve got room, you take it away from them.", shows = "leap", at = 2.1f, wide = true },
            new Hint_ { number = 8, text = "Ha! Fifty-eight years old. My knees are going to hate me for that." },
            new Hint_ { number = 12, text = "This one\u2019s my favourite. Cross your arms, let it hum, and nobody goes anywhere.", shows = "arms", at = 2.9f, wide = true },
            new Hint_ { number = 9, text = "It throws grenades, too. Not in here, obviously." },
            new Hint_ { number = 10, text = "I taught Croxian all of this, you know. He still drops his shoulder too early." },
            new Hint_ { number = 11, text = "Here. It\u2019s yours again. Bring it back in one piece. And yourself.", shows = "gives", at = 0.9f }
        };

        class Lesson
        {
            public Player_ orion, me;
            public Vector3 middle, along, across, home;
            public bool wide, wasWide, begun;
            /// <summary>He is in the middle of a line, and has turned to where he will do it.</summary>
            public bool says, turned;
            public float since, drill;
        }
        Lesson lesson;

        /// <summary>They have the rifle and have slept badly, and he is aboard and on their side.</summary>
        bool ToLesson => Awake4 && save.station.shellBreaker && save.station.jewelRetaken && !save.station.orionTaught && save.station.zarkDream && save.growth.told.Contains("zark.dream")
            && save.station.CroxianSpared && save.belongings.Count(Arms.ShellBreaker) > 0 && decks != null && !sealed_ && hands_.Exists(h => h.id == "orion");
        bool learning_;

        IEnumerator Learns_(float after)
        {
            if (learning_ || !ToLesson) yield break;
            learning_ = true;
            yield return Quiet_(after);
            while (ToLesson && (doing != Doing.Walks || dozes || scripted || airborne || attends || quarrel != null || dreaming_)) yield return null;
            learning_ = false;
            if (!ToLesson || leaving) yield break;
            var (at, look) = (feet, facing);
            int was = deck;
            Attends(true);
            for (float b = black; b < 1f; b = Mathf.MoveTowards(b, 1f, Time.deltaTime / 0.8f)) { shade_ = b; yield return null; }
            shade_ = 1f;
            var l = Stands_up_for_it();
            yield return null;
            StartCoroutine(Shades(0f, 1.0f));
            for (float t = 0f; t < 0.9f && !Skipped_(); t += Time.deltaTime) yield return null;
            bool nico = Fled("nico") != null || save.station.company.Contains("nico");
            foreach (var h in Lesson_)
            {
                if (skipped_) break;
                if (h.nico && !nico) continue;
                l.wide = h.wide;
                Coroutine shows = h.shows != null ? StartCoroutine(Shows_how(l, h.shows, h.at)) : null;
                l.says = true;
                yield return Speaks_(l.orion.name, l.orion.actor, h.text, h.Recording);
                l.says = false;
                // A move that has begun is seen to its end
                for (float t = 0f; t < 4f && l.drill > 0f && !Skipped_(); t += Time.deltaTime) yield return null;
                if (shows != null && skipped_) StopCoroutine(shows);
            }
            folk.Hush();
            yield return Shades(1f, skipped_ ? 0.35f : 1f);
            lesson = null;
            view.nearClipPlane = 0.25f;
            Destroy(l.orion.actor.gameObject);
            walker.Body.gameObject.SetActive(true);
            walker.headYaw = walker.headPitch = walker.hunch = 0f;
            Attends(false);
            save.station.orionTaught = true;
            if (!save.growth.told.Contains("orion.arms")) save.growth.told.Add("orion.arms");
            Musters();
            Onto_(was, "lift");
            feet = decks.Inside(was, at, 0.4f);
            facing = orbit = look;
            Snapshot();
            yield return Shades(0f, 1f);
            shade_ = null; black = 0f;
            Sound(thud, 0.8f, 0.6f);
            ui.Notice("THE CARAPACE RIFLE", "THE MASCAR WAY", 11f, Mobile.On
                ? "Three quick shots: burst  \u00b7  Hold: leap  \u00b7  Sprint and shoot: charge  \u00b7  Up close: the butt  \u00b7  Guard and shoot: grenade  \u00b7  Guard and use: cross your arms"
                : "Three quick clicks: burst  \u00b7  Hold: leap  \u00b7  Sprint and click: charge  \u00b7  Up close: the butt  \u00b7  R: grenade  \u00b7  Z: cross your arms");
        }

        /// <summary>The two of them on the deck with the most room, and nobody else.</summary>
        Lesson Stands_up_for_it()
        {
            Unmeet();
            hands_.Clear();
            if (party != null) foreach (var c in party.Imported) c.elsewhere = true;
            var (to, middle, longways) = Arena(decks);
            if (rooms != null) Destroy(rooms.gameObject);
            deck = space.aboard = to;
            rooms = DecksView.Begin(inside, decks, to, outdoors);
            Lit_();
            Lands();
            if (impacts == null) impacts = Impacts.Begin();
            var l = new Lesson { middle = middle, along = longways ? Vector3.forward : Vector3.right, across = longways ? Vector3.right : Vector3.back };
            // Filmed from where there is more room, and he goes the way where there is more of it
            var high = new Vector3(0f, 1.4f, 0f);
            float Free(Vector3 way, float far) => decks.Sees(deck, middle + high, middle + high + way * far);
            if (Free(l.across, 3.6f) < Free(-l.across, 3.6f)) l.across = -l.across;
            if (Free(l.along, 6f) < Free(-l.along, 6f)) l.along = -l.along;
            Player_ Puts_(string id, PrologueActor body, Vector3 where, Vector3 at_)
            {
                var p = new Player_ { id = id, name = id == "me" ? "" : CompanionFile.Get(id).name.ToUpperInvariant(), actor = body, at = decks.Inside(deck, where, 0.34f) };
                p.yaw = Direction(Flat(at_ - p.at));
                body.pace = body.walk = 0f;
                body.ground = p.at; body.yaw = p.yaw; body.Calm(); body.Pose(0f);
                return p;
            }
            var his = CompanionFile.Get("orion");
            Vector3 stands = middle - l.along * 1.9f, mine = middle - l.along * 0.9f - l.across * 1.35f;
            var body_ = PrologueActor.Cast(his.name, his.Look(catalog), catalog, inside);
            body_.Wield(null);
            body_.drilled = true;
            l.orion = Puts_("orion", body_, stands, mine);
            l.me = Puts_("me", walker, mine, stands);
            walker.Wield(Arms.ShellBreaker);
            l.home = l.orion.at;
            feet = l.me.at; facing = l.me.yaw;
            return lesson = l;
        }

        /// <summary>What he does with it. "drill" says how long it still takes at most.</summary>
        IEnumerator Shows_how(Lesson l, string what, float at)
        {
            var a = l.orion.actor;
            float ahead = Direction(Flat(l.along));
            IEnumerator Waits(float s) { for (float t = 0f; t < s; t += Time.deltaTime) yield return null; }
            // As far as that into the line, or until somebody goes on to the next
            IEnumerator Hears(float s) { yield return null; yield return null; while (lesson == l && l.says && heardFor < s) yield return null; }
            if (what == "takes")
            {
                yield return Hears(at);
                if (lesson != l) yield break;
                walker.Wield(null); a.Wield(Arms.ShellBreaker);
                Sound(thud, 0.3f, 1.6f);
                yield break;
            }
            if (what == "gives") { yield return Hears(at); if (lesson != l) yield break; a.Wield(null); walker.Wield(Arms.ShellBreaker); Sound(thud, 0.3f, 1.6f); yield break; }
            l.drill = 9f; l.turned = false;
            // Back to where he began, and round to where there is room
            l.orion.goal = Flat(l.home - l.orion.at).magnitude > 0.3f ? l.home : (Vector3?)null;
            while (lesson == l && l.orion.goal != null && l.drill > 5.5f) yield return null;
            l.orion.goal = null;
            yield return Hears(at - 0.45f);
            l.turned = true;
            yield return Hears(at);
            for (float t = 0f; t < 0.5f && lesson == l && Mathf.Abs(Mathf.DeltaAngle(l.orion.yaw, ahead)) > 2f; t += Time.deltaTime) yield return null;
            if (lesson != l) yield break;
            switch (what)
            {
                case "burst":
                    for (int i = 0; i < 3; i++)
                    {
                        while (lesson == l && !a.Attack() && l.drill > 0f) yield return null;
                        yield return Waits(0.5f);
                    }
                    break;
                case "butt": a.Drills(Drill.Butt); Sound(swing, 0.5f, 0.85f); break;
                case "charge": a.Drills(Drill.Charge); Sound(swing, 0.7f, 0.5f); break;
                case "arms":
                    if (a.Drills(Drill.Hold)) Stasis.Rolls(inside, () => a.ground, p => { var h = new Vector3(0f, 1.2f, 0f); return decks != null ? Vector3.Lerp(a.ground, p, decks.Sees(deck, a.ground + h, p + h)) : p; }, () => a != null ? a.Ring : -1f);
                    break;
                case "leap":
                    a.spring = 3.6f;
                    a.holding = true;
                    a.Attack();
                    yield return Waits(0.75f);
                    if (lesson != l) yield break;
                    a.holding = false;
                    Sound(swing, 0.7f, 0.62f);
                    break;
            }
            while (lesson == l && a.Attacking && l.drill > 0f) yield return null;
            if (lesson != l) yield break;
            a.spring = null;
            yield return Waits(0.35f);
            l.drill = 0f; l.turned = false;
        }

        void Taught_(float dt)
        {
            var l = lesson;
            ui.Prompt(null);
            stand.Clear();
            stand.Add(l.orion.at); stand.Add(l.me.at);
            if (rooms.Tick(stand, dt)) Sound(swing, 0.07f, 0.55f);
            impacts.Tick(dt);
            l.drill = Mathf.Max(0f, l.drill - dt);
            var o = l.orion;
            var a = o.actor;
            float goes = 0f, want = l.drill > 0f && l.turned ? Direction(Flat(l.along)) : Direction(Flat(l.me.at - o.at));
            if (o.goal is Vector3 goal)
            {
                var to = Flat(goal - o.at);
                float step = Mathf.Min(to.magnitude, 2.2f * dt);
                if (to.magnitude < 0.05f) o.goal = null;
                else { want = Direction(to); o.at += new Vector3(to.normalized.x, 0f, to.normalized.y) * step; goes = 2.2f; }
            }
            if (a.Carried)
            {
                var way = Ahead(o.yaw) * (a.Rush * (a.Drill == Drill.Charge ? 0.55f : 1f) * dt);
                o.at += new Vector3(way.x, 0f, way.y);
                if (a.Drill == Drill.Charge) goes = 7f;
            }
            else o.yaw = Mathf.MoveTowardsAngle(o.yaw, want, 420f * dt);
            o.at = decks.Inside(deck, o.at, 0.4f);
            a.headroom = decks.Roof(deck, o.at) - 1.95f;
            bool talks = voice_ != null && voice_.isPlaying;
            a.pace = a.Carried ? goes : Mathf.MoveTowards(a.pace, goes, dt * 14f);
            a.hunch = talks ? 2f + 1.4f * Mathf.Sin(Time.time * 2.1f) : 0f;
            a.headPitch = talks ? 2.4f * Mathf.Sin(Time.time * 5.7f) : 0f;
            a.ground = o.at; a.yaw = o.yaw;
            a.Pose(dt);
            if (a.Closed) { Stasis.Closes(inside, false); jolted = Mathf.Max(jolted, 0.5f); }
            if (a.Struck)
            {
                if (a.Shoots)
                {
                    // Into the far wall
                    var from = o.at + new Vector3(0f, 1.35f, 0f);
                    var there = Ahead(o.yaw) * 14f;
                    var end = from + new Vector3(there.x, 0f, there.y);
                    impacts.Hit(Vector3.Lerp(from, end, decks.Sees(deck, from, end) - 0.01f), -new Vector3(there.x, 0f, there.y).normalized, Brood.Hunting, 0.5f);
                    jolted = Mathf.Max(jolted, 0.2f);
                }
                else if (a.Drill == Drill.Leap) { Shell.Stamp(inside, o.at, Brood.Hunting, PrologueActor.Stamps * 0.7f); jolted = Mathf.Max(jolted, 0.9f); }
            }
            var m = l.me;
            float at_ = Direction(Flat(o.at - m.at));
            m.yaw = Mathf.MoveTowardsAngle(m.yaw, at_, 160f * dt);
            walker.headYaw = Mathf.Clamp(Mathf.DeltaAngle(m.yaw, at_), -50f, 50f);
            walker.pace = 0f;
            walker.ground = m.at; walker.yaw = m.yaw;
            walker.Pose(dt);
            pack?.Tick(dt);
            Films_lesson(l, dt);
        }

        /// <summary>His face while he talks, and all of him from the side while he shows something.</summary>
        void Films_lesson(Lesson l, float dt)
        {
            l.since += dt;
            bool wide = l.wide || l.drill > 0f, cut = !l.begun || wide != l.wasWide;
            if (cut) l.since = 0f;
            l.begun = true; l.wasWide = wide;
            Vector3 from, to;
            float angle;
            if (wide)
            {
                to = Vector3.Lerp(l.middle, l.orion.at, 0.55f) + new Vector3(0f, 1.15f, 0f);
                from = l.middle + l.across * 3.9f + l.along * 1.3f + new Vector3(0f, 1.55f, 0f);
                angle = 52f;
            }
            else
            {
                var face = l.orion.actor.Head.position + new Vector3(0f, 0.02f, 0f);
                var back = l.me.at - l.orion.at; back.y = 0f;
                back = back.sqrMagnitude > 0.01f ? back.normalized : l.along;
                to = face - new Vector3(0f, 0.10f, 0f);
                from = face + back * 1.35f + l.across * 0.55f + new Vector3(0f, 0.02f, 0f) - back * (0.02f * l.since);
                angle = 38f;
            }
            from.y = Mathf.Clamp(from.y, 0.4f, decks.Roof(deck, l.middle) - 0.3f);
            from = Vector3.Lerp(to, from, decks.Sees(deck, to, from));
            if (cut) { eye = from; focusAt = to; view.fieldOfView = angle; }
            else { float k = 1f - Mathf.Exp(-dt * 6f); eye = Vector3.Lerp(eye, from, k); focusAt = Vector3.Lerp(focusAt, to, k); }
            jolted = Mathf.MoveTowards(jolted, 0f, dt * 2.2f);
            float shake = GameSettings.ReducedMotion ? 0f : jolted * 1.4f;
            view.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(focusAt - eye) * Quaternion.Euler(Mathf.Sin(Time.time * 71f) * shake, Mathf.Sin(Time.time * 57f) * shake, 0f));
            walker.Body.gameObject.SetActive(wide || Flat(l.me.at - eye).magnitude > 0.9f && Off(l.me.at, eye, focusAt) > 0.45f);
        }
    }
}
