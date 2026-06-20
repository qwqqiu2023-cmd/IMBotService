using IEIS.IMBotService.Application.Contracts.Input;
using IEIS.IMBotService.Application.Contracts.Model;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Services;

namespace IEIS.IMBotService.Application.Contracts.ServiceInterface
{
    public interface IStreamMessageLogService: IApplicationService
    {
        Task<bool> InsertMessageLogAsync(StreamMessageRequest request);
    }
}
