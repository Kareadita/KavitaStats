using System.ComponentModel;

namespace KavitaStats.Entities.Enum;

public enum ReadingListProvider
{
    [Description("Kavita")]
    None = 0,
    [Description("File")]
    File = 1,
    [Description("Url")]
    Url = 2,
}
