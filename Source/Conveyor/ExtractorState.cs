using System;
using System.Collections.Generic;
using RimWorld;
using VanillaFurnitureExpandedFactory;
using Verse;

namespace BeltExtractors
{
    internal static class ExtractorState
    {
        private static readonly Dictionary<Building_Conveyor, Extractor> Extractors =
            new Dictionary<Building_Conveyor, Extractor>();

        private static readonly List<KeyValuePair<Building_Conveyor, Extractor>> TickBuffer =
            new List<KeyValuePair<Building_Conveyor, Extractor>>();

        // The game the belts above belong to. Loading another game starts the list again.
        private static Game game;

        internal static bool HasStorageInput(Building_Conveyor conveyor) => Extractors.ContainsKey(conveyor);

        internal static void Set(Building_Conveyor conveyor, Building_Storage storage)
        {
            ForgetOtherGames();
            if (storage == null)
            {
                Extractors.Remove(conveyor);
                return;
            }
            if (Extractors.TryGetValue(conveyor, out Extractor extractor))
                extractor.storage = storage;
            else
                Extractors[conveyor] = new Extractor { storage = storage };
        }

        internal static void Remove(Building_Conveyor conveyor) => Extractors.Remove(conveyor);

        internal static void Tick(Map map)
        {
            ForgetOtherGames();
            if (Extractors.Count == 0)
                return;

            // A pull moves items around, so go through a copy in case anything changes the list meanwhile.
            TickBuffer.Clear();
            TickBuffer.AddRange(Extractors);
            int now = Find.TickManager.TicksGame;
            for (int i = 0; i < TickBuffer.Count; i++)
            {
                Building_Conveyor conveyor = TickBuffer[i].Key;
                if (conveyor.Map != map)
                    continue;
                // One belt that fails, say beside a modded storage, mustn't stop the others.
                try
                {
                    ExtractorPull.Tick(conveyor, TickBuffer[i].Value, now);
                }
                catch (Exception error)
                {
                    Log.ErrorOnce($"[Belt Extractors] An extractor belt failed to pull: {error}", conveyor.thingIDNumber ^ 0x6E1B07);
                }
            }
            TickBuffer.Clear();
        }

        private static void ForgetOtherGames()
        {
            if (game == Current.Game)
                return;
            Extractors.Clear();
            game = Current.Game;
        }
    }

    internal sealed class Extractor
    {
        public Building_Storage storage;

        // When an empty storage gets looked at again.
        public int nextScanTick;
    }
}
