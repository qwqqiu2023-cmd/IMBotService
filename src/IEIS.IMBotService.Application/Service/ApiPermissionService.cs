using IEIS.IMBotService.Application.Contracts;
using IEIS.IMBotService.Application.Contracts.Dto;
using IEIS.IMBotService.Application.Contracts.ServiceInterface;
using IEIS.IMBotService.Application.Contracts.Vo;
using IEIS.IMBotService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Caching;
using Volo.Abp.Domain.Repositories;

namespace IEIS.IMBotService.Application.Service
{
    public class ApiPermissionService : ApplicationService, IApiPermissionService
    {
        private readonly IRepository<ApiPermission> _apiPermissionRepository;
        private readonly IRepository<RobotAgent> _robotAgentRepository;
        private readonly IRepository<Domain.Entities.System> _systemRepository;
        private readonly IDistributedCache<List<string>> _robotCache;
        private const string RobotApiPermissionCacheKey = "robot:apipermission_";
        public ApiPermissionService(IRepository<ApiPermission> apiPermissionRepository,
            IRepository<Domain.Entities.System> systemRepository,
            IRepository<RobotAgent> robotAgentRepository,
            IDistributedCache<List<string>> robotCache) 
        {
            _apiPermissionRepository = apiPermissionRepository;
            _robotAgentRepository = robotAgentRepository;
            _systemRepository = systemRepository;
            _robotCache = robotCache;
        }
        public async Task<List<SystemVo>> GetSystemAsync()
        {
            var models = await (await _systemRepository.GetQueryableAsync()).IgnoreQueryFilters().Select(x => new SystemVo()
            {
                Id = x.Id,
                Name = x.Name,
            }).ToListAsync();
            return models;
        }
        public async Task<List<BotBoundPermissionVo>> GetBotPermissionAsync(QueryBotPermissionDot input)
        {
            var queryable = (await _apiPermissionRepository.GetQueryableAsync()).IgnoreQueryFilters()
                .WhereIf(!string.IsNullOrWhiteSpace(input.Filter), x => x.Name.Contains(input.Filter))
                .WhereIf(input.SystemId != null && input.SystemId != 0, x => x.System.Id == input.SystemId);
            var permissions= await queryable.Where(x=>x.RobotAgents.Any(bot => bot.Id == input.BotId)).Select(x => new BotBoundPermissionVo()
            {
                ApiId = x.Id,
                ApiName = x.Name,
                Details = "查看相关API/事件",
                Description = x.Description,
                Url = x.Url
            }).ToListAsync();
            return permissions;
        }
        public async Task<AllSystemPermission> GetAllPermissionAsync(QueryAllPermissionDot input)
        {
            var allSystem = await _systemRepository.GetListAsync();
            var queryable = (await _apiPermissionRepository.GetQueryableAsync()).IgnoreQueryFilters();
            if (input.Type == ActivatePermissionType.Name)
            {
                queryable = queryable.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), x => x.Name.Contains(input.Filter));
            }
            else if (input.Type == ActivatePermissionType.Url)
            {
                queryable = queryable.WhereIf(!string.IsNullOrWhiteSpace(input.Filter), x => x.Url.Contains(input.Filter));
            }
            var models = await queryable.Select(x => new BotPermissionVo()
            {
                SystemId = x.System.Id,
                ApiId = x.Id,
                ApiName = x.Name,
                Description = x.Description,
                Url = x.Url,
                IsChecked = x.RobotAgents.Any(bot => bot.Id == input.BotId)
            }).ToListAsync();
            return new AllSystemPermission()
            {
                Systems = allSystem.Select(x => (x.Id, x.Name)).ToList(),
                Permissions = models
            };
        }
        public async Task<bool> AssignBotPermissionsAsync(AssignPermissionDto input)
        {
            var bot = await (await _robotAgentRepository.GetQueryableAsync()).Include(r => r.ApiPermissions).FirstOrDefaultAsync(r => r.Id == input.BotId);
            if (bot == null)
            {
                throw new UserFriendlyException("未找到该机器人应用");
            }
            List<ApiPermission> newPermissions = new List<ApiPermission>();
            if (input.SelectedApiIds != null && input.SelectedApiIds.Any())
            {
                newPermissions = await (await _apiPermissionRepository.GetQueryableAsync()).IgnoreQueryFilters()
                    .Where(a => input.SelectedApiIds.Contains(a.Id))
                    .ToListAsync();
            }
            bot.ApiPermissions = newPermissions;
            await _robotAgentRepository.UpdateAsync(bot);
            await _robotCache.RemoveAsync(RobotApiPermissionCacheKey + bot.Id);
            return true;
        }
        public async Task<bool> CloseApiPermissionsAsync(CloseApiPermissionDto input)
        {
            var bot = await (await _robotAgentRepository.GetQueryableAsync()).Include(r => r.ApiPermissions).FirstOrDefaultAsync(r => r.Id == input.BotId);
            if (bot == null)
            {
                throw new UserFriendlyException("未找到该机器人应用");
            }
            bot.ApiPermissions.RemoveAll(x => x.Id == input.ApiId);
            await _robotAgentRepository.UpdateAsync(bot);
            await _robotCache.RemoveAsync(RobotApiPermissionCacheKey + bot.Id);
            return true;
        }

        public async Task<bool> AddSystemAsync(string name)
        {
            var model = await (await _systemRepository.GetQueryableAsync()).IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Name == name);
            if (model == null)
            {
                await _systemRepository.InsertAsync(new Domain.Entities.System()
                {
                    Name = name,
                });
            }
            return true;
        }

        public async Task<bool> DeleteSystemAsync(string name)
        {
            await _systemRepository.DeleteDirectAsync(x => x.Name == name);
            return true;
        }
        public async Task<List<ApiPermissionVo>> GetApiPermissionAsync()
        {
            var models = await (await _apiPermissionRepository.GetQueryableAsync()).Include(x => x.System).IgnoreQueryFilters().Select(x => new ApiPermissionVo()
            {
                Name = x.Name,
                SystemName = x.System.Name,
                Id = x.Id,
                Description = x.Description,
                Url = x.Url,
            }).ToListAsync();
            return models;
        }
        public async Task<bool> AddApiPermissionAsync(AddApiPermissionDto input)
        {
            var systemModel = await (await _systemRepository.GetQueryableAsync()).IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Name == input.SystemName);
            if (systemModel == null)
            {
                throw new UserFriendlyException("不存在该系统");
            }
            var model = await (await _apiPermissionRepository.GetQueryableAsync()).IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Name == input.Name);
            if (model != null)
            {
                model.System = systemModel;
                model.Name = input.Name;
                model.Description = input.Description;
                model.Url = input.Url;
                model.LastModificationTime = DateTime.Now;
                model.LastModifierId = this.CurrentUser.Id;
                await _apiPermissionRepository.UpdateAsync(model);
                return true;
            }
            await _apiPermissionRepository.InsertAsync(new ApiPermission()
            {
                System = systemModel,
                Name = input.Name,
                Url = input.Url,
                Description = input.Description,
                Creator = this.CurrentUser.GivenName,
                CreationTime = DateTime.Now,
                CreatorId = this.CurrentUser.Id
            });
            return true;
        }

        public async Task<bool> UpdateApiPermissionAsync(UpdateApiPermissionDto input)
        {
            var model = await (await _apiPermissionRepository.GetQueryableAsync()).IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == input.Id);
            if (model != null)
            {
                model.Name = input.Name;
                model.Url = input.Url;
                model.Description = input.Description;
                await _apiPermissionRepository.UpdateAsync(model);
            }
            return true;
        }

        public async Task<bool> DeleteApiPermissionAsync(long id)
        {
            await _apiPermissionRepository.DeleteDirectAsync(x => x.Id == id);
            return true;
        }
    }
}
