using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace Dignite.Site.BlobManagementMigration;

/// <summary>
/// A row of <c>SiteDirectoryDescriptors</c>: a folder of one container in the file library Site kept before 3.0, as 2.x
/// stored it. Each editor filed uploads in a tree of their own (<c>CreatorId</c>). Read-only, like
/// <see cref="LegacySiteFile"/>.
/// </summary>
public class LegacySiteDirectory : AuditedAggregateRoot<Guid>, IMultiTenant
{
    protected LegacySiteDirectory()
    {
    }

    public LegacySiteDirectory(Guid id, string containerName, string name, Guid? parentId, int order, Guid? tenantId)
        : base(id)
    {
        ContainerName = containerName;
        Name = name;
        ParentId = parentId;
        Order = order;
        TenantId = tenantId;
    }

    public virtual string ContainerName { get; protected set; } = default!;

    public virtual string Name { get; protected set; } = default!;

    public virtual Guid? ParentId { get; protected set; }

    /// <summary>Position among its siblings.</summary>
    public virtual int Order { get; protected set; }

    public virtual Guid? TenantId { get; protected set; }
}
