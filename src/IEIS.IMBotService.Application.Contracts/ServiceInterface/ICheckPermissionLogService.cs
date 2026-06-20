using IEIS.IMBotService.Application.Contracts.Dto;
using IEIS.IMBotService.Application.Contracts.Input;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Services;

namespace IEIS.IMBotService.Application.Contracts.ServiceInterface
{
    public interface ICheckPermissionLogService: IApplicationService
    {
        Task<bool> InserCheckPermissionLogAsync(CheckApiPermissionDto request);
    }
}
