using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Dignite.Abp.BlobManagement;
using Dignite.Abp.BlobManagement.Imports;
using Dignite.Site.BlobManagementMigration.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Volo.Abp;
using Volo.Abp.BlobStoring;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Uow;
using BlobManagementFile = Dignite.Abp.BlobManagement.FileDescriptor;
using BlobManagementFileConsts = Dignite.Abp.BlobManagement.FileDescriptorConsts;

namespace Dignite.Site.BlobManagementMigration;

/// <summary>
/// Moves the live files of the file library Site kept before 3.0 (<c>SiteFileDescriptors</c>) into Blob Management, so
/// that nothing a 2.x site stored stops working:
/// <list type="bullet">
/// <item>Each live file becomes a Blob Management file of the same <b>id</b>, name, type, size, creator and creation
/// time, in the container of the same name and the same tenant, <b>marked public</b>: every file of Site's containers is
/// read by the site's visitors.</item>
/// <item>Its physical <b>BLOB name is the 2.x file's own</b>, so the addresses stored with contents, settings and
/// templates (<c>/api/site-public/files/{container}/{blob}</c>, which Site 3.0 redirects to Blob Management's
/// <c>/blobs/{container}/{blob}</c>) keep working; nothing stored is rewritten. A file that owned its bytes keeps them where
/// they are: Blob Management's container of that name reads the same storage. A dedup <i>reference</i> - an address of
/// its own, the bytes of another file's blob - gets a copy of those bytes under its own name, because Blob Management
/// shares no bytes between files. A blob that only references used, its owner deleted, is removed once the copies are
/// committed.</item>
/// <item>The directory a file was filed in is kept on the file as <c>ExtraProperties["Site:DirectoryPath"]</c>
/// (<c>a/b</c>, by name), and in a container that allows directories the file is filed there, the directories created by
/// Blob Management's <see cref="DirectoryPathImporter"/>. 2.x kept a tree per editor; trees of the same names become
/// one.</item>
/// </list>
/// Bytes are copied with the storage provider directly, past the container's upload pipeline: a file is stored as it
/// was, not converted again. Runs again safely: a file Blob Management has (by id) is skipped, a copy that exists is not
/// made twice, and the directory import files only files not filed yet.
/// <see cref="SiteBlobManagementMigrationOptions.DryRun"/> reports without writing.
/// </summary>
public class SiteBlobManagementMigrator : ITransientDependency
{
    public const string DirectoryPathProperty = "Site:DirectoryPath";

    /// <summary>How many ids are looked up in Blob Management at a time.</summary>
    protected const int LookupBatchSize = 500;

    protected IDbContextProvider<ISiteLegacyFileLibraryDbContext> LegacyDbContextProvider { get; }

    protected IRepository<BlobManagementFile, Guid> BlobManagementFiles { get; }

    protected DirectoryPathImporter DirectoryPathImporter { get; }

    protected IBlobProviderSelector BlobProviderSelector { get; }

    protected IBlobContainerConfigurationProvider BlobContainerConfigurationProvider { get; }

    protected IBlobNormalizeNamingService BlobNormalizeNamingService { get; }

    protected IDataFilter DataFilter { get; }

    protected ICurrentTenant CurrentTenant { get; }

    protected IUnitOfWorkManager UnitOfWorkManager { get; }

    protected SiteBlobManagementMigrationOptions Options { get; }

    public ILogger<SiteBlobManagementMigrator> Logger { get; set; } = NullLogger<SiteBlobManagementMigrator>.Instance;

    public SiteBlobManagementMigrator(
        IDbContextProvider<ISiteLegacyFileLibraryDbContext> legacyDbContextProvider,
        IRepository<BlobManagementFile, Guid> blobManagementFiles,
        DirectoryPathImporter directoryPathImporter,
        IBlobProviderSelector blobProviderSelector,
        IBlobContainerConfigurationProvider blobContainerConfigurationProvider,
        IBlobNormalizeNamingService blobNormalizeNamingService,
        IDataFilter dataFilter,
        ICurrentTenant currentTenant,
        IUnitOfWorkManager unitOfWorkManager,
        IOptions<SiteBlobManagementMigrationOptions> options)
    {
        LegacyDbContextProvider = legacyDbContextProvider;
        BlobManagementFiles = blobManagementFiles;
        DirectoryPathImporter = directoryPathImporter;
        BlobProviderSelector = blobProviderSelector;
        BlobContainerConfigurationProvider = blobContainerConfigurationProvider;
        BlobNormalizeNamingService = blobNormalizeNamingService;
        DataFilter = dataFilter;
        CurrentTenant = currentTenant;
        UnitOfWorkManager = unitOfWorkManager;
        Options = options.Value;
    }

    /// <summary>
    /// Migrates the files of the current tenant; for the host - no current tenant - every file in the host's database,
    /// the host's and every tenant's that shares it. A tenant with a database of its own is migrated with that tenant
    /// current. One report per tenant that has files or directories, the host's first.
    /// </summary>
    [UnitOfWork]
    public virtual async Task<List<SiteBlobManagementMigrationReport>> MigrateAsync(CancellationToken cancellationToken = default)
    {
        List<LegacySiteFile> files;
        List<LegacySiteDirectory> directories;
        using (CurrentTenant.Id == null ? DataFilter.Disable<IMultiTenant>() : NullDisposable.Instance)
        using (DataFilter.Disable<ISoftDelete>())
        {
            // Deleted files too: a reference's owner may have been deleted, and its blob still holds the reference's bytes.
            var dbContext = await LegacyDbContextProvider.GetDbContextAsync();
            files = await dbContext.LegacySiteFiles.AsNoTracking().ToListAsync(cancellationToken);
            directories = await dbContext.LegacySiteDirectories.AsNoTracking().ToListAsync(cancellationToken);
        }

        var reports = new List<SiteBlobManagementMigrationReport>();
        var tenantIds = files.Select(file => file.TenantId)
            .Concat(directories.Select(directory => directory.TenantId))
            .Distinct()
            .OrderBy(tenantId => tenantId.HasValue)
            .ThenBy(tenantId => tenantId)
            .ToList();
        foreach (var tenantId in tenantIds)
        {
            using (CurrentTenant.Change(tenantId))
            {
                var report = await MigrateTenantAsync(
                    tenantId,
                    files.Where(file => file.TenantId == tenantId).ToList(),
                    directories.Where(directory => directory.TenantId == tenantId).ToList(),
                    cancellationToken);
                Log(report);
                reports.Add(report);
            }
        }

        return reports;
    }

    /// <summary>Migrates one tenant's files, in that tenant. <paramref name="files"/> includes the deleted ones.</summary>
    protected virtual async Task<SiteBlobManagementMigrationReport> MigrateTenantAsync(
        Guid? tenantId,
        List<LegacySiteFile> files,
        List<LegacySiteDirectory> directories,
        CancellationToken cancellationToken)
    {
        var report = new SiteBlobManagementMigrationReport { TenantId = tenantId, DryRun = Options.DryRun };
        var live = files.Where(file => !file.IsDeleted).ToList();
        report.Files = live.Count;

        var paths = DescribeDirectories(directories, live, report);
        var migrated = await GetMigratedIdsAsync(live.Select(file => file.Id).ToList(), cancellationToken);

        // The blobs a reference that could not be migrated still needs: never removed as orphans.
        var stillNeeded = new HashSet<(string ContainerName, string BlobName)>();
        foreach (var file in live)
        {
            if (migrated.Contains(file.Id))
            {
                report.AlreadyMigrated++;
                continue;
            }

            var reason = await MigrateFileAsync(file, paths, report, cancellationToken);
            if (reason != null)
            {
                report.Skipped.Add($"{file.ContainerName}/{file.BlobName}: {reason}");
                if (file.IsReference)
                {
                    stillNeeded.Add((file.ContainerName, file.StoredBlobName));
                }
            }
        }

        if (!Options.DryRun)
        {
            await FileIntoDirectoriesAsync(live, report, cancellationToken);
        }

        await RemoveOrphanedBlobsAsync(live, stillNeeded, report, cancellationToken);
        return report;
    }

    /// <summary>Migrates one live file; returns why it was not, or <c>null</c>.</summary>
    protected virtual async Task<string?> MigrateFileAsync(
        LegacySiteFile file,
        Dictionary<Guid, string> paths,
        SiteBlobManagementMigrationReport report,
        CancellationToken cancellationToken)
    {
        if (!BlobContainerConfigurationProvider.IsManagedContainer(file.ContainerName))
        {
            return $"the container '{file.ContainerName}' is not a Blob Management container in this host.";
        }

        if (file.BlobName.Length > BlobManagementFileConsts.MaxBlobNameLength)
        {
            return $"the name is longer than Blob Management's {BlobManagementFileConsts.MaxBlobNameLength} characters.";
        }

        if (file.IsReference)
        {
            if (!await CopyBlobAsync(file.ContainerName, file.StoredBlobName, file.BlobName, cancellationToken))
            {
                return $"its bytes ({file.StoredBlobName}) are missing from storage.";
            }

            report.References++;
            report.CopiedBytes += file.Size;
        }
        else
        {
            if (!await BlobExistsAsync(file.ContainerName, file.BlobName, cancellationToken))
            {
                return "its bytes are missing from storage.";
            }

            report.Owners++;
        }

        var descriptor = new BlobManagementFile(
            file.Id,
            file.ContainerName,
            file.Name,
            file.BlobName,
            string.IsNullOrWhiteSpace(file.MimeType) ? "application/octet-stream" : file.MimeType,
            file.Size,
            // Blob Management's hash is one an upload was verified against (SHA-256, base64); 2.x's was its own dedup key.
            hash: null,
            clientId: null,
            tenantId: file.TenantId)
        {
            CreatorId = file.CreatorId,
            CreationTime = file.CreationTime
        };

        descriptor.SetPublic(true);

        if (file.DirectoryId is { } directoryId && paths.TryGetValue(directoryId, out var path))
        {
            descriptor.SetProperty(DirectoryPathProperty, path, validate: false);
        }

        if (!Options.DryRun)
        {
            await BlobManagementFiles.InsertAsync(descriptor, autoSave: true, cancellationToken);
        }

        return null;
    }

    /// <summary>The ids of <paramref name="ids"/> Blob Management has, deleted ones included.</summary>
    protected virtual async Task<HashSet<Guid>> GetMigratedIdsAsync(List<Guid> ids, CancellationToken cancellationToken)
    {
        var migrated = new HashSet<Guid>();
        using (DataFilter.Disable<ISoftDelete>())
        {
            foreach (var batch in ids.Chunk(LookupBatchSize))
            {
                var found = await BlobManagementFiles.GetListAsync(file => batch.Contains(file.Id), cancellationToken: cancellationToken);
                migrated.UnionWith(found.Select(file => file.Id));
            }
        }

        return migrated;
    }

    /// <summary>
    /// Files the migrated files of each container that allows directories by their <see cref="DirectoryPathProperty"/>,
    /// with Blob Management's <see cref="DirectoryPathImporter"/>. In a container that allows none, the path stays on the
    /// file.
    /// </summary>
    protected virtual async Task FileIntoDirectoriesAsync(
        List<LegacySiteFile> live,
        SiteBlobManagementMigrationReport report,
        CancellationToken cancellationToken)
    {
        var containerNames = live
            .Where(file => file.DirectoryId != null)
            .Select(file => file.ContainerName)
            .Distinct()
            .Where(containerName => BlobContainerConfigurationProvider.IsManagedContainer(containerName) &&
                                    BlobContainerConfigurationProvider.GetBlobManagementContainerConfiguration(containerName).AllowDirectories)
            .OrderBy(containerName => containerName, StringComparer.Ordinal);

        foreach (var containerName in containerNames)
        {
            var imported = await DirectoryPathImporter.ImportAsync(
                new DirectoryPathImportRequest(containerName, DirectoryPathProperty, dryRun: false),
                cancellationToken);

            report.FilesFiled[containerName] = imported.FilesFiled.Count;
            report.DirectoriesCreated[containerName] = imported.DirectoriesCreated.Count;
            foreach (var skipped in imported.FilesSkipped)
            {
                report.Skipped.Add($"{containerName}: file {skipped.FileId} stays at the top of the container, its directory '{skipped.Path}' not created: {skipped.Reason}.");
            }
        }
    }

    /// <summary>
    /// The path of every directory by name (<c>a/b</c>), recorded in the report by container - empty ones included - and
    /// returned by id.
    /// </summary>
    protected virtual Dictionary<Guid, string> DescribeDirectories(
        List<LegacySiteDirectory> directories,
        List<LegacySiteFile> live,
        SiteBlobManagementMigrationReport report)
    {
        var byId = directories.ToDictionary(directory => directory.Id);
        var paths = new Dictionary<Guid, string>();
        foreach (var directory in directories)
        {
            var names = new List<string>();
            var seen = new HashSet<Guid>();
            for (LegacySiteDirectory? current = directory;
                 current != null && seen.Add(current.Id);
                 current = current.ParentId is { } parentId && byId.TryGetValue(parentId, out var parent) ? parent : null)
            {
                names.Insert(0, current.Name);
            }

            paths[directory.Id] = string.Join('/', names);
        }

        report.Directories = directories.Count;
        report.EmptyDirectories = directories.Count(directory =>
            live.All(file => file.DirectoryId != directory.Id) &&
            directories.All(child => child.ParentId != directory.Id));
        foreach (var directory in directories.OrderBy(directory => paths[directory.Id], StringComparer.Ordinal))
        {
            if (!report.DirectoryPaths.TryGetValue(directory.ContainerName, out var list))
            {
                report.DirectoryPaths[directory.ContainerName] = list = new List<string>();
            }

            list.Add(paths[directory.Id]);
        }

        return paths;
    }

    /// <summary>
    /// Removes, once the migration is committed, the blobs that only references used and whose owner had been deleted:
    /// every live reference to them now has a copy of its own, and no file of Blob Management names them. A blob a
    /// reference that could not be migrated still needs stays.
    /// </summary>
    protected virtual async Task RemoveOrphanedBlobsAsync(
        List<LegacySiteFile> live,
        HashSet<(string ContainerName, string BlobName)> stillNeeded,
        SiteBlobManagementMigrationReport report,
        CancellationToken cancellationToken)
    {
        var orphans = live
            .Where(file => file.IsReference)
            .Select(file => (file.ContainerName, BlobName: file.StoredBlobName))
            .Distinct()
            .Where(blob => !stillNeeded.Contains(blob))
            .Where(blob => !live.Any(file => !file.IsReference && file.ContainerName == blob.ContainerName && file.BlobName == blob.BlobName))
            .ToList();

        var removable = new List<(string ContainerName, string BlobName)>();
        using (DataFilter.Disable<ISoftDelete>())
        {
            foreach (var orphan in orphans)
            {
                if (!await BlobManagementFiles.AnyAsync(file => file.ContainerName == orphan.ContainerName && file.BlobName == orphan.BlobName, cancellationToken))
                {
                    removable.Add(orphan);
                }
            }
        }

        report.OrphanedBlobs = removable.Count;
        if (Options.DryRun || removable.Count == 0)
        {
            return;
        }

        // The provider names a tenant's blobs by the current tenant: capture it for the callback.
        var tenantId = CurrentTenant.Id;
        async Task RemoveAsync()
        {
            using (CurrentTenant.Change(tenantId))
            {
                foreach (var (containerName, blobName) in removable)
                {
                    try
                    {
                        var (provider, configuration, name) = GetProvider(containerName, blobName);
                        await provider.DeleteAsync(new BlobProviderDeleteArgs(containerName, configuration, name));
                    }
                    catch (Exception exception)
                    {
                        Logger.LogWarning(exception, "Could not remove the orphaned blob {ContainerName}/{BlobName}; it is unreachable bytes, nothing more.", containerName, blobName);
                    }
                }
            }
        }

        if (UnitOfWorkManager.Current != null)
        {
            UnitOfWorkManager.Current.OnCompleted(RemoveAsync);
        }
        else
        {
            await RemoveAsync();
        }
    }

    /// <summary>
    /// Copies the stored bytes of <paramref name="sourceBlobName"/> to <paramref name="targetBlobName"/>, unless that
    /// exists; <c>false</c> when the source is missing. A dry run copies nothing.
    /// </summary>
    protected virtual async Task<bool> CopyBlobAsync(string containerName, string sourceBlobName, string targetBlobName, CancellationToken cancellationToken)
    {
        var (provider, configuration, target) = GetProvider(containerName, targetBlobName);
        if (await provider.ExistsAsync(new BlobProviderExistsArgs(containerName, configuration, target, cancellationToken)))
        {
            return true;
        }

        var (_, _, source) = GetProvider(containerName, sourceBlobName);
        if (Options.DryRun)
        {
            return await provider.ExistsAsync(new BlobProviderExistsArgs(containerName, configuration, source, cancellationToken));
        }

        await using var stream = await provider.GetOrNullAsync(new BlobProviderGetArgs(containerName, configuration, source, cancellationToken));
        if (stream == null)
        {
            return false;
        }

        await provider.SaveAsync(new BlobProviderSaveArgs(containerName, configuration, target, stream, overrideExisting: false, cancellationToken));
        return true;
    }

    protected virtual async Task<bool> BlobExistsAsync(string containerName, string blobName, CancellationToken cancellationToken)
    {
        var (provider, configuration, name) = GetProvider(containerName, blobName);
        return await provider.ExistsAsync(new BlobProviderExistsArgs(containerName, configuration, name, cancellationToken));
    }

    /// <summary>
    /// The container's storage provider, its configuration and the provider's name for <paramref name="blobName"/>:
    /// what <c>IBlobContainer</c> hands a provider, without the container's pipeline.
    /// </summary>
    protected virtual (IBlobProvider Provider, BlobContainerConfiguration Configuration, string BlobName) GetProvider(string containerName, string blobName)
    {
        var configuration = BlobContainerConfigurationProvider.Get(containerName);
        var naming = BlobNormalizeNamingService.NormalizeNaming(configuration, containerName, blobName);
        return (BlobProviderSelector.Get(containerName), configuration, naming.BlobName!);
    }

    protected virtual void Log(SiteBlobManagementMigrationReport report)
    {
        Logger.LogInformation(
            "Site's 2.x files {Mode} for tenant {TenantId}: {Files} live files, {AlreadyMigrated} already in Blob Management, " +
            "{Owners} owning their bytes, {References} dedup references ({CopiedBytes} bytes copied), {OrphanedBlobs} orphaned blobs removed, " +
            "{Directories} directories ({EmptyDirectories} empty), {Skipped} skipped.",
            report.DryRun ? "(dry run, nothing written)" : "migrated to Blob Management",
            report.TenantId?.ToString() ?? "host",
            report.Files, report.AlreadyMigrated, report.Owners, report.References, report.CopiedBytes, report.OrphanedBlobs,
            report.Directories, report.EmptyDirectories, report.Skipped.Count);

        foreach (var (containerName, paths) in report.DirectoryPaths)
        {
            Logger.LogInformation("2.x directories of {ContainerName}: {Paths}", containerName, string.Join(", ", paths));
        }

        foreach (var (containerName, filed) in report.FilesFiled)
        {
            Logger.LogInformation(
                "{ContainerName}: {FilesFiled} files filed into directories, {DirectoriesCreated} directories created.",
                containerName, filed, report.DirectoriesCreated.GetValueOrDefault(containerName));
        }

        foreach (var skipped in report.Skipped)
        {
            Logger.LogWarning("Not migrated: {Skipped}", skipped);
        }
    }
}
