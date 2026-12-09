using System.ComponentModel;

namespace KavitaStats.Entities.Enum;

public enum ScrobbleProvider
{
    [Description("Kavita")]
    Kavita = 0,
    [Description("AniList")]
    AniList = 1,
    [Description("MAL")]
    Mal = 2,
    [Description("Comic Book Roundup")]
    Cbr = 4,
    [Description("Hardcover")]
    Hardcover = 5,
    [Description("MangaBaka")]
    MangaBaka = 6,
}
