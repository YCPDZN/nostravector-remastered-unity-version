using System;
using System.Collections;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The back room of the farmhouse. There is no time to get to a doctor, so the wanderer brings Nico's son into the world: clean
    /// sheets and hot water first, then waiting for the right moment to tell her to push, and then a child that does not cry. He never
    /// will, and there is nothing wrong with him: he breathes, and looks at everybody. The words up to there were written for this game;
    /// their recordings are Birth_1.mp3 and so on in Resources/Ferry. Naming him is from the browser game. The
    /// delivery is the one scene that cannot be skipped.
    /// </summary>
    public partial class Escape
    {
        const string Mother = "NICO";

        // The numbers count on through all of these: they are the names of the recordings.
        static readonly (string who, string text)[] InTime =
        {
            (Mother, "Don\u2019t just stand there. He\u2019s coming. He\u2019s coming right now."),
            (Mascar, "There\u2019s a doctor down by the harbour. If I carry you, we can\u2026"),
            (Mother, "I wouldn\u2019t make it to the gate. It\u2019s tonight, it\u2019s here, and it\u2019s you two."),
            (Mascar, "I\u2019ve set bones, and I\u2019ve sewn people shut. I have never done this. Look at my hands. They won\u2019t keep still."),
            (Mascar, "Yours do. Two weeks ago I kept you alive, wanderer. Tonight it\u2019s your turn to do that for somebody."),
            (Mother, "There are clean sheets on the chest. And the kettle, on the stove out front. It should still be hot. Hurry."),
            (Mascar, "I\u2019ll stay with her. Sheets and hot water. Go.")
        };
        static readonly (string who, string text)[] Ready =
        {
            (Mascar, "Good. Now, what do I call you, ma\u2019am?"),
            (Mother, "Nico. My name is Nico."),
            (Mascar, "Then take my hand, Nico, and squeeze as hard as you like. Our friend here will tell you when."),
            (Mother, "Here it comes. Oh, here it comes. Tell me when!")
        };
        /// <summary>After each push but the last.</summary>
        static readonly (string who, string text)[][] Between_ =
        {
            new[] { (Mascar, "That\u2019s it. That\u2019s it! Now breathe. In\u2026 and out.") },
            new[] { (Mother, "I can\u2019t. I can\u2019t do another one."), (Mascar, "You held a door shut against three lions tonight. You can do this.") },
            new[] { (Mascar, "I can see him! One more, Nico. The last one. Give it everything you have!") }
        };
        static readonly (string who, string text)[] Silence =
        {
            (Mother, "Why isn\u2019t he crying? Somebody tell me why he isn\u2019t crying!"),
            (Mascar, "Rub his back, wanderer. With the cloth. Gently, and don\u2019t stop.")
        };
        static readonly (string who, string text)[] Breathes =
        {
            (Mascar, "There. There he is. He\u2019s breathing. Look at him!"),
            (Mother, "Give him to me. Please. Oh, look at you. Look at you."),
            (Mother, "Not one cry. He only looks at us. Quiet as anything. As if nothing in this world could frighten him.")
        };
        /// <summary>From here on it is as it was told before, with its recordings from Farm_4.</summary>
        static readonly (string who, string text)[] Naming =
        {
            (Mascar, "Then he\u2019s braver than the rest of us. Does he have a name?"),
            (Mother, "Orion. My grandmother used to show me the three stars of his belt from this porch. I promised her a long time ago."),
            (Mascar, "Orion. That\u2019s my name."),
            (Mother, "Then I suppose he was always going to be safe tonight."),
            (Mascar, "He\u2019s got a good name. Strong. Better than the man who had it first."),
            (Mother, "My husband went into town yesterday for supplies. He should have been back by now."),
            (Mascar, "We\u2019ll find him. You rest. Nobody else is coming through that door tonight.")
        };

        const float Floor = Farmhouse.Floor, Mattress = Farmhouse.Floor + 0.47f;
        /// <summary>Where the lamp, the cradle, the head of the bed and everybody else is. In the frame of the farm.</summary>
        static readonly Vector3 HerFeet = new Vector3(11.92f, Mattress, -2.75f), HerSeat = new Vector3(12.42f, Floor, -2.12f), Cradle = new Vector3(11.45f, Floor, -1.30f), Kneels = new Vector3(11.18f, Floor, -2.75f), Beside = new Vector3(12.62f, Floor, -1.42f);

        enum Child { Unborn, Held, WithHer, Asleep }

        PrologueActor nico;
        Transform room, leaf, cradle, sheet, kettle, cloths, child;
        Child baby = Child.Unborn;
        bool linen, water;
        float opened, straining;

        Vector3 Chest => Farm(13.4f, Floor, 2.6f);
        Vector3 Stove => Farm(5.8f, Floor, -3.1f);
        Vector3 In(Vector3 p) => farm.Scene(p);

        // ------------------------------------------------------------ the room

        /// <summary>What is in the farmhouse that can move. Built when somebody comes near, and gone when they have left.</summary>
        void Furnish()
        {
            room = new GameObject("Nico's room").transform;
            room.SetParent(transform, false);
            Transform Thing(string name, Action<Pen> draw, Vector3 at)
            {
                var t = new GameObject(name).transform;
                t.SetParent(room, false);
                t.localPosition = at;
                var pen = new Pen();
                draw(pen);
                Shown.Under(t, pen, name);
                return t;
            }
            leaf = Thing("Door", Nursery.Door, new Vector3(Farmhouse.Between, Floor, Farmhouse.DoorTo - 0.03f));
            cradle = Thing("Cradle", Nursery.Cradle, Cradle);
            sheet = Thing("Blanket", Nursery.Blanket, new Vector3(HerFeet.x - 0.10f, Mattress, HerFeet.z));
            kettle = Thing("Kettle", Nursery.Kettle, Vector3.zero);
            cloths = Thing("Sheets", Nursery.Sheets, Vector3.zero);
            child = Thing("Child", Nursery.Child, Vector3.zero);
            var lamp = new GameObject("Lamp").AddComponent<Light>();
            lamp.transform.SetParent(room, false);
            lamp.transform.localPosition = new Vector3(13.2f, Floor + 1.05f, -1.25f);
            lamp.type = LightType.Point; lamp.range = 8f; lamp.intensity = 3.4f; lamp.color = new Color(1f, 0.72f, 0.42f);
            // And one in the front room, for when Daniel Brown lives there
            hung = new GameObject("Lamp in the front room").AddComponent<Light>();
            hung.transform.SetParent(room, false);
            hung.transform.localPosition = Farmhouse.Hung - new Vector3(0f, 0.25f, 0f);
            hung.type = LightType.Point; hung.range = 8f; hung.intensity = 3.2f; hung.color = new Color(1f, 0.76f, 0.48f);
            // What it throws back from the south end of the room, so nobody stands in the dark there
            var back_ = new GameObject("Its light by the table").AddComponent<Light>();
            back_.transform.SetParent(hung.transform, false);
            back_.transform.localPosition = new Vector3(3.9f, 2.3f, -2.4f) - hung.transform.localPosition;
            back_.type = LightType.Point; back_.range = 5f; back_.intensity = 1.5f; back_.color = hung.color;
            hung.gameObject.SetActive(false);
            opened = Told.inside && !Told.summoned ? 1f : 0f;
            linen = water = false;
            baby = Told.nico ? Child.Asleep : Child.Unborn;
        }

        void Indoors(float dt)
        {
            bool here = Standing(farm) && Off(farm) < There;
            if (!here)
            {
                if (room != null && playing == null) { Destroy(room.gameObject); room = null; if (nico != null) Destroy(nico.gameObject); nico = null; }
                if (Told.Bedside && orion != null && playing == null) orion.gameObject.SetActive(false);
                party.Staying = Told.Bedside ? Friend : null;
                return;
            }
            if (room == null) Furnish();
            if (nico == null && catalog.Person("Nico") is WandererBody body) { nico = PrologueActor.Cast("Nico", body, transform); }
            room.SetPositionAndRotation(farm.at, Quaternion.Euler(0f, farm.turn, 0f));

            // From her trial on she is gone, and Daniel Brown keeps that door shut: the boy sleeps behind it
            bool shut = !Told.inside || Told.summoned;
            opened = Mathf.MoveTowards(opened, shut ? 0f : 1f, dt * 1.4f);
            leaf.localRotation = Quaternion.Euler(0f, -96f * Smooth(opened), 0f);
            bool born = baby != Child.Unborn;
            sheet.gameObject.SetActive(baby == Child.Unborn || baby == Child.Held || Told.timeSkip);
            cradle.localRotation = Quaternion.Euler(0f, 0f, baby == Child.Asleep ? Mathf.Sin(Time.time * 1.5f) * 4f : 0f);
            // By the bed once somebody has brought them.
            kettle.localPosition = water || born ? new Vector3(10.95f, Floor, -1.95f) : new Vector3(5.72f, Floor + 0.85f, -3.0f);
            cloths.localPosition = linen || born ? new Vector3(10.60f, Floor, -2.35f) : new Vector3(13.35f, Floor + 0.65f, 2.45f);
            Swaddle();
            if (Told.timeSkip) Tucked();
            if (nico != null && nico.gameObject.activeSelf == Told.summoned) nico.gameObject.SetActive(!Told.summoned);
            if (hung != null && hung.gameObject.activeSelf != Told.fled) hung.gameObject.SetActive(Told.fled);

            party.Staying = Told.Bedside ? Friend : null;
            if (playing == null)
            {
                if (Told.Bedside) { var o = Orion(); o.gameObject.SetActive(true); Kneel(o); }
                if (!Told.summoned) Lie(Told.nico);
                // The door is still shut.
                var q = farm.Local(player.at);
                if (shut && !Mine && q.x > Farmhouse.Between - 0.42f && q.x < Farmhouse.East && Mathf.Abs(q.z) < Farmhouse.Side && q.y < 2.8f)
                {
                    q.x = Farmhouse.Between - 0.42f;
                    var back = farm.Scene(q);
                    player.at.x = player.actor.ground.x = back.x; player.at.z = player.actor.ground.z = back.z;
                }
            }
        }

        Light hung;
        /// <summary>Two years old, and in the bed: asleep on his back, with the blanket up to his chest.</summary>
        void Tucked()
        {
            cradle.gameObject.SetActive(false);
            child.gameObject.SetActive(true);
            child.localScale = Vector3.one * 1.9f;
            child.SetPositionAndRotation(In(new Vector3(12.98f, Mattress + 0.11f, -2.75f)), Quaternion.Euler(0f, farm.turn, 0f));
            sheet.localPosition = new Vector3(12.05f, Mattress, -2.75f);
            sheet.localScale = new Vector3(0.96f, 0.72f + 0.02f * Mathf.Sin(Time.time * 1.6f), 0.95f);
        }

        void Swaddle()
        {
            child.gameObject.SetActive(baby != Child.Unborn);
            if (baby == Child.Unborn) return;
            if (baby == Child.Asleep || baby == Child.WithHer && nico == null) { child.SetPositionAndRotation(cradle.TransformPoint(new Vector3(0f, 0.46f, -0.04f)), cradle.rotation * Quaternion.Euler(0f, -90f, 0f)); return; }
            var who = baby == Child.Held ? player.actor : nico;
            float size = who.Body.Height / 1.85f;
            var chest = who.Bone("Chest").position;
            var turn = Quaternion.Euler(0f, who.yaw, 0f);
            // In the crook of the left arm, tilted towards their face.
            child.SetPositionAndRotation(chest + turn * new Vector3(-0.03f, 0.13f, 0.25f) * size, turn * Quaternion.Euler(-4f, 0f, 0f) * Quaternion.Euler(0f, 0f, -10f) * Quaternion.Euler(0f, 180f, 0f));
        }

        /// <summary>Nico, on her back with her head to the wall, or on the edge of the bed once it is over.</summary>
        void Lie(bool up)
        {
            if (nico == null) return;
            float t = Time.time;
            bool talks = speaking && speaker == Mother;
            nico.pace = -1f;
            // One hand in his, the other on her belly.
            if (!up)
            {
                nico.rightArm = (new Vector3(-8f, 1f, 41f), new Vector3(10f, 0f, 0f), held ? 1f : 0f);
                nico.leftArm = (new Vector3(10f, 39f, -12f), new Vector3(-74f, 6f, 8f), 1f);
            }
            else Cradles(nico, baby == Child.WithHer);
            if (up)
            {
                nico.supine = 0f; nico.seated = 1f;
                nico.ground = In(HerSeat);
                nico.yaw = farm.turn - 6f;
                nico.hunch = 7f + Mathf.Sin(t * 0.8f);
                nico.headPitch = (talks ? 2f + Mathf.Sin(t * 5.6f) * 2.2f : baby == Child.WithHer ? 19f : 12f) + Mathf.Sin(t * 0.5f) * 2f;
                nico.headYaw = baby == Child.WithHer ? talks ? -4f : -9f : -26f + Mathf.Sin(t * 0.4f) * 5f;
            }
            else
            {
                nico.seated = 0f; nico.supine = 1f;
                nico.ground = In(HerFeet);
                nico.yaw = farm.turn - 90f;
                nico.hunch = 0f;
                nico.headPitch = 13f + (talks ? Mathf.Sin(t * 6.4f) * 2.6f : 0f) + straining * (9f + Mathf.Sin(t * 27f) * 0.8f);
                nico.headYaw = Mathf.Sin(t * 0.9f) * 11f * (1f - straining) + 10f;
            }
            nico.Pose(Time.deltaTime);
            held = false;
        }

        /// <summary>Both arms under a child.</summary>
        static void Cradles(PrologueActor who, bool on)
        {
            who.leftArm = (new Vector3(-2f, 33f, -9f), new Vector3(-71f, 3f, 7f), on ? 1f : 0f);
            who.rightArm = (new Vector3(-2f, -33f, 11f), new Vector3(-71f, -7f, -2f), on ? 1f : 0f);
        }

        /// <summary>He is beside her and holds her hand. Comes before Lie.</summary>
        void Kneel(PrologueActor o)
        {
            held = true;
            o.pace = 0f; o.raise = 0f; o.onCall = false;
            o.kneel = 1f; o.lunge = 0.35f;
            o.leftArm = (new Vector3(-64f, 15f, 18f), new Vector3(20f, -2f, -20f), 1f);
            o.ground = In(Beside);
            o.yaw = farm.turn + 168f;
            Nod(o, speaking && speaker == Mascar);
            o.hunch += 13f;
            o.headPitch -= 9f;
            o.Pose(Time.deltaTime);
        }

        /// <summary>The wanderer, at the foot of the bed.</summary>
        void Attend()
        {
            var w = player.actor;
            w.kneel = 1f; w.lunge = baby == Child.Held ? 0f : 0.45f;
            Cradles(w, baby == Child.Held);
            w.headPitch = baby == Child.Held ? 24f : 8f;
            Pose(In(Kneels), farm.turn + 90f);
        }

        // ------------------------------------------------------------ sheets and water

        string IndoorOffer
        {
            get
            {
                if (room == null) return null;
                if (Told.nico) return Near(In(HerSeat), 1.9f) ? "Speak to Nico" : null;
                if (!linen && Near(Chest, 1.6f)) return "Take the clean sheets";
                if (!water && Near(Stove, 1.6f)) return "Take the kettle";
                return linen && water && Near(In(Kneels), 1.9f) ? "Kneel down by the bed" : null;
            }
        }

        void IndoorUse()
        {
            if (Told.nico) { playing = StartCoroutine(Again()); return; }
            if (!linen && Near(Chest, 1.6f)) { linen = true; ui.Gain("Clean sheets"); sound(step, 0.4f); }
            else if (!water && Near(Stove, 1.6f)) { water = true; ui.Gain("A kettle of hot water"); sound(Sounds.Clash(), 0.12f); }
            else playing = StartCoroutine(Delivery());
        }

        IEnumerator Again()
        {
            var line = StartCoroutine(Say(Mother, Naming[5].text, "Farm_9"));
            while (speaking) { Lie(true); yield return null; }
            yield return line;
            ui.Hush();
            playing = null;
        }

        // ------------------------------------------------------------ scenes

        bool held;
        /// <summary>Everybody in the room, for every frame of a scene.</summary>
        Action stage;

        IEnumerator Talk((string who, string text)[] lines, int from, string file, Action<int, float> each)
        {
            for (int i = 0; i < lines.Length && !skipped; i++)
            {
                int n = i;
                yield return Line(lines[i].who, lines[i].text, file + (from + i), t => { stage(); each(n, t); });
            }
            ui.Hush();
        }

        Vector3 HerFace => nico != null ? nico.Head.position : Farm(13.35f, Floor + 0.72f, -2.75f);

        void SeeHer(float t = 0f) => Film(Farm(12.30f + t * 0.02f, 1.52f, -1.86f), HerFace + new Vector3(0f, 0.02f, 0f), 34f);
        void SeeHim() => Film(Farm(11.95f, 1.42f, -2.55f), Orion().Head.position - new Vector3(0f, 0.04f, 0f), 40f);
        void SeeUs(float t = 0f) => Film(Farm(11.0f + t * 0.03f, 2.6f, -0.95f), Farm(12.6f, 0.7f, -2.45f), 54f);
        void SeeMe() => Film(Farm(12.95f, 1.62f, -3.25f), player.actor.Head.position - new Vector3(0f, 0.12f, 0f), 38f);

        /// <summary>They come in, and there is no time.</summary>
        IEnumerator Labour()
        {
            // Night has fallen by the time the door is open.
            if (PlanetSky.SunOver(farm.sight.Direction) > -6.0) PlanetSky.Seconds = PlanetSky.SecondsFor(farm.sight.Direction, -9.0, false);
            Told.inside = true;
            opened = 1f;
            Changed?.Invoke();
            skipped = false;
            blood.Clean();
            var o = Orion();
            o.gameObject.SetActive(true);
            o.lunge = 0f; o.kneel = 0f;
            Vector3 mine = Farm(9.9f, Floor, -0.6f), his = Farm(11.3f, Floor, -0.5f);
            stage = () => { Lie(false); Pose(mine, Look(mine, In(HerFeet))); o.kneel = 0f; o.lunge = 0f; Pose(o, Mascar, his, Look(his, turning ? mine : HerFace)); };
            stage();
            yield return new WaitForSeconds(0.4f);
            var open = StartCoroutine(Darken(0f, 1.2f));
            yield return Talk(InTime, 1, "Birth_", (n, t) =>
            {
                turning = n == 4 || n == 6;
                if (n == 0 && t < 2.4f) Film(Farm(8.6f + t * 0.06f, 2.35f, -2.75f), Farm(12.8f, 0.8f, -2.3f), 44f);
                else if (n == 0 || n == 2 || n == 5) SeeHer(t);
                else if (n == 1) Film(Farm(12.2f, 1.45f, -2.3f), o.Head.position, 34f);
                else { Close(o, 1.35f, turning ? 0.35f : -0.45f); Mind(); }
            });
            turning = false;
            StopCoroutine(open);
            Dark(0f);
            Release();
            Film(false);
            player.Put(mine + new Vector3(0f, 0.05f, 0f), farm.turn);
            Face?.Invoke(player.heading);
            party.Staying = Friend;
            party.Absent = false;
            ui.Notice("THE BABY IS COMING", "FETCH CLEAN SHEETS AND HOT WATER", 5f);
        }
        bool turning;

        IEnumerator Delivery()
        {
            party.Absent = Mine = true;
            skipped = false;
            whole = true;
            Film(true);
            var o = Orion();
            o.gameObject.SetActive(true);
            player.actor.Wield(null);
            stage = () => { Kneel(o); Lie(false); Attend(); };
            stage();
            heartRate = 1.2f; heartLoud = 0.35f;
            yield return Talk(Ready, 8, "Birth_", (n, t) => { if (n == 1 || n == 3) SeeHer(t); else if (n == 0 && t < 1.4f) SeeUs(t); else SeeHim(); });

            // Four times she has to be told when. Nothing can go wrong but the timing, and then she waits for the next one.
            if (!skipped) ui.Notice("WAIT UNTIL IT SAYS PUSH", Mobile.On ? "THEN TAP" : "THEN PRESS E", 5f);
            int number = 12;
            for (int i = 0; i < 4 && !skipped; i++)
            {
                yield return Push(i);
                if (i == 3) break;
                yield return Talk(Between_[i], number, "Birth_", (n, t) => { straining = Mathf.MoveTowards(straining, 0f, Time.deltaTime); if (i == 1 && n == 0) SeeHer(t); else SeeHim(); });
                number += Between_[i].Length;
            }

            // He is here, and he does not make a sound.
            straining = 0f;
            yield return Darken(1f, 0.25f);
            baby = Child.Held;
            for (float t = 0f; t < 0.5f; t += Time.deltaTime) { stage(); yield return null; }
            heartRate = 1.7f;
            var open = StartCoroutine(Darken(0f, 0.9f));
            if (!skipped)
            {
                yield return For(2.6f, t => { stage(); SeeMe(); });
                yield return Talk(Silence, 16, "Birth_", (n, t) => { if (n == 0) SeeHer(t); else SeeHim(); });
                yield return Rub();
            }
            // Not a cry, only a breath, and everybody's heart slows down again.
            heartRate = 0f;
            yield return For(2.4f, t => { stage(); SeeMe(); });
            yield return Talk(Breathes[..2], 18, "Birth_", (n, t) => { if (n == 0) SeeHim(); else SeeHer(t); });
            StopCoroutine(open);
            yield return Darken(1f, 0.9f);

            // A little later she sits up, with him in her arms.
            baby = Child.WithHer;
            var w = player.actor;
            w.kneel = w.lunge = 0f;
            Cradles(w, false);
            Vector3 mine = Farm(10.55f, Floor, 0.15f), his = Farm(12.0f, Floor, 0.35f);
            stage = () =>
            {
                Lie(true);
                Pose(mine, Look(mine, In(HerSeat)));
                w.headPitch = 7f;
                o.kneel = o.lunge = o.leftArm.much = 0f;
                Pose(o, Mascar, his, Look(his, In(HerSeat)));
                o.headPitch += 8f;
            };
            for (float t = 0f; t < 0.9f; t += Time.deltaTime) { stage(); yield return null; }
            open = StartCoroutine(Darken(0f, 1.4f));
            var her = nico != null ? nico : o;
            void Him(float t) => Film(child.position + farm.root.rotation * new Vector3(0.10f - t * 0.01f, 0.66f, 0.46f), child.position + new Vector3(-0.06f, 0.03f, 0f), 34f);
            yield return Talk(new[] { Breathes[2] }, 20, "Birth_", (n, t) => { if (t < 3.2f) Film(Farm(9.2f + t * 0.06f, 1.7f, -3.0f), Farm(12.15f, 1.0f, -1.1f), 42f); else Him(t - 3.2f); });
            yield return Talk(Naming, 4, "Farm_", (n, t) =>
            {
                switch (n)
                {
                    case 0: case 6: Over(o, her, -1f, 32f); break;
                    case 1: if (t > 4.4f) { Him(t - 4.4f); return; } Close(her, 1.25f, 0.25f); break;
                    case 2: Close(o, 1.2f, 0.25f, -0.04f, 28f); break;
                    case 3: Over(her, o, -1f, 28f); break;
                    case 4: Close(o, 1.5f, -0.35f); break;
                    default: Close(her, 1.4f, -0.3f); break;
                }
                Mind();
            });
            StopCoroutine(open);
            yield return Darken(1f, 1.4f);
            baby = Child.Asleep;
            Told.nico = true;
            Changed?.Invoke();
            whole = false;
            Film(false);
            ui.Card("THE NEXT MORNING", "NICO\u2019S HUSBAND NEVER CAME HOME", "Somewhere in Ad-Nostra there is a man who does not know yet that he has a son.");
            PlanetSky.Seconds = PlanetSky.SecondsFor(farm.sight.Direction, 14.0, true);
            save.works.rested = PlanetSky.Seconds;
            o.gameObject.SetActive(false);
            Release();
            Mine = true;
            for (float t = 0f; t < 6f; t += Time.deltaTime) { Lie(true); yield return null; }
            ui.Card(null);
            Mine = false;
            party.Staying = null;
            player.Put(On(Farm(-2.4f, 0.2f, 0.6f)), farm.turn - 90f);
            Friend?.who.Put(On(Farm(-1.6f, 0.2f, -1.1f)), farm.turn - 90f);
            party.Absent = false;
            Face?.Invoke(player.heading);
            Good?.Invoke(5, "Brought a child into the world");
            playing = null;
            yield return Darken(0f, 2f);
            Tell?.Invoke("LOOK FOR HIM IN AD-NOSTRA", "FIND DANIEL BROWN");
        }

        /// <summary>It builds up, and at its height she has to be told to push. Too early or too late, and it comes again.</summary>
        IEnumerator Push(int number)
        {
            float room = 1.35f;
            while (!skipped)
            {
                float rise = 2.1f + 0.5f * Mathf.Sin(number * 2.4f + room * 5f), said = 0f;
                bool early = false, now = false;
                for (float t = 0f; t < rise && !Skipping(); t += Time.deltaTime)
                {
                    stage();
                    straining = Mathf.MoveTowards(straining, 0.55f * t / rise, Time.deltaTime * 2f);
                    if ((said -= Time.deltaTime) <= 0f) { said = 1.1f; ui.Word("BREATHE", 0.8f); sound(gasp, 0.22f); }
                    if (number % 2 == 0) SeeHer(t); else SeeUs(t);
                    yield return null;
                    // On a phone the word that skips is also a tap.
                    if (Skipping()) break;
                    if (Onward()) { early = true; break; }
                }
                if (skipped) break;
                if (early) { ui.Word("NOT YET", 0.9f); yield return For(1.1f, t => { stage(); straining = Mathf.MoveTowards(straining, 0f, Time.deltaTime); SeeHer(t); }); continue; }
                ui.Word("PUSH!", room);
                sound(heart, 0.8f);
                for (float t = 0f; t < room && !now && !Skipping(); t += Time.deltaTime)
                {
                    stage();
                    straining = Mathf.MoveTowards(straining, 0.75f, Time.deltaTime * 3f);
                    SeeHer(t);
                    yield return null;
                    now = !Skipping() && Onward();
                }
                if (skipped) break;
                if (!now)
                {
                    // Easier every time.
                    room = Mathf.Min(room + 0.6f, 3f);
                    ui.Word("WAIT FOR THE NEXT ONE", 1.1f);
                    yield return For(1.3f, t => { stage(); straining = Mathf.MoveTowards(straining, 0f, Time.deltaTime); SeeHer(t); });
                    continue;
                }
                ui.Word("GOOD", 1f);
                sound(gasp, 0.6f);
                jolt = 0.35f;
                yield return For(1.7f, t => { stage(); straining = Mathf.MoveTowards(straining, t < 1.2f ? 1f : 0.3f, Time.deltaTime * 4f); if (t < 1.1f) SeeHer(t); else SeeMe(); });
                break;
            }
            ui.Word("", 0f);
        }

        /// <summary>With the cloth, over his back, until he makes up his mind.</summary>
        IEnumerator Rub()
        {
            const int Enough = 7;
            ui.Notice("RUB HIS BACK", Mobile.On ? "TAP, AND KEEP TAPPING" : "PRESS E, AND KEEP PRESSING", 6f);
            float rubbed = 0f, quiet = 0f;
            int done = 0;
            for (float t = 0f; done < Enough && t < 25f && !Skipping(); t += Time.deltaTime)
            {
                rubbed = Mathf.MoveTowards(rubbed, 0f, Time.deltaTime * 3f);
                stage();
                player.actor.sway = Mathf.Sin(rubbed * Mathf.PI) * 2.5f;
                Film(Farm(12.05f, 1.62f, -2.35f), child.position + new Vector3(0f, 0.05f + 0.01f * rubbed, 0f), 36f - done * 0.9f);
                yield return null;
                if (Skipping()) break;
                if ((quiet -= Time.deltaTime) > 0f || !Onward()) continue;
                quiet = 0.22f;
                rubbed = 1f;
                done++;
                sound(step, 0.14f);
            }
            player.actor.sway = 0f;
        }
    }
}
