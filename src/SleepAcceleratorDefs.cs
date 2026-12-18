namespace SleepAcceleratorStacks;

/// <summary>
/// The facility defs this mod treats as sleep accelerators: vanilla's <c>SleepAccelerator</c>
/// plus any facility, e.g. a modded or wall-mounted variant, that boosts bed rest effectiveness.
/// </summary>
public static class SleepAcceleratorDefs
{
    private const string VanillaDefName = "SleepAccelerator";

    private static HashSet<ThingDef> defs = [];

    /// <summary>All sleep accelerator defs. Empty until <see cref="Initialize"/> runs.</summary>
    public static IReadOnlyCollection<ThingDef> All => defs;

    /// <summary>Cheap membership test used from the Harmony patches.</summary>
    public static bool Contains(ThingDef? def) => def is not null && defs.Contains(def);

    /// <summary>Collects the defs. Call once the def database is loaded.</summary>
    public static void Initialize() =>
        defs = new HashSet<ThingDef>(DefDatabase<ThingDef>.AllDefsListForReading
            .Where(def => def.GetCompProperties<CompProperties_Facility>() is { } props
                && (def.defName == VanillaDefName || BoostsBedRest(props))));

    private static bool BoostsBedRest(CompProperties_Facility props) =>
        props.statOffsets?.Any(m => m.stat == StatDefOf.BedRestEffectiveness && m.value > 0f) == true;
}
