using System.ComponentModel;

namespace KavitaStats.Entities.Enum;

public enum ImageOrigin
{
    [Description("Scan")]
    Scan = 0,
    [Description("Upload")]
    Upload = 1,
    [Description("Kavita+")]
    KavitaPlus = 2,
    [Description("CoversDB")]
    CoversDb = 3,
    [Description("OIDC")]
    Oidc = 4,
    [Description("Composite")]
    Composite = 5,
    [Description("Legacy")]
    Legacy = 6,
    [Description("Website")]
    Website = 7
}
