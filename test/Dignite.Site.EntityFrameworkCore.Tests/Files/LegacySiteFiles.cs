using System;
using System.IO;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Dignite.Site.BlobManagementMigration;
using Dignite.Site.BlobManagementMigration.EntityFrameworkCore;
using Volo.Abp.BlobStoring;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.MultiTenancy;

namespace Dignite.Site.Files;

/// <summary>
/// Writes files the way Site 2.x's file library stored them: the bytes under a blob name of their own, with the storage
/// provider and past the container's pipeline, and a row of <c>SiteFileDescriptors</c>. Call inside a unit of work.
/// </summary>
public class LegacySiteFiles : ITransientDependency
{
    protected IDbContextProvider<ISiteLegacyFileLibraryDbContext> DbContextProvider { get; }

    protected IBlobProviderSelector BlobProviderSelector { get; }

    protected IBlobContainerConfigurationProvider BlobContainerConfigurationProvider { get; }

    protected IBlobNormalizeNamingService BlobNormalizeNamingService { get; }

    protected ICurrentTenant CurrentTenant { get; }

    public LegacySiteFiles(
        IDbContextProvider<ISiteLegacyFileLibraryDbContext> dbContextProvider,
        IBlobProviderSelector blobProviderSelector,
        IBlobContainerConfigurationProvider blobContainerConfigurationProvider,
        IBlobNormalizeNamingService blobNormalizeNamingService,
        ICurrentTenant currentTenant)
    {
        DbContextProvider = dbContextProvider;
        BlobProviderSelector = blobProviderSelector;
        BlobContainerConfigurationProvider = blobContainerConfigurationProvider;
        BlobNormalizeNamingService = blobNormalizeNamingService;
        CurrentTenant = currentTenant;
    }

    /// <summary>Stores <paramref name="bytes"/> as a file of the current tenant that owns its blob.</summary>
    public virtual async Task<LegacySiteFile> CreateAsync(
        string containerName, string fileName, string mimeType, byte[] bytes, Guid? directoryId = null)
    {
        var blobName = Guid.NewGuid().ToString("N") + Path.GetExtension(fileName);
        await SaveBytesAsync(containerName, blobName, bytes);

        return await InsertAsync(new LegacySiteFile(
            Guid.NewGuid(), containerName, blobName, fileName, mimeType, bytes.Length,
            hash: Convert.ToHexString(SHA256.HashData(bytes)), referBlobName: null, directoryId, CurrentTenant.Id));
    }

    /// <summary>
    /// A second file with the bytes of <paramref name="owner"/>, as the library's content dedup stored one: an address of
    /// its own, no bytes of its own, and no hash.
    /// </summary>
    public virtual Task<LegacySiteFile> CreateReferenceAsync(LegacySiteFile owner, string fileName, Guid? directoryId = null)
    {
        return InsertAsync(new LegacySiteFile(
            Guid.NewGuid(), owner.ContainerName, Guid.NewGuid().ToString("N") + Path.GetExtension(owner.BlobName), fileName,
            owner.MimeType, owner.Size, hash: null, referBlobName: owner.StoredBlobName, directoryId, CurrentTenant.Id));
    }

    public virtual async Task<LegacySiteDirectory> CreateDirectoryAsync(string containerName, string name, Guid? parentId = null)
    {
        var dbContext = await DbContextProvider.GetDbContextAsync();
        var directory = new LegacySiteDirectory(Guid.NewGuid(), containerName, name, parentId, 0, CurrentTenant.Id);
        await dbContext.LegacySiteDirectories.AddAsync(directory);
        await dbContext.SaveChangesAsync();
        return directory;
    }

    /// <summary>Marks <paramref name="file"/> deleted, as the library soft-deleted one.</summary>
    public virtual async Task DeleteAsync(LegacySiteFile file)
    {
        var dbContext = await DbContextProvider.GetDbContextAsync();
        var row = await dbContext.LegacySiteFiles.FindAsync(file.Id);
        row!.IsDeleted = true;
        await dbContext.SaveChangesAsync();
    }

    /// <summary>Whether the provider holds a blob of that name for the current tenant.</summary>
    public virtual Task<bool> BlobExistsAsync(string containerName, string blobName)
    {
        var (provider, configuration, name) = GetProvider(containerName, blobName);
        return provider.ExistsAsync(new BlobProviderExistsArgs(containerName, configuration, name));
    }

    /// <summary>Removes the bytes of a blob, as a storage that lost them.</summary>
    public virtual Task DeleteBlobAsync(string containerName, string blobName)
    {
        var (provider, configuration, name) = GetProvider(containerName, blobName);
        return provider.DeleteAsync(new BlobProviderDeleteArgs(containerName, configuration, name));
    }

    protected virtual async Task<LegacySiteFile> InsertAsync(LegacySiteFile file)
    {
        var dbContext = await DbContextProvider.GetDbContextAsync();
        await dbContext.LegacySiteFiles.AddAsync(file);
        await dbContext.SaveChangesAsync();
        return file;
    }

    protected virtual async Task SaveBytesAsync(string containerName, string blobName, byte[] bytes)
    {
        var (provider, configuration, name) = GetProvider(containerName, blobName);
        await provider.SaveAsync(new BlobProviderSaveArgs(containerName, configuration, name, new MemoryStream(bytes)));
    }

    protected virtual (IBlobProvider Provider, BlobContainerConfiguration Configuration, string BlobName) GetProvider(string containerName, string blobName)
    {
        var configuration = BlobContainerConfigurationProvider.Get(containerName);
        var naming = BlobNormalizeNamingService.NormalizeNaming(configuration, containerName, blobName);
        return (BlobProviderSelector.Get(containerName), configuration, naming.BlobName!);
    }
}
