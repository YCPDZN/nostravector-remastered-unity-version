using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// The body of one leader for their own films, as the Nostrapedia has it. One small file for each, in Resources/Stars, so that a
    /// phone only loads whoever is being watched. Made by the project builder.
    /// </summary>
    public class FilmStar : ScriptableObject
    {
        public WandererBody body;
        /// <summary>Holds things with the left hand, because there is something in the right one already.</summary>
        public bool lefty;
        /// <summary>How much of a gesture each arm makes. A cape or a train that is part of the arm comes along with it.</summary>
        [Range(0f, 1f)] public float reachLeft = 1f, reachRight = 1f;
        /// <summary>For models whose arm is a single bone: where the hand is, seen from the shoulder, in metres.</summary>
        public Vector3 grip = new Vector3(0f, -0.6f, 0f);
    }
}
