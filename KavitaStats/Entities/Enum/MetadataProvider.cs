using System.ComponentModel;

namespace KavitaStats.Entities.Enum;

public enum MetadataProvider
{
    [Description("Hardcover")]
    Hardcover = 2,
    [Description("MangaBaka")]
    Mangabaka = 3,
    [Description("Comic Book Roundup")]
    ComicBookRoundup = 4,
}
