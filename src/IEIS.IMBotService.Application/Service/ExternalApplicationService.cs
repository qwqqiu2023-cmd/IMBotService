using IEIS.IMBotService.Application.Contracts.Dto;
using IEIS.IMBotService.Application.Contracts.ServiceInterface;
using IEIS.IMBotService.Application.Contracts.Vo;
using IEIS.IMBotService.Domain.Entities;
using IEIS.IMBotService.Domain.Shared;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace IEIS.IMBotService.Application.Service
{
    public class ExternalApplicationService : ApplicationService, IExternalApplicationService
    {
        private readonly IRepository<ExternalApplication> _externalApplicationRepository;
        public ExternalApplicationService(IRepository<ExternalApplication> externalApplicationRepository) 
        {
            _externalApplicationRepository = externalApplicationRepository;
        }
        public async Task<bool> CreateUrlAppAsync(CreateUrlAppDto input)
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
            var model = new ExternalApplication()
            {
                Name = input.Name,
                Introduction = input.Introduction,
                IconType = input.IconType,
                IconColor = input.IconColor,
                IconFileId = input.IconFileId,
                IconName = input.IconName,
                Url = input.Url
            };
            await _externalApplicationRepository.InsertAsync(model);
            return true;
        }

        public async Task<bool> UpdateExternalUrlAsync(EditUrlAppDto input)
        {
            var model = await (await _externalApplicationRepository.GetQueryableAsync()).FirstOrDefaultAsync(x => x.Id == input.Id);
            if (model != null)
            {
                model.Name = input.Name;
                model.Introduction = input.Introduction;
                model.Url = input.Url;
                model.IconType = input.IconType;
                model.IconColor = input.IconColor;
                model.IconFileId = input.IconFileId;
                model.IconName = input.IconName;
                await _externalApplicationRepository.UpdateAsync(model);
                return true;
            }
            return false;
        }
        public async Task<bool> DeleteExternalUrlAsync(long id)
        {
            await _externalApplicationRepository.DeleteDirectAsync(x => x.Id == id);
            return true;
        }

        public async Task<List<ExternalUrlVo>> QueryExternalUrlAsync(string filter)
        {
            var simpleRobotAgents = await (await _externalApplicationRepository.GetQueryableAsync()).WhereIf(!string.IsNullOrWhiteSpace(filter), x => x.Name.Contains(filter) || x.Introduction.Contains(filter)).Select(x => new ExternalUrlVo
            {
                Id = x.Id,
                IconColor = x.IconColor,
                IconFileId = x.IconFileId,
                IconName = x.IconName,
                IconType = x.IconType,
                Name = x.Name,
                Introduction = x.Introduction,
                Url = x.Url
            }).ToListAsync();
            return simpleRobotAgents;
        }
    }
}
