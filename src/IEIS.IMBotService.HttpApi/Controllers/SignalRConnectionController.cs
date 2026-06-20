using IEIS.IMBotService.Application.Contracts;
using IEIS.IMBotService.Application.Contracts.Model;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.AspNetCore.Mvc;

namespace IEIS.IMBotService.HttpApi.Controllers
{
    /// <summary>
    /// 查看机器人长连接状态
    /// </summary>
    [Route("api/im-bot/[controller]")]
    public class SignalRConnectionController: AbpController
    {
        private readonly IConnectionTracker _connectionTracker;
        /// <summary>
        /// 
        /// </summary>
        public SignalRConnectionController(IConnectionTracker connectionTracker)
        {
            _connectionTracker = connectionTracker;
        }
        /// <summary>
        /// 获取所有机器人长连接
        /// </summary>
        /// <returns></returns>
        [HttpGet("GetAllConnection")]
        public async Task<List<SignalRConnectionInfo>> GetAllConnectionAsync()
        {
            return await Task.FromResult(_connectionTracker.GetAll().ToList());
        }
    }
}
