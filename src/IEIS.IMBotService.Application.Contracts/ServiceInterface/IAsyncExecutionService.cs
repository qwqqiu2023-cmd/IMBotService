using IEIS.IMBotService.Application.Contracts.Input;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Services;

namespace IEIS.IMBotService.Application.Contracts.ServiceInterface
{
    public interface IAsyncExecutionService: IApplicationService
    {
        Task AddOfflineInboundMessageAsync(OfflineBotInboundMessageInput input);
        Task MessageToBotAsync(string connectionId, long botId);
    }
}
