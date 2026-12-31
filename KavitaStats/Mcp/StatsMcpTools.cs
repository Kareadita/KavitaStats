using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using KavitaStats.Data;
using KavitaStats.Entities;
using KavitaStats.Entities.Enum;
using KavitaStats.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using ModelContextProtocol;
using ModelContextProtocol.Server;

namespace KavitaStats.Mcp;

public record StatsSchema(string Notes, IReadOnlyList<string> V3Tables, IReadOnlyList<string> V2Tables,
    IReadOnlyDictionary<string, IReadOnlyDictionary<int, string>> Enums);

public record StatsOverview(int ActiveInstalls, int TotalInstalls, int V3ReportingInstalls, int V3OptedOutInstalls,
    int V3Users, IReadOnlyList<HistoricalSnapshot> RecentWeeklySnapshots);

[McpServerToolType]
public class StatsMcpTools(ReadOnlySqlRunner sqlRunner, DataContextV3 dataContextV3, IUiStatsCacheService cacheService)
{
    private const string SchemaNotes = """
        stats-v3.db ("v3") is the current data. stats.db ("v2") is legacy data from Kavita versions before v3 stats.

        v3 tables:
        - ServerStat: one row per Kavita install, unique on InstallId. The row is overwritten each time the install reports in, so it is the latest state, not history.
        - UserStat, LibraryStat, RelationshipStat, MediaErrorStat, ImageOriginStat: child rows of ServerStat via ServerStatId, replaced on every report. UserStat is one row per user account on that install.
        - ImageOriginStat: stored images (covers, avatars, favicons) on the install, one row per Origin (Scan = extracted by the scanner, Upload = a user's file or URL, KavitaPlus, CoversDb, Oidc = a user's picture from their OIDC provider, Composite = built from item covers, Legacy = written before Kavita recorded origins, Website = a favicon). Kavita 0.9.2 on. Installs on a Kavita that does not send them have ServerStat.TotalImages NULL. The Legacy share shows how far the image backfill got.
        - MediaErrorStat: unreadable or problem files on the install, one row per Reason, with how many of them the admin dismissed. Installs on a Kavita that does not send media errors have ServerStat.TotalMediaErrors NULL; installs with none have 0 and no rows. Filter TotalMediaErrors IS NOT NULL when computing rates.
        - LibraryStat scan columns (NULL when not reported, or no normal library scan since the upgrade): LastScanDurationMs is the last non-forced library scan, up to the library save; LastScanFolderCount is the folders below the roots that scan walked; LastScanListMs, LastScanWalkMs and LastScanParseMs are its step times, whose sum is less than the duration, which also covers processing. MultiFileEpubChapterCount is epub chapters made of more than one file (Kavita issue #5007). FolderWatchMode is the library's setting, NULL from a Kavita that does not send it. FolderWatchMethod is how the library notices changes right now, the setting resolved against its mounts (Trial = watched while Kavita checks the watcher sees changes, Failed = polled because that check found the watcher missed changes, Polling = polled by setting or because the mount is a network type), Off when the server's switch is off, NULL from a Kavita that does not send it. LastScanOutcome is how the last library scan ended, forced or not, aborted ones included (Kavita 0.9.2 on): CompletedEmpty = the scan finished but the library has no series afterwards; RootEmpty, RootUnreadable and RootMissing = the scan aborted on its root folder check (RootMissing also covers a root's drive not being available); NULL from a Kavita that does not send it or when the library has had no library scan since the upgrade. OnNetworkMount is true when any root of the library sits on network storage (SMB, NFS, rclone and other network types, Windows UNC and mapped network drives), false when its mounts were detected and none is, NULL from a Kavita that does not send it or when the mounts were never detected (watch mode Off, or the server switch off). Prefer it over inferring network storage from FolderWatchMethod, which reads Failed or Polling for reasons other than the mount.
        - ServerStat.EnableFolderWatching is the server-wide folder watching switch, NULL from a Kavita that does not send it.
        - Kobo sync (Kavita 0.9.2 on): ServerStat.KoboDeviceCount is the install's Kobos across all users, NULL from a Kavita that does not send Kobo stats, 0 when it has none. KoboDeviceStat is one row per Kobo, a child of UserStat via UserStatId (replaced on every report) with its display settings. KoboDeviceStat.Model is the model the Kobo reports (e.g. 'Kobo Libra 2'), 'Redacted' when Kavita found the reported value did not look like a model and censored it before sending, NULL when none was sent; Preset Custom often means Kavita does not know that model name. UserStat.KoboCreateOnDeckCollection and KoboForwardToStore are NULL for users without a Kobo. ServerStat.KoboImageProcessingDisabled is the admin's switch that turns off every image step but resize, grayscale and quality; KoboDefaultsChanged is true when the admin's default image steps differ from Kavita's built-in ones.
        - ServerStat.KepubifyEnabled is the kepubify setting, KepubifySource the binary in use (Custom = a path set in appsettings.json), KepubifyOffReason why it is off (NULL when working, or the startup check had not finished). All NULL from a Kavita that does not send them.
        - ClientDeviceTypeStat: child of ServerStat, active client devices per ClientType seen in the last 30 days. No rows from a Kavita that does not send them.
        - ServerStat.CpuArchitecture is the Kavita process's architecture (an x64 image emulated on an Arm host reports X64). X64InstructionLevel is the highest x86-64 level the CPU supports, read on the install so it is the real CPU even in Docker; NULL on Arm. .NET 11 will not start below V2, and below V3 it JIT compiles more at startup. Both NULL from a Kavita that does not send them.
        - Kavita+ outcomes (all NULL or no rows from a Kavita that does not send them; join ServerStat to KavitaPlusPeriod or check ActiveKavitaPlusSubscription to tell paying installs apart, since a lapsed install keeps its old match data): LibraryStat.SeriesMatched / SeriesNotMatched / SeriesMatchFailed (Kavita+ found no match) / SeriesMatchOptedOut (a user set the series to never match) count the library's series, NULL when the library does not allow matching. MatchProviderStat: child of ServerStat, series with an id from each provider (a series can have several). KavitaPlusFailureStat: child of ServerStat, failed Kavita+ audit log entries per Category in the last 30 days. ServerStat.ScrobbleBacklogCount is unprocessed scrobble events, ScrobbleBacklogOldestDays the age of the oldest (NULL when there are none).
        - CollectionSourceStat and ReadingListProviderStat: children of UserStat, the user's collections per Source (Kavita = a normal collection, any other source = synced by Kavita+, MissingSeriesCount = series on the source list Kavita could not find) and reading lists per Provider (None = built in Kavita, File = a CBL upload, Url = added through the CBL manager or a URL feed).
        - LibraryStat.MetadataProvider is the Kavita+ metadata provider set on the library, NULL from a Kavita that does not send it. It is a setting with a default per LibraryType, sent whether or not the install has Kavita+, and single series can override it, so it does not say where a series was matched.
        - LibraryStat.ComicSeriesVolumesOnly / ComicSeriesIssuesOnly / ComicSeriesVolumesAndIssues: how a comic library's series are organized, specials ignored. VolumesOnly = every chapter sits in a numbered volume (trade paperbacks), IssuesOnly = every chapter sits outside a volume (single issues). Sent only for Comic and ComicVine libraries; NULL for every other type and from a Kavita that does not send them. Series that hold only specials are in none of the three, so they do not add up to the library's series count.
        - ServerStat.UsingRestrictedProfiles is derived by KavitaStats from the install's users (any AgeRestriction other than NotApplicable), backfilled in October 2026; Kavita stopped sending it with v3 stats.
        - HistoricalSnapshot: weekly totals of installs and users. Columns from ActiveInstalls on are NULL before October 2026. ActiveInstalls is the kavitareader.com number (v2 and v3, opted-out included); the other new columns are v3 without opted-out installs. ChurnedInstalls counts installs whose last report was 30 to 37 days before the snapshot. KoboSyncInstalls (NULL before December 2026) counts active installs with KoboDeviceCount > 0.
        - SnapshotVersionCount: per HistoricalSnapshot (HistoricalSnapshotId), active v3 installs per KavitaVersion.
        - InstallLifecycle: one row per v3 install, unique on InstallId, never deleted by the yearly cleanup, so it covers installs ServerStat no longer has. FirstSeen and LastSeen are the first and last report. Seeded = 1 rows were created from ServerStat in October 2026: their FirstSeen is ServerStat.Created, the first v3 report (v3 began 2024-12-07), not the real first report.
        - KavitaPlusPeriod: one row per Kavita+ subscription period of an install (InstallLifecycleId). EndedOn NULL means still subscribed. CancellingOn is when the subscription was set to cancel while still active. IsFree is NULL when unknown. Seeded = 1 periods started on or before StartedOn, not on it.
          EndReason: WentSilent = the install stopped reporting for 30 days with Kavita+ on (EndedOn is its last report; it reopens if the install returns), OptedOut = the same but the install opted out, LicenseRemoved = the admin removed the license, Unknown = a Kavita without the KavitaPlusState field reported the flag off (expiry, removal or an outage), PlanChanged = free or paid changed and the next period starts the same day, so it is not churn.

        Conventions:
        - LastModified on ServerStat is the last time the install reported. The kavitareader.com site counts an install as "active" when LastModified is within the last 10 days.
        - Exclude ServerStat rows with OptedOut = 1 unless the question is about opt-outs.
        - Opt-outs are only recorded from October 2026. Installs that opted out before then look like any silent install until the yearly cleanup removes them.
        - ServerStat.InitialInstallDate is NULL when the install reported a date before Kavita's first release (2021-01-20).
        - HistoricalSnapshot.UniqueInstalls counts every ServerStat row that has not opted out, including installs silent for up to a year (the cleanup deletes them after that). It is not the active count.
        - Dates are TEXT, e.g. '2026-01-31 14:05:00'. Created and LastModified are UTC. Compare with datetime('now', '-30 days').
        - Enum columns are stored as integers, see Enums for the mapping.
        - UserStat.Roles, UserStat.DevicePlatforms and LibraryStat.FileTypes are JSON arrays. Query them with json_each, e.g. SELECT COUNT(*) FROM UserStat, json_each(UserStat.DevicePlatforms) WHERE json_each.value = 2
        - An install that upgraded may exist in both v2 StatRecord and v3 ServerStat. Deduplicate on InstallId when combining.
        - sqlite_master, sqlite_schema and PRAGMA in any form are blocked. This tool gives you the full structure, do not try to introspect it in SQL.
        """;

    [McpServerTool(Name = "get_schema", ReadOnly = true)]
    [Description("Returns the table definitions of both stats databases, the integer meaning of every enum column, and notes on how to interpret the data. Call this before writing any query.")]
    public async Task<StatsSchema> GetSchema(CancellationToken cancellationToken)
    {
        return new StatsSchema(
            SchemaNotes,
            await sqlRunner.GetTableDefinitionsAsync(StatsDatabase.V3, cancellationToken),
            await sqlRunner.GetTableDefinitionsAsync(StatsDatabase.V2, cancellationToken),
            GetEnumMappings());
    }

    [McpServerTool(Name = "run_query", ReadOnly = true)]
    [Description("Runs a read-only SQLite SELECT against a stats database and returns up to 500 rows. Aggregate in SQL rather than pulling raw rows.")]
    public async Task<SqlQueryResult> RunQuery(
        [Description("Which database to query: V3 (current) or V2 (legacy)")] StatsDatabase database,
        [Description("A single SQLite SELECT statement")] string sql,
        CancellationToken cancellationToken)
    {
        try
        {
            return await sqlRunner.QueryAsync(database, sql, cancellationToken);
        }
        catch (SqliteException ex)
        {
            throw new McpException($"SQLite error: {ex.Message}");
        }
    }

    [McpServerTool(Name = "get_overview", ReadOnly = true)]
    [Description("Headline numbers: active installs (reported in the last 10 days, the figure on kavitareader.com and the README badge), installs seen in the last year across v2 and v3, v3 install and user counts, and the last 12 weekly snapshots. ActiveInstalls and TotalInstalls count opted-out installs; V3ReportingInstalls, V3OptedOutInstalls and V3Users exclude them. Do not compare the two groups directly.")]
    public async Task<StatsOverview> GetOverview(CancellationToken cancellationToken)
    {
        var snapshots = await dataContextV3.HistoricalSnapshot
            .OrderByDescending(s => s.Date)
            .Take(12)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        return new StatsOverview(
            await cacheService.GetActiveInstallsAsync(),
            await cacheService.GetTotalInstallsAsync(),
            await dataContextV3.ServerStat.CountAsync(s => !s.OptedOut, cancellationToken),
            await dataContextV3.ServerStat.CountAsync(s => s.OptedOut, cancellationToken),
            await dataContextV3.UserStat.CountAsync(u => !u.ServerStat.OptedOut, cancellationToken),
            snapshots);
    }

    private static IReadOnlyDictionary<string, IReadOnlyDictionary<int, string>> GetEnumMappings()
    {
        return typeof(LibraryType).Assembly.GetTypes()
            .Where(t => t.IsEnum && t.Namespace == typeof(LibraryType).Namespace)
            .OrderBy(t => t.Name)
            .ToDictionary(
                t => t.Name,
                t => (IReadOnlyDictionary<int, string>) Enum.GetValues(t).Cast<object>()
                    .ToDictionary(Convert.ToInt32, v => v.ToString()));
    }
}
