using System.ComponentModel;

namespace KavitaStats.Entities.Enum;

public enum KoboDevicePreset
{
    [Description("Custom")]
    Custom = 0,
    [Description("Libra Colour")]
    LibraColour = 1,
    [Description("Clara Colour")]
    ClaraColour = 2,
    [Description("Libra 2 / Libra H2O")]
    LibraTwo = 3,
    [Description("Clara BW / Clara 2E / Clara HD")]
    ClaraBw = 4,
    [Description("Sage / Forma")]
    Sage = 5,
    [Description("Elipsa / Aura ONE")]
    Elipsa = 6,
}
