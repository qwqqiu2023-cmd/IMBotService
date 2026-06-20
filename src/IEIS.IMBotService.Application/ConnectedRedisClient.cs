using FreeRedis;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace IEIS.IMBotService.Application
{
    public class ConnectedRedisClient: RedisClient
    {
        public readonly string _redisPrefix = "Im:Socket:Connected_";
        public ConnectedRedisClient(IConfiguration configuration) : base(configuration["ImServerOption:RedisClient"] + ",poolsize=10,defaultDatabase=3")
        {
        }
    }
}
