using KavitaStats.Entities.Enum;

namespace KavitaStats.DTOs.V3;

public class MatchProviderStatV3
{
    public ScrobbleProvider Provider { get; set; }
    public int Count { get; set; }
}
