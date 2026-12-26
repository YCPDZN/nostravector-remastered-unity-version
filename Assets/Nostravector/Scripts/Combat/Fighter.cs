using UnityEngine;

namespace Nostravector
{
    /// <summary>All that a bout has to know about the player, whoever moves them: the open world on Earth, or a station or a world far from it.</summary>
    public class Fighter
    {
        public PrologueActor actor;
        /// <summary>The feet. While swimming, the surface above them.</summary>
        public Vector3 at;
        public float heading;
        public bool swimming;
    }
}
