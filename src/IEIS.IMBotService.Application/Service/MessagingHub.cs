using IEIS.IMBotService.Application.Contracts;
using IEIS.IMBotService.Application.Contracts.Input;
using IEIS.IMBotService.Application.Contracts.Model;
using IEIS.IMBotService.Application.Contracts.ServiceInterface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Qlz.IMWS.PackageModel;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.AspNetCore.SignalR;
using Volo.Abp.Uow;

namespace IEIS.IMBotService.Application.Service
{
    /// <summary>
    /// 给智能体应用体系接入
    /// </summary>
    [Authorize(AuthenticationSchemes = "BotBearer")]
    [HubRoute("/api/im-bot/messaging-hub")]
    public class MessagingHub: AbpHub
    {
        public override async Task OnConnectedAsync()
        {
            string tokenType = Context.User?.FindFirst("token_type")?.Value;
            string botAppId = Context.User?.FindFirst("bot_app_id")?.Value;
            if (tokenType != "bot" || string.IsNullOrWhiteSpace(botAppId) || !this.CurrentUser.IsAuthenticated)
            {
                Context.Abort();
                return;
            }
            try
            {
                var httpContext = Context.GetHttpContext();
                var clientIp = httpContext?.Connection?.RemoteIpAddress?.ToString();
                var ips = httpContext.Request.Headers["X-Forwarded-For"].ToString();
                if (string.IsNullOrWhiteSpace(clientIp))
                {
                    var listIp = ips.Split(",");
                    if (listIp.Length > 0)
                    {
                        clientIp = listIp[0];
                    }
                }
                var userAgent = httpContext?.Request.Headers.UserAgent.ToString();
                var model = new SignalRConnectionInfo
                {
                    ConnectionId = Context.ConnectionId,
                    HubName = nameof(MessagingHub),
                    AppId = botAppId,
                    BotId = (CurrentUser?.Id).GetValueOrDefault(),
                    ConnectedTime = DateTime.Now,
                    Name = CurrentUser?.Name,
                    ClientIp = clientIp,
                    UserAgent = userAgent,
                };
                var _signalrConnectionService = this.LazyServiceProvider.LazyGetRequiredService<ISignalrConnectionService>();
                await _signalrConnectionService.ConnectedAsync(model);
                Logger.LogInformation(
                    "SignalR connected. ConnectionId={ConnectionId}, UserId={UserId}, UserName={UserName}, IP={IP}",
                    Context.ConnectionId,
                    CurrentUser.UserId,
                    CurrentUser.UserName,
                    clientIp ?? "unknown"
                );
                var _asyncExecutionService = this.LazyServiceProvider.LazyGetRequiredService<IAsyncExecutionService>();
                _ = Task.Run(() =>
                {
                    _asyncExecutionService.MessageToBotAsync(model.ConnectionId,model.BotId);
                });
            }
            catch (Exception ex)
            {
                Logger.LogError(
                ex,
                "Save SignalR connection failed. ConnectionId={ConnectionId}, UserName={UserName}",
                Context.ConnectionId,
                CurrentUser?.UserName);

            }
            //await Groups.AddToGroupAsync(Context.ConnectionId, $"bot:{botAppId}");
            await base.OnConnectedAsync();
        }
        public async Task AckMessageAsync(string messageId,string senderId)
        {
            //消息应答
            UserDto userDto = new UserDto()
            {
                UserId = (CurrentUser?.Id).GetValueOrDefault(),
                UserName = CurrentUser?.GivenName,
                Name = CurrentUser?.GivenName,
                EnterpriseId = CurrentUser.TenantId.GetValueOrDefault()
            };
            var _ackMessagesService = this.LazyServiceProvider.LazyGetRequiredService<IAckMessagesService>();
            await _ackMessagesService.AddAckMessageAsync(messageId,senderId,userDto);
        }
        public async Task BindBot(BindBotRequest request)
        {
            string botAppId = Context.User?.FindFirst("bot_app_id")?.Value;
            if (!string.Equals(botAppId, request.AppId, StringComparison.Ordinal))
            {
                throw new HubException("Bot 身份不匹配");
            }

            await Groups.AddToGroupAsync(Context.ConnectionId, $"bot:{request.AppId}");
        }
        public override async Task OnDisconnectedAsync(Exception exception)
        {
            try
            {
                var _signalrConnectionService = this.LazyServiceProvider.LazyGetRequiredService<ISignalrConnectionService>();
                await _signalrConnectionService.DisconnectedAsync(new SignalRDisconnectedInput()
                {
                    ConnectionId = Context.ConnectionId,
                    DisconnectReason = exception?.Message
                });
                Logger.LogInformation(
                    "SignalR disconnected. ConnectionId={ConnectionId}, Reason={Reason}",
                    Context.ConnectionId,
                    exception?.Message
                );
            }
            catch (Exception ex)
            {
                Logger.LogError(
                    ex,
                    "Update SignalR disconnected status failed. ConnectionId={ConnectionId}",
                    Context.ConnectionId
                );
            }
            await base.OnDisconnectedAsync(exception);
        }
    }
    public record BindBotRequest(string AppId);
}
