using System.ComponentModel;

namespace KavitaStats.Entities.Enum;

public enum ClientDeviceType
{
    [Description("Unknown")]
    Unknown = 0,
    [Description("Web Browser")]
    WebBrowser = 1,
    [Description("Web App")]
    WebApp = 2,
    [Description("KOReader")]
    KoReader = 3,
    [Description("Panels")]
    Panels = 4,
    [Description("Librera")]
    Librera = 5,
    [Description("OPDS Client")]
    OpdsClient = 6,
    [Description("Kobo")]
    Kobo = 7,
    [Description("Tooling")]
    Tooling = 8,
}
