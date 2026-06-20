using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using Volo.Abp.Auditing;
using Volo.Abp.Domain.Entities;
using Volo.Abp.MultiTenancy;

namespace IEIS.IMBotService.Domain.Entities
{
    public class BotAckMessage : Entity<long>, IMultiTenant, IMayHaveCreator<string>, ICreationAuditedObject
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public override long Id { get => base.Id; protected set => base.Id = value; }
        /// <summary>
        /// 应答
        /// </summary>
        public DateTime AckTime { get; set; }
        /// <summary>
        /// 应答的消息Id
        /// </summary>
        public string MessageId { get; set; }
        /// <summary>
        /// 机器人id
        /// </summary>
        public long BotId { get; set; }
        public long? TenantId { get; set; }

        public string Creator { get; set; }

        public DateTime CreationTime { get; set; }

        public long? CreatorId { get; set; }
    }
}
