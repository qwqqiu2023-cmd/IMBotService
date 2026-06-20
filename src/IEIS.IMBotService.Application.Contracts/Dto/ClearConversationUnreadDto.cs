using System;
using System.Collections.Generic;
using System.Text;

namespace IEIS.IMBotService.Application.Contracts.Dto
{
    public class ClearConversationUnreadDto
    {
        public long BotId { get; set; }
        /// <summary>
        /// PC/APP
        /// </summary>
        public string Platform { get; set; }
        /// <summary>
        /// websocket连接的sessionID
        /// </summary>
        public string SessionId { get; set; }
    }
}
