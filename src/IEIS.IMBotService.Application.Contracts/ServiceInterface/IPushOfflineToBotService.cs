using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Services;

namespace IEIS.IMBotService.Application.Contracts.ServiceInterface
{
    public interface IPushOfflineToBotService: IApplicationService
    {
        Task MessageToBotAsync(string connectionId, long botId);
    }
}
