using IEIS.IMBotService.Application.Contracts.Dto;
using IEIS.IMBotService.Application.Contracts.Vo;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace IEIS.IMBotService.Application.Contracts.ServiceInterface
{
    public interface IRobotUsersService: IApplicationService
    {
        Task<PagedResultDto<RobotRoleVo>> GetRobotUsersAsync(long userId);
        Task<bool> SetRobotUsersAsync(SetUserRobotPermissionsDto userRobot);
    }
}
