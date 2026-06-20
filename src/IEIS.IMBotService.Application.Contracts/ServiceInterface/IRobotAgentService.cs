using IEIS.IMBotService.Application.Contracts.Dto;
using IEIS.IMBotService.Application.Contracts.Input;
using IEIS.IMBotService.Application.Contracts.Vo;
using IEIS.IMBotService.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Services;

namespace IEIS.IMBotService.Application.Contracts.ServiceInterface
{
    public interface IRobotAgentService: IApplicationService
    {
        Task<bool> CreateBotAsync(CreateBotInput input);
        Task<bool> DeleteBotAsync(long id);
        Task<bool> SetEnabledAsync(long id,bool isEnabled);
        Task<bool> UpdateBotIconAsync(EditBotIconInput input);
        Task<bool> UpdateRobotAsync(EditBotDto input);
        Task<List<SimpleRobotAgentVo>> QueryRobotAgentAsync(string filter);
        Task<DetailRobotAgentVo> GetRobotAgentAsync(long id);
        Task<List<UserRobotAgentVo>> GetUserRobotAgentAsync(RoleMenuType? type, string filter);
    }
}
