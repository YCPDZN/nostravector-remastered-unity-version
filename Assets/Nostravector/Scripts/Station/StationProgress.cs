using System;
using System.Collections.Generic;

namespace Nostravector
{
    /// <summary>How far one wanderer has come in the research station. Kept in the save.</summary>
    [Serializable]
    public class StationProgress
    {
        /// <summary>They came round in the bunk; they heard James out; they slept and dreamt; they went out through the hatch.</summary>
        public bool woke, talked, slept, left;
        /// <summary>What they have looked at.</summary>
        public List<string> seen = new List<string>();
    }
}
