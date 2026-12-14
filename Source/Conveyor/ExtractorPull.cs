using System;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using VanillaFurnitureExpandedFactory;
using Verse;

namespace BeltExtractors
{
    internal static class ExtractorPull
    {
        // How long an extractor waits before looking in an empty storage again.
        internal const int EmptyStorageRecheckTicks = 30;

        // VFE Factory's own members. If an update renames one, the pull carries on without it.
        private static readonly FieldInfo LastItemProgressField =
            AccessTools.Field(typeof(Building_Conveyor), "lastItemProgress");

        private static readonly AccessTools.FieldRef<Building_Conveyor, float> LastItemProgress =
            LastItemProgressField == null ? null : AccessTools.FieldRefAccess<Building_Conveyor, float>(LastItemProgressField);

        private static readonly MethodInfo ResetConveyorStateMethod =
            AccessTools.Method(typeof(Building_Conveyor), "ResetConveyorState");

        private static readonly Action<Building_Conveyor> ResetConveyorState =
            ResetConveyorStateMethod == null ? null : AccessTools.MethodDelegate<Action<Building_Conveyor>>(ResetConveyorStateMethod);

        internal static void Tick(Building_Conveyor conveyor, Extractor extractor, int now)
        {
            if (!conveyor.Spawned || conveyor.innerContainer.Count > 0)
                return;

            // VFE Factory skips the whole tick of a belt that's empty but waiting, and nothing behind an extractor
            // would wake it up.
            if (conveyor.state == Building_Conveyor.ConveyorState.Waiting)
            {
                if (ResetConveyorState != null)
                    ResetConveyorState(conveyor);
                else
                    conveyor.state = Building_Conveyor.ConveyorState.Empty;
            }

            if (now < extractor.nextScanTick)
                return;

            Building_Storage storage = extractor.storage;
            Thing item = storage.Spawned ? FirstItem(storage, conveyor.Map) : null;
            if (item == null)
            {
                extractor.nextScanTick = now + EmptyStorageRecheckTicks;
                return;
            }

            Thing taken = item.SplitOff(item.stackCount);
            if (taken.Spawned) taken.DeSpawn();
            conveyor.innerContainer.TryAdd(taken);
            conveyor.state = Building_Conveyor.ConveyorState.Moving;
            conveyor.itemProgress = -1f;
            if (LastItemProgress != null)
                LastItemProgress(conveyor) = -1f;
        }

        private static Thing FirstItem(Building_Storage storage, Map map)
        {
            foreach (IntVec3 cell in storage.AllSlotCells())
            {
                foreach (Thing t in cell.GetThingList(map))
                {
                    if (t.def.category == ThingCategory.Item)
                        return t;
                }
            }
            return null;
        }
    }
}
