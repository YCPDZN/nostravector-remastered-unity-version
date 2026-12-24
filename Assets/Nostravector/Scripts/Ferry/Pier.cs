using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// What happens at the Ross Sea ferry: James Brown says what he is, goes over the side, and Croxian Mascar comes for the wanderer.
    /// The ferry moves round to the second berth while they run. Everything here is in the frame of the pier: z out to sea, x north.
    /// </summary>
    public partial class Escape
    {
        static readonly string[] Turned =
        {
            "Stop right there, Wanderer. Before you take another step toward that ferry, look at me. You have followed every beacon I pointed at and every promise I handed you. Did you ever stop to wonder why I made it all sound so easy?",
            "I found you unconscious in the snow, and you decided that made me a good man. One offered hand, one warm shelter, and suddenly you trusted me with your life. That was your first mistake. Kindness is a very convincing disguise when someone is desperate enough to need it.",
            "You were a fool to trust me. I told you I was staying with you, and you heard loyalty. What I meant was that I was keeping you close enough to watch. Every step you took brought your suit and your supplies closer to the only way off this continent.",
            "The station was real. The blizzards were real. So was the road to the coast. A lie works better when most of it is true. All I had to invent was the part where the two of us were going to leave together.",
            "You remember my little speech about the Sol System? Mars, Europa, Saturn beyond the windows of a ship. I meant every word of it. I want those worlds. I simply never intended to share the journey with you.",
            "I watched you gather provisions and charge those power cells. You thought we were preparing for our escape. You were preparing for mine. You carried the weight, took the risks, and thanked me for showing you where to go.",
            "Even when we built that bed, you left me standing watch. You closed your eyes beside a stranger and called it safety. Whatever you saw in your sleep, it did not teach you enough. You still woke up ready to follow me to the water.",
            "There is the ferry. A working engine, a route north, and a deck full of places where a man can disappear. Once Antarctica slips below the horizon, nobody aboard will care who I used to be. Nobody will come back to ask what happened on this bridge.",
            "Do not look at the gangway. Look at me. You have spent this whole journey thinking the next destination would solve everything. The station, the depot, the coast. You never noticed that the danger kept walking beside you.",
            "You want to know why I did not leave you in the snow? Because you were useful alive. Your suit kept moving when the cold should have stopped you. Your hands carried what mine could not. I needed you to reach this bridge. I do not need you beyond it.",
            "Africa is still the plan. Warm air, crowded harbours, a place to sell what I have and find passage farther out. You can keep imagining some grand expedition if it helps. For me, this has always been about getting out with more than I came in with.",
            "Now put your supplies down. Slowly. The power cells first, then the rest of the pack. I would rather walk aboard without an argument, but do not confuse that preference with mercy. There is no one on this bridge who can make me keep my promises.",
            "You are looking at my hand now. Finally. I wondered how long it would take you to notice what I was keeping inside this coat. Keep your distance, Wanderer. One more step and this conversation ends a great deal sooner than you would like.",
            "Do you understand how foolish you have been? You gave me your trust because the alternative frightened you. That is what people do when the world gets cold and empty. They choose the nearest voice and hope it belongs to someone worth following.",
            "This is where we part company. I board the ferry with your supplies, and you stay here with the ice and all those promises you believed. Do not reach for me. Do not run. You should have learned to fear the man who kept telling you there was nothing to fear."
        };
        static readonly string[] Named =
        {
            "Well. That is one way to settle a debt.",
            "James Brown owed my people a great deal. He was meant to hand you over to us, not rob you and run for Africa.",
            "You have saved me the trouble of dealing with him. That does not mean I am grateful.",
            "My name is Croxian Mascar. Remember it, wanderer. It is the last name you are going to learn.",
            "The ferry will not wait for you. And I will not let you reach it."
        };
        static readonly string[] Barks =
        {
            "Run, wanderer. Run while your legs still work.",
            "Every step you take, I am one step closer.",
            "The ice keeps whatever I give it.",
            "Is that all your suit can do?",
            "Turn around and face me. No? I thought not.",
            "James ran too. Look where it got him.",
            "You cannot outrun a storm, and you cannot outrun me."
        };
        /// <summary>Croxian calls Silas Brennan out of the east. The recording is Ferry/Silas.mp3.</summary>
        const string Summons = "SILAS! NOW!";
        const string TooClose = "Too close.", Farewell = "Go on, then. Sail away. We will find you again.";
        /// <summary>Seconds the ferry takes to the second berth.</summary>
        const float Crossing = 22f;
        /// <summary>The level of Croxian and of Silas. It is a warning: nobody can beat them here, whatever theirs is.</summary>
        const int Reaper = 30;
        /// <summary>Seconds James waits before he shoots.</summary>
        const float Patience = 10f;

        /// <summary>Silas has been called; he stands by while Croxian throws his scythe.</summary>
        bool called, watching;
        /// <summary>Whose blow was the last one.</summary>
        Explorer slayer;
        bool pushing, pushed, dead, near;
        float sail, chasing, grace, health, breath, winded, nextBark, hurt;
        int lastBark = -1;
        Transform gun;

        /// <summary>Out into the bay, along the shore, and astern to the jetty.</summary>
        static (float x, float z) Round(float u)
        {
            float x = 117.5f * Smooth(Part(u, 0.04f, 0.80f)), z = u < 0.80f ? 22f * Smooth(Part(u, 0f, 0.26f)) : Mathf.Lerp(22f, 6f, Smooth(Part(u, 0.80f, 1f)));
            return (x, z);
        }

        // ------------------------------------------------------------ James

        /// <summary>He says what he is, and then it is him or them. Whoever waits too long is shot, and he says it all again.</summary>
        IEnumerator Betrayal()
        {
            while (true)
            {
                yield return Confession();
                if (pushed) break;
                yield return Shoot();
            }
            yield return Overboard();
        }

        IEnumerator Confession()
        {
            var j = james.James;
            if (camp.Driving) camp.Leave();
            if (camp.Building) camp.ToggleBuilding();
            james.Borrowed = true;
            james.Mate.Take(Order.Follow);
            james.Mate.aboard = false;
            party.Absent = Quiet = true;
            Told.rover = Told.terminal = true;
            j.actor.gameObject.SetActive(true);
            j.actor.Body.gameObject.SetActive(true);
            j.actor.kneel = j.actor.raise = 0f;
            j.Put(Pier(0.4f, Harbours.Deck, 28.4f), Harbours.Heading(ferry, 0f, -1f));
            player.Put(Pier(0f, Harbours.Deck, 23.6f), Harbours.Heading(ferry, 0f, 1f));
            Face?.Invoke(player.heading);
            ship.Tied = true;
            sail = 0f;
            Film(true);
            // Black still, if he has just shot them.
            if (dark > 0f) StartCoroutine(Darken(0f, 0.8f));
            speaker = "";
            var w = player.actor;

            yield return For(3.4f, t => Shot = (Pier(-9f + t * 0.35f, 2.9f - t * 0.12f, 15f + t * 0.5f), Pier(2.4f, 2.0f, 29f), 44f));
            for (int i = 0; i < Turned.Length && !skipped; i++)
            {
                if (i == 12) Draw(j.actor);
                int shot = new[] { 0, 1, 2, 3, 4, 5, 6, 7, 1, 2, 8, 0, 9, 4, 3 }[i];
                var line = StartCoroutine(Say("JAMES BROWN", Turned[i], "Betrayal_" + (i + 1)));
                for (float t = 0f; t == 0f || speaking; t += Time.deltaTime)
                {
                    switch (shot)
                    {
                        case 0: Over(j.actor, w, 1f, 30f - t * 0.25f); break;
                        case 5: Over(j.actor, w, -1f, 30f - t * 0.2f); break;
                        case 1: Close(j.actor, 1.75f - t * 0.018f, 0.45f); break;
                        case 4: Close(j.actor, 1.55f - t * 0.012f, -0.5f, 0.0f); break;
                        case 2: Over(w, j.actor, -1f, 32f); break;
                        case 6: Close(w, 1.6f, 0.4f); break;
                        case 3: Shot = (Pier(-8.6f + t * 0.10f, 1.5f, 24.2f + t * 0.12f), Pier(1.2f, 1.75f, 26.6f), 36f); break;
                        case 7: Shot = (Pier(-2.6f, 1.25f + t * 0.03f, 20.6f + t * 0.10f), Pier(8.2f, 4.2f, 38f), 50f); break;
                        case 8: Shot = (Pier(-2.9f, 2.6f, 20f), Pier(2.6f - t * 0.05f, 2.0f, 52f), 40f); break;
                        default:
                        {
                            var hand = j.actor.Palm;
                            Shot = (hand + Quaternion.Euler(0f, j.actor.yaw, 0f) * new Vector3(-0.75f, 0.22f, 0.95f), Vector3.Lerp(hand, j.actor.Head.position, Smooth(Part(t, 4f, 8f))), 34f);
                            break;
                        }
                    }
                    yield return null;
                }
                yield return line;
            }

            // It is the player's turn, and nobody says a word. The seconds stand still while a menu, the map or the phone is open.
            Draw(j.actor);
            Film(false);
            pushed = false;
            pushing = true;
            ui.Notice(Mobile.On ? "GET CLOSE AND TAP" : "GET CLOSE AND PRESS E", "PUSH HIM INTO THE WATER", 5f);
            for (float t = 0f; !pushed && t < Patience; t += hands ? Time.deltaTime : 0f)
            {
                float hurry = Part(t, Patience * 0.4f, Patience);
                ui.Word($"{Mathf.CeilToInt(Patience - t)}", 0.3f);
                ui.Red = 0.28f * hurry + beat * 0.12f * hurry;
                heartRate = Mathf.Lerp(1.1f, 2.4f, hurry); heartLoud = 0.4f + 0.4f * hurry;
                var gap = Flat(j.at) - Flat(player.at);
                if (player.actor.Struck && gap.magnitude < 2.2f && Mathf.Abs(Mathf.DeltaAngle(player.heading, Mathf.Atan2(gap.x, gap.y) * Mathf.Rad2Deg)) < 60f) pushed = true;
                yield return null;
            }
            pushing = false;
            heartRate = 0f;
            ui.Red = 0f;
            ui.Word("", 0f);
        }

        /// <summary>One shot. The picture goes black, and the scene begins again.</summary>
        IEnumerator Shoot()
        {
            var j = james.James;
            var w = player.actor;
            Mine = true;
            w.Calm();
            ui.Letterbox(true);
            // Wherever they were running, or flying: they are hit on the pier in front of him.
            var q = Harbours.Local(ferry, player.at);
            var gap = Flat(player.at) - Flat(j.at);
            if (player.airborne || player.swimming || Mathf.Abs(q.x) > 2.9f || q.z < 16f || q.z > 40f || gap.magnitude > 9f || gap.magnitude < 1.6f) player.Put(Pier(0f, Harbours.Deck, 24.4f), 0f);
            player.heading = w.yaw = Look(player.at, j.at);
            var chest = player.at + new Vector3(0f, 1.15f * w.Body.Height / 1.85f, 0f);
            var away = chest - j.at;
            away.y = 0f;
            away.Normalize();
            for (float t = 0f; t < 0.7f; t += Time.deltaTime) { Close(j.actor, 1.5f - t * 0.15f, -0.4f); yield return null; }
            sound(bang, 1f);
            ui.Flare();
            jolt = 1.2f;
            blood.Spray(chest, away * 2.2f + Vector3.up * 1.1f, 18);
            // They go down towards him, so he stands over them in the picture.
            Vector3 eye = player.at + Quaternion.Euler(0f, 32f, 0f) * away * 3.6f + new Vector3(0f, 1.3f, 0f);
            bool pooled = false;
            for (float t = 0f; t < 2.6f; t += Time.deltaTime)
            {
                w.collapse = Mathf.Clamp01(t / 1.3f);
                Shot = (eye, w.Head.position, 44f);
                if (t > 1.2f && !pooled) { pooled = true; sound(thud, 0.7f); blood.Pool(player.at - away * 0.6f + new Vector3(0f, 0.015f, 0f), 0.9f, 1.4f); }
                dark = Part(t, 1.3f, 2.5f); ui.Black = dark;
                yield return null;
            }
            Dark(1f);
            ui.Notice("YOU WAITED TOO LONG", "JAMES BROWN SHOT YOU", 3f);
            yield return new WaitForSeconds(2.2f);
            Release();
            Holster();
            blood.Clean();
        }

        IEnumerator Overboard()
        {
            var j = james.James;
            Film(true);
            float edge = -3.5f;
            j.Put(Pier(-1.7f, Harbours.Deck, 28.4f), Harbours.Heading(ferry, 1f, 0f));
            player.Put(Pier(-0.72f, Harbours.Deck, 28.4f), Harbours.Heading(ferry, -1f, 0f));
            j.actor.raise = 1f;
            var seen = (Pier(-9.6f, 0.4f, 25.0f), Pier(-2.2f, 1.35f, 28.2f), 40f);
            for (float t = 0f; t < 0.45f; t += Time.deltaTime) { Shot = seen; yield return null; }
            player.actor.Attack();
            for (float t = 0f; t < 0.7f && !player.actor.Struck; t += Time.deltaTime) { Shot = seen; yield return null; }
            sound(thud, 0.9f);
            jolt = 0.5f;
            falling = true;
            Holster();
            Vector3 from = j.at, water = Pier(edge - 3.4f, Harbours.Sea, 28.6f);
            var a = j.actor;
            float yaw = a.yaw;
            a.raise = 0f;
            for (float t = 0f; t < 1.15f; t += Time.deltaTime)
            {
                float k = t / 1.15f;
                var p = Vector3.Lerp(from, water, k);
                p.y = Mathf.Lerp(from.y, water.y - 0.7f, k * k) + Mathf.Sin(k * Mathf.PI) * 0.75f;
                a.ground = p; a.yaw = yaw + k * 40f; a.airborne = true; a.climb = 2f - 9f * k; a.pace = 0f; a.sway = k * 34f;
                a.Pose(Time.deltaTime);
                Shot = seen;
                yield return null;
            }
            sound(splash, 1f);
            for (int i = 0; i < 3; i++) spray.Spray(water + new Vector3(0f, 0.1f, 0f), new Vector3(0f, 3.2f + i * 1.5f, 0f), 28, 0.42f);
            var rings = Ripples(water);
            bool told = false;
            for (float t = 0f; t < 3.4f; t += Time.deltaTime)
            {
                float k = Mathf.Clamp01(t / 2.2f);
                a.ground = water + new Vector3(0f, -0.9f - k * 1.9f, 0f); a.sway = 34f + 20f * k;
                a.airborne = false; a.swimming = true;
                a.Pose(Time.deltaTime);
                for (int i = 0; i < rings.Length; i++) { float u = t * 0.36f - i * 0.17f; rings[i].localScale = u > 0f && u < 1f ? new Vector3(0.6f + u * 7f, 1f, 0.6f + u * 7f) : Vector3.zero; }
                if (t < 0.9f) Shot = seen;
                else Shot = (Pier(-1.9f, 2.5f, 26.7f), water + new Vector3(0f, 0.2f, 0f), 46f);
                if (t > 1.1f && !told) { told = true; ui.Notice("JAMES BROWN", "IS GONE", 3.4f); }
                yield return null;
            }
            foreach (var r in rings) Destroy(r.gameObject);
            falling = false;
            a.swimming = false; a.sway = 0f;
            james.Leave();
            Told.pushed = true;
            Changed?.Invoke();
            yield return Arrival(false);
        }
        bool falling;

        /// <summary>What he kept inside the coat.</summary>
        void Draw(PrologueActor who)
        {
            if (gun != null) return;
            gun = Pistol("James's pistol");
            sound(Sounds.Clash(), 0.18f);
        }

        /// <summary>To be laid into somebody's hand.</summary>
        Transform Pistol(string name)
        {
            var pistol = new GameObject(name).transform;
            pistol.SetParent(transform, false);
            var pen = new Pen();
            pen.Paint(new Color(0.07f, 0.075f, 0.085f)).Box(0f, 0.035f, 0.075f, 0.030f, 0.042f, 0.21f).Box(0f, -0.035f, -0.012f, 0.028f, 0.11f, 0.045f);
            pen.Paint(new Color(0.20f, 0.21f, 0.23f)).Tube(new Vector3(0f, 0.040f, 0.17f), new Vector3(0f, 0.040f, 0.205f), 0.011f, 0.011f, 8);
            pen.Shine(new Color(0.95f, 0.45f, 0.18f)).Box(0f, 0.058f, 0.02f, 0.008f, 0.006f, 0.05f);
            Shown.Under(pistol, pen, "Pistol");
            return pistol;
        }
        void Holster() { if (gun != null) Destroy(gun.gameObject); gun = null; }

        Transform[] Ripples(Vector3 at)
        {
            var all = new Transform[4];
            for (int i = 0; i < all.Length; i++)
            {
                var pen = new Pen();
                pen.Paint(new Color(0.46f, 0.68f, 0.78f)).Ring(Vector3.zero, 0.483f, 0.5f, 0.012f, 56);
                all[i] = new GameObject("Ripple").transform;
                all[i].SetParent(transform, false);
                all[i].position = new Vector3(at.x, Planet.SeaLevel(at.x, at.z) + 0.06f, at.z);
                all[i].localScale = Vector3.zero;
                Shown.Under(all[i], pen, "Ripple", false);
            }
            return all;
        }

        // ------------------------------------------------------------ Croxian Mascar

        /// <param name="again">He has introduced himself before.</param>
        IEnumerator Arrival(bool again)
        {
            if (camp.Building) camp.ToggleBuilding();
            party.Absent = Quiet = true;
            sail = 0f;
            crox ??= new Croxian(catalog, planet, life, town, transform) { Hit = Hurt, Sound = sound };
            crox.pace = Mathf.Lerp(5.6f, 6.9f, (int)Difficulties.Current / 5f);
            // Dressed now, because a body is too much work for the middle of a chase.
            silas ??= new Brennan(catalog, planet, life, town, transform) { Hit = Slashed, Sound = sound };
            silas.pace = crox.pace * 0.94f;
            silas.Show(false);
            crox.Show(true);
            var c = crox.who;
            ship.Tied = true;
            Moor();
            c.Put(Pier(again ? 1.0f : 10.2f, again ? Harbours.Deck : Harbours.Sea + Ship.Deck, 30f), Harbours.Heading(ferry, -1f, 0f));
            player.Put(Pier(-0.4f, Harbours.Deck, 21.5f), Harbours.Heading(ferry, 0f, 1f));
            Face?.Invoke(player.heading);
            Film(true);
            crossing = null;
            introducing = true;

            if (!again)
            {
                sound(horn, 0.55f);
                ui.Notice("SOMEONE STEPS OFF THE FERRY", "???", 4.2f);
                crossing = Pier(1.0f, Harbours.Deck, 30f);
                yield return For(2.7f, t => Shot = (Pier(0.2f, 0.75f, 25.6f), c.actor.ground + new Vector3(0f, 1.2f, 0f), 42f));
                yield return For(2.6f, t => Shot = (Pier(-2.4f, 1.1f, 32.2f), c.actor.ground + new Vector3(0f, 1.35f, 0f), 44f));
                c.Put(Pier(1.0f, Harbours.Deck, 30f), Harbours.Heading(ferry, 0f, -1f));
                crossing = null;
                for (int i = 0; i < Named.Length && !skipped; i++)
                {
                    // Nobody knows who he is until he says so himself, in the fourth line.
                    var line = StartCoroutine(Say(i < 3 ? "???" : "CROXIAN MASCAR", Named[i], "Croxian_" + (i + 1), true));
                    for (float t = 0f; t == 0f || speaking; t += Time.deltaTime)
                    {
                        if (i == 0) Shot = (Pier(-2.5f, 0.85f + t * 0.05f, 25.2f), c.actor.ground + new Vector3(0f, 1.45f, 0f), 40f);
                        else if (i == 1) Close(c.actor, 1.7f - t * 0.03f, -0.42f);
                        else if (i == 2) Over(player.actor, c.actor, -1f, 34f);
                        else if (i == 3) Close(c.actor, 1.45f - t * 0.03f, -0.35f, -0.10f, 27f);
                        else Over(c.actor, player.actor, -1f, 34f);
                        yield return null;
                    }
                    yield return line;
                }
            }
            introducing = false;
            Film(false);
            Set();
            while (!aboard) yield return dead ? Fallen() : null;
            yield return Boarding();
        }
        Vector3? crossing;
        bool introducing;
        bool aboard;

        /// <summary>Everybody to their places, and the ferry casts off without them.</summary>
        void Set()
        {
            health = Full; breath = 100f;
            chasing = sail = winded = hurt = grace = 0f;
            dead = near = aboard = called = watching = false;
            nextBark = 5f;
            slayer = crox.who;
            silas.Show(false);
            Release();
            blood.Clean();
            crox.Show(true);
            crox.who.Put(Pier(0.8f, Harbours.Deck, 30f), Harbours.Heading(ferry, 0f, -1f));
            crox.Begin();
            player.Put(Pier(0f, Harbours.Deck, 14f), Harbours.Heading(ferry, 0f, -1f));
            Face?.Invoke(player.heading);
            ship.Tied = false;
            Chased = true;
            Moor();
            sound(horn, 0.7f);
            score.clip = Resources.Load<AudioClip>("Ferry/Chase");
            if (score.clip != null && !score.isPlaying) score.Play();
            scoreTo = 1f;
            ui.Notice("THE FERRY MOVES TO THE SECOND BERTH", "RUN", 4.5f);
        }

        /// <summary>Whether they have breath left to sprint. Called every frame of the chase.</summary>
        public bool Sprints(bool wanted, float dt)
        {
            bool runs = wanted && breath > 0f && (winded <= 0f || breath > 22f);
            if (runs) { breath = Mathf.Max(0f, breath - 7.5f * dt); if (breath <= 0f) winded = 1.6f; }
            else { breath = Mathf.Min(100f, breath + (winded > 0f ? 12f : 20f) * dt); winded -= dt; }
            return runs;
        }
        public bool Rolls => breath > 12f;
        bool rolled;

        void Chase(float dt)
        {
            chasing += dt;
            sail = Mathf.Clamp01(chasing / Crossing);
            bool tied = sail >= 1f;
            if (tied && !ship.Tied) { ship.Tied = true; sound(horn, 0.5f); ui.Notice("THE GANGWAY IS DOWN", "GET ABOARD", 4f); }
            ship.pace = tied ? 0f : 5f * Mathf.Sin(Mathf.Clamp01(sail) * Mathf.PI);
            ship.swell = 0.2f;

            var body = player.actor;
            if (body.Dodging && !rolled) breath = Mathf.Max(0f, breath - 14f);
            rolled = body.Dodging;
            if (!dead)
            {
                crox.Tick(dt, player, to => Ashore(crox.who.at, to));
                if (!called && (chasing > 9f || Harbours.Local(ferry, player.at).x > 26f)) Summon();
                if (called) silas.Tick(dt, player, crox.who.at, to => Ashore(silas.who.at, to));
                // Nothing they have can hurt either of them.
                if (body.Struck && (Within(crox.who, 2.5f) || called && Within(silas.who, 2.5f))) { sound(Sounds.Clash(), 0.8f); body.Reel(0.7f); ui.Word("PARRIED", 0.8f); jolt = 0.4f; }
                if (player.swimming) { health -= Difficulties.Exposure(9f) * dt; hurt = Mathf.Max(hurt, 0.35f); if (health <= 0f) dead = true; }
                if ((nextBark -= dt) <= 0f)
                {
                    int i = Random.Range(0, Barks.Length);
                    if (i == lastBark) i = (i + 1) % Barks.Length;
                    lastBark = i;
                    Bark(Barks[i], "Bark_" + (i + 1));
                    nextBark = Random.Range(8f, 12f);
                }
                if (tied && !player.airborne && !player.swimming && ship.Aboard(player.at) && ship.Local(player.at).y < Ship.Deck + 0.6f) aboard = true;
            }
            if (barkUntil > 0f && Time.time > barkUntil) { barkUntil = 0f; ui.Hush(); }
            hurt = Mathf.MoveTowards(hurt, health < 35f ? 0.30f : 0f, dt * 0.8f);
            ui.Red = hurt + beat * (health < 35f ? 0.16f : 0f);
            heartRate = health < 35f ? 1.7f : 0f; heartLoud = 0.6f;
            if (Shot == null) ui.Duel("CROXIAN MASCAR", 1f, 1f, Mathf.Clamp01(health / Full), breath / 100f, Vector3.zero, false, false, false, null, Reaper, save.growth.Level);
            ui.Second(Shot == null && called ? "SILAS BRENNAN" : null, Reaper, save.growth.Level);
        }

        bool Within(Explorer who, float metres) => (Flat(who.at) - Flat(player.at)).magnitude < metres;

        /// <summary>He comes from inland, which is the east, ahead of whoever runs along the shore to the second berth.</summary>
        void Summon()
        {
            called = true;
            voice.Stop();
            Bark(Summons, "Silas");
            nextBark = Mathf.Max(nextBark, 7f);
            var q = Harbours.Local(ferry, player.at);
            var at = Pier(Mathf.Clamp(q.x + 20f, 0f, Harbours.Jetty - 6f), 0f, Mathf.Min(q.z, 0f) - 26f);
            silas.Begin(life.Around(town.Around(at, 1.2f), 0.8f), player.at);
            ui.Notice("SOMEONE COMES FROM THE EAST", "SILAS BRENNAN", 3.5f);
        }

        /// <summary>Round the water: from one pier to the other he has to run along the shore.</summary>
        Vector3 Ashore(Vector3 from, Vector3 to)
        {
            Vector3 c = Harbours.Local(ferry, from), p = Harbours.Local(ferry, to);
            bool Out(Vector3 q, float x, float wide) => q.z > 1.4f && Mathf.Abs(q.x - x) < wide;
            const float Gap = 1.25f, Gap2 = 0.85f;
            bool here = Out(c, 0f, 4.6f), there = Out(c, Harbours.Jetty, 3.6f), pier = p.z > 1.4f && p.x < 30f, jetty = p.z > 1.4f && p.x > 100f;
            Vector3 way;
            if (here && !pier) way = new Vector3(Gap, 0f, -2.5f);
            else if (there && !jetty) way = new Vector3(Harbours.Jetty + Gap2, 0f, -2.5f);
            else if (!there && jetty) way = Mathf.Abs(c.x - Harbours.Jetty - Gap2) > 0.8f || c.z < -4f ? new Vector3(Harbours.Jetty + Gap2, 0f, -2f) : new Vector3(Harbours.Jetty + Gap2, 0f, 4f);
            else if (!here && pier) way = Mathf.Abs(c.x - Gap) > 0.8f || c.z < -4f ? new Vector3(Gap, 0f, -2f) : new Vector3(Gap, 0f, 4f);
            else if (here) way = new Vector3(Mathf.Clamp(p.x, -2.9f, 2.9f), 0f, Mathf.Clamp(p.z, 3.4f, 50f));
            else if (there) way = new Vector3(Mathf.Clamp(p.x, Harbours.Jetty - 1.9f, Harbours.Jetty + 1.9f), 0f, Mathf.Clamp(p.z, 3.4f, Harbours.JettyEnd - 0.7f));
            else way = new Vector3(p.x, 0f, Mathf.Min(p.z, 0.4f));
            return Pier(way.x, 0f, way.z);
        }

        void Hurt(float raw, Vector3 from, bool close) { if (Lands(raw, from)) { near = close; slayer = crox.who; } }
        void Slashed(float raw, Vector3 from) { if (Lands(raw, from)) { near = false; slayer = silas.who; } }

        /// <summary>True when a blow of either of them gets through.</summary>
        bool Lands(float raw, Vector3 from)
        {
            if (dead || aboard || !Chased) return false;
            var body = player.actor;
            if (body.Untouchable) { ui.Word("DODGED", 0.7f); return false; }
            // Nobody is cut twice by the same throw, by both of them at once, or before they have found their feet.
            if (chasing < grace) return false;
            grace = chasing + 1.3f;
            if (Wound(raw, from)) dead = true;
            return true;
        }

        /// <summary>All the health the wanderer has at their level.</summary>
        float Full => Levels.Health(save.growth.Level);

        /// <summary>What a blow, a scythe or a claw does to the player. True when it was one too many.</summary>
        bool Wound(float raw, Vector3 from)
        {
            var body = player.actor;
            bool held = body.Guarded;
            float armour = Mathf.Clamp01(save.belongings.Guard / 100f), taken = Difficulties.DamageTaken(raw * (1f - 0.45f * armour)) * (held ? 0.35f : 1f);
            health -= taken;
            hurt = Mathf.Max(hurt, held ? 0.4f : 0.85f);
            jolt = Mathf.Max(jolt, held ? 0.5f : 1.1f);
            var chest = player.at + new Vector3(0f, 1.15f * body.Body.Height / 1.85f, 0f);
            var away = (chest - from); away.y = 0f;
            if (held) sound(Sounds.Clash(), 0.9f);
            else
            {
                sound(thud, 0.9f);
                body.Flinch();
                blood.Spray(chest, away.normalized * 2.2f + Vector3.up * 1.2f, 16);
                var floor = player.at;
                floor.y = Mathf.Max(planet.Height(floor.x, floor.z), town.Top(floor.x, floor.z, player.at.y + 0.3f)) + 0.015f;
                if (!player.airborne && !player.swimming) blood.Pool(floor + away.normalized * 0.5f, Random.Range(0.5f, 0.9f), 0.5f);
            }
            return health <= 0f;
        }

        /// <summary>Beaten. It begins again from the pier.</summary>
        IEnumerator Fallen()
        {
            Chased = false;
            Mine = true;
            heartRate = 0f;
            scoreTo = 0f;
            player.actor.Calm();
            if (near) Bark(TooClose, "Killed");
            ui.EndDuel();
            ui.Letterbox(true);
            var away = player.at - slayer.at;
            away.y = 0f;
            away = Quaternion.Euler(0f, 32f, 0f) * (away.sqrMagnitude > 0.01f ? away.normalized : Vector3.forward);
            // They fall away from whoever it was, so he stands over them in the picture.
            player.heading = player.actor.yaw = Look(slayer.at, player.at);
            Vector3 eye = player.at + away * 3.6f + new Vector3(0f, 1.3f, 0f);
            down = 0f;
            for (float t = 0f; t < 2.4f; t += Time.deltaTime)
            {
                down = Mathf.Clamp01(t / 1.3f);
                player.actor.collapse = down;
                Shot = (eye, player.actor.Head.position, 44f);
                crox.Walk(crox.who.at, true, null, Time.deltaTime);
                if (called) silas.Watch(player.at, Time.deltaTime);
                dark = Part(t, 1.1f, 2.3f); ui.Black = dark;
                yield return null;
            }
            ui.Hush();
            ui.Notice(slayer == crox.who ? "CROXIAN MASCAR CUT YOU DOWN" : "SILAS BRENNAN CUT YOU DOWN", "AGAIN", 3f);
            crox.Show(false);
            silas.Show(false);
            yield return new WaitForSeconds(1.4f);
            Shot = null;
            ui.Letterbox(false);
            ui.Red = 0f;
            Set();
            yield return Darken(0f, 0.8f);
        }
        float down;

        // ------------------------------------------------------------ aboard

        /// <summary>He throws his scythe after them. It goes through, and comes back to him.</summary>
        IEnumerator Boarding()
        {
            Chased = false;
            ui.EndDuel();
            ui.Hush();
            ui.Red = 0f;
            heartRate = 0f;
            Film(true);
            Mine = true;
            var w = player.actor;
            w.Calm();
            w.Wield(null);
            crox.Begin();
            crox.who.Put(Pier(Harbours.Jetty + 0.85f, 0f, 4.2f), Harbours.Heading(ferry, 0f, 1f));
            // The other one leaves it to him, and looks on from the shore.
            watching = called;
            if (called) silas.Begin(Pier(Harbours.Jetty - 1.2f, 0f, -3f), player.at);
            ship.Tied = false;
            sound(horn, 0.8f);
            blood.Clean();

            // The ferry leaves by itself from here on.
            sailing = true;
            course = Pier(129.5f, Harbours.Sea, 50f);
            float gone = 0f, slow = 1f, north = ship.turn;
            var spot = new Vector3(-1.6f, Ship.Deck, -19.3f);
            void Sail()
            {
                float dt = Time.deltaTime * slow;
                gone += dt;
                ship.pace = Mathf.Min(6f, gone * 0.85f);
                ship.swell = Mathf.Min(0.5f, 0.1f + gone * 0.05f);
                course += Quaternion.Euler(0f, north, 0f) * new Vector3(0f, 0f, ship.pace * dt);
                ship.Put(course, north);
                Stand(spot, 176f);
            }
            var c = crox.who;
            Vector3 mark = Pier(Harbours.Jetty + 0.6f, Harbours.Deck, 25f);
            bool stood = false;
            for (float t = 0f; t < 3.6f && !stood; t += Time.deltaTime)
            {
                Sail();
                stood = Run(c, mark, 6.6f);
                Shot = (c.actor.ground + Pierwards(-1.5f, 1.9f, -4.4f), c.actor.ground + Pierwards(2.6f, 1.3f, 8f), 46f);
                yield return null;
            }

            // He plants his feet.
            float draw = 0f;
            c.actor.Attack(0.75f);
            while (draw < 2.6f)
            {
                Sail();
                draw += Time.deltaTime;
                c.Tick(new Wish { face = Look(c.at, w.ground) }, Time.deltaTime);
                Shot = (c.actor.ground + Pierwards(1.5f, 0.75f, 2.9f), c.actor.Head.position + new Vector3(0f, -0.12f, 0f), 38f);
                if (c.actor.Struck) break;
                yield return null;
            }
            Wounded();
            crox.Throw(w.ground + new Vector3(0f, 1.22f * w.Body.Height / 1.85f, 0f), 3.2f);
            Vector3 lens = crox.BladeAt;
            bool cut = false, back = false;
            slow = 0.75f;
            for (float t = 0f; t < 6f; t += Time.deltaTime)
            {
                float dt = Time.deltaTime * slow;
                Sail();
                c.Tick(new Wish { face = Look(c.at, w.ground) }, dt);
                bool caught = crox.Fly(dt, cut ? c.at : w.ground);
                Vector3 at = crox.BladeAt, chest = w.ground + new Vector3(0f, 1.05f * w.Body.Height / 1.85f, 0f), line = (chest - c.at); line.y = 0f; line.Normalize();
                float gap = (Flat(at) - Flat(chest)).magnitude;
                if (!cut)
                {
                    // Behind the scythe, all the way across the water.
                    lens = Vector3.Lerp(lens, at - line * 2.7f + new Vector3(0f, 0.75f, 0f), 1f - Mathf.Exp(-Time.deltaTime * 14f));
                    Shot = (lens, Vector3.Lerp(at, chest, 0.6f), 52f);
                    if (gap < 0.75f || Vector3.Dot(chest - at, line) < 0f)
                    {
                        cut = true; slow = 0.16f; hitAt = t;
                        sound(thud, 1f); sound(Sounds.Smash(), 0.45f); sound(gasp, 0.9f);
                        ui.Flare();
                        w.Flinch();
                        bleeding = 0.06f;
                        blood.Spray(chest, line * 3.4f + Vector3.up * 1.0f, 34); blood.Spray(chest, -line * 1.6f + Vector3.up * 0.8f, 12);
                        jolt = 1.4f;
                    }
                }
                else if (t - hitAt < 0.75f)
                {
                    slow = Mathf.Lerp(0.16f, 0.6f, Smooth(Part(t - hitAt, 0.35f, 0.75f)));
                    Shot = (ship.Scene(spot + new Vector3(2.7f, 1.25f, -0.5f)), chest + new Vector3(0f, 0.1f, 0f), 40f);
                    See(0.75f * (1f - Part(t - hitAt, 0f, 0.7f)), 0f, 0f, 0f, 0f);
                }
                else
                {
                    // And back into his hand.
                    if (!back) { back = true; blood.Spray(chest, -line * 2.6f + Vector3.up * 0.6f, 16); bleeding = 0.12f; sound(thud, 0.6f); }
                    slow = 0.8f;
                    Shot = (c.actor.ground - line * 2.3f + Vector3.Cross(Vector3.up, line) * 1.05f + new Vector3(0f, 1.75f, 0f), Vector3.Lerp(c.actor.Head.position, at, 0.7f), 46f);
                }
                if (caught) { jolt = 0.4f; break; }
                yield return null;
            }
            slow = 1f;
            SeeClearly();
            Told.escaped = true;
            Changed?.Invoke();
            for (float t = 0f; t < 0.6f; t += Time.deltaTime) { Sail(); c.Tick(new Wish { face = Look(c.at, w.ground) }, Time.deltaTime); yield return null; }

            var words = StartCoroutine(Say("CROXIAN MASCAR", Farewell, "Escape", true, 1.0f));
            for (float t = 0f; t == 0f || speaking; t += Time.deltaTime)
            {
                Sail();
                c.Tick(new Wish { face = Look(c.at, w.ground) }, Time.deltaTime);
                if (t < 2.2f) Close(c.actor, 1.6f, 0.45f, -0.06f); else Shot = (c.actor.ground + Pierwards(-1.3f, 1.9f, -3.4f), ship.Scene(new Vector3(0f, 4.4f, -14f)), 42f);
                yield return null;
            }
            yield return words;
            ui.Hush();
            scoreTo = 0f;

            // What it did to them.
            float fall = 0f;
            Blood.Stain pool = null;
            heartRate = 1.9f; heartLoud = 0.8f;
            for (float t = 0f; t < 6.4f; t += Time.deltaTime)
            {
                Sail();
                fall = Part(t, 1.7f, 2.05f) * 0.45f + Part(t, 4.3f, 5.2f) * 0.55f;
                w.collapse = fall; w.hunch = 24f * Smooth(Part(t, 0.1f, 1.2f)); w.headPitch = 18f * Part(t, 0.3f, 1.3f); w.clutch = Smooth(Part(t, 0.1f, 0.8f)) * (1f - Part(t, 4.2f, 4.7f)); w.sway = Mathf.Sin(t * 2.3f) * 5f * (1f - Part(t, 4.2f, 5f));
                bleeding = 0.12f + t * 0.016f;
                if (t > 0.3f && Random.value < Time.deltaTime * 16f) blood.Spray(WoundAt, new Vector3(0f, -0.4f, 0f), 2, 0.5f);
                if (t > 1.95f && pool == null) { sound(thud, 0.8f); jolt = 0.5f; pool = blood.Pool(ship.Rocked(spot + new Vector3(0.1f, 0.03f, -0.35f)), 1.5f, 5f, ship.Body); }
                if (t > 5.15f && !downed) { downed = true; sound(thud, 1f); jolt = 0.8f; }
                float k = Part(t, 0f, 6.4f);
                Shot = (ship.Rocked(spot + new Vector3(-1.4f - k * 0.5f, 1.15f - k * 0.6f, -1.75f)), w.Head.position + new Vector3(0f, -0.18f, 0f), 46f);
                Roll = -4f - 7f * k;
                See(0.25f + 0.3f * k + beat * 0.22f, k * 0.5f, Part(t, 5.1f, 6.3f) * 0.9f + Mathf.Max(0f, 1f - Mathf.Abs(t - 3.4f) / 0.2f) * 0.7f, 0.35f * k, 0.55f * k);
                dark = Part(t, 5.4f, 6.3f); ui.Black = dark;
                yield return null;
            }
            downed = false;
            Dark(1f);
            crox.Show(false);
            watching = false;
            silas.Show(false);
            Roll = 0f;
            yield return Voyage();
        }
        bool downed;
        float hitAt;

        Vector3 Pierwards(float x, float y, float z) => Pier(x, y, z) - Pier(0f, 0f, 0f);
        static float Look(Vector3 from, Vector3 to) => Mathf.Atan2(to.x - from.x, to.z - from.z) * Mathf.Rad2Deg;

        /// <summary>Runs somewhere in a scene. True once there.</summary>
        static bool Run(Explorer who, Vector3 to, float speed)
        {
            var gap = Flat(to) - Flat(who.at);
            bool there = gap.magnitude < 0.3f;
            who.Tick(new Wish { sprint = true, way = there ? Vector2.zero : gap.normalized * (speed / Explorer.Sprint) }, Time.deltaTime);
            return there;
        }

        /// <summary>The wanderer on the deck of a ship that goes somewhere. Degrees against the bow.</summary>
        void Stand(Vector3 spot, float degrees)
        {
            var w = player.actor;
            player.at = ship.Scene(spot);
            w.ground = ship.Rocked(spot);
            w.deckway = Way;
            player.heading = w.yaw = ship.turn + degrees;
        }
    }
}
