using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace Dignite.Site.BlobManagementMigration.EntityFrameworkCore;

/// <summary>
/// The tables of the file library Site kept before 3.0, read by <see cref="SiteBlobManagementMigrator"/>. A host whose
/// own DbContext holds Site's tables (<c>[ReplaceDbContext(typeof(ISiteDbContext))]</c>) implements this interface on it
/// as well, replaces it (<c>[ReplaceDbContext(typeof(ISiteLegacyFileLibraryDbContext))]</c>) and calls
/// <see cref="SiteLegacyFileLibraryModelBuilderExtensions.ConfigureSiteLegacyFileLibrary"/> in its <c>OnModelCreating</c>,
/// for as long as the migration is installed.
/// </summary>
[ConnectionStringName(SiteDbProperties.ConnectionStringName)]
public interface ISiteLegacyFileLibraryDbContext : IEfCoreDbContext
{
    DbSet<LegacySiteFile> LegacySiteFiles { get; }

    DbSet<LegacySiteDirectory> LegacySiteDirectories { get; }
}
