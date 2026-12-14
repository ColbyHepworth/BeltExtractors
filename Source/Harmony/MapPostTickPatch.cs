using System;
using HarmonyLib;
using Verse;

namespace BeltExtractors
{
    // Once per map per tick, so belts that aren't extractors pay nothing.
    [HarmonyPatch(typeof(Map), nameof(Map.MapPostTick))]
    public static class MapPostTickPatch
    {
        public static void Postfix(Map __instance)
        {
            try
            {
                ExtractorState.Tick(__instance);
            }
            catch (Exception error)
            {
                Log.ErrorOnce($"[Belt Extractors] Extractor belts failed to pull: {error}", 0x6E1B07);
            }
        }
    }
}
