using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Random = UnityEngine.Random;

namespace Nostravector
{
    /// <summary>
    /// The Salt Lantern. Daniel Brown stands in its far corner with a woman who is not Nico: Tigris, who is only called the spy here. Orion goes for him, and the player fights it out as Orion,
    /// with the regulars along the walls and MC Irie shouting from the bar. The woman works for somebody in New London: before anybody asks her
    /// name she has made her report, and the Federation is at the door. Words, recordings and music are from the browser game, all but her report, which was written and recorded for this one.
    /// </summary>
    public partial class Escape
    {
        static readonly (string who, string text)[] Caught =
        {
            (Mascar, "Daniel?"),
            (Daniel, "Orion?! Wait. Wait, this isn\u2019t what it looks like."),
            (Mascar, "Your wife is lying in that farmhouse with your newborn son in her arms."),
            (Mascar, "And you are here.")
        };
        const string Screamed = "Get off him! Somebody help!", Avenged = "That\u2019s for Nico.", Leaving = "Come on. He can explain the rest to her himself when he wakes up.";
        /// <summary>What the woman says at the door. New in this game; the recording is Cantina_8.mp3.</summary>
        const string Reported = "It\u2019s done, General. Both of them, in front of everybody. You can send your guards in.";

        /// <summary>Whoever is in her ear. It is Thomas Hawthorne, and nobody is told so before New London.</summary>
        const string Unknown = "????";
        /// <summary>What he has to say to that, also new in this game: General_1.mp3 to General_5.mp3.</summary>
        static readonly string[] Praise =
        {
            "Well done, whore.",
            "The farmer was never worth anything. The old man is. And so is whatever he dragged in off that ferry.",
            "My guards are already in the street. Walk out before they walk in, and don\u2019t look back.",
            "You were never in that cantina. He never learned your name, and neither will anybody else.",
            "Your money is where it always is, bitch. Don\u2019t call me again. When I want you, I\u2019ll send for you."
        };

        static readonly (string who, string text)[] Seized =
        {
            (Officer, "Federation Guard! Nobody move!"),
            (Officer, "You. And you, old man. Hands where I can see them."),
            (Mascar, "He had it coming."),
            (Officer, "That\u2019s for the Federation to decide. A beating in a Federation port is a matter for New London."),
            (Mascar, "New London? For a fight in a cantina?"),
            (Officer, "For a man who nearly died on the floor of one. Move.")
        };

        /// <summary>MC Irie, in the order of the recordings Irie_1.mp3 to Irie_20.mp3.</summary>
        static readonly string[] Hype =
        {
            "Wha gwan, Salt Lantern! Tonight: one grandfather, one liar! Mek some NOISE!",
            "Bwoy! Yuh feel dat one?",
            "Lick him again, Orion!",
            "Him a get mash up!",
            "Wicked! Wicked!",
            "Bumbaclaat combo! Di old man nuh done yet!",
            "One, two, THREE! Rassclaat, seen!",
            "Him BODY slam him! Bloodclaat, mi cyaan believe it!",
            "Up an\u2019 DOWN! Lawd have mercy, raas!",
            "Him DROP! Get up, Daniel, yuh bumbaclaat!",
            "Daniel pon di bloodclaat floor! Count him, somebody!",
            "Rassclaat! Careful, old man, keep yuh guard up!",
            "Bumbaclaat, Daniel have some fight inna him!",
            "Him block it! Raas, smart, smart.",
            "Di old man a BURN! Bloodclaat, him ready fi di big one!",
            "OHHHH! BUMBACLAAT! Dat a di END a dat!",
            "K.O.! Daniel Brown, yuh rassclaat DONE fi di night!",
            "Orion drop! Bloodclaat! Run it back, run it back!",
            "Bumbaclaat! Him lick him so hard, mi feel it from up yah!",
            "Lights out, bloodclaat! Somebody pick him up off di floor!"
        };
        /// <summary>Which of them fit what has just happened.</summary>
        static readonly Dictionary<string, int[]> Fits = new Dictionary<string, int[]>
        {
            ["open"] = new[] { 1 }, ["big"] = new[] { 2, 3, 4, 5, 19 }, ["combo"] = new[] { 6, 7 }, ["slam"] = new[] { 8, 9 }, ["down"] = new[] { 10, 11 }, ["hurt"] = new[] { 12, 13 },
            ["block"] = new[] { 14 }, ["rageOn"] = new[] { 15 }, ["finish"] = new[] { 16 }, ["ko"] = new[] { 17, 20 }, ["lost"] = new[] { 18 }
        };

        class Regular { public string name; public Vector2 at; public float up; public int armour, trim, skin; public bool she; }
        static readonly Regular[] Regulars =
        {
            new Regular { name = Irie, at = new Vector2(-94.6f, 16.8f), up = 1.02f, armour = 0xD9302A, trim = 0xF0F0F0, skin = 5 },
            new Regular { name = "REGULAR 1", at = new Vector2(-89.0f, 9.1f), armour = 0x8F3A2A, trim = 0xD9C4A0, skin = 2 },
            new Regular { name = "REGULAR 2", at = new Vector2(-97.1f, 12.6f), armour = 0x3F6F8F, trim = 0xE8DCC6, skin = 3 },
            new Regular { name = "REGULAR 3", at = new Vector2(-87.0f, 11.4f), armour = 0x5B7A4B, trim = 0x2B2F36, skin = 4, she = true },
            new Regular { name = "REGULAR 4", at = new Vector2(-96.9f, 15.2f), armour = 0xC9A24A, trim = 0x2B2F36, skin = 5 },
            new Regular { name = "REGULAR 5", at = new Vector2(-86.9f, 13.6f), armour = 0xE8DCC6, trim = 0x3D4F7A, skin = 1 },
            new Regular { name = "REGULAR 6", at = new Vector2(-94.4f, 9.0f), armour = 0x7D5A44, trim = 0xC9A24A, skin = 4 },
            new Regular { name = "REGULAR 7", at = new Vector2(-96.6f, 9.6f), armour = 0x9959C5, trim = 0x2B2F36, skin = 3, she = true }
        };
        /// <summary>Where the Federation's soldiers come to a stand, the officer first.</summary>
        static readonly Vector2[] Posts = { new Vector2(-91.9f, 10.9f), new Vector2(-89.6f, 11.8f), new Vector2(-94.1f, 11.9f), new Vector2(-90.7f, 9.6f) };
        static string Squad(int i) => i == 0 ? Officer : "HFOS GUARD " + i;
        static int Watch => PhoneGraphics.Sparing ? 2 : Posts.Length;

        static readonly Vector2 Corner = new Vector2(-88.4f, 16.4f), Nearby = new Vector2(-88.02f, 16.86f), Away_ = new Vector2(-86.95f, 17.8f);

        Brawl brawl;
        Coroutine gathering;
        bool gathered;
        Light[] lit;
        /// <summary>The player has Orion's fists.</summary>
        public bool Brawling { get; private set; }
        /// <summary>What the thumbs ask for, on a touch screen.</summary>
        public Func<Fists> Thumbs;
        /// <summary>The big move is ready.</summary>
        public bool Raging => brawl != null && brawl.Fury >= 1f;

        // ------------------------------------------------------------ before anybody comes in

        /// <summary>Called while Daniel is in there. They are dressed one by one, on the way to the door, so nothing stutters at it.</summary>
        void Lantern(float dt, bool free, bool here, Vector3 q)
        {
            float far = new Vector2(q.x - AdNostra.Ring.x, q.z - AdNostra.Ring.y).magnitude;
            if (!here || far > 110f) { if (gathered && playing == null) Scatter(); return; }
            if (!gathered && gathering == null && far < 80f) gathering = StartCoroutine(Gather());
            if (!gathered || playing != null) return;
            bool near = far < 45f;
            Company(near, dt, 0.2f);
            foreach (string name in new[] { Daniel, Spy }) if (Extra(name).gameObject.activeSelf != near) Extra(name).gameObject.SetActive(near);
            if (near) Embrace(dt);
            if (free && !camp.Driving && !player.airborne && AdNostra.Inside(q, 0.35f)) playing = StartCoroutine(SaltLantern());
        }

        IEnumerator Gather()
        {
            Enter(Daniel, Farmer(), Mason.Hex(0x6A7A4B), Mason.Hex(0x4A3A2A));
            yield return null;
            // Tigris, as she is on the bridge of the Cygnus. Nobody here knows her name
            if (EnterKnown(Spy, "Tigris") is PrologueActor spy) spy.Body.WearCape(false);
            else Enter(Spy, new WandererLook { species = Species.Human, gender = Gender.Female, outfit = 1, face = 0, hairStyle = 1, hair = 1, skin = 2 }, Mason.Hex(0x8F2F5A), Mason.Hex(0x2B2F36));
            yield return null;
            for (int i = 0; i < (PhoneGraphics.Sparing ? 4 : Regulars.Length); i++)
            {
                var r = Regulars[i];
                if (r.name == Irie && EnterKnown(Irie, "Irie") != null) { yield return null; continue; }
                Enter(r.name, Regular_(i), Mason.Hex(r.armour), Mason.Hex(r.trim));
                yield return null;
            }
            for (int i = 0; i < Watch; i++) { Soldier(Squad(i)); yield return null; }
            Lamps();
            gathered = true;
            gathering = null;
        }

        int Man(string outfit) => Mathf.Max(0, Array.FindIndex(catalog[Species.Human].maleWardrobe.outfits, o => o.name == outfit));
        int Visage(string face) => Mathf.Max(0, Array.FindIndex(catalog[Species.Human].maleWardrobe.faces, f => f.name == face));
        /// <summary>Daniel Brown, here and in his farmhouse.</summary>
        WandererLook Farmer() => new WandererLook { species = Species.Human, gender = Gender.Male, outfit = Man("Young Orion"), face = Visage("Thomas"), hairStyle = 2, hair = 2, skin = 4 };
        WandererLook Regular_(int i)
        {
            var r = Regulars[i];
            return new WandererLook
            {
                species = Species.Human, gender = r.she ? Gender.Female : Gender.Male, skin = r.skin, hair = 1 + i % 3, beard = i % 2 == 0,
                outfit = r.she ? i % 2 : Man(i % 2 == 0 ? "James" : "Young Orion"), face = r.she ? 1 + i % 2 : Visage(new[] { "Young Orion", "Darius", "James", "Croxian" }[i % 4]), hairStyle = i % 5
            };
        }

        /// <summary>The lamps over the tables, for real.</summary>
        void Lamps()
        {
            lit = new Light[PhoneGraphics.Sparing ? 2 : AdNostra.Hung.Length];
            for (int i = 0; i < lit.Length; i++)
            {
                lit[i] = new GameObject("Cantina lamp").AddComponent<Light>();
                lit[i].transform.SetParent(transform, false);
                lit[i].type = LightType.Point; lit[i].range = 9f; lit[i].intensity = PhoneGraphics.Sparing ? 4f : 2.6f; lit[i].color = new Color(1f, 0.74f, 0.46f);
            }
        }

        /// <summary>Closing time.</summary>
        void Scatter()
        {
            if (gathering != null) StopCoroutine(gathering);
            gathering = null;
            gathered = false;
            Leaves();
            if (lit != null) foreach (var l in lit) if (l != null) Destroy(l.gameObject);
            lit = null;
        }

        /// <summary>The two of them have eyes for nobody else.</summary>
        void Embrace(float dt)
        {
            PrologueActor d = Extra(Daniel), s = Extra(Spy);
            Vector3 a = Town(Corner.x, Corner.y), b = Town(Nearby.x, Nearby.y);
            foreach (var (who, at, other) in new[] { (d, a, b), (s, b, a) })
            {
                Arms_(who, who == d ? 52f : 70f, who == d ? -10f : -14f, who == d ? 48f : 42f);
                who.pace = 0f;
                who.ground = at;
                who.yaw = Look(at, other);
                who.headPitch = 4f + Mathf.Sin(Time.time * 0.9f) * 2f;
                who.headYaw = who == d ? 9f : -9f;
                who.hunch = 5f;
                who.Pose(dt);
            }
        }

        /// <summary>Those along the walls, and the one on the bar who never stands still.</summary>
        /// <param name="noise">How excited they are, 0 to 1.</param>
        void Company(bool on, float dt, float noise)
        {
            for (int i = 0; i < (lit?.Length ?? 0); i++) { lit[i].enabled = on; if (on) lit[i].transform.position = AdNostra.Scene(harbour, AdNostra.Hung[i].x, AdNostra.Hung[i].y - 0.25f, AdNostra.Hung[i].z); }
            var middle = Town(AdNostra.Ring.x, AdNostra.Ring.y);
            foreach (var r in Regulars)
            {
                if (!(Extra(r.name) is PrologueActor who) || who == null) continue;
                bool mc = r.name == Irie;
                // He sits at a table and has other things on his mind (Affairs.cs)
                if (mc && plotting) continue;
                var at = Town(r.at.x, r.at.y, AdNostra.RoomFloor + r.up);
                // Nobody stands between the camera and the fight.
                bool seen = on && !(Shot is (Vector3 eye, Vector3, float) && (Flat(eye) - Flat(at)).sqrMagnitude < (mc ? 0.3f : 1.1f));
                if (who.gameObject.activeSelf != seen) who.gameObject.SetActive(seen);
                if (!seen) continue;
                float t = Time.time * (mc ? 7f : 4.6f) + r.at.x * 3f + r.at.y;
                who.pace = 0f;
                who.ground = at + new Vector3(0f, Mathf.Max(0f, Mathf.Sin(t)) * 0.06f * noise, 0f);
                who.yaw = Look(at, middle);
                who.headPitch = mc ? 10f : 2f;
                who.headYaw = Mathf.Sin(t * 0.3f) * 6f;
                pumped = mc ? Mathf.MoveTowards(pumped, 0f, dt * 1.5f) : pumped;
                if (mc)
                {
                    // One arm pumps, the other one points.
                    who.rightArm = (new Vector3(-140f - 24f * Mathf.Sin(t * 1.4f) * noise - 16f * pumped, 0f, 12f), new Vector3(-28f, 0f, 0f), 1f);
                    who.leftArm = (new Vector3(-86f, 0f, -14f), new Vector3(-14f, 0f, 0f), 1f);
                }
                else
                {
                    float up = noise > 0.5f ? 1f : 0f;
                    who.leftArm = (new Vector3(-84f - 62f * Mathf.Max(0f, Mathf.Sin(t)), 0f, -14f), new Vector3(-36f, 0f, 0f), Mathf.MoveTowards(who.leftArm.much, up, dt * 3f));
                    who.rightArm = (new Vector3(-84f - 62f * Mathf.Max(0f, Mathf.Sin(t + 1.3f)), 0f, 14f), new Vector3(-36f, 0f, 0f), Mathf.MoveTowards(who.rightArm.much, up, dt * 3f));
                }
                who.Pose(dt);
            }
        }
        float pumped;

        // ------------------------------------------------------------ the scene

        IEnumerator SaltLantern()
        {
            party.Absent = Quiet = Mine = true;
            skipped = false;
            if (camp.Building) camp.ToggleBuilding();
            Sheathe();
            Film(true);
            PrologueActor o = Orion(), d = Extra(Daniel), s = Extra(Spy), w = player.actor;
            Fresh(w);
            Fresh(o);
            o.gameObject.SetActive(true);
            Vector3 mine = Town(-92.3f, 9.5f), corner = Town(Corner.x, Corner.y), aside = Town(Away_.x, Away_.y), out_ = Town(-89.2f, 15.4f), goes = Town(-91.2f, 13.4f);
            o.ground = Town(-93.4f, 9.3f);
            o.yaw = Look(o.ground, corner);
            for (int i = 0; i < Caught.Length && !skipped; i++)
            {
                int n = i;
                yield return Line(Caught[i].who, Caught[i].text, "Cantina_" + (i + 1), t =>
                {
                    float dt = Time.deltaTime;
                    Company(true, dt, 0.2f);
                    Pose(mine, Look(mine, d.ground));
                    if (n == 0) Embrace(dt);
                    else
                    {
                        // Caught: they spring apart, and he puts his hands up.
                        Arms_(d, 92f, 16f, 46f, n == 1 ? Smooth(Part(t, 0f, 0.35f)) : 1f);
                        s.leftArm.much = s.rightArm.much = Mathf.MoveTowards(s.leftArm.much, 0f, dt * 5f);
                        Walks(d, Daniel, n < 3 ? corner : out_, 1.2f, Look(d.ground, o.ground), false);
                        Walks(s, Spy, aside, 2.2f, Look(s.ground, o.ground), false);
                    }
                    Walks(o, Mascar, n < 3 ? o.ground : goes, 1.9f, Look(o.ground, d.ground), false);
                    if (n == 0) Shot = (Town(-92.7f, 8.95f + 0.5f * t, 1.78f), Town(-88.2f, 16.6f, 1.42f), 44f);
                    else if (n == 1) Shot = (Town(-90.5f + 0.05f * t, 14.3f, 1.62f), d.Head.position, 40f);
                    else if (n == 2) Close(o, 1.55f - t * 0.05f, 0.45f);
                    else Shot = (Town(-93.0f, 15.3f, 1.32f), o.Head.position - new Vector3(0f, 0.05f, 0f), 42f);
                });
            }
            ui.Hush();
            yield return Fists_(o, d, s, goes, out_);
            yield return Afterwards(o, d, s);
            Told.daniel = true;
            Changed?.Invoke();
            yield return Arrest(o, d);
        }

        // ------------------------------------------------------------ the fight

        static string Hands => Gamepad.current != null && Gamepad.current.wasUpdatedThisFrame
            ? "X  PUNCH     Y  UPPERCUT     B  GRAB AND SLAM     LT  BLOCK     RT  RAGE"
            : "WASD  MOVE     CLICK  PUNCH     RIGHT CLICK  UPPERCUT     E  GRAB AND SLAM     SHIFT  BLOCK     F  RAGE, WHEN IT IS FULL";

        Fists ReadFists()
        {
            var f = Thumbs?.Invoke() ?? default;
            var k = Keyboard.current;
            if (k != null)
            {
                f.move += new Vector2((k.dKey.isPressed || k.rightArrowKey.isPressed ? 1f : 0f) - (k.aKey.isPressed || k.leftArrowKey.isPressed ? 1f : 0f), (k.wKey.isPressed || k.upArrowKey.isPressed ? 1f : 0f) - (k.sKey.isPressed || k.downArrowKey.isPressed ? 1f : 0f));
                f.punch |= k.jKey.wasPressedThisFrame;
                f.upper |= k.kKey.wasPressedThisFrame;
                f.grab |= k.lKey.wasPressedThisFrame || k.eKey.wasPressedThisFrame;
                f.rage |= k.fKey.wasPressedThisFrame || k.qKey.wasPressedThisFrame;
                f.block |= k.leftShiftKey.isPressed || k.spaceKey.isPressed;
            }
            var m = Mouse.current;
            if (m != null && !Mobile.On) { f.punch |= m.leftButton.wasPressedThisFrame; f.upper |= m.rightButton.wasPressedThisFrame; }
            var p = Gamepad.current;
            if (p != null)
            {
                f.move += p.leftStick.ReadValue();
                f.punch |= p.buttonWest.wasPressedThisFrame;
                f.upper |= p.buttonNorth.wasPressedThisFrame;
                f.grab |= p.buttonEast.wasPressedThisFrame;
                f.rage |= p.rightTrigger.wasPressedThisFrame || p.rightShoulder.wasPressedThisFrame;
                f.block |= p.leftTrigger.isPressed || p.leftShoulder.isPressed || p.buttonSouth.isPressed;
            }
            f.move = Vector2.ClampMagnitude(f.move, 1f);
            return f;
        }

        /// <summary>Keeps whoever fights, and the camera, inside the four walls, off the bar and out of the tables.</summary>
        Vector2 InTheRoom(Vector2 p)
        {
            var q = AdNostra.Local(harbour, new Vector3(p.x, harbour.at.y, p.y));
            float x = Mathf.Clamp(q.x, AdNostra.RoomWest + 0.4f, AdNostra.RoomEast - 0.4f), z = Mathf.Clamp(q.z, AdNostra.RoomFront + 0.45f, AdNostra.RoomBack - 0.4f);
            if (x < -90.9f && z > 15.5f) z = 15.5f;
            foreach (var table in AdNostra.Tables)
            {
                var off = new Vector2(x, z) - table;
                if (off.magnitude < 0.95f) { off = off.sqrMagnitude > 1e-4f ? off.normalized : Vector2.up; x = table.x + off.x * 0.95f; z = table.y + off.y * 0.95f; }
            }
            var s = Town(x, z);
            return new Vector2(s.x, s.z);
        }

        /// <summary>MC Irie has something to say about it. He finishes his sentences, unless it is really big.</summary>
        void Cry(string about, bool now)
        {
            if (!Fits.TryGetValue(about, out var some) || !now && (Time.time < cryAt || about == "big" && Random.value < 0.35f)) return;
            int n = some[Random.Range(0, some.Length)];
            if (n == cried && some.Length > 1) n = some[(Array.IndexOf(some, n) + 1) % some.Length];
            cried = n;
            pumped = 1f;
            Heard_(Irie, Hype[n - 1], "Irie_" + n);
            cryAt = barkUntil + 1.2f;
        }
        float cryAt;
        int cried;

        /// <summary>Somebody shouts while the fight goes on.</summary>
        void Heard_(string who, string text, string file)
        {
            var clip = Resources.Load<AudioClip>("Ferry/" + file);
            float length = clip != null ? clip.length : text.Length * 0.058f + 1.1f;
            if (clip != null) { voice.clip = clip; voice.volume = GameSettings.Master; voice.Play(); }
            if (FaceOf(who) is WandererBody face && face != null) face.Speak(voice, text, length);
            ui.Speak(who);
            ui.Type(text, text.Length);
            barkUntil = Time.time + length + 0.5f;
        }

        IEnumerator Fists_(PrologueActor o, PrologueActor d, PrologueActor s, Vector3 his, Vector3 theirs)
        {
            Film(false);
            skipped = false;
            score.clip = Resources.Load<AudioClip>("Ferry/Brawl");
            if (score.clip != null) score.Play();
            scoreTo = 1f;
            for (int round = 0; ; round++)
            {
                blood.Clean();
                Fresh(o);
                Fresh(d);
                Fresh(s);
                float noise = 0.7f;
                bool pooled = false, screamed = round > 0;
                brawl = new Brawl(o, d, his, theirs, Town(AdNostra.Ring.x, AdNostra.Ring.y), 3.1f, InTheRoom, sound)
                {
                    Shout = (about, now) => { noise = 1f; Cry(about, now); },
                    Word = (text, seconds) => ui.Word(text, seconds),
                    Combo = ui.Combo,
                    Landed = (at, hard) => blood.Spray(at, new Vector3(Random.Range(-1f, 1f), 0.5f + hard, Random.Range(-1f, 1f)), 3 + (int)(11f * hard), 0.45f)
                };
                Brawling = true;
                ui.Brawl(true, Hands);
                if (round == 0) ui.Notice("YOU ARE ORION MASCAR", "PUT DANIEL BROWN DOWN", 3.6f);
                cryAt = 0f;
                if (round == 0) Cry("open", true); else barkUntil = 0f;
                var mine = Town(-92.3f, 9.3f);
                while (!brawl.Finished)
                {
                    float dt = Mathf.Min(Time.deltaTime, 0.05f);
                    // A menu is open.
                    if (dt <= 0f) { yield return null; continue; }
                    brawl.Tick(dt, ReadFists());
                    jolt = Mathf.Max(jolt, brawl.TakeJolt());
                    Shot = brawl.Shot;
                    ui.Brawling(brawl.Mine, brawl.Theirs, brawl.Fury);
                    ui.Red = 0.30f * Mathf.Clamp01(1f - brawl.Mine * 3f);
                    noise = Mathf.MoveTowards(noise, brawl.Over ? 1f : 0.7f, dt * 0.4f);
                    Company(true, dt, noise);
                    bool room = (Flat(brawl.Shot.eye) - Flat(mine)).sqrMagnitude > 1.1f;
                    if (player.actor.gameObject.activeSelf != room) player.actor.gameObject.SetActive(room);
                    Pose(mine, Look(mine, d.ground));
                    Walks(s, Spy, Town(Away_.x, Away_.y), 1f, Look(s.ground, d.ground), false);
                    Arms_(s, 62f, -8f, 112f, 0.9f);
                    foreach (var b in new[] { o, d }) if (b.Stepped) sound(step, 0.1f);
                    if (!screamed && barkUntil > 0f && Time.time > barkUntil - 0.2f) { screamed = true; Heard_(Spy, Screamed, "Cantina_5"); cryAt = barkUntil + 0.6f; }
                    if (barkUntil > 0f && Time.time > barkUntil) { barkUntil = 0f; ui.Hush(); }
                    if (brawl.Over && !pooled) { pooled = true; var down = brawl.Won ? d : o; blood.Pool(down.ground - Quaternion.Euler(0f, down.yaw, 0f) * new Vector3(0f, -0.015f, 1.3f), 0.8f, 5f); }
                    yield return null;
                }
                Brawling = false;
                ui.Red = 0f;
                if (brawl.Won) break;
                yield return Darken(1f, 0.6f);
                ui.Brawl(false);
                ui.Hush();
                ui.Notice("ORION IS DOWN", "RUN IT BACK", 2.4f);
                yield return new WaitForSeconds(1.6f);
                StartCoroutine(Darken(0f, 0.6f));
            }
            brawl = null;
            ui.Brawl(false);
            barkUntil = 0f;
            scoreTo = 0.25f;
            player.actor.gameObject.SetActive(true);
        }

        /// <summary>He stays where he fell.</summary>
        void Floored(PrologueActor who)
        {
            who.supine = 1f;
            who.pace = -1f;
            who.leftArm.much = who.rightArm.much = 0f;
            who.headPitch = 0f;
            who.headYaw = 20f;
            who.Pose(Time.deltaTime);
        }

        IEnumerator Afterwards(PrologueActor o, PrologueActor d, PrologueActor s)
        {
            Film(true);
            Fresh(o);
            Vector3 lies = d.ground, chest = lies - Quaternion.Euler(0f, d.yaw, 0f) * new Vector3(0f, 0f, 1.1f), mine = Town(-93.4f, 12.6f), aside = Town(Away_.x, Away_.y), door = Town(-91.9f, 9.2f), street = Town(-92f, 4.4f);
            o.ground = new Vector3(o.ground.x, lies.y, o.ground.z);
            void Rest(float noise)
            {
                Company(true, Time.deltaTime, noise);
                Floored(d);
                Pose(mine, Look(mine, o.ground));
            }
            yield return Line(Mascar, Avenged, "Cantina_6", t => { Rest(0.3f); Walks(o, Mascar, o.ground, 1f, Look(o.ground, chest), false); Walks(s, Spy, aside, 1f, Look(s.ground, d.ground), false); Close(o, 1.5f, 0.4f, -0.12f); Mind(); });
            bool slips = false;
            if (!skipped) yield return Line(Mascar, Leaving, "Cantina_7", t =>
            {
                Rest(0.15f);
                Walks(o, Mascar, o.ground, 1f, Look(o.ground, mine), false);
                // Behind their backs she makes for the door.
                s.leftArm.much = s.rightArm.much = Mathf.MoveTowards(s.leftArm.much, 0f, Time.deltaTime * 3f);
                slips |= Walks(s, Spy, slips ? door : Town(-87.2f, 11.9f), 2.3f, Look(s.ground, door), false);
                Over(o, player.actor, 1f, 36f);
                Mind();
            });
            if (!skipped)
            {
                s.ground = Town(-90.2f, 9.3f);
                yield return Line(Spy, Reported, "Cantina_8", t =>
                {
                    Rest(0f);
                    Walks(o, Mascar, o.ground, 1f, Look(o.ground, mine), false);
                    // Two fingers to her ear.
                    s.rightArm = (new Vector3(-64f, 0f, 34f), new Vector3(-134f, 0f, 0f), Smooth(Part(t, 0.3f, 0.8f)));
                    Walks(s, Spy, door, 1.4f, Look(door, street) + 24f, false);
                    if (t < 1.6f) Shot = (Town(-93.5f, 10.7f, 1.62f), s.Head.position, 38f);
                    else Shot = (Town(-91.0f - t * 0.03f, 8.95f, 1.6f), s.Head.position, 34f);
                });
            }
            // And the answer in her ear. The two of them behind her hear none of it.
            for (int i = 0; i < Praise.Length && !skipped; i++)
            {
                int n = i;
                yield return Line(Unknown, Praise[i], "General_" + (i + 1), t =>
                {
                    Rest(0f);
                    Walks(o, Mascar, o.ground, 1f, Look(o.ground, mine), false);
                    s.rightArm = (new Vector3(-64f, 0f, 34f), new Vector3(-134f, 0f, 0f), 1f);
                    Walks(s, Spy, door, 1.4f, Look(door, street) + (n == 0 ? 24f : 40f), false);
                    // The first line goes home, and she does not let it show for long.
                    s.headPitch = n == 0 ? 12f * Smooth(Part(t, 0.5f, 1.2f)) : 3f;
                    s.Pose(0f);
                    if (n == 0) Close(s, 1.15f - t * 0.03f, 0.35f, 0f, 30f);
                    else if (n == 1) Shot = (Town(-91.5f, 8.75f, 1.5f), Vector3.Lerp(s.Head.position, o.Head.position, 0.55f), 46f);
                    else if (n == 2) Shot = (Town(-93.1f, 10.1f, 1.66f), s.Head.position, 38f);
                    else if (n == 3) Close(s, 1.3f, -0.45f, 0f, 32f);
                    else Shot = (Town(-91.0f, 8.95f, 1.6f), s.Head.position, 32f - t * 0.4f);
                    if (n == 0 || n == 3) Mind();
                });
            }
            ui.Hush();
            if (!skipped)
            {
                yield return For(1.8f, t =>
                {
                    Rest(0f);
                    s.rightArm.much = Mathf.MoveTowards(s.rightArm.much, 0f, Time.deltaTime * 3f);
                    Walks(o, Mascar, o.ground, 1f, Look(o.ground, mine), false);
                    Walks(s, Spy, street, 2.8f, 0f, false);
                    Shot = (Town(-90.6f, 13.2f, 1.7f), Town(-92f, 8.3f, 1.3f), 44f);
                });
            }
            ui.Notice("SHE IS GONE BEFORE ANYONE CAN ASK HER NAME", "WHO IS THE GENERAL?", 4.5f);
            s.gameObject.SetActive(false);
        }

        // ------------------------------------------------------------ the Federation

        IEnumerator Arrest(PrologueActor o, PrologueActor d)
        {
            skipped = false;
            scoreTo = 0f;
            Vector3 mine = Town(-92.9f, 13.6f), his = Town(-91.4f, 14.2f);
            var squad = new List<(PrologueActor who, Transform gun, Vector3 to)>();
            for (int i = 0; i < Watch; i++)
            {
                var g = Soldier(Squad(i));
                Fresh(g);
                g.gameObject.SetActive(true);
                g.ground = Town(AdNostra.RoomDoor + (i % 2) * 0.5f, 5.6f - i * 1.1f);
                g.yaw = Look(g.ground, mine);
                squad.Add((g, Rifle(), Town(Posts[i].x, Posts[i].y)));
            }
            PrologueActor first = squad[0].who;
            float surrender = 0f;
            void Everybody()
            {
                float dt = Time.deltaTime;
                Company(true, dt, 0f);
                Floored(d);
                for (int i = 0; i < squad.Count; i++)
                {
                    var (who, gun, to) = squad[i];
                    // In through the door first, and then to their places.
                    bool inside = AdNostra.Local(harbour, who.ground).z > 8.7f;
                    who.raise = 1f;
                    who.leftArm = (new Vector3(-64f, 0f, 26f), new Vector3(-40f, 0f, 0f), 1f);
                    Walks(who, i == 0 ? Officer : "", inside ? to : Town(AdNostra.RoomDoor, 8.9f), 3.6f, Look(who.ground, i % 2 == 1 ? his : mine), false);
                    gun.SetPositionAndRotation(who.Palm, Quaternion.Euler(-3f, who.yaw, 0f));
                }
                Arms_(o, 158f, 20f, 26f, surrender);
                Walks(o, Mascar, his, 1.4f, Look(his, first.ground), false);
                Arms_(player.actor, 158f, 20f, 26f, surrender);
                Pose(mine, Look(mine, first.ground));
            }
            sound(thud, 0.9f);
            jolt = 0.4f;
            yield return For(1.5f, t => { Everybody(); Shot = (Town(-94.9f, 12.4f, 1.75f), Town(-91.8f, 9.2f, 1.3f), 48f); });
            for (int i = 0; i < Seized.Length && !skipped; i++)
            {
                int n = i;
                var (who, text) = Seized[i];
                yield return Line(who, text, "Arrest_" + (i + 1), t =>
                {
                    if (n > 0) surrender = Mathf.MoveTowards(surrender, 1f, Time.deltaTime * 1.6f);
                    Everybody();
                    if (n == 0) Shot = (Town(-93.2f, 14.6f, 1.7f), first.Head.position, 44f);
                    else if (n == 1) Shot = (Town(-90.4f, 10.4f, 1.8f), Vector3.Lerp(o.Head.position, player.actor.Head.position, 0.5f), 46f);
                    else if (who == Mascar) Close(o, 1.5f, n == 2 ? 0.45f : -0.4f);
                    else Over(first, player.actor, n == 3 ? 1f : -1f, 34f);
                    Mind();
                });
            }
            ui.Hush();
            StartCoroutine(Darken(1f, 1.0f));
            yield return For(1.2f, t => { Everybody(); Shot = (Town(-94.9f, 12.4f, 1.75f), Town(-91.6f, 12.4f, 1.3f), 46f); });
            foreach (var g in squad) Destroy(g.gun.gameObject);
            yield return Transported();
        }
    }
}
