using IEIS.IMBotService.Domain.Shared;
using IEIS.IMServer.Domain.Shared.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace IEIS.IMBotService.Application.Contracts.Model
{
    public class ResMessage
    {
        /// <summary>
        /// 发送者
        /// </summary>
        public string SendUserId { get; set; }
        /// <summary>
        /// 机器人id
        /// </summary>
        public string BotId { get; set; }

        public string ContentJson { get; set; }
        /// <summary>
        /// 发送时间
        /// </summary>
        public DateTime SendTime { get; set; }
        /// <summary>
        /// 发送时间戳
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
