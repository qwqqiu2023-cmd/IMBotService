using IEIS.IMBotService.Application.Contracts.Dto;
using IEIS.IMBotService.Application.Contracts.Input;
using IEIS.IMBotService.Application.Contracts.Model;
using IEIS.IMBotService.Application.Contracts.ServiceInterface;
using Microsoft.AspNetCore.SignalR;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Services;

namespace IEIS.IMBotService.Application.Service
{
    public class SendMessageService : ApplicationService, ISendMessageService
    {
        private readonly IHubContext<MessagingHub> _hubContext;
        public SendMessageService(IHubContext<MessagingHub> hubContext) 
        {
            _hubContext = hubContext;
        }
        public async Task<bool> SendMessageToBotAsync(SendMsgDto input, string token)
        {
            var dsd = _hubContext.Clients.Users("","");
            await _hubContext.Clients.All.SendAsync("InboundMessage", new BotInboundMessage
            {
                BotAppId = "bot_c6134ed6cee948fa9eb6e73b57fd6290",
                SenderId = this.CurrentUser.UserId.GetValueOrDefault().ToString(),
                ChatType = "dm",
                MessageId = input.MessageId,
                ConversationId = "1",
                Text = input.Text,
                UserToken = token
            });
            return true;
        }
    }
}
