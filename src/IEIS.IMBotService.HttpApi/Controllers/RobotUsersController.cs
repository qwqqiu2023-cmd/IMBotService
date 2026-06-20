using IEIS.IMBotService.Application.Contracts.Dto;
using IEIS.IMBotService.Application.Contracts.ServiceInterface;
using IEIS.IMBotService.Application.Contracts.Vo;
using IEIS.IMBotService.Application.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Dtos;
using Volo.Abp.AspNetCore.Mvc;

namespace IEIS.IMBotService.HttpApi.Controllers
{
    /// <summary>
    /// 附加权限使用
    /// </summary>
    [Route("api/im-bot/[controller]")]
    [Authorize]
    public class RobotUsersController : AbpController
    {
        private readonly IRobotUsersService _robotUsersService;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="robotUsersService"></param>
        public RobotUsersController(IRobotUsersService robotUsersService)
        {
            _robotUsersService = robotUsersService;
        }
        /// <summary>
        /// 获取用户和机器人对应关系
        /// </summary>
        /// <param name="userId"></param>
        /// <returns></returns>
        [HttpPost("GetRobotUsers")]
        public async Task<PagedResultDto<RobotRoleVo>> GetRobotUsersAsync([FromQuery] long userId)
        {
            return await _robotUsersService.GetRobotUsersAsync(userId);
        }
        /// <summary>
        /// 附加用户权限
        /// </summary>
        /// <param name="userRobot"></param>
        /// <returns></returns>
        [HttpPost("SetRobotUsers")]
        public async Task<bool> SetRobotUsersAsync([FromBody] SetUserRobotPermissionsDto userRobot)
        {
            return await _robotUsersService.SetRobotUsersAsync(userRobot);
        }
    }
}
