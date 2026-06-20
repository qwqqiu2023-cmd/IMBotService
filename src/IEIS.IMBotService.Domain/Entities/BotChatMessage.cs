using IEIS.IMBotService.Domain.Shared;
using IEIS.IMServer.Domain.Shared.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace IEIS.IMBotService.Domain.Entities
{
    public class BotChatMessage : FullAuditedAggregateRoot<long>, IMultiTenant
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public override long Id { get => base.Id; protected set => base.Id = value; }
        /// <summary>
        /// 机器人Id
        /// </summary>
        public long BotId {  get; set; }
        /// <summary>
        /// 用户userId
        /// </summary>
        public long OwnerId { get; set; }
        /// <summary>
        /// 发送者Id
        /// 机器人Id或者用户userId
        /// </summary>
        public string SenderId {  get; set; }
        /// <summary>
        /// 发送者类型
        /// </summary>
        public GroupSendType Type { get; set; }
        /// <summary>
        /// 内容
        /// </summary>
        [Column(TypeName = "jsonb")]
        public string ContentJson { get; set; }
        /// <summary>
        /// 描述
        /// 用来搜索用的
        /// 文本信息/图片名字/文件名字
        /// </summary>
        public string Describe { get; set; }
        /// <summary>
        /// 发送时间
        /// </summary>
        public DateTime SendTime { get; set; }
        /// <summary>
        /// 时间戳
        /// </summary>
        public long SendTimeStamp { get; set; }
        /// <summary>
        /// 消息Id
        /// </summary>
        public string MessageId { get; set; }

        /// <summary>
        /// 会话类型 1.个人对个人消息   3.群消息
        /// </summary>
        public ConversationType ConversationType { get; set; }
        /// <summary>
        /// 消息类型
        /// </summary>
        public ContentType ContentType { get; set; }
        /// <summary>
        /// 租户/企业id
        /// </summary>
        public long? TenantId { get; set; }
        /// <summary>
        /// 创建人名字
        /// </summary>
        public string Creator { get; set; }
        public bool IsReach {  get; set; }
    }
}
