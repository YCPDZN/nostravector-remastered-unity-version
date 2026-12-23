using System;
using System.Collections.Generic;

namespace Nostravector
{
    /// <summary>How far one wanderer has come in the story. Kept in the save.</summary>
    [Serializable]
    public class StationProgress
    {
        /// <summary>They came round in the bunk; they heard James out; they slept and dreamt; they went out through the hatch.</summary>
        public bool woke, talked, slept, left;
        /// <summary>Out on the ice: they watched James meet the officer; they spoke to him and he came along.</summary>
        public bool sawMeeting, found;
        /// <summary>The camp: a crafting table stands, a teleporter stands, James spoke of the storm, a shelter stands, the storm has blown over.</summary>
        public bool table, linked, warned, sheltered, weathered;
        /// <summary>James made a bed; they lie in it; they heard Am-Grek out.</summary>
        public bool bedded, dreaming, dreamt;
        /// <summary>The chapter in Antarctica is over, and the teleporters reach the rest of the world.</summary>
        public bool WorldOpen => dreamt;
        /// <summary>Seconds of the super blizzard that are over.</summary>
        public float stormed;
        /// <summary>Continents they have set foot on.</summary>
        public List<string> continents = new List<string>();
        /// <summary>What they have looked at.</summary>
        public List<string> seen = new List<string>();
    }
}
