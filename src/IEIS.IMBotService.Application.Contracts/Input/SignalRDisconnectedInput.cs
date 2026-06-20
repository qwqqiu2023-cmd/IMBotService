using System;
using System.Collections.Generic;
using System.Text;

namespace IEIS.IMBotService.Application.Contracts.Input
{
    public class SignalRDisconnectedInput
    {
        public string ConnectionId { get; set; } 

        public string DisconnectReason { get; set; }
    }
}
