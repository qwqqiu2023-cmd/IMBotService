using System;
using System.Collections.Generic;
using System.Text;

namespace IEIS.IMBotService.Application.Contracts.Model
{
    public class SignalRConnectionInfo
    {
        public string ConnectionId { get; set; }
        public string HubName { get; set; }
        public long BotId { get; set; }
        public string AppId { get; set; }
        public string Name { get; set; }
        public string ClientIp { get; set; }
        public DateTime ConnectedTime { get; set; }
        public string UserAgent { get; set; }
    }
}
