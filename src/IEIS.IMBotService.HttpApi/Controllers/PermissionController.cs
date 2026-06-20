using IEIS.IMBotService.Application.Contracts;
using IEIS.IMBotService.Application.Contracts.Dto;
using IEIS.IMBotService.Application.Contracts.ServiceInterface;
using IEIS.IMBotService.Application.Contracts.Vo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.AspNetCore.Mvc;

namespace IEIS.IMBotService.HttpApi.Controllers
{
    /// <summary>
    /// 权限管理
    /// </summary>
    [Route("api/im-bot/[controller]")]
    [Authorize]
    public class PermissionController: AbpController
    {
        private readonly IApiPermissionService _apiPermissionService;
        /// <summary>
        /// 
        /// </summary>
        public PermissionController(IApiPermissionService apiPermissionService) 
        {
            _apiPermissionService = apiPermissionService;
        }
        /// <summary>
        /// 获取所有系统
        /// </summary>
        /// <returns></returns>
        [HttpPost("GetSystem")]
        public async Task<List<SystemVo>> GetSystemAsync()
        {
            return await _apiPermissionService.GetSystemAsync();
        }
        /// <summary>
        /// 获取已有api权限
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost("GetBotPermission")]
        public async Task<List<BotBoundPermissionVo>> GetBotPermissionAsync([FromBody]QueryBotPermissionDot input)
        {
            return await _apiPermissionService.GetBotPermissionAsync(input);
        }
        /// <summary>
        /// 获取所有的api权限
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost("GetAllPermission")]
        public async Task<AllSystemPermission> GetAllPermissionAsync([FromBody] QueryAllPermissionDot input)
        {
            return await _apiPermissionService.GetAllPermissionAsync(input);
        }
        /// <summary>
        /// 开通api权限
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost("AssignBotPermissions")]
        public async Task<bool> AssignBotPermissionsAsync([FromBody] AssignPermissionDto input)
        {
            return await _apiPermissionService.AssignBotPermissionsAsync(input);
        }
        /// <summary>
        /// 关闭某个权限
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost("CloseApiPermissions")]
        public async Task<bool> CloseApiPermissionsAsync([FromBody] CloseApiPermissionDto input)
        {
            return await _apiPermissionService.CloseApiPermissionsAsync(input);
        }
        /// <summary>
        /// 获取api权限
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetApiPermission")]
        public async Task<List<ApiPermissionVo>> GetApiPermissionAsync()
        {
            return await _apiPermissionService.GetApiPermissionAsync();
        }
        /// <summary>
        /// 增加api权限
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost("AddApiPermission")]
        public async Task<bool> AddApiPermissionAsync([FromBody] AddApiPermissionDto input)
        {
            return await _apiPermissionService.AddApiPermissionAsync(input);
        }
        /// <summary>
        /// 修改api权限
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost("UpdateApiPermission")]
        public async Task<bool> UpdateApiPermissionAsync([FromBody] UpdateApiPermissionDto input)
        {
            return await _apiPermissionService.UpdateApiPermissionAsync(input);
        }
        /// <summary>
        /// 删除api权限
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost("DeleteApiPermission")]
        public async Task<bool> DeleteApiPermissionAsync(long id)
        {
            return await _apiPermissionService.DeleteApiPermissionAsync(id);
        }
        /// <summary>
        /// 增加权限系统
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        [HttpPost("AddApiSystem")]
        public async Task<bool> AddApiSystemAsync(string name)
        {
            return await _apiPermissionService.AddSystemAsync(name);
        }
        /// <summary>
        /// 删除权限系统
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        [HttpPost("DeleteApiSystem")]
        public async Task<bool> DeleteApiSystemAsync(string name)
        {
            return await _apiPermissionService.DeleteSystemAsync(name);
        }
    }
}
