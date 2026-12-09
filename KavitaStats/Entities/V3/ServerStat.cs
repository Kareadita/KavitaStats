using System;
using System.Collections.Generic;
using KavitaStats.Entities.Enum;
using KavitaStats.Entities.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace KavitaStats.Entities.V3;

[Index("InstallId", IsUnique = true)]
public class ServerStat : IHasDate
{
    public int Id { get; set; }
    public string InstallId { get; set; }
    /// <summary>
    /// Has the server opted out of sending stats
    /// </summary>
    public bool OptedOut { get; set; }
    public string Os { get; set; }
    public bool IsDocker { get; set; }
    public string DotnetVersion { get; set; }
    public string KavitaVersion { get; set; }
    public string InitialKavitaVersion { get; set; }
    /// <summary>
    /// Null when the install reported a date before Kavita's first release
    /// </summary>
    public DateTime? InitialInstallDate { get; set; }
    public int NumOfCores { get; set; }
    public CpuArchitecture? CpuArchitecture { get; set; }
    public X64InstructionLevel? X64InstructionLevel { get; set; }
    public string OsLocale { get; set; }
    public long TimeToOpeCbzMs { get; set; }
    public long TimeToOpenCbzPages { get; set; }
    public long TimeToPingKavitaStatsApi { get; set; }

    public int NumberOfCollections { get; set; }
    public int NumberOfReadingLists { get; set; }
    public int TotalFiles { get; set; }
    public int TotalGenres { get; set; }
    public int TotalSeries { get; set; }
    public int TotalLibraries { get; set; }
    public int TotalPeople { get; set; }
    public int MaxSeriesInALibrary { get; set; }
    public int MaxVolumesInASeries { get; set; }
    public int MaxChaptersInASeries { get; set; }

    public bool OpdsEnabled { get; set; }
    public bool? EnableFolderWatching { get; set; }
    public EncodeFormat EncodeMediaAs { get; set; }
    public DateTime LastReadTime { get; set; }
    public bool ActiveKavitaPlusSubscription { get; set; }
    public bool UsingRestrictedProfiles { get; set; }
    public bool MatchedMetadataEnabled { get; set; }
    public bool OidcEnabled { get; set; }
    /// <summary>
    /// Sum of <see cref="MediaErrors"/> counts, null when the Kavita version does not send media errors
    /// </summary>
    public int? TotalMediaErrors { get; set; }
    /// <summary>
    /// Sum of <see cref="ImageOrigins"/> counts, null when the Kavita version does not send image origins
    /// </summary>
    public int? TotalImages { get; set; }
    /// <summary>
    /// Kobo devices across all users, null when the Kavita version does not send Kobo stats
    /// </summary>
    public int? KoboDeviceCount { get; set; }
    public bool? KoboImageProcessingDisabled { get; set; }
    /// <summary>
    /// The admin's default Kobo image steps differ from Kavita's built-in ones
    /// </summary>
    public bool? KoboDefaultsChanged { get; set; }
    public bool? KepubifyEnabled { get; set; }
    public KepubifySource? KepubifySource { get; set; }
    /// <summary>
    /// Null when kepubify is working, or the Kavita version does not send it
    /// </summary>
    public KepubifyOffReason? KepubifyOffReason { get; set; }
    /// <summary>
    /// Unprocessed scrobble events, null when the Kavita version does not send it
    /// </summary>
    public int? ScrobbleBacklogCount { get; set; }
    /// <summary>
    /// Age in days of the oldest unprocessed scrobble event, null when there is none
    /// </summary>
    public int? ScrobbleBacklogOldestDays { get; set; }

    public DateTime Created { get; set; }
    public DateTime LastModified { get; set; }

    public ICollection<LibraryStat> Libraries { get; set; }
    public ICollection<RelationshipStat> Relationships { get; set; }
    public ICollection<UserStat> Users { get; set; }
    public ICollection<MediaErrorStat> MediaErrors { get; set; }
    public ICollection<ImageOriginStat> ImageOrigins { get; set; }
    public ICollection<ClientDeviceTypeStat> ClientDeviceTypes { get; set; }
    public ICollection<MatchProviderStat> MatchProviders { get; set; }
    public ICollection<KavitaPlusFailureStat> KavitaPlusFailures { get; set; }

}