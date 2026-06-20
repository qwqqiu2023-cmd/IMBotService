using IEIS.IMBotService.Application.Contracts.Input;
using IEIS.IMBotService.Application.Contracts.Model;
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
    /// 接收机器人消息
    /// </summary>
    [Route("api/im-bot/[controller]")]
    [Authorize(AuthenticationSchemes = "BotBearer")]
    public class AgentMessageController: AbpController
    {
        private readonly IAgentMessageService _agentMessageService;
        private readonly IRobotReplyMessageLogService _robotReplyMessageLogService;
        private readonly IStreamMessageLogService _streamMessageLogService;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="agentMessageService"></param>
        /// <param name="robotReplyMessageLogService"></param>
        /// <param name="streamMessageLogService"></param>
        public AgentMessageController(IAgentMessageService agentMessageService,
            IRobotReplyMessageLogService robotReplyMessageLogService,
            IStreamMessageLogService streamMessageLogService) 
        {
            _agentMessageService = agentMessageService;
            _robotReplyMessageLogService = robotReplyMessageLogService;
            _streamMessageLogService = streamMessageLogService;
        }
        /// <summary>
        /// 消息回调
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("ClientReply")]
        public async Task<ClientReplyResponse> ClientReplyAsync([FromBody] BotMessageRequest request)
        {
            await _robotReplyMessageLogService.InsertMessageLogAsync(request);
            return await _agentMessageService.ClientReplyAsync(request);
        }
        /// <summary>
        /// 流式回调
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost("StreamReply")]
        public async Task<bool> StreamReplyAsync([FromBody] StreamMessageRequest request)
        {
            return await _streamMessageLogService.InsertMessageLogAsync(request);
        }
    }
}
