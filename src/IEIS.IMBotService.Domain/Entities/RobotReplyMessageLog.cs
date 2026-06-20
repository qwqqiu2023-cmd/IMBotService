using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using Volo.Abp.Domain.Entities;

namespace IEIS.IMBotService.Domain.Entities
{
    public class RobotReplyMessageLog : Entity<long>
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public override long Id { get => base.Id; protected set => base.Id = value; }
        /// <summary>
        /// 机器人Id
        /// </summary>
        public long RobotId { get; set; }
        public string AppId {  get; set; }
        /// <summary>
        /// 回复的消息Id
        /// </summary>
        public string ReplyToMessageId { get; set; }
        /// <summary>
        /// 请求参数
        /// </summary>
        [Column(TypeName = "jsonb")]
        public string Request { get; set; }
        /// <summary>
        /// 租户/企业id
        /// </summary>
        public long? TenantId { get; set; }
    }
}
