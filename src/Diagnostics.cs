using System.Text;
using HarmonyLib;

namespace SleepAcceleratorStacks;

/// <summary>Log output for checking that the limit is applied and how beds see their accelerators.</summary>
public static class Diagnostics
{
    private const string Tag = "[SleepAcceleratorStacks]";

    public static void LogLimitApplied(ThingDef def, int oldMax, int newMax) =>
        Log.Message($"{Tag} {def.defName} ({def.modContentPack?.PackageId ?? "unknown mod"}): maxSimultaneous {oldMax} -> {newMax}");

    public static void LogCompatibilityApplied(string target) =>
        Log.Message($"{Tag} Compatibility patch applied: {target}");

    public static void LogCompatibilityFailed(string target, string reason) =>
        Log.Warning($"{Tag} Compatibility patch for {target} not applied: {reason}. Its own per-bed limit may still apply.");

    public static void LogNoDefsFound() =>
        Log.Warning($"{Tag} No sleep accelerator def found (is Royalty or a mod adding one active?). The mod does nothing.");

    /// <summary>Dumps every built accelerator, its links, and each linked bed's view of them.</summary>
    public static void LogSpawnedState()
    {
        if (Current.ProgramState != ProgramState.Playing || Find.Maps == null)
            return;

        var sb = new StringBuilder($"{Tag} Spawned state:");
        var beds = new HashSet<Thing>();

        foreach (var map in Find.Maps)
        foreach (var def in SleepAcceleratorDefs.All)
        foreach (var thing in map.listerThings.ThingsOfDef(def))
        {
            var facility = thing.TryGetComp<CompFacility>();
            var linked = facility?.LinkedBuildings ?? [];
            sb.AppendLine().Append($"  {Describe(thing)} rot={thing.Rotation} power={PowerState(thing)} canBeActive={facility?.CanBeActive}");
            sb.Append($" max={facility?.Props.maxSimultaneous} linkedTo=[{string.Join(", ", linked.Select(Describe))}]");
            beds.UnionWith(linked);
            AppendNearbyBedChecks(sb, thing);
        }

        foreach (var bed in beds)
        {
            var affected = bed.TryGetComp<CompAffectedByFacilities>();
            if (affected == null)
                continue;

            var stat = StatDefOf.BedRestEffectiveness;
            sb.AppendLine().Append($"  Bed {Describe(bed)} {stat.defName}={bed.GetStatValue(stat)} facilityOffset={affected.GetStatOffset(stat)}");
            foreach (var facility in affected.LinkedFacilitiesListForReading)
                sb.AppendLine().Append($"    {Describe(facility)} active={affected.IsFacilityActive(facility)}");
        }

        AppendDefInfo(sb);
        AppendHarmonyPatches(sb);
        Log.Message(sb.ToString());
    }

    /// <summary>For each bed touching the accelerator, shows which vanilla link check fails.</summary>
    private static void AppendNearbyBedChecks(StringBuilder sb, Thing accelerator)
    {
        var rect = accelerator.OccupiedRect();
        var nearbyBeds = GenAdj.CellsAdjacent8Way(accelerator)
            .Where(c => c.InBounds(accelerator.Map))
            .SelectMany(c => c.GetThingList(accelerator.Map).OfType<Building_Bed>())
            .Distinct();

        foreach (var bed in nearbyBeds)
        {
            var affected = bed.TryGetComp<CompAffectedByFacilities>();
            var slots = Enumerable.Range(0, bed.SleepingSlotsCount).Select(bed.GetSleepingSlotPos).ToList();
            bool cardinalToHead = slots.Any(s => s.IsAdjacentToCardinalOrInside(rect));
            bool facingHead = slots.Any(s => rect.MovedBy(accelerator.Rotation.FacingCell).Contains(s));

            sb.AppendLine().Append($"    near bed {Describe(bed)} rot={bed.Rotation} heads=[{string.Join(", ", slots)}]");
            sb.Append($" cardinalToHead={cardinalToHead} facingHead={facingHead}");
            sb.Append($" canPotentiallyLink={affected?.CanPotentiallyLinkTo(accelerator.def, accelerator.Position, accelerator.Rotation)}");
            sb.Append($" canLink={affected?.CanLinkTo(accelerator)}");
        }
    }

    /// <summary>Catches defs whose facility comp props are not the ones this mod patched.</summary>
    private static void AppendDefInfo(StringBuilder sb)
    {
        foreach (var def in SleepAcceleratorDefs.All)
        {
            var patched = def.GetCompProperties<CompProperties_Facility>();
            sb.AppendLine().Append($"  Def {def.defName} from {def.modContentPack?.PackageId} comps=[");
            sb.Append(string.Join(", ", def.comps.Select(c =>
                c is CompProperties_Facility f
                    ? $"{c.GetType().Name}(max={f.maxSimultaneous}{(ReferenceEquals(f, patched) ? ", patched" : "")})"
                    : c.GetType().Name)));
            sb.Append(']');
        }
    }

    /// <summary>Lists Harmony patches other mods (and this one) put on the facility classes.</summary>
    private static void AppendHarmonyPatches(StringBuilder sb)
    {
        var targets = new[] { typeof(CompAffectedByFacilities), typeof(CompFacility), typeof(Building_Bed) };
        foreach (var method in Harmony.GetAllPatchedMethods().Where(m => targets.Contains(m.DeclaringType)))
        {
            IEnumerable<string> owners = Harmony.GetPatchInfo(method)?.Owners ?? (IEnumerable<string>)[];
            sb.AppendLine().Append($"  Harmony patch on {method.DeclaringType.Name}.{method.Name} by [{string.Join(", ", owners)}]");
        }
    }

    private static string Describe(Thing thing) => $"{thing.def.defName}#{thing.thingIDNumber}@{thing.Position}";

    private static string PowerState(Thing thing) =>
        thing.TryGetComp<CompPowerTrader>() is { } power ? (power.PowerOn ? "on" : "off") : "none";
}
