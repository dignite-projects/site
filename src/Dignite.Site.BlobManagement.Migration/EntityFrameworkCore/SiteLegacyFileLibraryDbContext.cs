using Microsoft.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace Dignite.Site.BlobManagementMigration.EntityFrameworkCore;

/// <summary>
/// <see cref="ISiteLegacyFileLibraryDbContext"/> on Site's connection string, for a host that keeps Site's tables on that
/// connection rather than in a DbContext of its own.
/// </summary>
[ConnectionStringName(SiteDbProperties.ConnectionStringName)]
public class SiteLegacyFileLibraryDbContext : AbpDbContext<SiteLegacyFileLibraryDbContext>, ISiteLegacyFileLibraryDbContext
{
    public DbSet<LegacySiteFile> LegacySiteFiles { get; set; } = default!;

    public DbSet<LegacySiteDirectory> LegacySiteDirectories { get; set; } = default!;

    public SiteLegacyFileLibraryDbContext(DbContextOptions<SiteLegacyFileLibraryDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ConfigureSiteLegacyFileLibrary();
    }
}
