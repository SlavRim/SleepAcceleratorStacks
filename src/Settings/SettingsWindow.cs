namespace SleepAcceleratorStacks.Settings;

/// <summary>Draws the mod settings page.</summary>
public static class SettingsWindow
{
    /// <summary>Highest finite limit offered by the slider.</summary>
    private const int SliderMax = 10;

    /// <summary>The slider's last notch, which stands for "unlimited".</summary>
    private const int UnlimitedNotch = SliderMax + 1;

    public static void Draw(Rect inRect, Settings settings)
    {
        var listing = new Listing_Standard();
        listing.Begin(inRect);

        DrawMaxPerBed(listing, settings);
        listing.Gap();
        listing.Label(Translations.MaxPerBedNote.Translate());

        listing.End();
    }

    private static void DrawMaxPerBed(Listing_Standard listing, Settings settings)
    {
        int notch = ToNotch(settings);
        listing.Label(Translations.MaxPerBed.Translate(FormatNotch(notch)));
        notch = Mathf.RoundToInt(listing.Slider(notch, 1, UnlimitedNotch));
        settings.maxPerBed = FromNotch(notch);
    }

    private static int ToNotch(Settings settings) =>
        settings.IsUnlimited ? UnlimitedNotch : Mathf.Clamp(settings.maxPerBed, 1, SliderMax);

    private static int FromNotch(int notch) =>
        notch >= UnlimitedNotch ? Settings.Unlimited : notch;

    private static string FormatNotch(int notch) =>
        notch >= UnlimitedNotch ? Translations.Unlimited.Translate().ToString() : notch.ToString();
}
