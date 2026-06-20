using IEIS.IMBotService.Application.Contracts.Vo;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Services;

namespace IEIS.IMBotService.Application.Contracts.ServiceInterface
{
    public interface IBotChatService: IApplicationService
    {
        Task<List<BotChatMessageVo>> GetBotChatMessageAsync(long botId, long? startTimeStamp);
    }
}
