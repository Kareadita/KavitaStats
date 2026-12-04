using System.ComponentModel;

namespace KavitaStats.Entities.Enum;

public enum KoboCropMode
{
    [Description("Off")]
    Off = 0,
    [Description("Margins")]
    Margins = 1,
    [Description("Margins and Page Numbers")]
    MarginsAndPageNumbers = 2,
}
