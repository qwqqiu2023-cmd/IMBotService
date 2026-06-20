using Qlz.IMWS.PackageModel;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Services;

namespace IEIS.IMBotService.Application.Contracts.ServiceInterface
{
    public interface IAckMessagesService: IApplicationService
    {
        Task AddAckMessageAsync(string messageId, string senderId, UserDto user);
    }
}
