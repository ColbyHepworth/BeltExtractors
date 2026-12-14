using HarmonyLib;
using PipeSystem;
using RimWorld;
using VanillaFurnitureExpandedFactory;
using Verse;

namespace BeltExtractors
{
    [HarmonyPatch(typeof(Building_Conveyor), "InvalidateCache")]
    public static class BuildingConveyorInvalidateCachePatch
    {
        public static void Postfix(Building_Conveyor __instance, ref bool ___cachedShowItems, ref Graphic ___cachedGraphic)
        {
            bool wasExtractor = ExtractorState.HasStorageInput(__instance);
            IntVec3 behindCell = __instance.Position + __instance.Rotation.Opposite.FacingCell;

            Building_Storage validStorage = null;
            if (behindCell.InBounds(__instance.Map))
            {
                foreach (Thing t in behindCell.GetThingList(__instance.Map))
                {
                    if (t is Building_Storage storage
                        && !(storage is Building_FactoryHopper)
                        && storage.def.GetModExtension<FactoryHopperExtension>()?.isfactoryHopper != true)
                    {
                        validStorage = storage;
                        break;
                    }
                }
            }

            ExtractorState.Set(__instance, validStorage);
            if (validStorage != null)
                ___cachedShowItems = false;
            // The graphic is picked once and cached, so make sure it's picked again after this belt changes.
            if (validStorage != null || wasExtractor)
                ___cachedGraphic = null;
        }
    }
}
