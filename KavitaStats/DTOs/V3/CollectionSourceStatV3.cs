using KavitaStats.Entities.Enum;

namespace KavitaStats.DTOs.V3;

public class CollectionSourceStatV3
{
    public ScrobbleProvider Source { get; set; }
    public int Count { get; set; }
    public int MissingSeriesCount { get; set; }
}
