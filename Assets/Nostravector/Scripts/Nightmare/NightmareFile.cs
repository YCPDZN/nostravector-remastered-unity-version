using System;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// One nightmare of Chapter III, as it is written in Resources/Nightmare: who is in it, shot by shot what they do and say, and what the
    /// others say when the wanderer wakes up. Every species has its own, named after it. NightmareDirector.cs plays it.
    /// </summary>
    [Serializable]
    public class NightmareFile
    {
        /// <summary>The card: a small line and a big one.</summary>
        public string small = "", big = "";
        public Role[] cast = Array.Empty<Role>();
        public Shot[] shots = Array.Empty<Shot>();
        /// <summary>"orion" and "nico", in the cabin.</summary>
        public Line[] wake = Array.Empty<Line>();

        /// <summary>Colours of its own, as "#RRGGBB", for those that are not red: the cards, the flash of a cut, and all that is seen.</summary>
        public string ink = "", flare = "", tint = "";
        /// <summary>From shot to shot within one place the cut is soft. Only a new place comes with a blow.</summary>
        public bool gentle;

        [Serializable]
        public class Role
        {
            public string id = "";
            /// <summary>What stands over their lines.</summary>
            public string who = "";
            /// <summary>Somebody from the Nostrapedia, by the id there. Empty for one of a playable species, in colours of their own.</summary>
            public string file = "";
            public string species = "", armour = "", trim = "";
            public bool female, beard;
            public int hair, skin;
            /// <summary>What they hold, by the id of the item.</summary>
            public string arms = "";
            /// <summary>What a crown is made of, for those who wear one.</summary>
            public string crown = "";
            /// <summary>Phones do without them.</summary>
            public bool spare;
        }

        /// <summary>Metres and degrees. Nobody who is not named in a shot is in it.</summary>
        [Serializable]
        public class Place
        {
            public string id = "";
            public float x, y, z, yaw;
            /// <summary>
            /// Empty for standing; or "knees", "kneel" for one knee, "down", or "aloft" with what they hold in the air. With their arms:
            /// "offer", "spread" or "point". "sky" for somebody who is yet to land.
            /// </summary>
            public string pose = "";
            /// <summary>They have put away what they hold.</summary>
            public bool bare;
            public float hunch, pitch, turn;
            /// <summary>Where they walk, if they have a speed.</summary>
            public float toX, toZ, speed;
        }

        [Serializable]
        public class Line
        {
            public string who = "", text = "", clip = "";
            /// <summary>Seconds of silence after it.</summary>
            public float pause;
            /// <summary>Shouted: the picture shakes with it.</summary>
            public bool loud;
        }

        /// <summary>
        /// Something that happens so many seconds into a line, or into a shot in which nobody speaks. "strike" with what they hold; "laugh";
        /// "fire", which swallows them; "land", out of the sky; "open" and "shut" for the rift behind the rock.
        /// </summary>
        [Serializable]
        public class Act
        {
            public int line;
            public float at;
            public string act = "", who = "";
            /// <summary>Somebody; "floor"; or "you", for whoever is dreaming.</summary>
            public string whom = "";
            /// <summary>"knees" if it only brings them down.</summary>
            public string then = "";
        }

        /// <summary>The camera glides from one place to the other for as long as the shot takes.</summary>
        [Serializable]
        public class Shot
        {
            public string set = "";
            public float[] from = Array.Empty<float>(), to = Array.Empty<float>(), at = Array.Empty<float>();
            public float angle = 40f, roll;
            public Place[] place = Array.Empty<Place>();
            public Line[] lines = Array.Empty<Line>();
            /// <summary>A card over the picture: a small line and a big one.</summary>
            public string small = "", big = "";
            /// <summary>How long it is when nobody speaks.</summary>
            public float seconds;
            public Act[] acts = Array.Empty<Act>();

            public Vector3 From => Point(from);
            public Vector3 To => to != null && to.Length > 2 ? Point(to) : From;
            public Vector3 At => Point(at);
            static Vector3 Point(float[] p) => new Vector3(p[0], p[1], p[2]);
        }

        static TextAsset Text(Species whose) => Resources.Load<TextAsset>("Nightmare/" + whose);

        /// <summary>Null for a species whose nightmare has not been written.</summary>
        public static NightmareFile Of(Species whose)
        {
            var text = Text(whose);
            return text != null ? JsonUtility.FromJson<NightmareFile>(text.text) : null;
        }

        public static bool Exists(Species whose) => Text(whose) != null;
    }
}
