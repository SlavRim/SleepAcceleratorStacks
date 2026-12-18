namespace SleepAcceleratorStacks;

/// <summary>
/// Vanilla caps how many facilities of one kind can link to a building through
/// <see cref="CompProperties_Facility.maxSimultaneous"/>; the sleep accelerator ships with 1.
/// The bed already sums the stat offsets of every linked, active facility, so raising
/// the cap is all it takes for the accelerators to stack.
/// </summary>
public static class SleepAcceleratorPatcher
{
    /// <summary>
    /// Applies the saved limit once defs are loaded. Queued from the mod constructor, where the
    /// def database is still empty.
    /// </summary>
    public static void ApplyOnStartup()
    {
        SleepAcceleratorDefs.Initialize();
        if (!SleepAcceleratorDefs.All.Any())
        {
            Diagnostics.LogNoDefsFound();
            return;
        }
        ApplyLimit(Mod.Settings.EffectiveMaxPerBed);
    }

    /// <summary>Applies the current settings and relinks built accelerators if the limit changed.</summary>
    public static void ApplySettings()
    {
        var changedDefs = ApplyLimit(Mod.Settings.EffectiveMaxPerBed);
        if (changedDefs.Count > 0)
            FacilityRelinker.RelinkSpawned(changedDefs);
        if (Prefs.DevMode)
            Diagnostics.LogSpawnedState();
    }

    /// <summary>Writes <paramref name="max"/> into the facility props and returns the defs that changed.</summary>
    private static List<ThingDef> ApplyLimit(int max)
    {
        var changed = new List<ThingDef>();
        foreach (var def in SleepAcceleratorDefs.All)
        {
            var props = def.GetCompProperties<CompProperties_Facility>();
            if (props.maxSimultaneous == max)
                continue;

            Diagnostics.LogLimitApplied(def, props.maxSimultaneous, max);
            props.maxSimultaneous = max;
            changed.Add(def);
        }
        return changed;
    }
}
