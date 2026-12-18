#if RW_1_5_OR_GREATER
using LudeonTK;
#endif

namespace SleepAcceleratorStacks;

/// <summary>Entries in the Dev mode debug actions menu.</summary>
public static class DebugActions
{
    [DebugAction("Sleep Accelerator Stacks", "Log accelerator state", allowedGameStates = AllowedGameStates.PlayingOnMap)]
    public static void LogState() => Diagnostics.LogSpawnedState();
}
