using KavitaStats.Entities.Enum;

namespace KavitaStats.Entities.V3;

/// <summary>
/// A user's reading lists from one provider
/// </summary>
public class ReadingListProviderStat
{
    public int Id { get; set; }
    public ReadingListProvider Provider { get; set; }
    public int Count { get; set; }

    public int UserStatId { get; set; }
    public virtual UserStat UserStat { get; set; }
}
