using System;
using System.Collections.Generic;
using System.Text;

namespace IEIS.IMBotService.Application.Contracts.Dto
{
    public class QueryBotChatDot
    {
        public long BotId { get; set; }
        public long? StartTimeStamp { get; set; }
    }
}
