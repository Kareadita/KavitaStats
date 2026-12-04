using KavitaStats.Entities.Enum;

namespace KavitaStats.DTOs.V3;

public class ClientDeviceTypeStatV3
{
    public ClientDeviceType ClientType { get; set; }
    /// <summary>
    /// Active devices of this type seen in the last 30 days
    /// </summary>
    public int ActiveCount { get; set; }
}
