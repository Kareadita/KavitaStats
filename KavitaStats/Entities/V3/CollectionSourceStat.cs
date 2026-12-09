using KavitaStats.Entities.Enum;

namespace KavitaStats.Entities.V3;

/// <summary>
/// A user's collections from one source. Kavita is a normal collection; any other source is synced by Kavita+
/// </summary>
public class CollectionSourceStat
{
    public int Id { get; set; }
    public ScrobbleProvider Source { get; set; }
    public int Count { get; set; }
    /// <summary>
    /// Series on the source lists that Kavita could not find in the library. 0 for Kavita collections
    /// </summary>
    public int MissingSeriesCount { get; set; }

    public int UserStatId { get; set; }
    public virtual UserStat UserStat { get; set; }
}
