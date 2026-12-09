using KavitaStats.Entities.Enum;

namespace KavitaStats.DTOs.V3;

public class KavitaPlusFailureStatV3
{
    public KavitaPlusAuditCategory Category { get; set; }
    public int Count { get; set; }
}
