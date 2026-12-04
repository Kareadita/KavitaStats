using System.ComponentModel;

namespace KavitaStats.Entities.Enum;

public enum KepubifyOffReason
{
    [Description("Disabled")]
    Disabled = 0,
    [Description("File Missing")]
    FileMissing = 1,
    [Description("Hash Mismatch")]
    HashMismatch = 2,
    [Description("Version Check Failed")]
    VersionCheckFailed = 3,
}
