using IEIS.IdGenerator;
using IEIS.IMBotService.Application.Contracts;
using IEIS.IMBotService.Application.Contracts.Dto;
using IEIS.IMBotService.Application.Contracts.Input;
using IEIS.IMBotService.Application.Contracts.ServiceInterface;
using IEIS.IMBotService.Application.Contracts.Vo;
using IEIS.IMBotService.Application.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Caching;

namespace IEIS.IMBotService.HttpApi.Controllers
{
    /// <summary>
    /// 机器人应用
    /// </summary>
    [Route("api/im-bot/[controller]")]
    [Authorize]
    public class RobotAgentController: AbpController
    {
        private readonly IRobotAgentService _robotAgentService;
        private readonly IDistributedCache<List<RobotAgentModel>> _robotAgentCache;
        /// <summary>
        /// 
        /// </summary>
        public RobotAgentController(IRobotAgentService robotAgentService,
            IDistributedCache<List<RobotAgentModel>> robotAgentCache) 
        {
            _robotAgentService = robotAgentService;
            _robotAgentCache = robotAgentCache;
        }
        /// <summary>
        /// 创建应用
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost("CreateBot")]
        public async Task<bool> CreateBotAsync([FromBody] CreateBotInput input)
        {
            return await _robotAgentService.CreateBotAsync(input);
        }
        /// <summary>
        /// 查询所有应用
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost("QueryRobotAgent")]
        public async Task<List<SimpleRobotAgentVo>> QueryRobotAgentAsync([FromBody] FilterInput input)
        {
            return await _robotAgentService.QueryRobotAgentAsync(input?.Filter);
        }
        /// <summary>
        /// 查询单个应用详情
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost("GetRobotAgent")]
        public async Task<DetailRobotAgentVo> GetRobotAgentAsync(long id)
        {
            return await _robotAgentService.GetRobotAgentAsync(id);
        }
        /// <summary>
        /// 删除应用
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost("DeleteBot")]
        public async Task<bool> DeleteBotAsync(long id)
        {
            return await _robotAgentService.DeleteBotAsync(id);
        }
        /// <summary>
        /// 修改图标
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost("UpdateBotIcon")]
        public async Task<bool> UpdateBotIconAsync([FromBody] EditBotIconInput input)
        {
            return await _robotAgentService.UpdateBotIconAsync(input);
        }
        /// <summary>
        /// 修改名字、描述
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost("UpdateRobot")]
        public async Task<bool> UpdateRobotAsync([FromBody] EditBotDto input)
        {
            return await _robotAgentService.UpdateRobotAsync(input);
        }
        /// <summary>
        /// 启用/停用
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost("SetEnabled")]
        public async Task<bool> SetEnabledAsync([FromBody] BotSetEnableInput input)
        {
            return await _robotAgentService.SetEnabledAsync(input.Id,input.IsEnabled);
        }
        /// <summary>
        /// 获取用户的机器人菜单
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost("GetUserRobotAgent")]
        public async Task<List<UserRobotAgentVo>> GetUserRobotAgentAsync([FromBody] FilterInput input)
        {
            return await _robotAgentService.GetUserRobotAgentAsync(input.Type,input.Filter);
        }
        /// <summary>
        /// 删除缓存
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost("RemoveRobotAgentCache")]
        public async Task<bool> RemoveRobotAgentCacheAsync([FromBody] FilterInput input)
        {
            await _robotAgentCache.RemoveAsync("robot:enterprises_"+this.CurrentTenant.Id.GetValueOrDefault());
            return true;
        }
    }
}
