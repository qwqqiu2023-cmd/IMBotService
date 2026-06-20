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
    /// OA发送消息
    /// </summary>
    [Route("api/im-bot/[controller]")]
    [Authorize]
    public class MessageExchangeController: AbpController
    {
        private readonly IMessageExchangeService _messageExchangeService;
        /// <summary>
        /// 
        /// </summary>
        /// <param name="messageExchangeService"></param>
        public MessageExchangeController(IMessageExchangeService messageExchangeService) 
        {
            _messageExchangeService = messageExchangeService;
        }
        /// <summary>
        /// 给机器人发送消息
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost("SendBotChatMessage")]
        public async Task<MessageAckVo> SendBotChatMessageAsync([FromBody] SendToBotDto input)
        {
            // 1. 获取 Authorization 头的值
            var authHeader = HttpContext.Request.Headers["Authorization"].FirstOrDefault();

            string token = null;

            // 2. 检查并提取 Bearer 后面的真实 Token 字符串
            if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer "))
            {
                token = authHeader.Substring("Bearer ".Length).Trim();
            }
            return await _messageExchangeService.SendBotChatMessageAsync(input, token);
        }
        /// <summary>
        /// 在群内给机器人发消息
        /// 群消息发送成功之后再调用此接口发送到机器人
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost("SendBotGroupChatMessage")]
        public async Task<MessageAckVo> SendBotGroupChatMessageAsync([FromBody] SendGroupMessageToBotsDto input)
        {
            // 1. 获取 Authorization 头的值
            var authHeader = HttpContext.Request.Headers["Authorization"].FirstOrDefault();

            string token = null;

            // 2. 检查并提取 Bearer 后面的真实 Token 字符串
            if (!string.IsNullOrEmpty(authHeader) && authHeader.StartsWith("Bearer "))
            {
                token = authHeader.Substring("Bearer ".Length).Trim();
            }
            return await _messageExchangeService.SendBotGroupChatMessageAsync(input, token);
        }
        /// <summary>
        /// 清空机器人的聊天列表
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost("ClearConversationUnread")]
        public async Task<bool> ClearConversationUnreadCountAsync([FromBody] ClearConversationUnreadDto input)
        {
            return await _messageExchangeService.ClearConversationUnreadCountAsync(input);
        }
        /// <summary>
        /// 清空机器人的数据
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost("ClearBotRecord")]
        public async Task<bool> ClearBotRecordAsync([FromBody] ClearBotDataDto input)
        {
            return await _messageExchangeService.ClearBotRecordAsync(input);
        }
    }
}
