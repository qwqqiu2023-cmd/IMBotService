using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using Volo.Abp.Auditing;
using Volo.Abp.Domain.Entities;
using Volo.Abp.MultiTenancy;

namespace IEIS.IMBotService.Domain.Entities;

public abstract class IMEntityBase<TKey> : BasicAggregateRoot<TKey>, IMultiTenant, IMayHaveCreator<string>, ICreationAuditedObject, IHasCreationTime, IMayHaveCreator
{
    public IMEntityBase() { }

    public IMEntityBase(TKey id) : base(id) { }

    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public override TKey Id { get => base.Id; protected set => base.Id = value; }


    public long? TenantId { get; set; }

    public string Creator { get; set; }

    public DateTime CreationTime { get; set; }

    public long? CreatorId { get; set; }
}
