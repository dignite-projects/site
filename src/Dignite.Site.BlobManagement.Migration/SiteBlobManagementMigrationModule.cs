using Dignite.Abp.BlobManagement;
using Dignite.Site.BlobManagementMigration.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.Modularity;

namespace Dignite.Site.BlobManagementMigration;

/// <summary>
/// Moves the files of the file library Site kept before 3.0 into Blob Management (<see cref="SiteBlobManagementMigrator"/>),
/// for a host that upgrades from Site 2.x with Entity Framework Core and Blob Management in its own process. The host
/// adds this module and keeps the 2.x tables in its model
/// (<see cref="SiteLegacyFileLibraryModelBuilderExtensions.ConfigureSiteLegacyFileLibrary"/>) for the upgrade, runs its
/// data seeding (or calls the migrator), reads the report in the log, sets <c>SiteBlobManagementMigration:DryRun</c> to
/// <c>false</c> and runs it again; then removes the module, and its next database migration drops the 2.x tables. See
/// <see cref="SiteBlobManagementMigrationOptions"/>.
/// </summary>
[DependsOn(
    typeof(SiteDomainModule),
    typeof(BlobManagementDomainModule),
    typeof(AbpEntityFrameworkCoreModule)
)]
public class SiteBlobManagementMigrationModule : AbpModule
{
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddAbpDbContext<SiteLegacyFileLibraryDbContext>();

        Configure<SiteBlobManagementMigrationOptions>(
            context.Services.GetConfiguration().GetSection(SiteBlobManagementMigrationOptions.ConfigurationSection));
    }
}
