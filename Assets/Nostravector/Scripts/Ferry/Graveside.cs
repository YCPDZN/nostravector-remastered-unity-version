using System;
using System.Collections;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Chapter IV: Archamus has sent them to Josiah Williams II, who stands at his father's grave outside New London and has not truly woken in two
    /// years. Whoever comes with questions is sent away, and may try again; whoever tells him about their own two years brings him back into the
    /// light, and he comes along. Words and recordings are from the browser game. The place is World/Churchyard.cs, the way there from space is in
    /// Space/HomeWorld.cs.
    /// </summary>
    public partial class Escape
    {
        const string Josiah = "JOSIAH WILLIAMS II";
        /// <summary>His name in the files of the companions. He looks just like the one who comes along.</summary>
        const string Heir = "josiah2";

        static readonly string[] AtTheGrave =
        {
            "Whatever you\u2019re selling, I don\u2019t want it.",
            "\u2026No. You\u2019re not selling anything. You\u2019ve got that look. Like you went somewhere you weren\u2019t supposed to come back from.",
            "This is my dad. Josiah Williams. Same name as me, without the two little lines. He used to joke that I got the upgrade.",
            "Terra Imperia came through here during the occupation. Door to door. He stood in front of ours.",
            "That was two years ago. I keep waiting for it to feel like two years.",
            "People tell me to get up. Eat something. Go outside. I am outside. I come here every day.",
            "If somebody sent you to fix me, tell them I\u2019m not broken. I\u2019m just\u2026 finished.",
            "And if you\u2019re here about the dreams, I don\u2019t talk about the dreams.",
            "Go on. Leave me with him."
        };
        static readonly string[] NotAMap =
        {
            "Archamus. Course it is. Everyone wants something out of me lately.",
            "The last time someone came to my door with questions, my dad answered them. Look where he is now.",
            "I\u2019m not a map. Go and ask somebody else."
        };
        static readonly string[] IntoTheLight =
        {
            "\u2026Two years. Yeah. You\u2019ve got the look of someone who slept through something.",
            "Did it feel like that for you? Like everyone else kept walking, and you were stuck on the same page?",
            "Dad would\u2019ve liked you. He liked anyone who didn\u2019t pretend to have the answers.",
            "He used to say grief is lazy. It just sits there. So you have to get up and do something for it, or it does nothing forever.",
            "I haven\u2019t done anything for two years. Except come here.",
            "The dreams started the night he died. A man in a grey suit, at a desk the size of a world. He signs papers, and stars go out.",
            "He looks like the old photos of my great-grandad, Josiah Richards. But he\u2019s older than that. Colder.",
            "Everyone in the dream calls him by a title. I\u2019ve never said it out loud, and I\u2019m not going to start now.",
            "Every night he opens the same file. The ships are in it. Grek warships, Chompy raiders, freighters. All of them.",
            "They\u2019re not wrecked. They\u2019re kept. Lined up in the dark on the first world the Catharsis ever had, deep in the core, under a violet sky that never gets light.",
            "I never told anyone. Who\u2019d believe it? But Archamus sent you, so I suppose somebody does.",
            "Bye, Dad. I\u2019ll bring you proper flowers when I\u2019m back.",
            "Right. Show me this ship of yours. And if I trip on the way in, that\u2019s Grandad Gareth\u2019s fault, not mine."
        };

        /// <summary>Somebody has come along for good.</summary>
        public Action Joined;

        SightView graves;
        /// <summary>How far down he is, 0 to 1, and how much of him has turned to whoever is there.</summary>
        float slump = 1f, turned;

        /// <summary>So many metres east and north of the middle of the churchyard.</summary>
        Vector3 Graves(float x, float y, float z) => graves.Scene(new Vector3(x, y, z));
        Vector3 His => On(Graves(Churchyard.Son.x, 0f, Churchyard.Son.y));
        Vector3 Beside_ => On(Graves(Churchyard.Son.x - 1.35f, 0f, Churchyard.Son.y - 0.35f));
        Vector3 Headstone => Graves(Churchyard.Stone.x, 0.7f, Churchyard.Stone.y);

        // ------------------------------------------------------------ what to do next

        string GraveGoal => !Told.JosiahWaits || playing != null || graves == null ? null
            : Off(graves) > Abroad ? "Find Josiah Williams II  \u00b7  the churchyard of Uxbridge, outside New London"
            : Told.josiahMet ? "Bring Josiah Williams II back into the light" : "Find Josiah Williams II in the churchyard of Uxbridge";

        (Vector3 at, string name)? GraveMark => !Told.JosiahWaits || playing != null || graves == null || Off(graves) > Abroad ? ((Vector3, string)?)null
            : (Graves(Churchyard.Son.x, 0f, Churchyard.Son.y), Josiah);

        PrologueActor Mourner => Extra(Josiah) is PrologueActor j && j != null ? j : null;

        string GraveOffer => Told.JosiahWaits && playing == null && !Avenging && Mourner != null && Near(His, 3.2f) ? "Speak to Josiah Williams II" : null;

        // ------------------------------------------------------------ every frame

        void GraveTick()
        {
            if (graves == null) return;
            bool here = Told.JosiahWaits && Standing(graves) && Off(graves) < 260.0;
            if (!here) { if (playing == null && Mourner != null) Leaves(Josiah); return; }
            if (playing != null) return;
            if (Mourner == null)
            {
                // The one who will walk beside them: nothing about him has been painted over
                if (!(CompanionFile.Get(Heir)?.Look(catalog) is WandererLook look)) return;
                var man = PrologueActor.Cast(Josiah, look, catalog, transform);
                man.pace = 0f;
                man.terrain = (x, z) => On(new Vector3(x, player.at.y, z)).y;
                man.ground = His;
                man.yaw = Look(man.ground, Headstone);
                cast[Josiah] = man;
                slump = 1f; turned = 0f;
            }
            // He hears them come, and does not turn round
            bool close = (Flat(player.at) - Flat(His)).sqrMagnitude < 4.5f * 4.5f;
            Mourns(close ? 0.72f : 1f, close ? 0.22f : 0f);
        }

        /// <summary>One frame of him: his head down, his shoulders in and his arms hanging, as far as that goes, and his eyes on the stone or on them.</summary>
        void Mourns(float low, float towards)
        {
            if (!(Mourner is PrologueActor j)) return;
            float dt = Time.deltaTime, t = Time.time;
            slump = Mathf.MoveTowards(slump, low, dt * 0.55f);
            turned = Mathf.MoveTowards(turned, towards, dt * 0.9f);
            bool talks = speaking && speaker == Josiah;
            j.ground = His;
            float stone = Look(j.ground, Headstone), them = Look(j.ground, player.at), k = Smooth(turned);
            // The head goes first, and the rest of him follows only if he means it
            j.yaw = Mathf.LerpAngle(stone, them, Mathf.Clamp01(k * 1.25f - 0.4f));
            j.headYaw = Mathf.Clamp(Mathf.DeltaAngle(j.yaw, them), -58f, 58f) * k + Mathf.Sin(t * 0.5f) * 1.5f;
            j.headPitch = 27f * slump + (talks ? Mathf.Sin(t * 5.6f) * 1.8f : 0f) + 1f;
            j.hunch = 13f * slump + Mathf.Sin(t * 1.1f) * 0.9f;
            Arms_(j, 2f, 3f, 5f, slump);
            j.pace = 0f;
            j.Pose(dt);
        }

        // ------------------------------------------------------------ the two of them

        /// <summary>The camera, somewhere in the churchyard.</summary>
        void From(float x, float y, float z, Vector3 focus, float angle) => Film(On(Graves(x, 0f, z)) + new Vector3(0f, y, 0f), focus, angle);

        IEnumerator AtHisSide()
        {
            party.Absent = Quiet = Mine = true;
            skipped = false;
            if (camp.Building) camp.ToggleBuilding();
            Sheathe();
            Film(true);
            var w = player.actor;
            var j = Mourner;
            Fresh(w);
            Vector3 mine = Beside_;
            float facing = Look(mine, Headstone);
            Vector3 Face_(PrologueActor who) => who.Head.position + new Vector3(0f, 0.03f, 0f);

            // Both of them, and one of eight places to see them from
            void Both(float low, float towards, int shot, float t)
            {
                Mourns(low, towards);
                facing = Mathf.MoveTowardsAngle(facing, towards > 0.5f ? Look(mine, j.ground) : Look(mine, Headstone), 70f * Time.deltaTime);
                Pose(mine, facing);
                Vector3 his = Face_(j), us = Face_(w), between = Vector3.Lerp(his, us, 0.5f);
                switch (shot)
                {
                    case 0: From(15.3f - 0.05f * t, 1.75f, -2.9f + 0.05f * t, Vector3.Lerp(his, Headstone, 0.45f), 40f); break;      // from behind, with the stone before them
                    case 1: Over(j, w, 1f, 33f); Mind(); break;
                    case 2: From(13.45f, 0.95f, 1.75f + 0.03f * t, Headstone, 38f); break;                                        // what it says
                    case 3: From(14.5f - 0.04f * t, 1.6f, 4.9f, between - new Vector3(0f, 0.12f, 0f), 38f); break;                  // across the stone
                    case 4: From(13.95f, 1.5f, 2.35f - 0.025f * t, his - new Vector3(0f, 0.05f, 0f), 34f); break;                  // his face
                    case 5: From(8.6f + 0.05f * t, 2.0f, -3.5f, Vector3.Lerp(between, Headstone, 0.35f) - new Vector3(0f, 0.3f, 0f), 36f); break;   // from the path
                    case 6: From(12.25f, 0.55f + 0.02f * t, 2.55f, his - new Vector3(0f, 0.08f, 0f), 40f); break;                  // from the flowers
                    default: From(15.4f, 1.55f, 0.9f + 0.03f * t, Vector3.Lerp(his, us, 0.25f), 32f); break;                      // from the side
                }
            }

            // ---- he says who lies there, once. After that he only wants to be left alone
            if (!Told.josiahMet)
            {
                int[] seen = { 0, 4, 2, 3, 7, 5, 1, 4, 0 };
                for (int i = 0; i < AtTheGrave.Length && !skipped; i++)
                {
                    int n = i;
                    var (low, towards) = n switch { 0 => (0.9f, 0.1f), 1 => (0.45f, 1f), 2 => (0.6f, 0f), 6 => (0.55f, 1f), 7 => (0.7f, 0.4f), 8 => (1f, 0f), _ => (0.85f, 0.15f) };
                    yield return Line(Josiah, AtTheGrave[i], "/Josiah/Meet_" + (i + 1), t => Both(low, towards, seen[n], t));
                }
                Told.josiahMet = true;
                Changed?.Invoke();
            }
            else yield return Line(Josiah, AtTheGrave[8], "/Josiah/Meet_9", t => Both(1f, 0.15f, 0, t));

            // ---- what they say to that
            skipped = false;
            int answer = -1;
            ui.Hush();
            ui.Skip(false);
            ui.Ask("Josiah Williams II", Morals.Colour(0f), "He does not look up", AtTheGrave[8], ("Archamus sent me. He says you know where the Catharsis are.", () => answer = 0), ("I lost two years too. I slept through them.", () => answer = 1));
            while (answer < 0) { Both(0.95f, 0.1f, 3, 0f); yield return null; }
            ui.StopTalking();
            ui.Letterbox(true);
            ui.Skip(true);
            if (answer == 0)
            {
                int[] seen = { 1, 6, 0 };
                for (int i = 0; i < NotAMap.Length && !skipped; i++)
                {
                    int n = i;
                    yield return Line(Josiah, NotAMap[i], "/Josiah/No_" + (i + 1), t => Both(n == 0 ? 0.5f : 0.9f, n == 0 ? 0.9f : 0f, seen[n], t));
                }
                Ends(mine, Look(mine, Headstone));
                ui.Notice("HE IS NOT READY FOR QUESTIONS", "BRING JOSIAH BACK INTO THE LIGHT", 5.5f, "Talk to him about something else than the Catharsis");
                Changed?.Invoke();
                yield break;
            }

            int[] views = { 1, 4, 3, 7, 5, 4, 7, 1, 3, 4, 1, 6, 3 };
            for (int i = 0; i < IntoTheLight.Length && !skipped; i++)
            {
                int n = i;
                // A little less of it with every line. One last look at the stone, and then he is with them.
                float low = n == 11 ? 0.7f : Mathf.Lerp(0.6f, 0f, n / 10f), towards = n is 3 or 4 or 5 or 9 ? 0.15f : n == 11 ? 0f : 1f;
                yield return Line(Josiah, IntoTheLight[i], "/Josiah/Light_" + (i + 1), t => Both(low, towards, views[n], t));
            }
            Told.josiahLight = Told.josiahMet = true;
            var at = j.ground;
            float yaw = j.yaw;
            Leaves(Josiah);
            Ends(mine, Look(mine, at));
            party.Join(Heir, at, yaw);
            Joined?.Invoke();
            ui.Notice("JOSIAH WILLIAMS II", "JOINS YOUR CREW", 5.5f);
            Tell?.Invoke("THE FIRST WORLD OF THE CATHARSIS", "TO BE CONTINUED");
            Changed?.Invoke();
        }
    }
}
