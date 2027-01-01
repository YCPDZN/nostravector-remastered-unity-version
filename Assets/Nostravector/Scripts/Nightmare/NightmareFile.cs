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
        /// <summary>What magic looks like here, that of the one side and of the other. Gold and violet without them.</summary>
        public string lit = "", dim = "";
        /// <summary>The music, by the name of a recording in Resources/Nightmare. Empty for the one that all of them have.</summary>
        public string song = "";
        /// <summary>How much of the colour is left, from -100 for none of it. As it was made without a number.</summary>
        public float faded = 4f;
        /// <summary>From shot to shot within one place the cut is soft. Only a new place comes with a blow.</summary>
        public bool gentle;
        /// <summary>No nightmare at all, only a scene that is told in the same way: no heart, no blood, nobody who falls asleep or wakes up.</summary>
        public bool plain;
        /// <summary>For such a scene after all: heartbeats a second, and how much of a dream the picture is, 0 to 1.</summary>
        public float pulse, haze = 0.35f;

        [Serializable]
        public class Role
        {
            public string id = "";
            /// <summary>What stands over their lines.</summary>
            public string who = "";
            /// <summary>Somebody from the Nostrapedia, by the id there, in colours of their own if any are given. Empty for one of a playable species.</summary>
            public string file = "";
            public string species = "", armour = "", trim = "";
            public bool female, beard;
            public int hair, skin;
            /// <summary>One of those who travel with the wanderer, by their id there, with what they carry.</summary>
            public string companion = "";
            /// <summary>The colour of the light that stands behind them, for a Prime who is only a shape in it, and for somebody who has been filled with it.</summary>
            public string aura = "";
            /// <summary>Somebody who is only heard. Nobody stands there.</summary>
            public bool voice;
            /// <summary>Whose mouth moves with it, if it is somebody's who is there.</summary>
            public string mouth = "";
            /// <summary>Somebody as they were in the war: a model of its own, by its name in Resources/Nightmare/Cast.</summary>
            public string model = "";
            /// <summary>From the wardrobe of the Humans, by name: clothes, face and hair. Or the army whose uniform they wear.</summary>
            public string outfit = "", face = "", style = "", army = "";
            /// <summary>Whoever is dreaming, the way they look.</summary>
            public bool self;
            /// <summary>The colour of a cape that is whole at the hem, for those who wear one.</summary>
            public string cape = "";
            /// <summary>For somebody from the Nostrapedia who leaves theirs at home.</summary>
            public bool capeless;
            /// <summary>For a soldier: the eyes are covered.</summary>
            public bool goggles;
            /// <summary>Only their outline is seen, and never who they are.</summary>
            public bool shade;
            /// <summary>What they carry in both hands: "war" or "pact" for the rifles of that time, or an army for the one of today.</summary>
            public string rifle = "";
            /// <summary>What they hold, by the id of the item.</summary>
            public string arms = "";
            /// <summary>What a crown is made of, for those who wear one.</summary>
            public string crown = "";
            /// <summary>Where it sits, for heads it was not made for: to the side, up and forward from the bone, how large, and how far it is tilted back.</summary>
            public float[] seat = Array.Empty<float>();
            /// <summary>The colour that their weapon leaves in the air, for those who fight a duel.</summary>
            public string edge = "";
            /// <summary>A model that was made to stand is given joints, so that it can fight.</summary>
            public bool limbs;
            /// <summary>Whose clothes that model wears, by the id there, for sisters who were modelled as one.</summary>
            public string wears = "";
            /// <summary>Their magic is the second one.</summary>
            public bool dark;
            /// <summary>Phones do without them.</summary>
            public bool spare;
            /// <summary>A companion's id: with that one at the wanderer's side, this one is not there.</summary>
            public string unless = "";
            /// <summary>And the other way round: they are only there if that companion is along.</summary>
            public string only = "";
            /// <summary>The colour of eyes that glow: always for whoever is dreaming, and for somebody else while something else looks out of them. And who it is that this one stands behind then.</summary>
            public string stare = "", haunts = "";
            /// <summary>Metres from the joint of the head up to those eyes, for faces that nobody has measured.</summary>
            public float brow = 0.115f;
            /// <summary>How much larger than their model they are.</summary>
            public float size = 1f;
            /// <summary>Silas Brennan, under his helmet.</summary>
            public bool brennan;
        }

        /// <summary>Metres and degrees. Nobody who is not named in a shot is in it.</summary>
        [Serializable]
        public class Place
        {
            public string id = "";
            public float x, y, z, yaw;
            /// <summary>
            /// Empty for standing; or "knees", "kneel" for one knee, "down", or "aloft" with what they hold in the air. With their arms:
            /// "plead", "cower", "grip" somebody by the throat who is "held", and "stab" through somebody who is "impaled"; "offer", "spread" or "point"; "aim" what they carry, "hug", "rage", "clutch" a hand over an eye, "cradle", on their knees
            /// with a child in their arms, or "weep", on their knees with both hands before their eyes. "sky" for somebody who is yet to land, "back" for somebody who was thrown on theirs, "throne" for a lord on his, "risen" once he has got up,
            /// "asleep" on a bed, "slung" over the shoulder of whoever is in "versus", "bears" for that one, and "looms" for somebody bent over a bed;
            /// and for those with wings "open", or "hover" over where they would stand. "still" for somebody who was only made to stand.
            /// </summary>
            public string pose = "";
            /// <summary>Whom they fight in the background, for as long as the shot takes. Nobody wins.</summary>
            public string versus = "";
            /// <summary>How fast they strike, if it is not 1.</summary>
            public float haste;
            /// <summary>They have put away what they hold.</summary>
            public bool bare;
            public float hunch, pitch, turn;
            /// <summary>Where they walk, if they have a speed.</summary>
            public float toX, toZ, speed;
            /// <summary>As with a role.</summary>
            public string unless = "", only = "";
            /// <summary>Something else looks out of their eyes from the start.</summary>
            public bool possessed;

            /// <summary>The same with something else about it, for what changes during a shot.</summary>
            public Place Now(Action<Place> change) { var p = (Place)MemberwiseClone(); change(p); return p; }
        }

        [Serializable]
        public class Line
        {
            public string who = "", text = "", clip = "";
            /// <summary>Seconds of silence after it.</summary>
            public float pause;
            /// <summary>Shouted: the picture shakes with it.</summary>
            public bool loud;
            /// <summary>For a long speech: the words come page by page, with a | between two of them in the text, and this says after how many seconds of the recording each page after the first one begins.</summary>
            public float[] turns = Array.Empty<float>();
        }

        /// <summary>
        /// Something that happens so many seconds into a line, or into a shot in which nobody speaks. "strike" with what they hold; "laugh", for some seconds or to the end of the shot;
        /// "fire", which swallows them; "land", out of the sky; "raise", what they hold, over their heads; "open" and "shut" for the rift
        /// of the place. "bolt" throws dark magic at somebody, "light" comes down on whoever it is, and "beam" is light against dark, which
        /// the light wins in the end. "song" changes the music to a recording in Resources/Nightmare, named in "whom", or back without one.
        /// For a duel: "leap" at somebody with a blow at the end of it; "slam" on the ground, and the wave goes to somebody; "lock", blade
        /// against blade for some seconds, until whoever it is done to is on one knee; "roll" and "hop", out of the way; "counter", a blow
        /// that comes at once; "slow", so many seconds in which time nearly stands still; "hail", for a lord with wings and a fire; "smite", when the light comes down on somebody and throws them.
        /// "boom", close by; "fall", for no reason that is seen; "rise" to their feet; "walk" to a place; "rage"; and "shatter", for a place of glass.
        /// For the Grob: "press", the red button of the king's arsenal; "launch", what is behind it; "doom", the clouds over Haeca; and "stars",
        /// which somebody calls down around somebody else for some seconds.
        /// For the Hamadalians: "ebb", when the sea goes down a step in so many seconds.
        /// For the House of Commons: "doors", when they fly open.
        /// For the plain on Mars: "thunder", lightning and a blow with it, in white if "whom" says so; "ranks", when everybody whose id begins with what is in "whom" is there at once out of a violet light; and "fists", when all of them lift an arm with whatever is in it.
        /// For Mercury: "beat" with a fist; "impale" and "draw"; "possess" and "release"; "snap" of a neck; "trip"; "lights" and "gate" of the bunker, "bang" on it; "sting", "gasp"; "heart", so many beats a second; "pose", which is in "whom"; and "vanish".
        /// For the throne of Carax: "stands", up from it to x and z, and "arms", when he opens them.
        /// For the house on Tamez Prime: "swing", its door, x of the way open.
        /// Anywhere: "hush", when the music stops and does not come back; "turn" to somebody; "bow", down on one knee; "ready", with their weapon up; and "omen", when the aurora turns red.
        /// </summary>
        [Serializable]
        public class Act
        {
            public int line;
            public float at;
            /// <summary>Counted from the end of the line and not from its beginning, however long its recording is.</summary>
            public bool after;
            public string act = "", who = "";
            /// <summary>Somebody; "floor"; or "you", for whoever is dreaming.</summary>
            public string whom = "";
            /// <summary>
            /// "knees" if it only brings them down, "back" if it throws them on it, "guard" if they catch it, "parry" if they knock it aside,
            /// "yield" if it takes the weapon out of their hand and puts them on their knees, "reel" if it drives them back, "out" for a fist that lays them flat, "eye" if it costs them one, "miss" for a bolt that finds nobody there, and "none" for one that somebody does not even notice.
            /// </summary>
            public string then = "";
            public float seconds;
            /// <summary>Where they walk to, and how fast if it is not as people walk.</summary>
            public float x, z, speed;
        }

        /// <summary>The camera glides from one place to the other for as long as the shot takes.</summary>
        [Serializable]
        public class Shot
        {
            public string set = "";
            public float[] from = Array.Empty<float>(), to = Array.Empty<float>(), at = Array.Empty<float>();
            public float angle = 40f, roll;
            /// <summary>Where the camera looks in the end, if it is somewhere else.</summary>
            public float[] look = Array.Empty<float>();
            /// <summary>Whom it goes along with, over whatever they do.</summary>
            public string follow = "";
            /// <summary>How much of a war there is around it, 0 to 1.</summary>
            public float storm;
            public Place[] place = Array.Empty<Place>();
            public Line[] lines = Array.Empty<Line>();
            /// <summary>A card over the picture: a small line and a big one.</summary>
            public string small = "", big = "";
            /// <summary>How long it is when nobody speaks.</summary>
            public float seconds;
            public Act[] acts = Array.Empty<Act>();
            /// <summary>Who the light from above is on from the start.</summary>
            public string light = "";
            /// <summary>Colours for the cards and the blows from this shot on, where a nightmare goes from one time to another.</summary>
            public string ink = "", flare = "";
            /// <summary>As with a role: this does not happen then.</summary>
            public string unless = "", only = "";
            /// <summary>The camera keeps up with whoever it follows, step by step.</summary>
            public bool rides;

            public Vector3 From => Point(from);
            public Vector3 To => to != null && to.Length > 2 ? Point(to) : From;
            public Vector3 At => Point(at);
            public Vector3? Look => look != null && look.Length > 2 ? Point(look) : (Vector3?)null;
            static Vector3 Point(float[] p) => new Vector3(p[0], p[1], p[2]);
        }

        /// <summary>Somebody travels with the wanderer, so whatever would have happened to them otherwise does not.</summary>
        public void Spares(string companion)
        {
            cast = Array.FindAll(cast, r => r.unless != companion);
            shots = Array.FindAll(shots, s => s.unless != companion);
            foreach (var s in shots) s.place = Array.FindAll(s.place, p => p.unless != companion);
        }

        /// <summary>Whatever is only there with somebody who may not be along.</summary>
        public void Needs(Predicate<string> along)
        {
            bool Here(string who) => string.IsNullOrEmpty(who) || along(who);
            cast = Array.FindAll(cast, r => Here(r.only));
            shots = Array.FindAll(shots, s => Here(s.only));
            foreach (var s in shots) s.place = Array.FindAll(s.place, p => Here(p.only));
        }

        static TextAsset Text(Species whose) => Resources.Load<TextAsset>("Nightmare/" + whose);

        /// <summary>Null for a species whose nightmare has not been written.</summary>
        public static NightmareFile Of(Species whose)
        {
            var text = Text(whose);
            return text != null ? JsonUtility.FromJson<NightmareFile>(text.text) : null;
        }

        public static bool Exists(Species whose) => Text(whose) != null;

        /// <summary>One that is not about a species, by the name of its file.</summary>
        public static NightmareFile Named(string name)
        {
            var text = Resources.Load<TextAsset>("Nightmare/" + name);
            return text != null ? JsonUtility.FromJson<NightmareFile>(text.text) : null;
        }
    }
}
