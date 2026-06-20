using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using Volo.Abp.Domain.Entities;

namespace IEIS.IMBotService.Domain.Entities
{
    public class OfflineInboundMessages: Entity<long>
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public override long Id { get => base.Id; protected set => base.Id = value; }
        /// <summary>
        /// 机器人id
        /// </summary>
        public long BotId {  get; set; }
        /// <summary>
        /// 谁发的消息
        /// </summary>
        public long FromUserId {  get; set; }
        public string BotAppId { get; set; }
        public string SenderId { get; set; }
        public string SenderName {  get; set; }
        public string ChatType {  get; set; }
        public string MessageId { get; set; }
        public string ConversationId { get; set; }
        public string Text {  get; set; }
        public string UserToken {  get; set; }
        public string Timestamp { get; set; }
        public string MessageType { get; set; }
        public string MediaJson {  get; set; }
    }
}
