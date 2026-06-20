using IEIS.IMBotService.Application.Contracts.Input;
using IEIS.IMBotService.Application.Contracts.Model;
using IEIS.IMBotService.Application.Contracts.ServiceInterface;
using IEIS.IMBotService.Domain.Entities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace IEIS.IMBotService.Application.Service
{
    public class StreamMessageLogService : ApplicationService, IStreamMessageLogService
    {
        private readonly IRepository<StreamMessageLog> _streamMessageLogRepository;
        public StreamMessageLogService(IRepository<StreamMessageLog> streamMessageLogRepository)
        {
            _streamMessageLogRepository = streamMessageLogRepository;
        }
        public async Task<bool> InsertMessageLogAsync(StreamMessageRequest request)
        {
            string botAppId = this.CurrentUser.FindClaim("bot_app_id")?.Value;
            var model = new StreamMessageLog()
            {
                AppId = botAppId,
                ReplyToMessageId = request.ReplyToMessageId,
                RobotId = this.CurrentUser.UserId.GetValueOrDefault(),
                TenantId = this.CurrentUser.TenantId.GetValueOrDefault(),
                Request = JsonConvert.SerializeObject(request)
            };
            await _streamMessageLogRepository.InsertAsync(model, true);
            return true;
        }
    }
}
