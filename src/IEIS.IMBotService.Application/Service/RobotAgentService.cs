using IEIS.IMBotService.Application.Contracts;
using IEIS.IMBotService.Application.Contracts.Dto;
using IEIS.IMBotService.Application.Contracts.Input;
using IEIS.IMBotService.Application.Contracts.ServiceInterface;
using IEIS.IMBotService.Application.Contracts.Vo;
using IEIS.IMBotService.Application.Model;
using IEIS.IMBotService.Domain.Entities;
using IEIS.IMBotService.Domain.Shared;
using IEIS.IMServer.Domain.Shared.Enum;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;
using Qlz.IMWS.PackageModel;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Caching;
using Volo.Abp.Domain.Repositories;

namespace IEIS.IMBotService.Application.Service
{
    public class RobotAgentService : ApplicationService, IRobotAgentService
    {
        private readonly IRepository<RobotAgent> _robotAgentRepository;
        private readonly IRepository<ExternalApplication> _externalApplicationRepository;
        private readonly IRepository<RobotRoles> _robotRolesRepository;
        private readonly IRepository<RobotUsers> _robotUsersRepository;
        private readonly IRepository<PcConversation> _pcConversationsRepository;
        private readonly IPushMessageService _pushMessageService;
        private readonly IDistributedCache<List<RobotAgentModel>> _robotAgentCache;
        private readonly IDistributedCache<List<long>> _robotIdsCache;
        private readonly IDistributedCache<List<long>> _userRobotIdsCache;
        private const string EnterprisesRobotCacheKey = "robot:enterprises_";
        private const string RobotRoleCacheKey = "robot:role_";
        private const string RobotUserCacheKey = "robot:user_";
        public RobotAgentService(IRepository<RobotAgent> robotAgentRepository,
            IRepository<RobotRoles> robotRolesRepository,
            IRepository<RobotUsers> robotUsersRepository,
            IRepository<ExternalApplication> externalApplicationRepository,
            IRepository<PcConversation> pcConversationsRepository,
            IPushMessageService pushMessageService,
            IDistributedCache<List<RobotAgentModel>> robotAgentCache,
            IDistributedCache<List<long>> robotIdsCache,
            IDistributedCache<List<long>> userRobotIdsCache)
        {
            _robotAgentRepository = robotAgentRepository;
            _robotRolesRepository = robotRolesRepository;
            _robotUsersRepository = robotUsersRepository;
            _externalApplicationRepository = externalApplicationRepository;
            _pcConversationsRepository = pcConversationsRepository;
            _pushMessageService = pushMessageService;
            _robotAgentCache = robotAgentCache;
            _robotIdsCache = robotIdsCache;
            _userRobotIdsCache = userRobotIdsCache;
        }
        public async Task<bool> CreateBotAsync(CreateBotInput input)
        {
            if (input.IconType == BotIconType.BuiltIn)
            {
                if (string.IsNullOrEmpty(input.IconColor) || string.IsNullOrEmpty(input.IconName))
                {
                    throw new UserFriendlyException("背景色或图标不能为空");
                }
            }
            else if (input.IconType == BotIconType.Custom)
            {
                if (input.IconFileId == null)
                {
                    throw new UserFriendlyException("自定义图标不可为空");
                }
            }
            var model = await _robotAgentRepository.FirstOrDefaultAsync(x => x.Name == input.Name);
            if (model != null)
            {
                throw new UserFriendlyException("名字不能有相同");
            }
            model = new RobotAgent()
            {
                Name = input.Name,
                IconName = input.IconName,
                Description = input.Description,
                JobDescription = input.JobDescription,
                IconColor = input.IconColor,
                IconFileId = input.IconFileId,
                IconType = input.IconType,
                AppId = GenerateAppId(),
                AppSecret = GenerateAppSecret(),
                IsEnabled = true
            };
            await _robotAgentRepository.InsertAsync(model);
            await _robotAgentCache.RemoveAsync(EnterprisesRobotCacheKey+this.CurrentTenant.Id.GetValueOrDefault());
            return true;
        }

        public async Task<bool> DeleteBotAsync(long id)
        {
            await _robotAgentRepository.DeleteAsync(x => x.Id == id);
            await _robotAgentCache.RemoveAsync(EnterprisesRobotCacheKey + this.CurrentTenant.Id.GetValueOrDefault());
            var content = new
            {
                Command = "updateBot",
            };
            PackageMessage pm = new PackageMessage
            {
                Content = JsonConvert.SerializeObject(content),
                ConversationType = ConversationType.ROBOT.GetHashCode(),
                Direction = EDirection.Send,
                TargetId = id.ToString(),
                TargetEnterpriseId = this.CurrentTenant.Id.GetValueOrDefault()
            };
            var senderUser = new UserDto { EnterpriseId = this.CurrentUser.TenantId.GetValueOrDefault(), Name = this.CurrentUser.GivenName, UserName = this.CurrentUser.UserName, UserId = this.CurrentUser.UserId.GetValueOrDefault(), SdkVer = "" };
            await _pushMessageService.PushAllBotMessageAsync(pm, senderUser, this.CurrentUser.TenantId.GetValueOrDefault());
            return true;
        }

        public async Task<DetailRobotAgentVo> GetRobotAgentAsync(long id)
        {
            return await (await _robotAgentRepository.GetQueryableAsync()).Where(x => x.Id == id).Select(x => new DetailRobotAgentVo
            {
                Id = x.Id,
                AppSecret = x.AppSecret,
                AppId = x.AppId,
                Description = x.Description,
                JobDescription = x.JobDescription,
                IconColor = x.IconColor,
                IconFileId = x.IconFileId,
                IconName = x.IconName,
                IconType = x.IconType,
                IsEnabled = x.IsEnabled,
                LastModificationTime = x.LastModificationTime ?? x.CreationTime,
                Name = x.Name,
            }).FirstOrDefaultAsync();
        }

        public async Task<List<SimpleRobotAgentVo>> QueryRobotAgentAsync(string filter)
        {
            var simpleRobotAgents = await (await _robotAgentRepository.GetQueryableAsync()).WhereIf(!string.IsNullOrWhiteSpace(filter), x => x.Name.Contains(filter) || x.Description.Contains(filter)).Select(x => new SimpleRobotAgentVo
            {
                Id = x.Id,
                IconColor = x.IconColor,
                IconFileId = x.IconFileId,
                IconName = x.IconName,
                IconType = x.IconType,
                IsEnabled = x.IsEnabled,
                LastModificationTime = x.LastModificationTime ?? x.CreationTime,
                Name = x.Name
            }).ToListAsync();
            return simpleRobotAgents;
        }

        public async Task<bool> SetEnabledAsync(long id, bool isEnabled)
        {
            var model = await _robotAgentRepository.GetAsync(x => x.Id == id);
            if (model != null)
            {
                model.IsEnabled = isEnabled;
                await _robotAgentRepository.UpdateAsync(model);
                await _robotAgentCache.RemoveAsync(EnterprisesRobotCacheKey + this.CurrentTenant.Id.GetValueOrDefault());
                var content = new
                {
                    Command = "updateBot",
                };
                PackageMessage pm = new PackageMessage
                {
                    Content = JsonConvert.SerializeObject(content),
                    ConversationType = ConversationType.ROBOT.GetHashCode(),
                    Direction = EDirection.Send,
                    TargetId = model.Id.ToString(),
                    TargetEnterpriseId = this.CurrentTenant.Id.GetValueOrDefault()
                };
                var senderUser = new UserDto { EnterpriseId = this.CurrentUser.TenantId.GetValueOrDefault(), Name = this.CurrentUser.GivenName, UserName = this.CurrentUser.UserName, UserId = this.CurrentUser.UserId.GetValueOrDefault(), SdkVer = "" };
                await _pushMessageService.PushAllBotMessageAsync(pm, senderUser, this.CurrentUser.TenantId.GetValueOrDefault());
                return true;
            }
            return false;
        }

        public async Task<bool> UpdateBotIconAsync(EditBotIconInput input)
        {
            var model = await _robotAgentRepository.GetAsync(x => x.Id == input.Id);
            if (model != null)
            {
                model.IconType = input.IconType;
                model.IconColor = input.IconColor;
                model.IconFileId = input.IconFileId;
                model.IconName = input.IconName;
                await _robotAgentRepository.UpdateAsync(model);
                await _robotAgentCache.RemoveAsync(EnterprisesRobotCacheKey + this.CurrentTenant.Id.GetValueOrDefault());
                var models = await (await _pcConversationsRepository.GetQueryableAsync()).IgnoreQueryFilters().Where(x => x.TargetId == model.Id.ToString() && x.ConversationType == ConversationType.ROBOT.GetHashCode()).ToListAsync();
                if (!models.Any())
                {
                    return true;
                }
                List<string> toUserIds = models.Select(x => x.OwnerId.ToString()).Distinct().ToList();
                var content = new
                {
                    Command = "modifyBot",
                    Name = model.Name
                };
                PackageMessage pm = new PackageMessage
                {
                    Content = JsonConvert.SerializeObject(content),
                    ConversationType = ConversationType.ROBOT.GetHashCode(),
                    Direction = EDirection.Send,
                    TargetId = model.Id.ToString(),
                    TargetEnterpriseId = this.CurrentTenant.Id.GetValueOrDefault()
                };
                var senderUser = new UserDto { EnterpriseId = this.CurrentUser.TenantId.GetValueOrDefault(), Name = this.CurrentUser.GivenName, UserName = this.CurrentUser.UserName, UserId = this.CurrentUser.UserId.GetValueOrDefault(), SdkVer = "" };
                await _pushMessageService.PushModifyBotNameMessageAsync(pm, senderUser, toUserIds);
                return true;
            }
            return false;
        }
        public string GenerateAppId(string prefix = "bot")
        {
            Span<byte> bytes = stackalloc byte[8];
            RandomNumberGenerator.Fill(bytes);
            return $"{prefix}_{Convert.ToHexString(bytes).ToLowerInvariant()}";
        }
        public string GenerateAppSecret()
        {
            Span<byte> bytes = stackalloc byte[32];
            RandomNumberGenerator.Fill(bytes);
            return Base64UrlEncode(bytes);
        }
        private string Base64UrlEncode(ReadOnlySpan<byte> bytes)
        {
            return Convert.ToBase64String(bytes)
                .TrimEnd('=')
                .Replace('+', '-')
                .Replace('/', '_');
        }

        public async Task<List<UserRobotAgentVo>> GetUserRobotAgentAsync(RoleMenuType? type, string filter)
        {
            //先找出用户的角色对应的机器人权限
            List<long> robotIds = new List<long>();
            var roleIdsStr = this.CurrentUser.FindClaim("role_ids")?.Value;
            if (!string.IsNullOrWhiteSpace(roleIdsStr))
            {
                var roleIds = JsonConvert.DeserializeObject<List<long>>(roleIdsStr);
                foreach(var roleId in roleIds)
                {
                    var cachedData = await _robotIdsCache.GetAsync(RobotRoleCacheKey + roleId);
                    if (cachedData != null && cachedData.Any())
                    {
                        robotIds.AddRange(cachedData);
                    }
                    else
                    {
                        var robotRoleIds = await (await _robotRolesRepository.GetQueryableAsync()).Where(x => x.RoleId == roleId).Select(x => x.RobotId).ToListAsync();
                        if (robotRoleIds.Any())
                        {
                            await _robotIdsCache.SetAsync(RobotRoleCacheKey + roleId, robotRoleIds);
                            robotIds.AddRange(robotRoleIds);
                        }
                    }
                }
            }
            var userCachedData = await _userRobotIdsCache.GetAsync(RobotUserCacheKey + this.CurrentUser.Id);
            if(userCachedData != null && userCachedData.Any())
            {
                robotIds.AddRange(userCachedData);
            }
            else
            {
                var robotUserIds = await (await _robotUsersRepository.GetQueryableAsync()).Where(x => x.UserId == this.CurrentUser.Id).Select(x => x.RobotId).ToListAsync();
                if (robotUserIds.Any())
                {
                    await _userRobotIdsCache.SetAsync(RobotUserCacheKey + this.CurrentUser.Id, robotUserIds);
                    robotIds.AddRange(robotUserIds);
                }
            }
            robotIds = robotIds.Distinct().ToList();
            if (!robotIds.Any())
            {
                return new List<UserRobotAgentVo>();
            }
            if (type == RoleMenuType.Bot)
            {
                var userRobotAgent = await (await _robotAgentRepository.GetQueryableAsync()).Where(x => robotIds.Any(r => r == x.Id) && x.IsEnabled)
                    .WhereIf(!string.IsNullOrWhiteSpace(filter), x => x.Name.Contains(filter) || x.Description.Contains(filter))
                    .OrderBy(x => x.CreationTime)
                    .Select(x => new UserRobotAgentVo
                    {
                        Id = x.Id,
                        IconColor = x.IconColor,
                        IconFileId = x.IconFileId,
                        IconName = x.IconName,
                        IconType = x.IconType,
                        Name = x.Name,
                        Description = x.Description,
                        Type = RoleMenuType.Bot
                    }).ToListAsync();
                return userRobotAgent;
            }
            else if (type == RoleMenuType.Url)
            {
                var userRobotAgent = await (await _externalApplicationRepository.GetQueryableAsync()).Where(x => robotIds.Any(r => r == x.Id))
                    .WhereIf(!string.IsNullOrWhiteSpace(filter), x => x.Name.Contains(filter) || x.Introduction.Contains(filter))
                    .OrderBy(x => x.CreationTime)
                    .Select(x => new UserRobotAgentVo
                    {
                        Id = x.Id,
                        IconColor = x.IconColor,
                        IconFileId = x.IconFileId,
                        IconName = x.IconName,
                        IconType = x.IconType,
                        Name = x.Name,
                        Description = x.Introduction,
                        Type = RoleMenuType.Url,
                        Url = x.Url
                    }).ToListAsync();
                return userRobotAgent;
            }
            else
            {
                var userRobotAgent1 = await (await _robotAgentRepository.GetQueryableAsync()).Where(x => robotIds.Any(r => r == x.Id) && x.IsEnabled)
                    .WhereIf(!string.IsNullOrWhiteSpace(filter), x => x.Name.Contains(filter) || x.Description.Contains(filter))
                    .OrderBy(x => x.CreationTime)
                    .Select(x => new UserRobotAgentVo
                    {
                        Id = x.Id,
                        IconColor = x.IconColor,
                        IconFileId = x.IconFileId,
                        IconName = x.IconName,
                        IconType = x.IconType,
                        Name = x.Name,
                        Description = x.Description,
                        Type = RoleMenuType.Bot
                    }).ToListAsync();
                var userRobotAgent2 = await (await _externalApplicationRepository.GetQueryableAsync()).Where(x => robotIds.Any(r => r == x.Id))
                    .WhereIf(!string.IsNullOrWhiteSpace(filter), x => x.Name.Contains(filter) || x.Introduction.Contains(filter))
                    .OrderBy(x => x.CreationTime)
                    .Select(x => new UserRobotAgentVo
                    {
                        Id = x.Id,
                        IconColor = x.IconColor,
                        IconFileId = x.IconFileId,
                        IconName = x.IconName,
                        IconType = x.IconType,
                        Name = x.Name,
                        Description = x.Introduction,
                        Type = RoleMenuType.Url,
                        Url = x.Url,
                    }).ToListAsync();
                if (userRobotAgent2.Any())
                {
                    userRobotAgent1.AddRange(userRobotAgent2);
                }
                return userRobotAgent1;
            }
        }

        public async Task<bool> UpdateRobotAsync(EditBotDto input)
        {
            var model = await (await _robotAgentRepository.GetQueryableAsync()).FirstOrDefaultAsync(x => x.Id == input.Id);
            if (model != null)
            {
                bool isUpdateCov = false;
                if (model.Name != input.BotName)
                {
                    //修改名字，需要修改聊天列表
                    isUpdateCov = true;
                }
                model.Name = input.BotName;
                model.Description = input.Description;
                model.JobDescription = input.JobDescription;
                model.IconType = input.IconType;
                model.IconColor = input.IconColor;
                model.IconFileId = input.IconFileId;
                model.IconName = input.IconName;
                await _robotAgentRepository.UpdateAsync(model);
                await _robotAgentCache.RemoveAsync(EnterprisesRobotCacheKey + this.CurrentTenant.Id.GetValueOrDefault());
                var models = await (await _pcConversationsRepository.GetQueryableAsync()).IgnoreQueryFilters().Where(x => x.TargetId == model.Id.ToString() && x.ConversationType == ConversationType.ROBOT.GetHashCode()).ToListAsync();
                if (!models.Any())
                {
                    return true;
                }
                if (isUpdateCov)
                {
                    foreach (var item in models)
                    {
                        item.Title = input.BotName;
                    }
                    await _pcConversationsRepository.UpdateManyAsync(models);
                }
                List<string> toUserIds = models.Select(x => x.OwnerId.ToString()).Distinct().ToList();
                var content = new
                {
                    Command = "modifyBot",
                    Name = input.BotName
                };
                PackageMessage pm = new PackageMessage
                {
                    Content = JsonConvert.SerializeObject(content),
                    ConversationType = ConversationType.ROBOT.GetHashCode(),
                    Direction = EDirection.Send,
                    TargetId = model.Id.ToString(),
                    TargetEnterpriseId = this.CurrentTenant.Id.GetValueOrDefault()
                };
                var senderUser = new UserDto { EnterpriseId = this.CurrentUser.TenantId.GetValueOrDefault(), Name = this.CurrentUser.GivenName, UserName = this.CurrentUser.UserName, UserId = this.CurrentUser.UserId.GetValueOrDefault(), SdkVer = "" };
                await _pushMessageService.PushModifyBotNameMessageAsync(pm, senderUser, toUserIds);
                return true;
            }
            return false;
        }
    }
}
