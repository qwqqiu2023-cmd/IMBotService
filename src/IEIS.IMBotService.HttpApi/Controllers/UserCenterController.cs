using IEIS.IMBotService.Application.Contracts.Dto;
using IEIS.IMBotService.Application.Contracts.Vo;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.AspNetCore.Mvc;

namespace IEIS.IMBotService.HttpApi.Controllers;

/// <summary>
/// 用户中心测试控制器
/// </summary>
[Route("api/im-bot/[controller]")]
[Authorize]
public class UserCenterController: AbpController
{
    /// <summary>
    /// 获取用户
    /// </summary>
    /// <returns></returns>
    [HttpPost("UserList")]
    public async Task<UserVo> GetUserListAsync(int PageIndex, int PageSize, [FromBody] UserTestDto input)
    {
        var dsds=this.CurrentUser.UserId;
        return await Task.FromResult<UserVo>(new UserVo()
        {
            UserId = 111,
            Sex = "男",
            Email = this.CurrentUser.Email,
            GivenName = string.IsNullOrWhiteSpace(input.Keyword) ?this.CurrentUser.GivenName:input.Keyword,
            JobNo = "5173",
            Name = string.IsNullOrWhiteSpace(input.Keyword) ? this.CurrentUser.Name : input.Keyword,
            PhoneNumber = this.CurrentUser.PhoneNumber,
            UserName = this.CurrentUser.UserName
        });
    }
}
/// <summary>
/// 
/// </summary>
public class UserTestDto
{
    /// <summary>
    /// 
    /// </summary>
    public string Keyword {  get; set; }
}
