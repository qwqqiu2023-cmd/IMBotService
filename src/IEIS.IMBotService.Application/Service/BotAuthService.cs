using IEIS.IMBotService.Application.Contracts;
using IEIS.IMBotService.Application.Contracts.Dto;
using IEIS.IMBotService.Application.Contracts.Input;
using IEIS.IMBotService.Application.Contracts.ServiceInterface;
using IEIS.IMBotService.Application.Contracts.Vo;
using IEIS.IMBotService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security;
using System.Security.Claims;
using System.Text;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Caching;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Security.Claims;

namespace IEIS.IMBotService.Application.Service;

public class BotAuthService : ApplicationService, IBotAuthService
{
    private readonly IRepository<RobotAgent> _robotAgentRepository;
    private readonly IConfiguration _configuration;
    private readonly IDistributedCache<List<string>> _robotCache;
    private const string RobotApiPermissionCacheKey = "robot:apipermission_";
    public BotAuthService(IRepository<RobotAgent> robotAgentRepository, 
        IConfiguration configuration,
        IDistributedCache<List<string>> robotCache)
    {
        _robotAgentRepository = robotAgentRepository;
        _configuration = configuration;
        _robotCache = robotCache;
    }
    public async Task<BotAccessTokenResponse> BotAccessTokenAsync(BotAccessTokenRequest request)
    {
        var ra = await (await _robotAgentRepository.GetQueryableAsync()).IgnoreQueryFilters().Include(x => x.ApiPermissions)
            .FirstOrDefaultAsync(x => x.AppId == request.AppId && x.AppSecret == request.AppSecret && x.IsEnabled && !x.IsDeleted);
        if (ra == null)
        {
            throw new UserFriendlyException("身份认证错误");
        }
        string issuer = _configuration["Jwt:Issuer"]!;
        string audience = _configuration["Jwt:Audience"]!;
        string secret = _configuration["Jwt:SecurityKey"]!;
        var expireAtUtc = DateTime.UtcNow.AddHours(2);
        var claims = new List<Claim>
        {
            new("token_type", "bot"),
            new("bot_app_id", ra.AppId),
            new(AbpClaimTypes.UserId,ra.Id.ToString()),
            new(AbpClaimTypes.Subject,ra.Id.ToString()),
            new(AbpClaimTypes.UserName,ra.AppId),
            new(AbpClaimTypes.GivenName,ra.Name),
            new(AbpClaimTypes.TenantId, ra.TenantId.GetValueOrDefault().ToString()),
            new("qlz_enterprise_id",ra.TenantId.GetValueOrDefault().ToString()),
        };
        if (ra.ApiPermissions != null && ra.ApiPermissions.Any())
        {
            foreach (var permission in ra.ApiPermissions)
            {
                claims.Add(new Claim("scope", permission.Url));
            }
        }

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var jwt = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: expireAtUtc,
            signingCredentials: creds);

        string accessToken = new JwtSecurityTokenHandler().WriteToken(jwt);
        return new BotAccessTokenResponse()
        {
            AccessToken = accessToken,
            ExpiresIn = (long)(expireAtUtc - DateTime.UtcNow).TotalSeconds
        };
    }

    public async Task<bool> CheckApiPermissionAsync(CheckApiPermissionDto input)
    {
        long botId = this.CurrentUser.Id.GetValueOrDefault();
        var urlsData = await _robotCache.GetAsync(RobotApiPermissionCacheKey + botId);
        if (urlsData == null)
        {
            var ra = await (await _robotAgentRepository.GetQueryableAsync()).IgnoreQueryFilters().Include(x => x.ApiPermissions)
                .FirstOrDefaultAsync(x => x.Id == botId && x.IsEnabled && !x.IsDeleted);
            if (ra.ApiPermissions == null || ra.ApiPermissions.Count() == 0)
            {
                return false;
            }
            urlsData = ra.ApiPermissions.Select(x => x.Url).ToList();
            if (urlsData.Any())
            {
                await _robotCache.SetAsync(RobotApiPermissionCacheKey + botId, urlsData);
            }
        }
        if (urlsData.Contains(input.Path))
        {
            //有权限
            return true;
        }
        return false;
    }
}
