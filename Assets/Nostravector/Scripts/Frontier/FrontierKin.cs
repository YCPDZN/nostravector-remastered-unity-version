using UnityEngine;

namespace Nostravector
{
    /// <summary>A species of the player's has been uplifted while they were on Earth. In space it is Space/SpaceKin.cs.</summary>
    public partial class FrontierDirector
    {
        void Raised(Kin kin)
        {
            var (small, big, below) = Uplifts.Tells(save, kin);
            if (kin.path == Uplift.Crew) party?.Join(Uplifts.Of + kin.id, player.at + Quaternion.Euler(0f, player.heading, 0f) * new Vector3(1.2f, 0f, 1.6f), player.heading + 180f);
            tidings.Enqueue((small, big));
            ui.Gain(below, true);
            if (Uplifts.Count(save) >= Uplifts.Goal && save.station.hakPalace && save.chapter == 4 && !save.growth.told.Contains("uplifts"))
            {
                save.growth.told.Add("uplifts");
                tidings.Enqueue(("MAIN QUEST COMPLETE", "FIVE PEOPLES STAND WITH YOU"));
            }
            Snapshot();
        }
    }
}
