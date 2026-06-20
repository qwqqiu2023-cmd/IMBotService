using IEIS.IMBotService.Application.Contracts.Dto;
using IEIS.IMBotService.Application.Contracts.Input;
using IEIS.IMBotService.Application.Contracts.Vo;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Services;

namespace IEIS.IMBotService.Application.Contracts.ServiceInterface
{
    public interface IBotAuthService: IApplicationService
    {
        Task<BotAccessTokenResponse> BotAccessTokenAsync(BotAccessTokenRequest request);
        Task<bool> CheckApiPermissionAsync(CheckApiPermissionDto input);
    }
}
