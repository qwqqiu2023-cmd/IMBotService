using FreeRedis;
using IEIS.IMBotService.Application.Model;
using IEIS.IMBotService.Application.Service;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace IEIS.IMBotService.Application
{
    public class SignalRRedisClient: RedisClient
    {
        public readonly string _redisPrefix = "WebSocket:Connected_";
        private readonly IHubContext<MessagingHub> _hubContext;
        public SignalRRedisClient(IConfiguration configuration,
            IHubContext<MessagingHub> hubContext) : base(configuration["ImServerOption:RedisClient"] + ",poolsize=10,defaultDatabase=4")
        {
            _hubContext= hubContext;
            this.Subscribe($"{_redisPrefix}ServerAll", RedisSubScribleAllMessage);
        }
        void RedisSubScribleAllMessage(string chan, object msg)
        {
            var msgtxt = msg as string;
            BotInboundMessageEvent eventArg = JsonConvert.DeserializeObject<BotInboundMessageEvent>(msgtxt);
            if (eventArg != null)
            {
                _= _hubContext.Clients.User(eventArg.BotId).SendAsync("InboundMessage", eventArg.Message);
            }
        }
    }
}
