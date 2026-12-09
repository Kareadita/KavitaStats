using KavitaStats.Entities.Enum;

namespace KavitaStats.Entities.V3;

/// <summary>
/// Failed Kavita+ audit log entries of one category in the last 30 days
/// </summary>
public class KavitaPlusFailureStat
{
    public int Id { get; set; }
    public KavitaPlusAuditCategory Category { get; set; }
    public int Count { get; set; }

    public int ServerStatId { get; set; }
    public virtual ServerStat ServerStat { get; set; }
}
