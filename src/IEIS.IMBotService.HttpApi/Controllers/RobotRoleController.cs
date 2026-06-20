using IEIS.IMBotService.Application.Contracts.Dto;
using IEIS.IMBotService.Application.Contracts.ServiceInterface;
using IEIS.IMBotService.Application.Contracts.Vo;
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
    /// 角色管理控制器
    /// </summary>
    [Route("api/im-bot/[controller]")]
    [Authorize]
    public class RobotRoleController: AbpController
    {
        private readonly IRobotRoleService _robotRoleService;
        /// <summary>
        /// 
        /// </summary>
        public RobotRoleController(IRobotRoleService robotRoleService)
        {
            _robotRoleService = robotRoleService;
        }
        /// <summary>
        /// 获取角色对应的机器人
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        [HttpPost("GetRobotRole")]
        public async Task<PagedResultDto<RobotRoleVo>> GetRobotRoleAsync([FromQuery]long? roleId)
        {
            return await _robotRoleService.GetRobotRoleAsync(roleId);
        }
        /// <summary>
        /// 设置机器人角色
        /// </summary>
        /// <param name="roleRobot"></param>
        /// <returns></returns>
        [HttpPost("SetRobotRole")]
        public async Task<bool> SetRobotRoleAsync([FromBody]SetRoleRobotPermissionsDto roleRobot)
        {
            return await _robotRoleService.SetRobotRoleAsync(roleRobot);
        }
    }
}
