using FreeRedis;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace IEIS.IMBotService.Application
{
    public class ServerRedisClient: RedisClient
    {
        public readonly string _groupPrefix = "Im:Group:Chan_";
        public readonly string _appDevice = "Im:APP:LogOn";
        public readonly string _groupSilencePrefix = "Im:Group:Silence_";
        public readonly string _webhookBlackPrefix = "Im:Webhook:Black";
        public ServerRedisClient(IConfiguration configuration) : base(configuration["ImServerOption:RedisClient"] + ",poolsize=10,defaultDatabase=2")
        {
        }
    }
}
