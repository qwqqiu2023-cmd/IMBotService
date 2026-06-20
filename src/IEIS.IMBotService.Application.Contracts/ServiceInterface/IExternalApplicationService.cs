using IEIS.IMBotService.Application.Contracts.Dto;
using IEIS.IMBotService.Application.Contracts.Input;
using IEIS.IMBotService.Application.Contracts.Vo;
using System;
using System.Collections.Generic;
using System.Text;

namespace IEIS.IMBotService.Application.Contracts.ServiceInterface
{
    public interface IExternalApplicationService
    {
        Task<bool> CreateUrlAppAsync(CreateUrlAppDto input);
        Task<bool> UpdateExternalUrlAsync(EditUrlAppDto input);
        Task<bool> DeleteExternalUrlAsync(long id);
        Task<List<ExternalUrlVo>> QueryExternalUrlAsync(string filter);
    }
}
