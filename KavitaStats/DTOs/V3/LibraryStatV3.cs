using System;
using System.Collections.Generic;
using KavitaStats.DTOs.V2;
using KavitaStats.Entities.Enum;
using KavitaStats.Entities.V3;

namespace KavitaStats.DTOs.V3;

public class LibraryStatV3
{
    public bool IncludeInDashboard { get; set; }
    public bool IncludeInSearch { get; set; }
    public bool UsingFolderWatching { get; set; }
    /// <summary>
    /// Are any exclude patterns setup
    /// </summary>
    public bool UsingExcludePatterns { get; set; }
    /// <summary>
    /// Will this library create collections from ComicInfo
    /// </summary>
    public bool CreateCollectionsFromMetadata { get; set; }
    /// <summary>
    /// Will this library create reading lists from ComicInfo
    /// </summary>
    public bool CreateReadingListsFromMetadata { get; set; }
    /// <summary>
    /// If the library has metadata turned on
    /// </summary>
    public bool EnabledMetadata { get; set; }
    /// <summary>
    /// Type of the Library
    /// </summary>
    public LibraryType LibraryType { get; set; }
    /// <summary>
    /// The Kavita+ metadata provider set on the library, null when not reported
    /// </summary>
    public MetadataProvider? MetadataProvider { get; set; }
    public List<FileTypeGroup> FileTypes { get; set; }
    /// <summary>
    /// Last time library was fully scanned
    /// </summary>
    public DateTime LastScanned { get; set; }
    /// <summary>
    /// Number of folders the library has
    /// </summary>
    public int NumberOfFolders { get; set; }
    public FolderWatchMode? FolderWatchMode { get; set; }
    public FolderWatchMethod? FolderWatchMethod { get; set; }
    public long? LastScanDurationMs { get; set; }
    public int? LastScanFolderCount { get; set; }
    public long? LastScanListMs { get; set; }
    public long? LastScanWalkMs { get; set; }
    public long? LastScanParseMs { get; set; }
    public ScanOutcome? LastScanOutcome { get; set; }
    public bool? OnNetworkMount { get; set; }
    /// <remarks>Counted for https://github.com/Kareadita/Kavita/issues/5007</remarks>
    public int? MultiFileEpubChapterCount { get; set; }
    /// <summary>
    /// The four match counts are null when the library does not allow Kavita+ matching
    /// </summary>
    public int? SeriesMatched { get; set; }
    public int? SeriesNotMatched { get; set; }
    public int? SeriesMatchFailed { get; set; }
    public int? SeriesMatchOptedOut { get; set; }
    /// <summary>
    /// The three shape counts are null for libraries that are not Comic or ComicVine
    /// </summary>
    public int? ComicSeriesVolumesOnly { get; set; }
    public int? ComicSeriesIssuesOnly { get; set; }
    public int? ComicSeriesVolumesAndIssues { get; set; }
}
