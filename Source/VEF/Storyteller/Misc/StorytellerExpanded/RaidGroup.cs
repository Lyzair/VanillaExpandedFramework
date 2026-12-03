using RimWorld;
using System;
using System.Collections.Generic;
using Verse;
using Verse.AI.Group;

namespace VEF.Storyteller
{
    public class RaidGroup : IExposable
    {
        public HashSet<Pawn> pawns;
        public HashSet<Lord> lords;
        public Faction faction;

        public RaidGroup()
        {
            pawns = new HashSet<Pawn>();
            lords = new HashSet<Lord>();
        }

        public void ExposeData()
        {
            var savedPawns = pawns;
            var savedLords = lords;
            var savedFaction = faction;
            if (Scribe.mode == LoadSaveMode.Saving)
            {
                // Saved by reference: a discarded pawn, a lord no lord manager holds any more or a removed faction
                // is not deep-saved anywhere, so the reload logs "Could not resolve reference ... Lord_N / Faction_N".
                // Write pruned copies and leave the live sets alone so every peer keeps identical state.
                savedPawns = new HashSet<Pawn>();
                foreach (var pawn in pawns)
                {
                    if (pawn != null && !pawn.Discarded) savedPawns.Add(pawn);
                }
                var liveLords = new HashSet<Lord>();
                foreach (var map in Find.Maps)
                {
                    var managed = map.lordManager?.lords;
                    if (managed == null) continue;
                    for (int i = 0; i < managed.Count; i++) liveLords.Add(managed[i]);
                }
                savedLords = new HashSet<Lord>();
                foreach (var lord in lords)
                {
                    if (lord != null && liveLords.Contains(lord)) savedLords.Add(lord);
                }
                if (savedFaction != null && !Find.FactionManager.AllFactionsListForReading.Contains(savedFaction))
                {
                    savedFaction = null;
                }
            }
            Scribe_Collections.Look(ref savedPawns, "pawns", LookMode.Reference);
            Scribe_Collections.Look(ref savedLords, "lords", LookMode.Reference);
            Scribe_References.Look(ref savedFaction, "faction");
            if (Scribe.mode != LoadSaveMode.Saving)
            {
                pawns = savedPawns ?? new HashSet<Pawn>();
                lords = savedLords ?? new HashSet<Lord>();
                faction = savedFaction;
            }
        }
    }
}
