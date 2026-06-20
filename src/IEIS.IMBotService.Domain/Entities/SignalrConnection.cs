using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Users;

namespace IEIS.IMBotService.Domain.Entities
{
    public class SignalrConnection : FullAuditedAggregateRoot<long>, IMultiTenant
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public override long Id { get => base.Id; protected set => base.Id = value; }
        public string ConnectionId { get; set; }
        public string HubName { get; set; }
        /// <summary>
        /// 对应RobotAgent的id
        /// </summary>
        public long BotId { get; set; }
        /// <summary>
        /// 对应RobotAgent的AppId
        /// </summary>
        public string AppId { get; set; }
        /// <summary>
        /// 对应RobotAgent的Name
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 连接时间
        /// </summary>
        public DateTime ConnectedTime { get; set; }
        /// <summary>
        /// 客户端Ip
        /// </summary>
        public string ClientIp { get; set; }
        public string UserAgent { get; set; }
        /// <summary>
        /// 断开原因
        /// </summary>
        public string DisconnectReason { get; set; }
        /// <summary>
        /// 租户/企业id
        /// </summary>
        public long? TenantId { get; set; }
        /// <summary>
        /// 创建人名字
        /// </summary>
        public string Creator { get; set; }
    }
}
