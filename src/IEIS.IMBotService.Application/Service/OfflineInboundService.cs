using IEIS.IMBotService.Application.Contracts.Input;
using IEIS.IMBotService.Application.Contracts.ServiceInterface;
using IEIS.IMBotService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.MultiTenancy;

namespace IEIS.IMBotService.Application.Service
{
    public class OfflineInboundService : ApplicationService, IOfflineInboundService
    {
        private readonly IRepository<BotAckMessage> _botAckMessageRepository;
        private readonly IRepository<OfflineInboundMessages> _offlineMessagesRepository;
        public OfflineInboundService(IRepository<BotAckMessage> botAckMessageRepository,
            IRepository<OfflineInboundMessages> offlineMessagesRepository) 
        {
            _botAckMessageRepository = botAckMessageRepository;
            _offlineMessagesRepository = offlineMessagesRepository;
        }
        public async Task AddOfflineInboundMessageAsync(OfflineBotInboundMessageInput input)
        {
            var ackMessage = await (await _botAckMessageRepository.GetQueryableAsync()).IgnoreQueryFilters().FirstOrDefaultAsync(x => x.MessageId == input.MessageId);
            if (ackMessage == null)
            {
                using (DataFilter.Disable<IMultiTenant>())
                {
                    await _offlineMessagesRepository.DeleteDirectAsync(x => x.BotId == input.BotId && x.ChatType == input.ChatType && x.FromUserId == input.FromUserId);
                }
                //如果没有应答说明离线了
                await _offlineMessagesRepository.InsertAsync(new OfflineInboundMessages()
                {
                    BotId = input.BotId,
                    BotAppId = input.BotAppId,
                    SenderId = input.SenderId,
                    SenderName = input.SenderName,
                    ChatType = input.ChatType,
                    ConversationId = input.ConversationId,
                    FromUserId = input.FromUserId,
                    MediaJson = input.MediaJson,
                    MessageId = input.MessageId,
                    MessageType = input.MessageType,
                    Text = input.Text,
                    Timestamp = input.Timestamp,
                    UserToken = input.UserToken,
                });
            }
        }
    }
}
