using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Nostravector
{
    /// <summary>Residents who are made out here, as on Earth (Frontier/Arrivals.cs): they beam over, stay a few minutes, and then live like all the others.</summary>
    public partial class SpaceDirector
    {
        /// <summary>Seconds.</summary>
        const float FirstVisit = 180f;
        readonly Dictionary<string, float> newcomers = new Dictionary<string, float>();

        bool IsNew(Resident r) => newcomers.TryGetValue(r.id, out float until) && Time.time < until;
        IEnumerable<Resident> Newcomers => newcomers.Count == 0 ? Enumerable.Empty<Resident>() : save.residents.Where(IsNew).Reverse();

        /// <summary>Somebody new, or a wanderer of this save who is among the residents already.</summary>
        void SendsIn(Resident r)
        {
            bool made = !save.residents.Contains(r), counts = made && save.station.FaceMade();
            if (made) save.residents.Add(r);
            newcomers[r.id] = Time.time + FirstVisit;
            heralds.Add(r.id);
            contacts = null;
            band.Look();
            if (counts) Faced(r); else ui.Notice("SOMEBODY NEW LIVES IN THIS WORLD", Speech.Name(r.look.callsign).ToUpperInvariant(), 5f);
            if (!Marching) folk.Gain($"{Speech.Name(r.look.callsign)} beams over as soon as you are on foot");
            Snapshot();
        }
    }
}
