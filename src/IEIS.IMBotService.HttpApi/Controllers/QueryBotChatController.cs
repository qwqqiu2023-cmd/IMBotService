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
    /// OA查询消息
    /// </summary>
    [Route("api/im-bot/[controller]")]
    [Authorize]
    public class QueryBotChatController: AbpController
    {
        /// <summary>
        /// 
        /// </summary>
        public readonly IBotChatService _botChatService;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="botChatService"></param>
        public QueryBotChatController(IBotChatService botChatService)
        {
            _botChatService = botChatService;
        }
        /// <summary>
        /// 获取机器人应用的聊天记录
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost("QueryBotChatMessageAsync")]
        public async Task<List<BotChatMessageVo>> QueryBotChatMessageAsync([FromBody] QueryBotChatDot input)
        {
            return await _botChatService.GetBotChatMessageAsync(input.BotId, input.StartTimeStamp);
        }
    }
}
