using IEIS.IMBotService.Application.Contracts.Input;
using IEIS.IMBotService.Application.Contracts.ServiceInterface;
using IEIS.IMBotService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using NewLife.Messaging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace IEIS.IMBotService.Application.Service
{
    public class RobotReplyMessageLogService : ApplicationService, IRobotReplyMessageLogService
    {
        private readonly IRepository<RobotReplyMessageLog> _robotReplyMessageLogRepository;
        public RobotReplyMessageLogService(IRepository<RobotReplyMessageLog> robotReplyMessageLogRepository) 
        {
            _robotReplyMessageLogRepository = robotReplyMessageLogRepository;
        }
        public async Task<bool> InsertMessageLogAsync(BotMessageRequest request)
        {
            try
            {
                string botAppId = this.CurrentUser.FindClaim("bot_app_id")?.Value;
                var model = new RobotReplyMessageLog()
                {
                    AppId = botAppId,
                    ReplyToMessageId = request.ReplyToMessageId,
                    RobotId = this.CurrentUser.UserId.GetValueOrDefault(),
                    TenantId = this.CurrentUser.TenantId.GetValueOrDefault(),
                    Request = JsonConvert.SerializeObject(request)
                };
                await _robotReplyMessageLogRepository.InsertAsync(model, true);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "InsertMessageLogAsync failed. request={request}", JsonConvert.SerializeObject(request));
            }
            return true;
        }
    }
}
