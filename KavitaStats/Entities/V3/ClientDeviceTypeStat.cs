using KavitaStats.Entities.Enum;

namespace KavitaStats.Entities.V3;

/// <summary>
/// Active client devices of one type, seen in the last 30 days
/// </summary>
public class ClientDeviceTypeStat
{
    public int Id { get; set; }
    public ClientDeviceType ClientType { get; set; }
    public int ActiveCount { get; set; }

    public int ServerStatId { get; set; }
    public virtual ServerStat ServerStat { get; set; }
}
