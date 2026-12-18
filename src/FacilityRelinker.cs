namespace SleepAcceleratorStacks;

/// <summary>Re-evaluates the links of facilities already built on the loaded maps.</summary>
public static class FacilityRelinker
{
    public static void RelinkSpawned(IEnumerable<ThingDef> facilityDefs)
    {
        if (Current.ProgramState != ProgramState.Playing || Find.Maps == null)
            return;

        var facilities = FindSpawned(facilityDefs).ToList();

        // Unlink everything first so relinking isn't skewed by stale links when the limit is lowered.
        foreach (var comp in facilities)
            comp.UnlinkAll();
        foreach (var comp in facilities)
            comp.LinkToNearbyBuildings();
    }

    private static IEnumerable<CompFacility> FindSpawned(IEnumerable<ThingDef> facilityDefs) =>
        from map in Find.Maps
        from def in facilityDefs
        from thing in map.listerThings.ThingsOfDef(def)
        let comp = thing.TryGetComp<CompFacility>()
        where comp != null
        select comp;
}
