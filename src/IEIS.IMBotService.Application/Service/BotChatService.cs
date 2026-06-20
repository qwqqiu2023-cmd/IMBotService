using IEIS.IMBotService.Application.Contracts.ServiceInterface;
using IEIS.IMBotService.Application.Contracts.Vo;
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
    public class BotChatService : ApplicationService, IBotChatService
    {
        private readonly IRepository<BotChatMessage> _botChatMessageRepository;
        public BotChatService(IRepository<BotChatMessage> botChatMessageRepository) 
        {
            _botChatMessageRepository = botChatMessageRepository;
        }
        public async Task<List<BotChatMessageVo>> GetBotChatMessageAsync(long botId, long? startTimeStamp)
        {
            using (DataFilter.Disable<IMultiTenant>())
            {
                var modes = await (await _botChatMessageRepository.GetQueryableAsync())
                    .Where(x => x.OwnerId == this.CurrentUser.Id && x.BotId == botId)
                    .WhereIf(startTimeStamp != null, x => x.SendTimeStamp < startTimeStamp).OrderByDescending(x => x.SendTimeStamp).Take(20)
                    .Select(x => new BotChatMessageVo()
                    {
                        BotId = x.BotId,
                        SendTime = x.SendTime,
                        SendTimeStamp = x.SendTimeStamp,
                        SendUserId = x.SenderId,
                        ContentJson = x.ContentJson,
                        ContentType = x.ContentType,
                        ConversationType = x.ConversationType,
                        MessageId = x.MessageId,
                        OwnerId = x.OwnerId,
                        Type = x.Type
                    }).ToListAsync();
                return modes;
            }
        }
    }
}
