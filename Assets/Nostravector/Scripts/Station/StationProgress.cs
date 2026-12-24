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
        /// <summary>The way out: James gave them his rover; they reached the ferry; he went over the side; they got aboard; they came round in Africa.</summary>
        public bool rover, terminal, pushed, escaped, landed;
        /// <summary>Chapter II: Orion Mascar came along; Nico called him; they reached the farmhouse; the lions are gone; they went in to her; her son is born.</summary>
        public bool joined, called, farm, lions, inside, nico;
        /// <summary>Nico is in labour, and Orion does not leave her.</summary>
        public bool Bedside => inside && !nico;
        /// <summary>They were out in the world before there was a ferry to take, so nothing is closed behind them again.</summary>
        public bool roamer;
        /// <summary>The chapter in Antarctica is over, and the teleporters reach the rest of the world.</summary>
        public bool WorldOpen => landed || roamer && dreamt;
        /// <summary>Seconds of the super blizzard that are over.</summary>
        public float stormed;
        /// <summary>Continents they have set foot on.</summary>
        public List<string> continents = new List<string>();
        /// <summary>Companions from the story who came along after Orion Mascar, by their id in CompanionLines.json.</summary>
        public List<string> company = new List<string>();
        /// <summary>What they have looked at.</summary>
        public List<string> seen = new List<string>();
    }
}
