using Qlz.IMWS.PackageModel;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Services;

namespace IEIS.IMBotService.Application.Contracts.ServiceInterface
{
    public interface IPcConversationService: IApplicationService
    {
        Task<bool> ClearBotConversationUnreadAsync(long botId);
        Task<bool> UpdateBotChatTextConversationAsync(DateTime sendDate, string text, long userId, string botId, string botName, UserDto senderUser, int count);
        Task<bool> UpdateGroupConversationsAsync(DateTime messageDate, string text, string groupId, string botName, UserDto senderUser, List<string> targetIds);
    }
}
