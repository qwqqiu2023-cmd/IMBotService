using IEIS.IMBotService.Application.Contracts.Dto;
using IEIS.IMBotService.Application.Contracts.ServiceInterface;
using IEIS.IMBotService.Application.Contracts.Vo;
using IEIS.IMBotService.Domain.Entities;
using IEIS.IMBotService.Domain.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Caching;
using Volo.Abp.Domain.Repositories;

namespace IEIS.IMBotService.Application.Service
{
    public class RobotRoleService : ApplicationService, IRobotRoleService
    {
        private readonly IRepository<RobotAgent> _robotAgentRepository;
        private readonly IRepository<ExternalApplication> _externalApplicationRepository;
        private readonly IRepository<RobotRoles> _robotRolesRepository;
        private readonly IDistributedCache<List<long>> _robotIdsCache;
        private const string RobotRoleCacheKey = "robot:role_";
        public RobotRoleService(IRepository<RobotAgent> robotAgentRepository,
            IRepository<ExternalApplication> externalApplicationRepository,
            IRepository<RobotRoles> robotRolesRepository,
            IDistributedCache<List<long>> robotIdsCache) 
        {
            _robotAgentRepository = robotAgentRepository;
            _externalApplicationRepository = externalApplicationRepository;
            _robotRolesRepository = robotRolesRepository;
            _robotIdsCache = robotIdsCache;
        }
        public async Task<PagedResultDto<RobotRoleVo>> GetRobotRoleAsync(long? roleId)
        {
            var robotQueryable = await _robotAgentRepository.GetQueryableAsync();
            var roleQueryable = await _robotRolesRepository.GetQueryableAsync();
            var query = from r in robotQueryable
                        select new RobotRoleVo
                        {
                            Type = RoleMenuType.Bot,
                            Id = r.Id,
                            Name = r.Name,
                            IsCheck = roleId.HasValue && roleQueryable.Any(x => x.RoleId == roleId.Value && x.RobotId == r.Id)
                        };
            var items = await query.ToListAsync();
            var count = await query.CountAsync();
            var externalQueryable = await _externalApplicationRepository.GetQueryableAsync();
            var equery = from e in externalQueryable
                        select new RobotRoleVo
                        {
                            Type = RoleMenuType.Url,
                            Id = e.Id,
                            Name = e.Name,
                            IsCheck = roleId.HasValue && roleQueryable.Any(r => r.RoleId == roleId.Value && r.RobotId == e.Id)
                        };
            var eitems = await equery.ToListAsync();
            var ecount = await equery.CountAsync();
            if (eitems.Any())
            {
                items.AddRange(eitems);
            }
            count = count + ecount;
            return new PagedResultDto<RobotRoleVo>() { Items = items, TotalCount = count };
        }

        public async Task<bool> SetRobotRoleAsync(SetRoleRobotPermissionsDto roleRobot)
        {
            using (DataFilter.Disable<ISoftDelete>())
            {
                await _robotRolesRepository.DeleteDirectAsync(x => x.RoleId == roleRobot.RoleId);
            }
            if (roleRobot.RobotIds != null && roleRobot.RobotIds.Any())
            {
                //
                List<RobotRoles> newRobotRoles = new List<RobotRoles>();
                foreach (var item in roleRobot.RobotIds)
                {
                    newRobotRoles.Add(new RobotRoles()
                    {
                        RobotId = item,
                        RoleId = roleRobot.RoleId
                    });
                }
                if (newRobotRoles.Any())
                {
                    await _robotRolesRepository.InsertManyAsync(newRobotRoles);
                }
            }
            await _robotIdsCache.RemoveAsync(RobotRoleCacheKey + roleRobot.RoleId);
            return true;
        }
    }
}
