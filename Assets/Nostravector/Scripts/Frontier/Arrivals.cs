using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Nostravector
{
    /// <summary>
    /// Residents who are made without leaving the game (Menu/ResidentMaker.cs, on J or in the pause menu). They beam over, go along with the
    /// player for a few minutes, and then live like all the others.
    /// </summary>
    public partial class FrontierDirector
    {
        /// <summary>Seconds.</summary>
        const float FirstVisit = 180f;
        readonly Dictionary<string, float> newcomers = new Dictionary<string, float>();

        bool IsNew(Resident r) => newcomers.TryGetValue(r.id, out float until) && Time.time < until;
        IEnumerable<Resident> Newcomers => newcomers.Count == 0 ? Enumerable.Empty<Resident>() : save.residents.Where(IsNew).Reverse();

        /// <summary>Somebody new, or a wanderer of this save who is among the residents already.</summary>
        void SendsIn(Resident r)
        {
            if (!save.residents.Contains(r)) save.residents.Add(r);
            ui.residents = save.residents.Count;
            newcomers[r.id] = Time.time + FirstVisit;
            heralds.Add(r.id);
            contacts = null;
            band.Look();
            tidings.Enqueue(("SOMEBODY NEW LIVES IN THIS WORLD", Speech.Name(r.look.callsign)));
            if (!Marching) ui.Gain($"{Speech.Name(r.look.callsign)} beams over as soon as you are on foot");
            Snapshot();
        }
    }
}
