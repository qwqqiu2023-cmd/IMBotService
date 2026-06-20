using IEIS.IMBotService.Application.Contracts.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace IEIS.IMBotService.Application.Model
{
    public class BotInboundMessageEvent
    {
        public string BotId {  get; set; }
        public BotInboundMessage Message { get; set; }
    }
}
