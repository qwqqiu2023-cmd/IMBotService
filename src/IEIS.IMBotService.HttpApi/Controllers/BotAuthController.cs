using IEIS.IMBotService.Application.Contracts;
using IEIS.IMBotService.Application.Contracts.Dto;
using IEIS.IMBotService.Application.Contracts.Input;
using IEIS.IMBotService.Application.Contracts.ServiceInterface;
using IEIS.IMBotService.Application.Contracts.Vo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.AspNetCore.Mvc;

namespace IEIS.IMBotService.HttpApi.Controllers;
/// <summary>
/// 机器人鉴权
/// </summary>
[Route("api/im-bot/[controller]")]
[Authorize(AuthenticationSchemes = "BotBearer")]
public class BotAuthController: AbpController
{
    private readonly IBotAuthService _botAuthService;
    private readonly ICheckPermissionLogService _checkPermissionLogService;
    /// <summary>
    /// 
    /// </summary>
    public BotAuthController(IBotAuthService botAuthService, ICheckPermissionLogService checkPermissionLogService)
    {
        _botAuthService = botAuthService;
        _checkPermissionLogService = checkPermissionLogService;
    }
    /// <summary>
    /// 智能体应用认证
    /// </summary>
    /// <param name="input"></param>
    /// <returns></returns>
    [HttpPost("BotAccessToken")]
    [AllowAnonymous]
    public async Task<BotAccessTokenResponse> BotAccessTokenAsync([FromBody] BotAccessTokenRequest input)
    {
        return await _botAuthService.BotAccessTokenAsync(input);
    }
    /// <summary>
    /// 接口权限校验
    /// </summary>
    /// <returns></returns>
    [HttpPost("CheckApiPermission")]
    public async Task<bool> CheckApiPermissionAsync([FromBody] CheckApiPermissionDto input)
    {
        await _checkPermissionLogService.InserCheckPermissionLogAsync(input);
        return await _botAuthService.CheckApiPermissionAsync(input);
    }
}
