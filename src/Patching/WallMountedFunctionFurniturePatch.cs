using HarmonyLib;

namespace SleepAcceleratorStacks.Patching;

/// <summary>
/// Compatibility with [DG] Wall Mounted Function Furniture (<c>wallmounted.functionfurniture</c>).
/// </summary>
/// <remarks>
/// That mod's Harmony patches on <see cref="CompAffectedByFacilities"/> put the vanilla and
/// wall-mounted sleep accelerators into one "SleepAccelerator" group with a hardcoded limit of 1,
/// bypassing <see cref="CompProperties_Facility.maxSimultaneous"/>. While the configured limit is
/// above 1, sleep accelerators are taken out of that group, which hands them back to vanilla
/// linking and the limit this mod sets. The patch is applied once; the settings decide per call.
/// <para>
/// <c>Facilities.Group</c> is patched rather than <c>Facilities.Limit</c> because the latter is
/// small enough to be inlined into its callers, which would make a patch on it unreliable.
/// </para>
/// </remarks>
public static class WallMountedFunctionFurniturePatch
{
    private const string FacilitiesTypeName = "WMFF.Additions.Facilities";
    private const string SleepAcceleratorGroup = "SleepAccelerator";

    /// <summary>Patches the mod if it is loaded.</summary>
    public static void Apply(Harmony harmony)
    {
        var facilities = GenTypes.GetTypeInAnyAssembly(FacilitiesTypeName);
        if (facilities == null)
            return;

        var group = AccessTools.Method(facilities, "Group", [typeof(ThingDef)]);
        if (group == null)
        {
            Diagnostics.LogCompatibilityFailed(nameof(WallMountedFunctionFurniturePatch), $"{FacilitiesTypeName}.Group not found");
            return;
        }

        harmony.Patch(group, postfix: new HarmonyMethod(typeof(WallMountedFunctionFurniturePatch), nameof(GroupPostfix)));
        Diagnostics.LogCompatibilityApplied(nameof(WallMountedFunctionFurniturePatch));
    }

    private static void GroupPostfix(ref string __result)
    {
        // At a limit of 1 the mod's own shared limit already matches; keep its behaviour.
        if (__result == SleepAcceleratorGroup && (Mod.Settings?.EffectiveMaxPerBed ?? 1) > 1)
            __result = null;
    }
}
