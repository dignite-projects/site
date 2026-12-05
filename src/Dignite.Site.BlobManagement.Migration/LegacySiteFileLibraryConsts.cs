namespace Dignite.Site.BlobManagementMigration;

/// <summary>The column lengths of the file library Site kept before 3.0, as 2.x declared them.</summary>
public static class LegacySiteFileLibraryConsts
{
    public const int MaxContainerNameLength = 64;

    public const int MaxBlobNameLength = 256;

    public const int MaxFileNameLength = 128;

    public const int MaxMimeTypeLength = 128;

    /// <summary>SHA-256 as upper-case hex.</summary>
    public const int MaxHashLength = 64;

    public const int MaxDirectoryNameLength = 256;
}
