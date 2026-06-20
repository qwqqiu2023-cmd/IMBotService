using IEIS.IMBotService.Application.Contracts.Dto;
using IEIS.IMBotService.Application.Contracts.Vo;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Services;

namespace IEIS.IMBotService.Application.Contracts.ServiceInterface
{
    public interface IMessageExchangeService: IApplicationService
    {
        Task<MessageAckVo> SendBotChatMessageAsync(SendToBotDto input, string token);
        Task<MessageAckVo> SendBotGroupChatMessageAsync(SendGroupMessageToBotsDto input, string token);
        Task<bool> ClearConversationUnreadCountAsync(ClearConversationUnreadDto input);
        Task<bool> ClearBotRecordAsync(ClearBotDataDto input);
    }
}
