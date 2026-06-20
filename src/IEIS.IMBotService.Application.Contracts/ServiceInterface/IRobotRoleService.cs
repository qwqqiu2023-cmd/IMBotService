using IEIS.IMBotService.Application.Contracts.Dto;
using IEIS.IMBotService.Application.Contracts.Vo;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace IEIS.IMBotService.Application.Contracts.ServiceInterface
{
    public interface IRobotRoleService : IApplicationService
    {
        Task<PagedResultDto<RobotRoleVo>> GetRobotRoleAsync(long? roleId);
        Task<bool> SetRobotRoleAsync(SetRoleRobotPermissionsDto roleRobot);
    }
}
