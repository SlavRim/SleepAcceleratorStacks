namespace SleepAcceleratorStacks.Settings;

public sealed class Settings : ModSettings
{
    /// <summary>Stored value meaning "no limit".</summary>
    public const int Unlimited = 0;

    /// <summary>Value handed to the game when the limit is off. Far above what can physically fit around a bed.</summary>
    private const int UnlimitedEffective = 999;

    /// <summary>How many sleep accelerators may link to one bed. <see cref="Unlimited"/> means no limit.</summary>
    public int maxPerBed = Unlimited;

    public bool IsUnlimited => maxPerBed <= Unlimited;

    public int EffectiveMaxPerBed => IsUnlimited ? UnlimitedEffective : maxPerBed;

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Values.Look(ref maxPerBed, nameof(maxPerBed), Unlimited);
    }
}
