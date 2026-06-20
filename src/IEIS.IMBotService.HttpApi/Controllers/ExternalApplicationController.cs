using IEIS.IMBotService.Application.Contracts.Dto;
using IEIS.IMBotService.Application.Contracts.Input;
using IEIS.IMBotService.Application.Contracts.ServiceInterface;
using IEIS.IMBotService.Application.Contracts.Vo;
using IEIS.IMBotService.Application.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.AspNetCore.Mvc;

namespace IEIS.IMBotService.HttpApi.Controllers
{
    /// <summary>
    /// 外部应用接口
    /// </summary>
    [Route("api/im-bot/[controller]")]
    [Authorize]
    public class ExternalApplicationController: AbpController
    {
        private readonly IExternalApplicationService _externalApplicationService;
        /// <summary>
        /// 
        /// </summary>
        public ExternalApplicationController(IExternalApplicationService externalApplicationService)
        {
            _externalApplicationService = externalApplicationService;
        }
        /// <summary>
        /// 创建外部应用入口
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost("CreateUrlApp")]
        public async Task<bool> CreateUrlAppAsync(CreateUrlAppDto input)
        {
            return await _externalApplicationService.CreateUrlAppAsync(input);
        }
        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost("QueryExternalUrl")]
        public async Task<List<ExternalUrlVo>> QueryExternalUrlAsync([FromBody] FilterInput input)
        {
            return await _externalApplicationService.QueryExternalUrlAsync(input?.Filter);
        }
        /// <summary>
        /// 修改名字、描述、url
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [HttpPost("UpdateExternalUrl")]
        public async Task<bool> UpdateExternalUrlAsync([FromBody] EditUrlAppDto input)
        {
            return await _externalApplicationService.UpdateExternalUrlAsync(input);
        }
        /// <summary>
        /// 删除应用
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost("DeleteExternalUrl")]
        public async Task<bool> DeleteExternalUrlAsync(long id)
        {
            return await _externalApplicationService.DeleteExternalUrlAsync(id);
        }
    }
}
