using IEIS.IMBotService.Application.Contracts.Dto;
using IEIS.IMBotService.Application.Contracts.ServiceInterface;
using IEIS.IMBotService.Application.Contracts.Vo;
using IEIS.IMBotService.Domain.Entities;
using IEIS.IMBotService.Domain.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using StackExchange.Redis;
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
    public class RobotUsersService : ApplicationService, IRobotUsersService
    {
        private readonly IRepository<RobotAgent> _robotAgentRepository;
        private readonly IRepository<ExternalApplication> _externalApplicationRepository;
        private readonly IRepository<RobotUsers> _robotUsersRepository;
        private readonly IDistributedCache<List<long>> _userRobotIdsCache;
        private const string RobotUserCacheKey = "robot:user_";
        public RobotUsersService(IRepository<RobotAgent> robotAgentRepository,
            IRepository<ExternalApplication> externalApplicationRepository,
            IRepository<RobotUsers> robotUsersRepository,
            IDistributedCache<List<long>> userRobotIdsCache)
        {
            _robotAgentRepository = robotAgentRepository;
            _externalApplicationRepository = externalApplicationRepository;
            _robotUsersRepository = robotUsersRepository;
            _userRobotIdsCache = userRobotIdsCache;
        }
        public async Task<PagedResultDto<RobotRoleVo>> GetRobotUsersAsync(long userId)
        {
            var robotQueryable = await _robotAgentRepository.GetQueryableAsync();
            var roleQueryable = await _robotUsersRepository.GetQueryableAsync();
            var query = from r in robotQueryable
                        select new RobotRoleVo
                        {
                            Type = RoleMenuType.Bot,
                            Id = r.Id,
                            Name = r.Name,
                            IsCheck = roleQueryable.Any(x => x.UserId == userId && x.RobotId == r.Id)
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
                             IsCheck = roleQueryable.Any(r => r.UserId == userId && r.RobotId == e.Id)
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

        public async Task<bool> SetRobotUsersAsync(SetUserRobotPermissionsDto userRobot)
        {
            using (DataFilter.Disable<ISoftDelete>())
            {
                await _robotUsersRepository.DeleteDirectAsync(x => x.UserId == userRobot.UserId);
            }
            if (userRobot.RobotIds != null && userRobot.RobotIds.Any())
            {
                //
                List<RobotUsers> newRobotUsers = new List<RobotUsers>();
                foreach (var item in userRobot.RobotIds)
                {
                    newRobotUsers.Add(new RobotUsers()
                    {
                        RobotId = item,
                        UserId = userRobot.UserId
                    });
                }
                if (newRobotUsers.Any())
                {
                    await _robotUsersRepository.InsertManyAsync(newRobotUsers);
                }
            }
            await _userRobotIdsCache.RemoveAsync(RobotUserCacheKey + userRobot.UserId);
            return true;
        }
    }
}
