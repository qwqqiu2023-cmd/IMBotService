using IEIS.IMBotService.Application.Contracts.Dto;
using Qlz.IMWS.PackageModel;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Services;

namespace IEIS.IMBotService.Application.Contracts.ServiceInterface
{
    public interface IPushMessageService: IApplicationService
    {
        Task PushSyncMessageAsync(PackageMessage message, UserDto senderUser, string sessionId);
        Task PushBotChatMessageAsync(PackageMessage message, UserDto senderUser, string toUserId);
        Task PushGroupChatMessageAsync(PackageMessage message, UserDto senderUser, List<string> targetUserIds);
        Task PushSyncMessageAsync(PackageMessage message, UserDto senderUser, string toUserId, string sessionId);
        Task PushModifyBotNameMessageAsync(PackageMessage message, UserDto senderUser, List<string> targetUserIds);
        Task PushAllBotMessageAsync(PackageMessage message, UserDto senderUser, long tenantId);
    }
}
