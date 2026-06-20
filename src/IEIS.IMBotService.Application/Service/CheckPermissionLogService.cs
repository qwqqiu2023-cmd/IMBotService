using IEIS.IMBotService.Application.Contracts.Dto;
using IEIS.IMBotService.Application.Contracts.ServiceInterface;
using IEIS.IMBotService.Domain.Entities;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace IEIS.IMBotService.Application.Service
{
    public class CheckPermissionLogService : ApplicationService, ICheckPermissionLogService
    {
        private readonly IRepository<CheckPermissionLog> _checkPermissionLogRepository;
        public CheckPermissionLogService(IRepository<CheckPermissionLog> checkPermissionLogRepository)
        {
            _checkPermissionLogRepository = checkPermissionLogRepository;
        }
        public async Task<bool> InserCheckPermissionLogAsync(CheckApiPermissionDto request)
        {
            try
            {
                string botAppId = this.CurrentUser.FindClaim("bot_app_id")?.Value;
                await _checkPermissionLogRepository.InsertAsync(new CheckPermissionLog()
                {
                    AppId = botAppId,
                    RobotId = this.CurrentUser.UserId.GetValueOrDefault(),
                    TenantId = this.CurrentUser.TenantId.GetValueOrDefault(),
                    Request = JsonConvert.SerializeObject(request)
                });
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "InserCheckPermissionLogAsync failed. request={request}", JsonConvert.SerializeObject(request));
            }
            return true;
        }
    }
}
