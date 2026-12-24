using System;
using System.Collections;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The first time the wanderer is back on the ice at the Ross Sea with Orion, by teleporter or by ferry, it all comes back: James with his hand
    /// in his coat, James in the water, and then Croxian Mascar. Orion shakes them out of it, and the player decides what to say to him. Whoever never goes
    /// back there has it in New London instead. Order, words and recordings are from the browser game.
    /// </summary>
    public partial class Escape
    {
        const string Shaken = "Hey. HEY!";
        static readonly string[] OnTheIce =
        {
            "Hey! HEY! Look at me! Snap out of it!",
            "You were screaming. Down on your knees, clawing at the boards like something was coming up this pier for you.",
            "There is nothing here. Ice, an empty pier and a ferry. That\u2019s all. Do you hear me?",
            "And that name. You screamed it over and over. The same name you whispered in my house with the fever burning you up.",
            "Don\u2019t say it again. Not to me. Not anywhere I can hear it.",
            "Now get up. I didn\u2019t cross an ocean to watch you fall apart on the first pier we found."
        };
        static readonly string[] Calm =
        {
            "Good.",
            "I\u2019m sorry I shouted. I\u2019ve watched men come home from a war and lose themselves on a quiet street, years after the shooting stopped. I won\u2019t let that happen to you.",
            "Come on. Let\u2019s get off this pier."
        };
        static readonly string[] Vengeance =
        {
            "And when you do, what? You\u2019ll kill him?",
            "You couldn\u2019t stand on this pier without falling apart. He would cut you down before you got close enough to say his name.",
            "I told you not to say it. You heard me, and you said it anyway.",
            "I\u2019m not leaving you out here on the ice. But we are done talking about him."
        };
        /// <summary>What he says instead in New London, by the number of the recording: Vision_London_1.mp3 and so on.</summary>
        static readonly string[] InLondon =
        {
            "You were screaming. Down on your knees in the middle of Parliament Square, clawing at the stones like something was coming for you.",
            "There is nothing here. Guards, statues and a clock tower. That\u2019s all. Do you hear me?",
            "Now get up. Half the Federation Guard just watched you fall apart, and we are in enough trouble already.",
            "Come on. On your feet, before they decide you\u2019re the one who needs locking up.",
            "You couldn\u2019t stand in a square full of statues without falling apart. He would cut you down before you got close enough to say his name.",
            "I\u2019m not leaving you on these stones. But we are done talking about him."
        };

        float haunted, gore, wokeTo;
        /// <summary>Where they came to. In New London the ground has been laid anew by then.</summary>
        Vector3 woke;

        /// <summary>Waits for them to be where it happened, with Orion beside them.</summary>
        void Haunted(float dt, bool free)
        {
            if (Told.vision || !Told.joined || playing != null) return;
            bool capital = Told.arrested && Off(london) < 250.0;
            bool ice = !capital && (!Told.called || Told.nico) && Standing(ferry) && Off(ferry) < 120.0;
            if (ice) { var q = Harbours.Local(ferry, player.at); ice = new Vector2(Mathf.Max(0f, Mathf.Abs(q.x) - 12f), q.z - Mathf.Clamp(q.z, 0f, 52f)).magnitude < 45f; }
            bool ready = (ice || capital) && free && !camp.Driving && !player.airborne && !player.swimming && !ship.Aboard(player.at) && !party.Speaking && !ui.Sheet.Open
                && Friend is Companion mate && mate.Shown && !mate.who.swimming && (mate.who.at - player.at).magnitude < 14f;
            if (!ready) { haunted = 0f; return; }
            if ((haunted += dt) < 2.4f) return;
            haunted = 0f;
            playing = StartCoroutine(Remembers(capital));
        }

        IEnumerator Remembers(bool capital)
        {
            Begins();
            var mate = Friend;
            Vector3 mine = On(player.at), his = mate.who.at;
            orion.ground = his;
            orion.yaw = Look(his, mine);
            yield return Nightmare(capital, mine, player.heading);
            Ends(woke, wokeTo);
            ui.Notice(capital ? "NEW LONDON" : "ANTARCTICA", capital ? "PARLIAMENT SQUARE" : "THE ROSS SEA", 4f);
            Changed?.Invoke();
        }

        /// <summary>Everything from the first shiver to what they answer Orion. The caller has the stage, and clears it.</summary>
        /// <param name="capital">In New London, far from where it happened.</param>
        /// <param name="mine">Where the player stands, and which way they look.</param>
        IEnumerator Nightmare(bool capital, Vector3 mine, float heading)
        {
            PrologueActor w = player.actor, o = Orion();
            skipped = false;
            Film(true);
            var place = planet.PlaceOf(mine);
            double hour = PlanetSky.Seconds;
            // ---- it gets hold of them
            ring.volume = 0f;
            ring.Play();
            gore = 0f;
            bool down = false;
            float gasped = 0.2f;
            heartLoud = 0.8f;
            yield return For(3.4f, t =>
            {
                float k = Part(t, 1.7f, 1.95f), push = t / 3.4f;
                heartRate = 1.9f + t * 0.35f;
                Arms_(w, 122f, 34f, 128f, Smooth(Part(t, 0.1f, 0.7f)));
                w.collapse = 0.45f * k;
                w.hunch = 8f + 14f * k + Mathf.Sin(t * 31f) * 1.5f;
                w.sway = Mathf.Sin(t * 27f) * 1.6f;
                w.headPitch = 14f;
                player.at = w.ground = mine;
                player.heading = w.yaw = heading;
                if (k >= 1f && !down) { down = true; sound(thud, 0.8f); jolt = 0.5f; }
                if (t > gasped) { gasped += 0.85f; sound(gasp, 0.35f); }
                Pose(o, Mascar, o.ground, Look(o.ground, mine));
                var f = Quaternion.Euler(0f, heading, 0f);
                Film(mine + f * new Vector3(0.55f, 0.85f - 0.2f * k, 2.3f - push * 0.8f), mine + new Vector3(0f, 1.5f - 0.55f * k, 0f), 42f);
                See(0.32f * push + beat * 0.18f, 0.2f + 0.4f * push, Mathf.Max(0f, Mathf.Sin(t * 5f)) * 0.25f * push, 0.5f * push, 0.2f + 0.4f * push);
            });

            // ---- the pier, as it was
            Dark(1f);
            w.gameObject.SetActive(false);
            o.gameObject.SetActive(false);
            var j = Enter("JAMES BROWN", PrologueDirector.JamesLook(catalog));
            crox ??= new Croxian(catalog, planet, life, town, transform) { Hit = Hurt, Sound = sound };
            crox.Show(false);
            if (capital)
            {
                Carry(ferry.sight.latitude, ferry.sight.longitude);
                PlanetSky.Seconds = PlanetSky.SecondsFor(ferry.sight.Direction, 4.0, true);
                for (float t = 0f; t < 9f && !(planet.Ready && Standing(ferry) && t > 0.4f); t += Time.unscaledDeltaTime) { Shot = (Pier(0f, 3f, 15f), Pier(0f, 2f, 30f), 44f); yield return null; }
            }
            sail = 0f;
            Moor();
            if (!skipped) yield return Memories(j);
            Leaves("JAMES BROWN");
            crox.Show(false);
            Holster();

            // ---- black, and somebody a long way off
            Dark(1f);
            See(0f, 0f, 0f, 0f, 0f);
            Roll = 0f;
            heartRate = 0f;
            ui.Hush();
            var knees = capital ? mine : Pier(0f, Harbours.Deck, 23.6f);
            float way = capital ? heading : Harbours.Heading(ferry, 0f, 1f);
            if (capital)
            {
                Carry(place.latitude, place.longitude);
                PlanetSky.Seconds = hour;
                for (float t = 0f; t < 9f && !(planet.Ready && Standing(london) && t > 0.4f); t += Time.unscaledDeltaTime) { Shot = (player.at + new Vector3(0f, 3f, 5f), player.at, 44f); yield return null; }
                // Laid against the same place again, but not to the millimetre.
                knees = On(player.at);
            }
            woke = knees;
            wokeTo = way;
            ring.volume = 0.10f * GameSettings.Master * GameSettings.Effects;
            yield return For(0.8f);
            if (!skipped) yield return Say(Mascar, Shaken, "Vision_0", false, 0.4f);
            ui.Hush();

            // ---- on their knees, and he is right in front of them
            Fresh(w);
            Fresh(o);
            w.gameObject.SetActive(true);
            o.gameObject.SetActive(true);
            w.collapse = 0.45f;
            var ahead = Quaternion.Euler(0f, way, 0f);
            Vector3 front = On(knees + ahead * new Vector3(0.12f, 0.1f, 1.25f));
            float bent = 1f, risen = 0f;
            void Both(bool up)
            {
                float dt = Time.deltaTime;
                risen = Mathf.MoveTowards(risen, up ? 1f : 0f, dt * 0.8f);
                bent = Mathf.MoveTowards(bent, up ? 0f : 1f, dt * 0.9f);
                w.collapse = 0.45f * (1f - Smooth(risen));
                w.hunch = 14f * (1f - risen);
                w.headPitch = -10f * (1f - risen);
                player.at = w.ground = knees;
                player.heading = w.yaw = way;
                o.pace = 0f;
                o.kneel = Smooth(bent);
                o.ground = front;
                o.yaw = way + 180f;
                Nod(o, speaking);
                o.hunch += 14f * bent;
                o.leftArm = (new Vector3(-58f, 0f, 10f), new Vector3(-20f, 0f, 0f), 0.85f * bent);
                o.rightArm = (new Vector3(-58f, 0f, -10f), new Vector3(-20f, 0f, 0f), 0.85f * bent);
                o.Pose(dt);
                ring.volume = Mathf.MoveTowards(ring.volume, 0f, dt * 0.03f);
            }
            StartCoroutine(Darken(0f, 0.7f));
            jolt = 0.3f;
            for (int i = 0; i < OnTheIce.Length && !skipped; i++)
            {
                int n = i, other = !capital ? 0 : i == 1 ? 1 : i == 2 ? 2 : i == 5 ? 3 : 0;
                yield return Line(Mascar, other > 0 ? InLondon[other - 1] : OnTheIce[i], other > 0 ? "Vision_London_" + other : "Vision_" + (i + 1), t =>
                {
                    Both(n == 5 && t > 0.6f);
                    float shock = n == 0 ? 1f - Part(t, 0.4f, 3f) : 0f;
                    See(0f, 0.25f * shock, 0f, 0.5f * shock, 0.6f * shock);
                    if (n % 3 == 0) Close(o, 1.35f, n == 0 ? 0.3f : -0.4f);
                    else if (n % 3 == 1) Shot = (knees + ahead * new Vector3(2.5f, 1.25f, 1.4f + t * 0.03f), knees + ahead * new Vector3(0f, 0.95f, 0.6f), 40f);
                    else Over(o, w, n == 5 ? 1f : -1f, 34f);
                    Mind();
                });
            }
            skipped = false;
            SeeClearly();
            ring.Stop();

            // ---- what they say to that
            int answer = -1;
            ui.Hush();
            ui.Skip(false);
            ui.Ask(Mascar, Morals.Colour(0f), "He is waiting for an answer", capital ? InLondon[2] : OnTheIce[5], ("Got it.", () => answer = 0), ("I will find Croxian. And when I do\u2026", () => answer = 1));
            while (answer < 0) { Both(true); Over(o, w, 1f, 34f); Mind(); yield return null; }
            ui.StopTalking();
            ui.Letterbox(true);
            ui.Skip(true);
            Told.vision = true;
            Told.vengeance = answer == 1;
            var bond = save.standing.With("orion");
            bond.influence = Mathf.Clamp(bond.influence + (answer == 1 ? -20f : 10f), 0f, 100f);
            Changed?.Invoke();
            var reply = answer == 1 ? Vengeance : Calm;
            for (int i = 0; i < reply.Length && !skipped; i++)
            {
                int n = i, other = !capital ? 0 : answer == 0 ? i == 2 ? 4 : 0 : i == 1 ? 5 : i == 3 ? 6 : 0;
                yield return Line(Mascar, other > 0 ? InLondon[other - 1] : reply[i], other > 0 ? "Vision_London_" + other : (answer == 1 ? "Vision_Vengeance_" : "Vision_Calm_") + (i + 1), t =>
                {
                    Both(true);
                    if (n % 2 == 0) Over(o, w, -1f, 33f); else Close(o, 1.5f, 0.4f);
                    Mind();
                });
            }
            ui.Hush();
            ui.Gain(answer == 1 ? "Orion Mascar: influence \u221220" : "Orion Mascar: influence +10", answer == 0);
            Fresh(o);
            o.gameObject.SetActive(false);
            Friend?.who.Put(front, way + 180f);
        }

        /// <summary>James, and then the other one. All of it through the player's own eyes, short and hard.</summary>
        IEnumerator Memories(PrologueActor j)
        {
            var c = crox.who;
            var body = crox.Body;
            const float Deck = Harbours.Deck;
            var watcher = Pier(0f, Deck, 23.4f);
            void Hazy(float red, float grey) { gore = Mathf.MoveTowards(gore, 0f, Time.deltaTime * 2.4f); See(red + beat * 0.2f + gore, 0.35f, 0f, grey, 0.22f + beat * 0.2f); }
            void Cut(float hard) { sound(swing_, 0.6f); jolt = hard; ui.Flare(); }
            void Struck_() { sound(thud, 1f); jolt = 0.9f; gore = 0.7f; }

            // James, his hand coming out of his coat
            j.gameObject.SetActive(true);
            var gun_ = Pistol("The pistol");
            heartRate = 2.5f; heartLoud = 1f;
            Dark(0f);
            Cut(0.3f);
            Vector3 there = Pier(0f, Deck, 28.4f);
            float facing = Harbours.Heading(ferry, 0f, -1f);
            float angle = -1f;
            yield return Line("JAMES BROWN", Turned[14], "Betrayal_15", t =>
            {
                j.raise = Smooth(Part(t, 0.2f, 1.2f));
                Pose(j, "JAMES BROWN", there, facing);
                gun_.SetPositionAndRotation(j.Palm, Quaternion.Euler(0f, j.yaw, 0f) * Quaternion.Euler(-6f, 0f, 0f));
                float now = Mathf.Floor(t / 4.2f) % 3f, k = Mathf.Repeat(t, 4.2f) / 4.2f;
                if (now != angle) { if (angle >= 0f) { sound(swing_, 0.35f); jolt = 0.12f; } angle = now; }
                if (now == 0f) { Shot = (Pier(0f, Deck + 1.62f, 23.6f + 0.9f * k), j.Head.position, 40f); Roll = 0f; }
                else if (now == 1f) { Shot = (Pier(-2.3f, Deck + 0.7f, 25.2f + 0.4f * k), j.Head.position, 40f); Roll = 9f; }
                else { Shot = (Pier(0.9f, Deck + 1.75f, 26.9f - 0.2f * k), j.Head.position, 38f); Roll = -5f; }
                Hazy(0.05f, 0.85f);
            });
            ui.Hush();
            Destroy(gun_.gameObject);

            // and over the side
            if (!skipped) Cut(0.4f);
            j.raise = 0f;
            Vector3 from = Pier(-1.7f, Deck, 28.4f), water = Pier(-6.9f, Harbours.Sea, 28.6f);
            bool wet = false;
            yield return For(1.35f, t =>
            {
                float k = Part(t, 0f, 1.0f);
                var p = Vector3.Lerp(from, water, k);
                p.y = Mathf.Lerp(from.y, water.y - 0.7f, k * k) + Mathf.Sin(k * Mathf.PI) * 0.75f;
                j.ground = p; j.yaw = facing + 90f + k * 40f; j.airborne = k < 1f; j.climb = 2f - 9f * k; j.sway = k * 34f; j.pace = 0f;
                j.Pose(Time.deltaTime);
                if (k >= 1f && !wet) { wet = true; j.gameObject.SetActive(false); sound(splash, 1f); jolt = 0.4f; for (int i = 0; i < 3; i++) spray.Spray(water + new Vector3(0f, 0.1f, 0f), new Vector3(0f, 3.2f + i * 1.5f, 0f), 24, 0.42f); }
                Shot = (Pier(-9.4f, Deck + 1.6f, 23.6f), Pier(-3.6f, Deck, 28.4f), 44f);
                Roll = 7f;
                Hazy(0.05f, 0.85f);
            });
            j.gameObject.SetActive(false);
            j.airborne = false;

            // ---- and then him
            void At(Vector3 where) => c.Put(where, Look(where, watcher));
            void Faces(float haste = 1f) { c.Tick(new Wish { face = Look(c.at, watcher) }, Time.deltaTime * haste); }
            void Swings(float haste = 1f)
            {
                if (!body.Attacking) body.Attack(0.12f);
                Faces(haste);
                if (body.Struck) { sound(swing_, 0.7f); Struck_(); }
            }
            if (skipped) yield break;
            crox.Show(true);
            crox.Catch(false);
            At(Pier(2.4f, Deck, 31.5f));
            Cut(0.5f);
            heartRate = 2.9f;
            yield return Line("CROXIAN MASCAR", Named[3], "Croxian_4", t =>
            {
                crox.Walk(Pier(0.4f, Deck, 28.6f), true, Look(c.at, watcher), Time.deltaTime);
                float k = Part(t, 0f, 6f);
                Shot = (Pier(1.3f - 0.6f * k, Deck + 0.45f + 0.7f * k, 25.6f - 0.4f * k), body.Head.position - new Vector3(0f, 0.08f, 0f), 42f);
                Roll = -5f + 3f * k;
                Hazy(0.24f, 0.75f);
            });
            if (skipped) yield break;
            // At them, faster than anybody should be.
            At(Pier(0.8f, Deck, 32f));
            Cut(0.4f);
            yield return For(1.7f, t =>
            {
                if ((Flat(c.at) - Flat(watcher)).magnitude > 2.2f) c.Tick(new Wish { sprint = true, way = (Flat(watcher) - Flat(c.at)).normalized }, Time.deltaTime * 1.25f); else Swings();
                Shot = (Pier(0f, Deck + 1.0f, 23.4f), body.Head.position - new Vector3(0f, 0.35f, 0f), 50f);
                Roll = 4f;
                Hazy(0.3f, 0.75f);
            });
            if (skipped) yield break;
            // The scythe, again and again
            At(Pier(0.1f, Deck, 25.6f));
            Cut(0.3f);
            yield return Line("CROXIAN MASCAR", Barks[0], "Bark_1", t =>
            {
                Swings();
                Shot = (Pier(-1.1f, Deck + 0.55f, 23.3f), body.Head.position - new Vector3(0f, 0.3f, 0f), 50f);
                Roll = 13f;
                Hazy(0.32f, 0.75f);
            });
            if (skipped) yield break;
            // He leaps
            Vector3 high = Pier(0f, Deck, 31f), low = Pier(0f, Deck, 25.2f);
            bool landed = false;
            Cut(0.3f);
            yield return Line("CROXIAN MASCAR", Barks[2], "Bark_3", t =>
            {
                float k = Part(t, 0.15f, 1.2f);
                if (k < 1f)
                {
                    var p = Vector3.Lerp(high, low, k) + new Vector3(0f, Mathf.Sin(k * Mathf.PI) * 4.2f, 0f);
                    c.at = body.ground = p; body.yaw = c.heading = Look(high, low); body.airborne = true; body.climb = 5f - 10f * k; body.pace = 0f;
                    body.Pose(Time.deltaTime);
                }
                else
                {
                    if (!landed) { landed = true; body.airborne = false; At(low); Struck_(); sound(Sounds.Smash(), 0.5f); life.Burst(low, 0.35f, 10); }
                    Faces();
                }
                Shot = (Pier(1.3f, Deck + 0.7f, 21.8f), body.Head.position - new Vector3(0f, 0.4f, 0f), 52f);
                Roll = -9f;
                Hazy(0.32f, 0.75f);
            });
            body.airborne = false;
            if (skipped) yield break;
            // Close
            At(Pier(0f, Deck, 25.0f));
            Cut(0.2f);
            yield return Line("CROXIAN MASCAR", TooClose, "Killed", t =>
            {
                Faces(0.5f);
                Shot = (Pier(0.25f, Deck + 1.62f, 23.4f + 0.16f * t), body.Head.position, 38f);
                Roll = 3f * Mathf.Sin(t * 5f);
                Hazy(0.38f, 0.8f);
            });
            if (skipped) yield break;
            // The last one, straight at them
            body.Calm();
            body.Attack(0.35f);
            bool hit = false;
            yield return For(1.5f, t =>
            {
                Faces();
                if (body.Struck && !hit) { hit = true; Struck_(); sound(Sounds.Smash(), 0.6f); gore = 1f; }
                Shot = (Pier(0f, Deck + 1.5f, 23.5f), body.Head.position - new Vector3(0f, 0.1f, 0f), 44f);
                Roll = 0f;
                Hazy(0.4f + (hit ? 0.4f : 0f), 0.8f);
                if (hit) Dark(Mathf.Min(1f, dark + Time.deltaTime * 2.6f));
            });
        }

        AudioClip swing_ => swing ??= Sounds.Swing();
    }
}
