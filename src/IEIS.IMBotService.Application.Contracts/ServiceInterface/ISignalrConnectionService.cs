using IEIS.IMBotService.Application.Contracts.Input;
using IEIS.IMBotService.Application.Contracts.Model;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Services;

namespace IEIS.IMBotService.Application.Contracts.ServiceInterface
{
    public interface ISignalrConnectionService: IApplicationService
    {
        Task ConnectedAsync(SignalRConnectionInfo input);

        Task DisconnectedAsync(SignalRDisconnectedInput input);
    }
}
