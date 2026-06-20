using IEIS.IMBotService.Application.Contracts.Dto;
using IEIS.IMBotService.Application.Contracts.Vo;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Services;

namespace IEIS.IMBotService.Application.Contracts.ServiceInterface
{
    public interface IApiPermissionService: IApplicationService
    {
        Task<List<SystemVo>> GetSystemAsync();
        Task<List<BotBoundPermissionVo>> GetBotPermissionAsync(QueryBotPermissionDot input);
        Task<AllSystemPermission> GetAllPermissionAsync(QueryAllPermissionDot input);
        Task<bool> AssignBotPermissionsAsync(AssignPermissionDto input);
        Task<bool> CloseApiPermissionsAsync(CloseApiPermissionDto input);
        Task<List<ApiPermissionVo>> GetApiPermissionAsync();
        Task<bool> AddApiPermissionAsync(AddApiPermissionDto input);
        Task<bool> UpdateApiPermissionAsync(UpdateApiPermissionDto input);
        Task<bool> DeleteApiPermissionAsync(long id);
        Task<bool> AddSystemAsync(string name);
        Task<bool> DeleteSystemAsync(string name);
    }
}
