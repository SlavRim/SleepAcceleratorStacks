global using Mod = SleepAcceleratorStacks.Mod;
using SleepAcceleratorStacks.Patching;
using SleepAcceleratorStacks.Settings;

namespace SleepAcceleratorStacks;

[StaticConstructorOnStartup]
public sealed class Mod : Verse.Mod
{
    public static Mod Instance { get; private set; }
    public static Settings.Settings Settings { get; private set; }

    static Mod()
    {
        HarmonyPatcher.Apply();
    }

    public Mod(ModContentPack content) : base(content)
    {
        Instance = this;
        Settings = GetSettings<Settings.Settings>();

        // Defs aren't loaded yet; run once the loading long event finishes.
        LongEventHandler.ExecuteWhenFinished(SleepAcceleratorPatcher.ApplyOnStartup);
    }

    public override string SettingsCategory() => Translations.SettingsCategory.Translate();

    public override void DoSettingsWindowContents(Rect inRect) => SettingsWindow.Draw(inRect, Settings);

    public override void WriteSettings()
    {
        base.WriteSettings();
        SleepAcceleratorPatcher.ApplySettings();
    }
}
