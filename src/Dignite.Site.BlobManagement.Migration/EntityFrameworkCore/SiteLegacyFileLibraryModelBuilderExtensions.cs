using Microsoft.EntityFrameworkCore;
using Volo.Abp;
using Volo.Abp.EntityFrameworkCore.Modeling;

namespace Dignite.Site.BlobManagementMigration.EntityFrameworkCore;

public static class SiteLegacyFileLibraryModelBuilderExtensions
{
    /// <summary>
    /// Maps <c>SiteFileDescriptors</c> and <c>SiteDirectoryDescriptors</c> exactly as Site 2.x did - columns, indexes and
    /// foreign keys - so that a host that calls this while it upgrades from 2.x keeps both tables: the migration it adds
    /// for Site 3.0 and Blob Management then creates Blob Management's tables and leaves these as they are. Once the files
    /// are migrated, the host stops calling this, and its next migration drops them.
    /// </summary>
    public static void ConfigureSiteLegacyFileLibrary(this ModelBuilder builder)
    {
        Check.NotNull(builder, nameof(builder));

        builder.Entity<LegacySiteDirectory>(b =>
        {
            b.ToTable(SiteDbProperties.DbTablePrefix + "DirectoryDescriptors", SiteDbProperties.DbSchema);
            b.ConfigureByConvention();

            b.Property(d => d.ContainerName).IsRequired().HasMaxLength(LegacySiteFileLibraryConsts.MaxContainerNameLength);
            b.Property(d => d.Name).IsRequired().HasMaxLength(LegacySiteFileLibraryConsts.MaxDirectoryNameLength);

            b.HasIndex(d => new { d.TenantId, d.ContainerName, d.CreatorId, d.ParentId });

            b.HasOne<LegacySiteDirectory>().WithMany().HasForeignKey(d => d.ParentId).OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<LegacySiteFile>(b =>
        {
            b.ToTable(SiteDbProperties.DbTablePrefix + "FileDescriptors", SiteDbProperties.DbSchema);
            b.ConfigureByConvention();

            b.Ignore(f => f.IsReference);
            b.Ignore(f => f.StoredBlobName);

            b.Property(f => f.ContainerName).IsRequired().HasMaxLength(LegacySiteFileLibraryConsts.MaxContainerNameLength);
            b.Property(f => f.BlobName).IsRequired().HasMaxLength(LegacySiteFileLibraryConsts.MaxBlobNameLength);
            b.Property(f => f.Name).IsRequired().HasMaxLength(LegacySiteFileLibraryConsts.MaxFileNameLength);
            b.Property(f => f.MimeType).IsRequired().HasMaxLength(LegacySiteFileLibraryConsts.MaxMimeTypeLength);
            b.Property(f => f.Hash).IsRequired().HasMaxLength(LegacySiteFileLibraryConsts.MaxHashLength);
            b.Property(f => f.ReferBlobName).IsRequired().HasMaxLength(LegacySiteFileLibraryConsts.MaxBlobNameLength);

            b.HasIndex(f => new { f.TenantId, f.ContainerName, f.BlobName })
                .IsUnique()
                .HasFilter($"{nameof(LegacySiteFile.TenantId)} IS NOT NULL");
            b.HasIndex(f => new { f.ContainerName, f.BlobName })
                .IsUnique()
                .HasFilter($"{nameof(LegacySiteFile.TenantId)} IS NULL");

            b.HasIndex(f => new { f.TenantId, f.ContainerName, f.Hash })
                .IsUnique()
                .HasFilter($"{nameof(LegacySiteFile.TenantId)} IS NOT NULL AND {nameof(LegacySiteFile.Hash)} <> '' AND {nameof(LegacySiteFile.IsDeleted)} = 0");
            b.HasIndex(f => new { f.ContainerName, f.Hash })
                .IsUnique()
                .HasFilter($"{nameof(LegacySiteFile.TenantId)} IS NULL AND {nameof(LegacySiteFile.Hash)} <> '' AND {nameof(LegacySiteFile.IsDeleted)} = 0");

            b.HasIndex(f => new { f.TenantId, f.ContainerName, f.ReferBlobName });
            b.HasIndex(f => new { f.TenantId, f.ContainerName, f.CreationTime, f.CreatorId, f.DirectoryId });

            b.HasOne<LegacySiteDirectory>().WithMany().HasForeignKey(f => f.DirectoryId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
