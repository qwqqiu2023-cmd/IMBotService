using IEIS.IMBotService.Application.Contracts.Model;
using IEIS.IMBotService.Application.Contracts.ServiceInterface;
using IEIS.IMBotService.Domain.Entities;
using IEIS.IMServer.Domain.Shared.Enum;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq.Dynamic.Core.Tokenizer;
using System.Text;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.MultiTenancy;

namespace IEIS.IMBotService.Application.Service
{
    public class PushOfflineToBotService : ApplicationService, IPushOfflineToBotService
    {
        private readonly IRepository<OfflineInboundMessages> _offlineMessagesRepository;
        private readonly IHubContext<MessagingHub> _hubContext;
        public PushOfflineToBotService(IRepository<OfflineInboundMessages> offlineMessagesRepository,
            IHubContext<MessagingHub> hubContext) 
        {
            _offlineMessagesRepository = offlineMessagesRepository;
            _hubContext = hubContext;
        }
        public async Task MessageToBotAsync(string connectionId, long botId)
        {
            //按userId分组，每个用户推送最后一条消息
            var query = (await _offlineMessagesRepository.GetQueryableAsync()).IgnoreQueryFilters().Where(x => x.BotId == botId && x.ChatType == "dm");

            var models = await query.OrderByDescending(x => x.Timestamp).Take(20).ToListAsync();
            if (models.Any())
            {
                foreach (var model in models)
                {
                    Thread.Sleep(3000);
                    var botMessage = new BotInboundMessage
                    {
                        BotAppId = model.BotAppId,
                        SenderId = model.SenderId,
                        SenderName = model.SenderName,
                        ChatType = model.ChatType,
                        MessageId = model.MessageId,
                        ConversationId = model.ConversationId,
                        Text = model.Text,
                        UserToken = model.UserToken,
                        Timestamp = model.Timestamp,
                        MessageType = model.MessageType,
                        Media = JsonConvert.DeserializeObject<List<BotInboundMedia>>(model.MediaJson)
                    };
                    await _hubContext.Clients.Client(connectionId).SendAsync("InboundMessage", botMessage);
                }
                var ids = models.Select(x => x.Id).ToList();
                using (DataFilter.Disable<IMultiTenant>())
                {
                    await _offlineMessagesRepository.DeleteDirectAsync(x => ids.Contains(x.Id));
                }
            }
        }
    }
}
