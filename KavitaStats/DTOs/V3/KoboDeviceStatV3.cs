using KavitaStats.Entities.Enum;

namespace KavitaStats.DTOs.V3;
#nullable enable

public class KoboDeviceStatV3
{
    /// <summary>
    /// The model the Kobo reports ("Kobo Libra 2"), "Redacted" when Kavita found it did not look like one, null when none was sent
    /// </summary>
    public string? Model { get; set; }
    public KoboDevicePreset Preset { get; set; }
    public bool IsGreyscale { get; set; }
    /// <summary>
    /// JPEG quality, 70 to 100
    /// </summary>
    public int Quality { get; set; }
    public bool AutoContrast { get; set; }
    public bool BlackLevel { get; set; }
    public KoboCropMode CropMargins { get; set; }
    public KoboSpreadMode Spreads { get; set; }
    /// <summary>
    /// A gamma value is set
    /// </summary>
    public bool GammaSet { get; set; }
    public bool Upscale { get; set; }
    /// <summary>
    /// Null when the device follows the series' reading profile
    /// </summary>
    public ReadingDirection? ReadingDirectionOverride { get; set; }
}
