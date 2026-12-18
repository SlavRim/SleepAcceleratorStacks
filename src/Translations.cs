namespace SleepAcceleratorStacks;

/// <summary>Keyed translation entries from <c>Assets/Languages/*/Keyed</c>.</summary>
public static class Translations
{
    private const string Prefix = "SleepAcceleratorStacks_";

    public const string SettingsCategory = Prefix + nameof(SettingsCategory);

    /// <summary>Slider label. Argument: the current limit, already formatted.</summary>
    public const string MaxPerBed = Prefix + nameof(MaxPerBed);

    public const string MaxPerBedNote = Prefix + nameof(MaxPerBedNote);

    public const string Unlimited = Prefix + nameof(Unlimited);
}
