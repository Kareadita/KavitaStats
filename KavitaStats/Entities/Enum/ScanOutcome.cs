using System.ComponentModel;

namespace KavitaStats.Entities.Enum;

public enum ScanOutcome
{
    [Description("Completed")]
    Completed = 0,
    [Description("Completed Empty")]
    CompletedEmpty = 1,
    [Description("Root Empty")]
    RootEmpty = 2,
    [Description("Root Unreadable")]
    RootUnreadable = 3,
    [Description("Root Missing")]
    RootMissing = 4,
    [Description("Failed")]
    Failed = 5
}
