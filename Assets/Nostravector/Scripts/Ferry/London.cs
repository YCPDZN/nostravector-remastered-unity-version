using System;
using System.Collections;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// New London. The Federation has brought the wanderer and Orion here over the fight in The Salt Lantern. They report at Parliament and are sent away
    /// again, Thomas Hawthorne comes out to have a look at them, and in the end they are called for their trial. That is where Chapter II stops for now.
    /// Words and recordings are from the browser game; the recording of the summons, London_5.mp3, was made for this one.
    /// </summary>
    public partial class Escape
    {
        const string Porter = "HFOS DOOR GUARD", Second = "HFOS GUARD";

        static readonly (string who, string text)[] Delivered =
        {
            (Officer, "Welcome to New London, capital of the Human Federation of Sol."),
            (Officer, "You\u2019re free to walk Westminster. Don\u2019t try to leave it. When the Council is ready for you, you report to the Houses of Parliament."),
            (Mascar, "Big Ben. Still standing. Thirty years since the war, and they never let it fall.")
        };
        const string NotYet = "The Council isn\u2019t ready for you yet. Wait in the square. They\u2019ll call when they want you.";
        const string Summoned = "The Council is ready for you. Both of you. Follow me.";
        /// <summary>To one of his own he is all warmth, and none of it is real. Hawthorne_1.mp3 to Hawthorne_8.mp3.</summary>
        static readonly (string who, string text)[] Friendly =
        {
            (Hawthorne, "There you are. My apologies for the guards. Protocol, you understand. Thomas Hawthorne. I run the Federation\u2019s government."),
            (Hawthorne, "One of our own, stranded at the bottom of the world, and nobody came for you. I\u2019m sorry. Truly."),
            (Hawthorne, "As for the cantina, let\u2019s call it what it was. A misunderstanding. I\u2019ve already had a word."),
            (Mascar, "Hawthorne."),
            (Hawthorne, "Orion Mascar. Thirty years since the war, and you still look at me like we\u2019re back in that trench."),
            (Hawthorne, "You\u2019re my guests here. The Council will want a word. A formality, nothing more. New London looks after its own."),
            (Hawthorne, "Do stay where my guards can see you, though. For your own safety."),
            (Mascar, "Don\u2019t believe a word of it. That man has never smiled at anyone he wasn\u2019t planning to use.")
        };
        /// <summary>To anybody else. Hawthorne_9.mp3 to Hawthorne_16.mp3.</summary>
        static readonly (string who, string text)[] Hostile =
        {
            (Hawthorne, "So this is what they dragged up from Africa."),
            (Hawthorne, "Thomas Hawthorne. Head of Government. You will call me General."),
            (Hawthorne, "Look around you. Every stone in this square was laid by human hands, after a war your kind never had to fight."),
            (Hawthorne, "And you walk into one of our ports and help put a Federation citizen on the floor."),
            (Mascar, "I put him on the floor. Not them."),
            (Hawthorne, "Orion Mascar. A hero of the war, running errands for aliens. How far you\u2019ve fallen."),
            (Hawthorne, "You are standing here because the President is a sentimental man. I am not. One step out of line, and you leave New London in chains."),
            (Mascar, "Well. Now you\u2019ve met the Federation\u2019s other face.")
        };

        float waited;

        Vector3 Westminster(float x, float z, float y = 0.1f) => london.Scene(new Vector3(x, y, z));
        /// <summary>A spot in front of the door of Parliament: so far to the west of the middle of it, and so far out of it.</summary>
        Vector3 Steps(float side, float out_, float up = 0.1f)
        {
            float a = Cities.ParliamentFaces * Mathf.Deg2Rad;
            return Westminster(Cities.Parliament.x + side * Mathf.Cos(a) + out_ * Mathf.Sin(a), Cities.Parliament.y - side * Mathf.Sin(a) + out_ * Mathf.Cos(a), up);
        }
        float Outwards => london.turn + Cities.ParliamentFaces;

        // ------------------------------------------------------------ every frame

        void LondonTick(float dt, bool free)
        {
            double off = Off(london);
            bool here = Standing(london) && off < 300.0;
            if (!here) { if (playing == null && Extra(Porter) != null) Leaves(); return; }
            if (playing != null) return;
            // Two of them keep the door.
            if (Extra(Porter) == null) { Soldier(Porter); return; }
            if (Extra(Second) == null) { Soldier(Second); return; }
            Keep();
            if (!Told.reported || !free || camp.Driving || player.airborne || player.swimming || off > 170.0 || party.Speaking || ui.Sheet.Open) return;
            waited += dt;
            if (!Told.hawthorne) { if (waited > 11f) playing = StartCoroutine(Audience()); }
            else if (waited > 9f) playing = StartCoroutine(Summons_());
        }

        void Keep()
        {
            foreach (var (name, side) in new[] { (Porter, 3.4f), (Second, -3.4f) })
            {
                if (!(Extra(name) is PrologueActor g) || g == null) continue;
                if (!g.gameObject.activeSelf) g.gameObject.SetActive(true);
                g.pace = 0f;
                Pose(g, name, On(Steps(side, -0.9f)), Outwards);
            }
        }

        string LondonOffer => playing == null && !Told.reported && Standing(london) && Near(Steps(0f, 0.8f), 4.2f) ? "Report to the Council" : null;

        // ------------------------------------------------------------ brought there

        IEnumerator Transported()
        {
            party.Absent = Quiet = Mine = true;
            Film(true);
            var w = player.actor;
            var o = Orion();
            yield return Darken(1f, 0.7f);
            ui.Hush();
            Fresh(w);
            Fresh(o);
            Scatter();
            blood.Clean();
            sound(thud, 0.6f);
            ui.Card("THE CAPITAL OF THE HUMAN FEDERATION OF SOL", "NEW LONDON");
            Carry(london.sight.latitude, london.sight.longitude);
            PlanetSky.Seconds = PlanetSky.SecondsFor(london.sight.Direction, 34.0, false);
            save.works.rested = PlanetSky.Seconds;
            float since = Time.time;
            for (float t = 0f; t < 10f && !(planet.Ready && Standing(london) && t > 0.5f); t += Time.unscaledDeltaTime) { Shot = (Westminster(-40f, -30f, 8f), Westminster(-46f, -50f, 4f), 46f); yield return null; }
            PrologueActor g = Soldier(Officer);
            yield return null;
            var h = Soldier(Second);
            Fresh(g); Fresh(h); Fresh(o);
            Vector3 mine = On(Westminster(-47.2f, -47.0f)), his = On(Westminster(-45.4f, -46.4f)), theirs = On(Westminster(-48.6f, -45.0f)), other = On(Westminster(-44.2f, -44.0f));
            foreach (var who in new[] { g, h, o }) who.gameObject.SetActive(true);
            w.gameObject.SetActive(true);
            Told.arrested = true;
            void Everybody()
            {
                Pose(mine, Look(mine, theirs));
                Pose(o, Mascar, his, Look(his, theirs));
                Pose(g, Officer, theirs, Look(theirs, mine));
                Pose(h, "", other, Look(other, his));
            }
            while (Time.time - since < 3.4f) { Everybody(); Shot = (Westminster(-40f, -30f, 8f), Westminster(-46f, -50f, 4f), 46f); yield return null; }
            skipped = false;
            ui.Card(null);
            StartCoroutine(Darken(0f, 1.4f));
            // From the clock of Big Ben down to the four of them.
            yield return For(5.2f, t => { Everybody(); float k = Smooth(t / 5.2f); Shot = (Vector3.Lerp(Westminster(-58f, -32f, 5f), Westminster(-52.5f, -40.5f, 1.9f), k), Vector3.Lerp(Westminster(-43f, -58f, 38f), Westminster(-46.4f, -47f, 1.5f), Smooth(Part(t, 1.4f, 5.0f))), 48f); });
            for (int i = 0; i < Delivered.Length && !skipped; i++)
            {
                int n = i;
                yield return Line(Delivered[i].who, Delivered[i].text, "London_" + (i + 1), t =>
                {
                    Everybody();
                    if (n == 0) Over(g, w, 1f, 34f);
                    else if (n == 1) { if (t < 4f) Close(g, 1.7f, -0.4f); else Over(g, o, -1f, 36f); }
                    else Shot = (o.Head.position + Quaternion.Euler(0f, o.yaw, 0f) * new Vector3(0.7f, -0.15f, 1.3f), o.Head.position + new Vector3(0f, 0.05f + 0.12f * Part(t, 1f, 4f), 0f), 42f);
                    if (n == 2) o.headPitch = -14f;
                    Mind();
                });
            }
            ui.Hush();
            if (!Told.vision) { Leaves(); yield return Nightmare(true, mine, Look(mine, his)); mine = woke; }
            else
            {
                o.gameObject.SetActive(false);
                Friend?.who.Put(his, Look(his, mine));
            }
            Leaves();
            Ends(mine, london.turn - 60f);
            waited = 0f;
            Changed?.Invoke();
            ui.Notice("NEW LONDON", "REPORT TO THE HOUSES OF PARLIAMENT", 5.5f);
        }

        /// <summary>The scene is over, and the player has their hands back.</summary>
        void Ends(Vector3 at, float heading)
        {
            Release();
            player.Put(at, heading);
            party.Absent = Quiet = false;
            Film(false);
            Dark(0f);
            SeeClearly();
            Face?.Invoke(heading);
            playing = null;
        }

        // ------------------------------------------------------------ at the door

        IEnumerator Reports()
        {
            Begins();
            PrologueActor o = Orion(), w = player.actor, g = Soldier(Porter);
            Vector3 mine = On(Steps(1.5f, 2.6f)), his = On(Steps(-0.2f, 3.2f));
            yield return Line(Porter, NotYet, "London_4", t =>
            {
                Keep();
                var at = g.ground;
                Pose(g, Porter, at, Look(at, mine));
                Pose(mine, Look(mine, at));
                Pose(o, Mascar, his, Look(his, at));
                if (t < 3f) Over(g, w, -1f, 38f); else Close(g, 1.7f, -0.35f);
                Mind();
            });
            ui.Hush();
            o.gameObject.SetActive(false);
            Friend?.who.Put(his, Outwards);
            Told.reported = true;
            waited = 0f;
            Ends(mine, Outwards);
            ui.Notice("THE COUNCIL ISN\u2019T READY FOR YOU", "WAIT IN THE SQUARE", 4.5f);
            Changed?.Invoke();
        }

        void Begins()
        {
            party.Absent = Quiet = Mine = true;
            skipped = false;
            if (camp.Building) camp.ToggleBuilding();
            Sheathe();
            Film(true);
            Fresh(player.actor);
            Fresh(Orion());
            orion.gameObject.SetActive(true);
        }

        // ------------------------------------------------------------ Thomas Hawthorne

        IEnumerator Audience()
        {
            Begins();
            yield return Darken(1f, 0.5f);
            var wardrobe = catalog[Species.Human].maleWardrobe;
            PrologueActor o = Orion(), w = player.actor, h = EnterKnown(Hawthorne, "ThomasHawthorne") ?? Enter(Hawthorne, new WandererLook
            {
                species = Species.Human, gender = Gender.Male, outfit = Mathf.Max(0, Array.FindIndex(wardrobe.outfits, x => x.name == "Hawthorne")), face = Mathf.Max(0, Array.FindIndex(wardrobe.faces, x => x.name == "Hawthorne")),
                hairStyle = Mathf.Max(0, Array.FindIndex(wardrobe.hair, x => x.name == "Swept"))
            }, null, null, true);
            Vector3 mine = On(Steps(0.9f, 5.4f)), his = On(Steps(-0.9f, 5.8f)), door = On(Steps(0f, -3.2f)), stands = On(Steps(0.1f, 3.3f));
            h.gameObject.SetActive(true);
            h.ground = door;
            h.yaw = Outwards;
            bool human = save.look.species == Species.Human, leaves = false;
            void Everybody()
            {
                Keep();
                // Hands behind his back for somebody he does not have to impress.
                if (!human) Arms_(h, -22f, 6f, 38f);
                if (leaves) Walks(h, Hawthorne, door, 1.9f, Outwards + 180f, true); else Walks(h, Hawthorne, stands, 1.6f, Look(stands, mine), true);
                Pose(mine, Look(mine, h.ground));
                Pose(o, Mascar, his, leaves ? Look(his, mine) : Look(his, h.ground));
            }
            StartCoroutine(Darken(0f, 0.7f));
            ui.Notice("PRIME MINISTER OF THE HUMAN FEDERATION OF SOL\nGENERAL OF THE TERRA IMPERIA MILITARY DIVISION", "THOMAS HAWTHORNE", 5f);
            yield return For(5f, t => { Everybody(); Shot = (Steps(2.9f - t * 0.1f, 6.9f, 1.5f), h.Head.position - new Vector3(0f, 0.15f, 0f), 40f); Mind(); });
            var lines = human ? Friendly : Hostile;
            for (int i = 0; i < lines.Length && !skipped; i++)
            {
                int n = i;
                var (who, text) = lines[i];
                // He has turned his back before Orion says what he thinks.
                if (i == lines.Length - 1) leaves = true;
                yield return Line(who, text, "Hawthorne_" + (i + (human ? 1 : 9)), t =>
                {
                    Everybody();
                    if (leaves) { if (t < 1.6f) Shot = (Steps(2.4f, 6.6f, 1.75f), h.Head.position, 40f); else Over(o, w, -1f, 34f); }
                    else if (who == Mascar) Close(o, 1.5f, 0.45f);
                    else if (n % 3 == 0) Over(h, w, 1f, 33f);
                    else if (n % 3 == 1) Close(h, 1.55f - t * 0.02f, -0.4f, 0f);
                    else Over(h, o, -1f, 34f);
                    Mind();
                });
            }
            ui.Hush();
            Leaves(Hawthorne);
            o.gameObject.SetActive(false);
            Friend?.who.Put(his, Look(his, mine));
            Told.hawthorne = true;
            waited = 0f;
            Ends(mine, Outwards);
            ui.Notice("NEW LONDON", "WAIT FOR THE COUNCIL", 4f);
            Changed?.Invoke();
        }

        // ------------------------------------------------------------ called

        IEnumerator Summons_()
        {
            Begins();
            sound(Sounds.Horn(), 0.25f);
            yield return Darken(1f, 0.5f);
            PrologueActor o = Orion(), w = player.actor, g = Soldier(Porter);
            Vector3 mine = On(Steps(0.9f, 5.2f)), his = On(Steps(-0.9f, 5.5f)), stands = On(Steps(0.1f, 3.0f)), door = On(Steps(0f, -3.2f));
            g.ground = On(Steps(0.3f, 1.2f));
            void Guard_() { if (Extra(Second) is PrologueActor s && s != null) Pose(s, "", On(Steps(-3.4f, -0.9f)), Outwards); }
            StartCoroutine(Darken(0f, 0.6f));
            yield return Line(Porter, Summoned, "London_5", t =>
            {
                Guard_();
                Walks(g, Porter, stands, 1.5f, Look(stands, mine), true);
                Pose(mine, Look(mine, g.ground));
                Pose(o, Mascar, his, Look(his, g.ground));
                if (t < 1.6f) Shot = (Steps(3.0f, 6.6f, 1.6f), g.Head.position - new Vector3(0f, 0.1f, 0f), 42f); else Over(g, w, 1f, 34f);
                Mind();
            });
            ui.Hush();
            skipped = false;
            w.ground = mine; o.ground = his;
            yield return For(5.6f, t =>
            {
                Guard_();
                Walks(g, "", door, 1.5f, Outwards + 180f, true);
                if (t > 0.7f) Walks(o, Mascar, On(Steps(-0.5f, -1.4f)), 1.45f, Outwards + 180f, true); else Pose(o, Mascar, his, Look(his, mine));
                // The body of the player is posed by Act.
                float k = Part(t, 0.9f, 5.2f);
                walking = k > 0f && k < 1f;
                w.walk = walking ? 0.62f : 0f;
                Vector3 at = On(Vector3.Lerp(mine, Steps(0.7f, -0.6f), k));
                player.at = w.ground = at;
                player.heading = w.yaw = Outwards + 180f;
                Shot = (Steps(1.9f + t * 0.1f, 9.4f + t * 0.25f, 1.7f + t * 0.35f), Steps(0f, 0f, 2.4f + t * 0.15f), 44f);
                Dark(Part(t, 4.0f, 5.5f));
            });
            Dark(1f);
            walking = false;
            sound(thud, 0.9f);
            Told.summoned = true;
            Changed?.Invoke();
            save.chapter = Mathf.Max(save.chapter, 2);
            ui.Card("TO BE CONTINUED", "THE LION OF HARBIN", "The Council has called the wanderer and Orion Mascar for their trial.");
            Film(false);
            Shot = (Steps(2.4f, 10.6f, 3.6f), Steps(0f, 0f, 3.2f), 44f);
            for (float t = 0f; t < 7.5f && !(t > 2.5f && Onward()); t += Time.deltaTime) yield return null;
            ui.Card(null);
            Leaves();
            o.gameObject.SetActive(false);
            Release();
            Friend?.who.Put(his, Outwards);
            player.Put(mine, Outwards);
            party.Absent = Quiet = false;
            Shot = null;
            Face?.Invoke(Outwards);
            playing = null;
            Tell?.Invoke("THE TRIAL COMES IN A LATER UPDATE", "THE WORLD IS OPEN");
            yield return Darken(0f, 2f);
        }
    }
}
