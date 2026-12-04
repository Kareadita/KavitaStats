using KavitaStats.Entities.Enum;

namespace KavitaStats.Entities.V3;
#nullable enable

/// <summary>
/// One Kobo a user syncs, with its display settings
/// </summary>
public class KoboDeviceStat
{
    public int Id { get; set; }
    /// <summary>
    /// The model the Kobo reports ("Kobo Libra 2"), "Redacted" when Kavita found it did not look like one, null when none was sent
    /// </summary>
    public string? Model { get; set; }
    public KoboDevicePreset Preset { get; set; }
    public bool IsGreyscale { get; set; }
    public int Quality { get; set; }
    public bool AutoContrast { get; set; }
    public bool BlackLevel { get; set; }
    public KoboCropMode CropMargins { get; set; }
    public KoboSpreadMode Spreads { get; set; }
    public bool GammaSet { get; set; }
    public bool Upscale { get; set; }
    /// <summary>
    /// Null when the device follows the series' reading profile
    /// </summary>
    public ReadingDirection? ReadingDirectionOverride { get; set; }

    public int UserStatId { get; set; }
    public virtual UserStat UserStat { get; set; } = null!;
}
