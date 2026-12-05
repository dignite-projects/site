using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Dignite.Abp.BlobManagement.Public;
using Dignite.Site.BlobManagementMigration;
using Dignite.Site.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Shouldly;
using Volo.Abp.Data;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.MultiTenancy;
using Xunit;
using BlobManagementDirectory = Dignite.Abp.BlobManagement.DirectoryDescriptor;
using BlobManagementFile = Dignite.Abp.BlobManagement.FileDescriptor;

namespace Dignite.Site.Files;

/// <summary>
/// The migration of Site 2.x's file library to Blob Management (<see cref="SiteBlobManagementMigrator"/>): ids, addresses
/// and bytes survive, references get bytes of their own, directories come back, every tenant of the host's database is
/// migrated in its own tenant, nothing is written in a dry run, and a second run changes nothing.
/// </summary>
public class SiteBlobManagementMigrator_Tests : SiteEntityFrameworkCoreTestBase
{
    private readonly SiteBlobManagementMigrator _migrator;
    private readonly LegacySiteFiles _legacy;
    private readonly IRepository<BlobManagementFile, Guid> _managedFiles;
    private readonly IRepository<BlobManagementDirectory, Guid> _managedDirectories;
    private readonly IBlobManagementPublicAppService _publicFiles;
    private readonly ICurrentTenant _currentTenant;

    public SiteBlobManagementMigrator_Tests()
    {
        _migrator = GetRequiredService<SiteBlobManagementMigrator>();
        _legacy = GetRequiredService<LegacySiteFiles>();
        _managedFiles = GetRequiredService<IRepository<BlobManagementFile, Guid>>();
        _managedDirectories = GetRequiredService<IRepository<BlobManagementDirectory, Guid>>();
        _publicFiles = GetRequiredService<IBlobManagementPublicAppService>();
        _currentTenant = GetRequiredService<ICurrentTenant>();
    }

    [Fact]
    public async Task A_Dry_Run_Reports_And_Writes_Nothing()
    {
        var bytes = TestFiles.Pdf("dry");
        await WithUnitOfWorkAsync(async () =>
        {
            var owner = await _legacy.CreateAsync(SiteFileContainerNames.Attachments, "a.pdf", "application/pdf", bytes);
            await _legacy.CreateReferenceAsync(owner, "b.pdf");
        });

        var report = (await WithUnitOfWorkAsync(() => _migrator.MigrateAsync())).ShouldHaveSingleItem();

        report.DryRun.ShouldBeTrue();
        report.TenantId.ShouldBeNull();
        report.Files.ShouldBe(2);
        report.Owners.ShouldBe(1);
        report.References.ShouldBe(1);
        report.CopiedBytes.ShouldBe(bytes.Length);
        (await WithUnitOfWorkAsync(() => _managedFiles.GetCountAsync())).ShouldBe(0);
    }

    [Fact]
    public async Task A_File_Keeps_Its_Id_Its_Address_And_Its_Directory()
    {
        Migrate();
        var bytes = TestFiles.Pdf("kept");
        var file = await WithUnitOfWorkAsync(async () =>
        {
            var parent = await _legacy.CreateDirectoryAsync(SiteFileContainerNames.Attachments, "events");
            var child = await _legacy.CreateDirectoryAsync(SiteFileContainerNames.Attachments, "2026", parent.Id);
            return await _legacy.CreateAsync(SiteFileContainerNames.Attachments, "kept.pdf", "application/pdf", bytes, child.Id);
        });

        var report = (await WithUnitOfWorkAsync(() => _migrator.MigrateAsync())).ShouldHaveSingleItem();

        report.Owners.ShouldBe(1);
        report.Skipped.ShouldBeEmpty();
        report.DirectoryPaths[SiteFileContainerNames.Attachments].ShouldBe(new[] { "events", "events/2026" });
        report.FilesFiled[SiteFileContainerNames.Attachments].ShouldBe(1);
        report.DirectoriesCreated[SiteFileContainerNames.Attachments].ShouldBe(2);

        var migrated = await WithUnitOfWorkAsync(() => _managedFiles.GetAsync(file.Id));
        migrated.ContainerName.ShouldBe(file.ContainerName);
        migrated.BlobName.ShouldBe(file.BlobName);
        migrated.Name.ShouldBe("kept.pdf");
        migrated.MimeType.ShouldBe("application/pdf");
        migrated.Size.ShouldBe(bytes.Length);
        migrated.Hash.ShouldBeNull();
        migrated.CreationTime.ShouldBe(file.CreationTime);
        migrated.IsPublic.ShouldBeTrue();
        migrated.IsPending.ShouldBeFalse();
        migrated.IsAddressedByName.ShouldBeFalse();
        migrated.GetProperty<string>(SiteBlobManagementMigrator.DirectoryPathProperty).ShouldBe("events/2026");

        (await GetDirectoryPathAsync(migrated.DirectoryId)).ShouldBe("events/2026");
        (await ReadPublicAsync(file.ContainerName, file.BlobName)).ShouldBe(bytes);
    }

    [Fact]
    public async Task A_Reference_Gets_Its_Bytes_At_Its_Own_Address_And_An_Orphaned_Blob_Goes()
    {
        Migrate();
        var bytes = TestFiles.Pdf("shared");
        var (owner, reference) = await WithUnitOfWorkAsync(async () =>
        {
            var o = await _legacy.CreateAsync(SiteFileContainerNames.Attachments, "owner.pdf", "application/pdf", bytes);
            var r = await _legacy.CreateReferenceAsync(o, "copy.pdf");
            return (o, r);
        });
        // The owner was deleted; its blob stayed for the reference.
        await WithUnitOfWorkAsync(() => _legacy.DeleteAsync(owner));

        var report = (await WithUnitOfWorkAsync(() => _migrator.MigrateAsync())).ShouldHaveSingleItem();

        report.Files.ShouldBe(1);
        report.References.ShouldBe(1);
        report.CopiedBytes.ShouldBe(bytes.Length);
        report.OrphanedBlobs.ShouldBe(1);

        (await WithUnitOfWorkAsync(() => _managedFiles.GetAsync(reference.Id))).BlobName.ShouldBe(reference.BlobName);
        (await _legacy.BlobExistsAsync(SiteFileContainerNames.Attachments, reference.BlobName)).ShouldBeTrue();
        (await _legacy.BlobExistsAsync(SiteFileContainerNames.Attachments, owner.BlobName)).ShouldBeFalse();
        (await ReadPublicAsync(reference.ContainerName, reference.BlobName)).ShouldBe(bytes);
    }

    [Fact]
    public async Task Of_Two_Files_With_The_Same_Bytes_Each_Keeps_Bytes_Of_Its_Own()
    {
        Migrate();
        var bytes = TestFiles.Pdf("same");
        var (owner, reference) = await WithUnitOfWorkAsync(async () =>
        {
            var o = await _legacy.CreateAsync(SiteFileContainerNames.Attachments, "owner.pdf", "application/pdf", bytes);
            return (o, await _legacy.CreateReferenceAsync(o, "copy.pdf"));
        });

        var report = (await WithUnitOfWorkAsync(() => _migrator.MigrateAsync())).ShouldHaveSingleItem();

        // Blob Management shares no bytes between files: the owner keeps its blob, the reference gets a copy.
        report.Owners.ShouldBe(1);
        report.References.ShouldBe(1);
        report.OrphanedBlobs.ShouldBe(0);
        (await WithUnitOfWorkAsync(() => _managedFiles.GetCountAsync())).ShouldBe(2);
        (await ReadPublicAsync(owner.ContainerName, owner.BlobName)).ShouldBe(bytes);
        (await ReadPublicAsync(reference.ContainerName, reference.BlobName)).ShouldBe(bytes);
    }

    [Fact]
    public async Task A_Second_Run_Changes_Nothing()
    {
        Migrate();
        await WithUnitOfWorkAsync(async () =>
        {
            var directory = await _legacy.CreateDirectoryAsync(SiteFileContainerNames.Images, "logos");
            await _legacy.CreateAsync(SiteFileContainerNames.Images, "pic.png", "image/png", TestFiles.Png(16, 16), directory.Id);
        });

        await WithUnitOfWorkAsync(() => _migrator.MigrateAsync());
        var second = (await WithUnitOfWorkAsync(() => _migrator.MigrateAsync())).ShouldHaveSingleItem();

        second.AlreadyMigrated.ShouldBe(1);
        second.Owners.ShouldBe(0);
        second.FilesFiled[SiteFileContainerNames.Images].ShouldBe(0);
        second.DirectoriesCreated[SiteFileContainerNames.Images].ShouldBe(0);
        (await WithUnitOfWorkAsync(() => _managedFiles.GetCountAsync())).ShouldBe(1);
        (await WithUnitOfWorkAsync(() => _managedDirectories.GetCountAsync())).ShouldBe(1);
    }

    [Fact]
    public async Task The_Host_Migrates_The_Files_Of_Every_Tenant_In_Its_Database_Each_In_Its_Tenant()
    {
        Migrate();
        var tenantId = Guid.NewGuid();
        var hostBytes = TestFiles.Pdf("host");
        var tenantBytes = TestFiles.Pdf("tenant");
        var hostFile = await WithUnitOfWorkAsync(() =>
            _legacy.CreateAsync(SiteFileContainerNames.Attachments, "host.pdf", "application/pdf", hostBytes));
        LegacySiteFile tenantFile;
        using (_currentTenant.Change(tenantId))
        {
            tenantFile = await WithUnitOfWorkAsync(async () =>
            {
                var directory = await _legacy.CreateDirectoryAsync(SiteFileContainerNames.Attachments, "menus");
                return await _legacy.CreateAsync(SiteFileContainerNames.Attachments, "tenant.pdf", "application/pdf", tenantBytes, directory.Id);
            });
        }

        var reports = await WithUnitOfWorkAsync(() => _migrator.MigrateAsync());

        reports.Select(report => report.TenantId).ShouldBe(new Guid?[] { null, tenantId });
        reports.ShouldAllBe(report => report.Owners == 1);
        (await ReadPublicAsync(hostFile.ContainerName, hostFile.BlobName)).ShouldBe(hostBytes);
        using (_currentTenant.Change(tenantId))
        {
            var migrated = await WithUnitOfWorkAsync(() => _managedFiles.GetAsync(tenantFile.Id));
            migrated.TenantId.ShouldBe(tenantId);
            (await GetDirectoryPathAsync(migrated.DirectoryId)).ShouldBe("menus");
            (await ReadPublicAsync(tenantFile.ContainerName, tenantFile.BlobName)).ShouldBe(tenantBytes);
        }

        // A tenant migrates only its own files, which the host has migrated already.
        using (_currentTenant.Change(tenantId))
        {
            var again = (await WithUnitOfWorkAsync(() => _migrator.MigrateAsync())).ShouldHaveSingleItem();
            again.TenantId.ShouldBe(tenantId);
            again.AlreadyMigrated.ShouldBe(1);
        }
    }

    [Fact]
    public async Task A_File_Whose_Bytes_Are_Missing_Is_Skipped_And_Its_Blob_Name_Kept_For_No_One()
    {
        Migrate();
        var (owner, reference) = await WithUnitOfWorkAsync(async () =>
        {
            var o = await _legacy.CreateAsync(SiteFileContainerNames.Attachments, "owner.pdf", "application/pdf", TestFiles.Pdf("lost"));
            return (o, await _legacy.CreateReferenceAsync(o, "copy.pdf"));
        });
        await WithUnitOfWorkAsync(() => _legacy.DeleteAsync(owner));
        await WithUnitOfWorkAsync(() => _legacy.DeleteBlobAsync(owner.ContainerName, owner.BlobName));

        var report = (await WithUnitOfWorkAsync(() => _migrator.MigrateAsync())).ShouldHaveSingleItem();

        report.References.ShouldBe(0);
        report.OrphanedBlobs.ShouldBe(0);
        report.Skipped.ShouldHaveSingleItem().ShouldStartWith($"{reference.ContainerName}/{reference.BlobName}: its bytes");
        (await WithUnitOfWorkAsync(() => _managedFiles.GetCountAsync())).ShouldBe(0);
    }

    [Fact]
    public async Task In_A_Container_Without_Directories_The_Path_Stays_On_The_File()
    {
        Migrate();
        var file = await WithUnitOfWorkAsync(async () =>
        {
            var directory = await _legacy.CreateDirectoryAsync(SiteFileContainerNames.ThemeAssets, "fonts");
            return await _legacy.CreateAsync(SiteFileContainerNames.ThemeAssets, "font.woff2", "font/woff2", new byte[] { 1, 2, 3 }, directory.Id);
        });

        var report = (await WithUnitOfWorkAsync(() => _migrator.MigrateAsync())).ShouldHaveSingleItem();

        report.Owners.ShouldBe(1);
        report.FilesFiled.ShouldBeEmpty();
        var migrated = await WithUnitOfWorkAsync(() => _managedFiles.GetAsync(file.Id));
        migrated.DirectoryId.ShouldBeNull();
        migrated.GetProperty<string>(SiteBlobManagementMigrator.DirectoryPathProperty).ShouldBe("fonts");
    }

    [Fact]
    public async Task Reports_Empty_Directories()
    {
        await WithUnitOfWorkAsync(() => _legacy.CreateDirectoryAsync(SiteFileContainerNames.Images, "empty"));

        var report = (await WithUnitOfWorkAsync(() => _migrator.MigrateAsync())).ShouldHaveSingleItem();

        report.Directories.ShouldBe(1);
        report.EmptyDirectories.ShouldBe(1);
        report.DirectoryPaths[SiteFileContainerNames.Images].ShouldBe(new[] { "empty" });
    }

    [Fact]
    public async Task Nothing_To_Migrate_Reports_Nothing()
    {
        (await WithUnitOfWorkAsync(() => _migrator.MigrateAsync())).ShouldBeEmpty();
    }

    private void Migrate()
    {
        GetRequiredService<IOptions<SiteBlobManagementMigrationOptions>>().Value.DryRun = false;
    }

    private async Task<string?> GetDirectoryPathAsync(Guid? directoryId)
    {
        return await WithUnitOfWorkAsync(async () =>
        {
            var names = new System.Collections.Generic.List<string>();
            for (var id = directoryId; id != null;)
            {
                var directory = await _managedDirectories.GetAsync(id.Value);
                names.Insert(0, directory.Name);
                id = directory.ParentId;
            }

            return names.Count == 0 ? null : string.Join('/', names);
        });
    }

    private async Task<byte[]> ReadPublicAsync(string containerName, string blobName)
    {
        var read = await _publicFiles.ReadAsync(
            containerName, blobName, new BlobManagementPublicReadInput(), new BlobManagementPublicReadRequest());
        using var memory = new MemoryStream();
        await read.Content!.GetStream().CopyToAsync(memory);
        return memory.ToArray();
    }
}
