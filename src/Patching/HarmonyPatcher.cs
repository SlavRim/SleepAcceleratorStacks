using HarmonyLib;

namespace SleepAcceleratorStacks.Patching;

public static class HarmonyPatcher
{
    public static Harmony Harmony { get; } = new (HarmonyId);

    public const string HarmonyId = "Sl4vP0weR.SleepAcceleratorStacks";

    public static void Apply()
    {
        WallMountedFunctionFurniturePatch.Apply(Harmony);
    }
}