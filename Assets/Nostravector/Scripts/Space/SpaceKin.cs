using System.Collections;
using UnityEngine;

namespace Nostravector
{
    /// <summary>Chapter IV, what Hak Chompjak asked for: five species of the player's own, uplifted. They are made in the pause menu (Kin/), and from there it comes back here.</summary>
    public partial class SpaceDirector
    {
        /// <summary>The first time that he has asked, how it is done.</summary>
        IEnumerator Tasks_(float after)
        {
            yield return Quiet_(after);
            if (leaving || !Uplifts.Asked(save)) yield break;
            ui.Notice("MAIN QUEST", "UPLIFT FIVE SPECIES", 9f, $"Make them in the Species Creator, in the {(Mobile.On ? "menu" : "pause menu (Esc)")}. Then choose what they become: crew, governor or empire");
            Sound(ping, 0.4f, 0.8f);
        }

        void Raised(Kin kin)
        {
            var (small, big, below) = Uplifts.Tells(save, kin);
            if (kin.path == Uplift.Crew && party != null)
            {
                bool about = walker != null && doing is Doing.Walks or Doing.Ashore;
                party.Join(Uplifts.Of + kin.id, about ? feet + Quaternion.Euler(0f, facing, 0f) * new Vector3(1.2f, 0f, 1.6f) : feet, facing + 180f);
                if (decks != null) Musters();
            }
            Sound(ping, 0.5f, 0.7f);
            ui.Notice(small, big, 6f, below);
            Teach(120f);
            Snapshot();
            if (Uplifts.Count(save) >= Uplifts.Goal && save.station.hakPalace && save.chapter == 4 && !save.growth.told.Contains("uplifts")) StartCoroutine(Five_());
        }

        IEnumerator Five_()
        {
            Told_("uplifts", 400f);
            Snapshot();
            yield return Quiet_(7f);
            if (leaving) yield break;
            Sound(ping, 0.6f, 0.6f);
            ui.Notice("MAIN QUEST COMPLETE", "FIVE PEOPLES STAND WITH YOU", 7f, "Hak Chompjak will have to talk about Carax now");
            StartCoroutine(Hails_(9f));
        }
    }
}
