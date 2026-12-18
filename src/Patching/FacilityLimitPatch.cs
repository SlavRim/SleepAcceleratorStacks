using HarmonyLib;

namespace SleepAcceleratorStacks.Patching;

/// <summary>
/// Enforces <see cref="SleepAcceleratorLimit"/> on the vanilla facility-linking methods.
/// </summary>
/// <remarks>
/// The postfixes run last (<see cref="Priority.Last"/>) and only touch sleep accelerators, so
/// whatever another mod's prefix or postfix decided about the per-bed limit is overridden, while
/// its placement rules still apply because <see cref="SleepAcceleratorLimit"/> calls the
/// (possibly patched) vanilla placement checks. Applied once; the settings decide per call.
/// </remarks>
public static class FacilityLimitPatch
{
    public static void Apply(Harmony harmony)
    {
        var type = typeof(CompAffectedByFacilities);
        Postfix(harmony, AccessTools.Method(type, nameof(CompAffectedByFacilities.CanPotentiallyLinkTo), [typeof(ThingDef), typeof(IntVec3), typeof(Rot4)]), nameof(CanPotentiallyLinkTo));
        Postfix(harmony, AccessTools.Method(type, nameof(CompAffectedByFacilities.GetPotentiallySupplantedFacility)), nameof(GetPotentiallySupplantedFacility));
        Postfix(harmony, AccessTools.Method(type, nameof(CompAffectedByFacilities.PotentialThingsToLinkTo)), nameof(PotentialThingsToLinkTo));
    }

    private static void Postfix(Harmony harmony, MethodInfo target, string postfix) =>
        harmony.Patch(target, postfix: new HarmonyMethod(typeof(FacilityLimitPatch), postfix) { priority = Priority.Last });

    private static void CanPotentiallyLinkTo(CompAffectedByFacilities __instance, ThingDef facilityDef, IntVec3 facilityPos, Rot4 facilityRot, ref bool __result)
    {
        if (SleepAcceleratorDefs.Contains(facilityDef))
            __result = SleepAcceleratorLimit.CanLink(__instance, facilityDef, facilityPos, facilityRot);
    }

    private static void GetPotentiallySupplantedFacility(CompAffectedByFacilities __instance, ThingDef facilityDef, ref Thing __result)
    {
        if (SleepAcceleratorDefs.Contains(facilityDef))
            __result = SleepAcceleratorLimit.Supplanted(__instance);
    }

    // Arguments by index: the map parameter is named differently across game versions.
    private static void PotentialThingsToLinkTo(ThingDef __0, IntVec3 __1, Rot4 __2, Map __3, ref IEnumerable<Thing> __result)
    {
        if (SleepAcceleratorDefs.All.Count > 0)
            __result = SleepAcceleratorLimit.PotentialLinks(__result, __0, __1, __2, __3);
    }
}
