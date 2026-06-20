using Abp.EventBus.Redis;
using IEIS.IMBotService.Application.Contracts;
using IEIS.IMBotService.Application.Contracts.ServiceInterface;
using IEIS.IMBotService.Application.Service;
using IEIS.IMBotService.Domain;
using IEIS.IMBotService.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application;
using Volo.Abp.AspNetCore.SignalR;
using Volo.Abp.Autofac;
using Volo.Abp.AutoMapper;
using Volo.Abp.Caching.StackExchangeRedis;
using Volo.Abp.Modularity;

namespace IEIS.IMBotService.Application;

[DependsOn(
    typeof(AbpAutofacModule),
    typeof(IMBotServiceApplicationContractsModule),
    typeof(AbpCachingStackExchangeRedisModule),
    typeof(AbpDddApplicationModule),
    typeof(AbpAspNetCoreSignalRModule),
    typeof(AbpAutoMapperModule),
    typeof(AbpEventBusRedisModule),
    typeof(EntityFrameworkDbModule)
    )]
public class IMBotServiceApplicationModule: AbpModule
{
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        IConfiguration configuration = context.Services.GetConfiguration();
        Configure<AbpRedisEventBusOptions>(options =>
        {
            options.Configuration = configuration["ImServerOption:RedisClient"];
        });
    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="context"></param>
    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        context.Services.AddSingleton<ConnectedRedisClient>();
        context.Services.AddSingleton<ServerRedisClient>();
        context.Services.AddSingleton<SignalRRedisClient>();
        var configuration = context.Services.GetConfiguration();
        Configure<HubOptions<MessagingHub>>(options =>
        {
            // 服务端如果 15 秒内没有业务消息，会自动给客户端发 SignalR ping
            options.KeepAliveInterval = TimeSpan.FromSeconds(15);

            // 服务端等待客户端消息/心跳的超时时间
            options.ClientTimeoutInterval = TimeSpan.FromSeconds(120);

            // 握手超时，默认一般 15 秒即可
            //options.HandshakeTimeout = TimeSpan.FromSeconds(15);
        });
        //Configure<HubOptions>(options =>
        //{
        //    options.KeepAliveInterval = TimeSpan.FromSeconds(15);
        //    options.ClientTimeoutInterval = TimeSpan.FromSeconds(120);
        //});
        ConfigureBotSignalRJwt(context, configuration);
    }
    private static void ConfigureBotSignalRJwt(ServiceConfigurationContext context, IConfiguration configuration)
    {
        string issuer = configuration["Jwt:Issuer"]!;
        string audience = configuration["Jwt:Audience"]!;
        string secret = configuration["Jwt:SecurityKey"]!;

        context.Services
            .AddAuthentication()
            .AddJwtBearer("BotBearer", options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = issuer,

                    ValidateAudience = true,
                    ValidAudience = audience,

                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey =
                        new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret)),

                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromMinutes(1)
                };
                //options.Events = new JwtBearerEvents
                //{
                //    OnMessageReceived = context =>
                //    {
                //        var accessToken = context.Request.Query["access_token"];
                //        var path = context.HttpContext.Request.Path;

                //        if (!string.IsNullOrEmpty(accessToken) &&
                //            path.StartsWithSegments("/api/im-bot/messaging-hub"))
                //        {
                //            context.Token = accessToken;
                //        }

                //        return Task.CompletedTask;
                //    }
                //};
            });
        context.Services.AddHostedService<InitializationInitHostedService>();
        context.Services.AddSingleton<IConnectionTracker, ConnectionTracker>();
    }
}
