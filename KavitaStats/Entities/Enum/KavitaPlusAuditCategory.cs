using System.ComponentModel;

namespace KavitaStats.Entities.Enum;

public enum KavitaPlusAuditCategory
{
    [Description("Match")]
    Match = 0,
    [Description("Metadata")]
    Metadata = 1,
    [Description("Scrobble")]
    Scrobble = 2,
    [Description("Sync")]
    Sync = 3,
    [Description("System")]
    System = 4,
}
