using IEIS.IMBotService.Application.Contracts.Input;
using IEIS.IMBotService.Application.Contracts.Vo;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Services;

namespace IEIS.IMBotService.Application.Contracts.ServiceInterface
{
    public interface IAgentMessageService: IApplicationService
    {
        Task<ClientReplyResponse> ClientReplyAsync(BotMessageRequest request);
    }
}
