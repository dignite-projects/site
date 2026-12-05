using System;
using Volo.Abp.Auditing;
using Volo.Abp.Domain.Entities;
using Volo.Abp.MultiTenancy;

namespace Dignite.Site.BlobManagementMigration;

/// <summary>
/// A row of <c>SiteFileDescriptors</c>: one file of the file library Site kept before 3.0, as 2.x stored it. Read-only -
/// <see cref="SiteBlobManagementMigrator"/> reads it and nothing writes it.
/// <para>
/// <b>Content dedup.</b> The library kept one copy of the same bytes per tenant and container: a second upload became a
/// <i>reference</i>, whose <see cref="ReferBlobName"/> names the blob that holds the bytes, while its own
/// <see cref="BlobName"/> is only its address. A blob stayed while a live descriptor referred to it, even after its owner
/// was deleted.
/// </para>
/// </summary>
public class LegacySiteFile : AggregateRoot<Guid>, ICreationAuditedObject, IDeletionAuditedObject, IMultiTenant
{
    protected LegacySiteFile()
    {
    }

    public LegacySiteFile(
        Guid id,
        string containerName,
        string blobName,
        string name,
        string mimeType,
        long size,
        string? hash,
        string? referBlobName,
        Guid? directoryId,
        Guid? tenantId)
        : base(id)
    {
        ContainerName = containerName;
        BlobName = blobName;
        Name = name;
        MimeType = mimeType;
        Size = size;
        Hash = hash ?? string.Empty;
        ReferBlobName = referBlobName ?? string.Empty;
        DirectoryId = directoryId;
        TenantId = tenantId;
    }

    public virtual string ContainerName { get; protected set; } = default!;

    /// <summary>The file's address in its container: <c>/api/site-public/files/{container}/{BlobName}</c>.</summary>
    public virtual string BlobName { get; protected set; } = default!;

    public virtual long Size { get; protected set; }

    /// <summary>The display name.</summary>
    public virtual string Name { get; protected set; } = default!;

    /// <summary>Detected from the content; empty on rows written before the library detected it.</summary>
    public virtual string MimeType { get; protected set; } = default!;

    /// <summary>SHA-256 (upper-case hex) of the uploaded bytes, on a blob's owner only.</summary>
    public virtual string Hash { get; protected set; } = string.Empty;

    /// <summary>When not empty, the blob that holds this file's bytes, which another descriptor owns or owned.</summary>
    public virtual string ReferBlobName { get; protected set; } = string.Empty;

    public virtual Guid? DirectoryId { get; protected set; }

    public virtual DateTime CreationTime { get; set; }

    public virtual Guid? CreatorId { get; set; }

    public virtual Guid? DeleterId { get; set; }

    public virtual DateTime? DeletionTime { get; set; }

    public virtual bool IsDeleted { get; set; }

    public virtual Guid? TenantId { get; protected set; }

    /// <summary>Whether the bytes are another descriptor's blob (<see cref="ReferBlobName"/>).</summary>
    public virtual bool IsReference => !string.IsNullOrEmpty(ReferBlobName);

    /// <summary>The blob that holds this file's bytes.</summary>
    public virtual string StoredBlobName => IsReference ? ReferBlobName : BlobName;
}
