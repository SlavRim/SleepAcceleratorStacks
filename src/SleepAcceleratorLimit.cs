namespace SleepAcceleratorStacks;

/// <summary>
/// The per-bed sleep accelerator limit, computed independently of vanilla's per-def
/// <see cref="CompProperties_Facility.maxSimultaneous"/> and of other mods' caps.
/// All sleep accelerator defs count together, so the limit is truly "per bed".
/// </summary>
public static class SleepAcceleratorLimit
{
    public static int Max => Mod.Settings.EffectiveMaxPerBed;

    /// <summary>Whether a sleep accelerator at the given spot may link to <paramref name="bed"/>.</summary>
    public static bool CanLink(CompAffectedByFacilities bed, ThingDef def, IntVec3 pos, Rot4 rot)
    {
        if (!FitsPlacement(bed, def, pos, rot))
            return false;

        var worst = Worst(bed, out int count);
        return count < Max || (worst != null && IsBetter(bed.parent, def, pos, rot, worst));
    }

    /// <summary>The linked accelerator a new one at the given spot would replace, if the bed is full.</summary>
    public static Thing Supplanted(CompAffectedByFacilities bed)
    {
        var worst = Worst(bed, out int count);
        return count >= Max ? worst : null;
    }

    /// <summary>
    /// Replaces the sleep accelerators in <paramref name="potential"/> with the closest
    /// <see cref="Max"/> that fit. Other facilities pass through untouched.
    /// </summary>
    public static IEnumerable<Thing> PotentialLinks(IEnumerable<Thing> potential, ThingDef myDef, IntVec3 myPos, Rot4 myRot, Map map)
    {
        foreach (var thing in potential)
        {
            if (!SleepAcceleratorDefs.Contains(thing.def))
                yield return thing;
        }

        var linkable = myDef.GetCompProperties<CompProperties_AffectedByFacilities>()?.linkableFacilities;
        if (linkable == null || map == null)
            yield break;

        var center = GenThing.TrueCenter(myPos, myRot, myDef.size, myDef.Altitude);
        var accelerators = linkable
            .Where(SleepAcceleratorDefs.Contains)
            .SelectMany(def => map.listerThings.ThingsOfDef(def))
            .Where(thing => CanEverLink(thing) && FitsPlacement(thing, myDef, myPos, myRot, map))
            .OrderBy(thing => Vector3.Distance(center, thing.TrueCenter()))
            .ThenBy(thing => thing.Position.x)
            .ThenBy(thing => thing.Position.z)
            .Take(Max);

        foreach (var thing in accelerators)
            yield return thing;
    }

    /// <summary>Placement rules (adjacency, facing, line of sight, med-bed only), including other mods' patches to them.</summary>
    private static bool FitsPlacement(CompAffectedByFacilities bed, ThingDef def, IntVec3 pos, Rot4 rot)
    {
        var parent = bed.parent;
#if RW_1_5_OR_GREATER
        if (!CompAffectedByFacilities.CanPotentiallyLinkTo_Static(def, pos, rot, parent.def, parent.Position, parent.Rotation, parent.Map))
#else
        if (!CompAffectedByFacilities.CanPotentiallyLinkTo_Static(def, pos, rot, parent.def, parent.Position, parent.Rotation))
#endif
            return false;
        return bed.IsPotentiallyValidFacilityForMe(def, pos, rot);
    }

    private static bool FitsPlacement(Thing facility, ThingDef myDef, IntVec3 myPos, Rot4 myRot, Map map)
    {
#if RW_1_5_OR_GREATER
        return CompAffectedByFacilities.CanPotentiallyLinkTo_Static(facility, myDef, myPos, myRot, map);
#else
        return CompAffectedByFacilities.CanPotentiallyLinkTo_Static(facility, myDef, myPos, myRot);
#endif
    }

    private static bool CanEverLink(Thing facility)
    {
        var comp = facility.TryGetComp<CompFacility>();
#if RW_1_6_OR_GREATER
        return comp != null && comp.CanLink();
#else
        return comp != null;
#endif
    }

    /// <summary>The farthest linked accelerator, and how many are linked.</summary>
    private static Thing Worst(CompAffectedByFacilities bed, out int count)
    {
        count = 0;
        Thing worst = null;
        foreach (var thing in bed.LinkedFacilitiesListForReading)
        {
            if (!SleepAcceleratorDefs.Contains(thing.def))
                continue;
            count++;
            if (worst == null || IsBetter(bed.parent, worst.def, worst.Position, worst.Rotation, thing))
                worst = thing;
        }
        return worst;
    }

    /// <summary>Vanilla's tie-breaking order (closer, then lower x, then lower z), but across defs.</summary>
    private static bool IsBetter(Thing bed, ThingDef def, IntVec3 pos, Rot4 rot, Thing than)
    {
        var center = bed.TrueCenter();
        float a = Vector3.Distance(center, GenThing.TrueCenter(pos, rot, def.size, def.Altitude));
        float b = Vector3.Distance(center, than.TrueCenter());
        if (a != b)
            return a < b;
        if (pos.x != than.Position.x)
            return pos.x < than.Position.x;
        return pos.z < than.Position.z;
    }
}
