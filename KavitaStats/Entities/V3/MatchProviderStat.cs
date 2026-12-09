using KavitaStats.Entities.Enum;

namespace KavitaStats.Entities.V3;

/// <summary>
/// Series with an id from one Kavita+ metadata provider
/// </summary>
public class MatchProviderStat
{
    public int Id { get; set; }
    public ScrobbleProvider Provider { get; set; }
    public int Count { get; set; }

    public int ServerStatId { get; set; }
    public virtual ServerStat ServerStat { get; set; }
}
