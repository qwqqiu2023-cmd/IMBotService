using IEIS.IMServer.Domain.Shared.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace IEIS.IMBotService.Application.Contracts.Vo
{
    public class BotChatMessageVo
    {
        /// <summary>
        /// 机器人Id
        /// </summary>
        public long BotId { get; set; }
        /// <summary>
        /// 用户userId
        /// </summary>
        public long OwnerId { get; set; }
        /// <summary>
        /// 发送者userId
        /// </summary>
        public string SendUserId { get; set; }
        /// <summary>
        /// 发送者类型
        /// </summary>
        public GroupSendType Type { get; set; }
        public string ContentJson { get; set; }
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
        /// 会话类型 1.个人对个人消息   2.群消息
        /// </summary>
        public ConversationType ConversationType { get; set; }
        /// <summary>
        /// 消息类型
        /// </summary>
        public ContentType ContentType { get; set; }
    }
}
