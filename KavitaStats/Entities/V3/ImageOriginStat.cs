using KavitaStats.Entities.Enum;

namespace KavitaStats.Entities.V3;

public class ImageOriginStat
{
    public int Id { get; set; }
    public ImageOrigin Origin { get; set; }
    public int Count { get; set; }

    public int ServerStatId { get; set; }
    public virtual ServerStat ServerStat { get; set; }
}
