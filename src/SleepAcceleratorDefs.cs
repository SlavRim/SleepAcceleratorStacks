namespace SleepAcceleratorStacks;

/// <summary>
/// Finds the facility defs this mod treats as sleep accelerators: vanilla's <c>SleepAccelerator</c>
/// plus any facility, e.g. a modded or wall-mounted variant, that boosts bed rest effectiveness.
/// </summary>
public static class SleepAcceleratorDefs
{
    private const string VanillaDefName = "SleepAccelerator";

    /// <summary>Loaded sleep accelerator defs that have a facility comp. Empty until defs are loaded.</summary>
    public static IReadOnlyList<ThingDef> All =>
        DefDatabase<ThingDef>.AllDefsListForReading
            .Where(def => def.GetCompProperties<CompProperties_Facility>() is { } props
                && (def.defName == VanillaDefName || BoostsBedRest(props)))
            .ToList();

    private static bool BoostsBedRest(CompProperties_Facility props) =>
        props.statOffsets?.Any(m => m.stat == StatDefOf.BedRestEffectiveness && m.value > 0f) == true;
}
