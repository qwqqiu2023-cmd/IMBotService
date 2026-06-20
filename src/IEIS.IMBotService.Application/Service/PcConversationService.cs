using IEIS.IMBotService.Application.Contracts.ServiceInterface;
using IEIS.IMBotService.Domain.Entities;
using IEIS.IMServer.Domain.Shared.Enum;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Qlz.IMWS.PackageModel;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace IEIS.IMBotService.Application.Service
{
    public class PcConversationService : ApplicationService, IPcConversationService
    {
        private readonly IRepository<PcConversation> _pcConversationsRepository;
        private readonly IRepository<ChatGroup> _chatGroupsRepository;
        public PcConversationService(IRepository<PcConversation> pcConversationsRepository, IRepository<ChatGroup> chatGroupsRepository) 
        {
            _pcConversationsRepository = pcConversationsRepository;
            _chatGroupsRepository = chatGroupsRepository;
        }
        public async Task<bool> UpdateBotChatTextConversationAsync(DateTime sendDate, string text, long userId, string botId, string botName, UserDto senderUser, int count)
        {
            try
            {
                DateTime epoch = new DateTime(1970, 1, 1).Add(TimeZoneInfo.Local.GetUtcOffset(DateTime.Now));
                var model = await (await _pcConversationsRepository.GetQueryableAsync()).IgnoreQueryFilters().FirstOrDefaultAsync(x => x.OwnerId == userId && x.TargetId == botId && x.ConversationType == ConversationType.ROBOT.GetHashCode());
                if (model == null)
                {
                    //新增
                    model = new PcConversation(Guid.NewGuid().ToString("N"))
                    {
                        ConversationType = ConversationType.ROBOT.GetHashCode(),
                        OwnerId = userId,
                        UpdateDate = sendDate,
                        UpdateTimeStamp = (long)(sendDate - epoch).TotalMilliseconds,
                        TargetId = botId,
                        LastMessageJson = text,
                        IsHide = false,
                        IsTop = false,
                        IsUndisturb = false,
                        UnreadCount = count,
                        CreationTime = DateTime.Now,
                        Creator = senderUser.Name,
                        CreatorId = senderUser.UserId,
                        TenantId = senderUser.EnterpriseId,
                        Title = botName
                    };
                    await _pcConversationsRepository.InsertAsync(model, true);
                }
                else
                {
                    //修改
                    model.LastMessageJson = text;
                    model.UpdateDate = sendDate;
                    model.UpdateTimeStamp = (long)(sendDate - epoch).TotalMilliseconds;
                    model.UnreadCount = model.UnreadCount + count;
                    await _pcConversationsRepository.UpdateAsync(model, true);
                }
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);
            }
            return true;
        }

        public async Task<bool> UpdateGroupConversationsAsync(DateTime messageDate, string text, string groupId, string botName, UserDto senderUser, List<string> targetIds)
        {
            try
            {
                DateTime epoch = new DateTime(1970, 1, 1).Add(TimeZoneInfo.Local.GetUtcOffset(DateTime.Now));
                var models = await (await _pcConversationsRepository.GetQueryableAsync()).IgnoreQueryFilters().Where(x => x.TargetId == groupId && targetIds.Contains(x.OwnerId.ToString()) && x.ConversationType == ConversationType.GROUP.GetHashCode()).ToListAsync();
                foreach (var item in models)
                {
                    if (messageDate > (item.UpdateDate ?? DateTime.MinValue))
                    {
                        //修改
                        item.LastMessageJson = botName + ": " + text;
                        item.UpdateDate = messageDate;
                        item.UpdateTimeStamp = (long)(messageDate - epoch).TotalMilliseconds;
                        item.UnreadCount = item.UnreadCount + 1;
                    }
                }
                await _pcConversationsRepository.UpdateManyAsync(models, true);
                //找出新增的
                var updateUserIds = models.Select(x => x.OwnerId.ToString()).ToList();
                var addUserIds = targetIds.Where(x => !updateUserIds.Contains(x)).ToList();
                if (addUserIds.Count > 0)
                {
                    //新增
                    var chatGroup = await (await _chatGroupsRepository.GetQueryableAsync()).IgnoreQueryFilters().FirstOrDefaultAsync(x => x.GroupId == groupId);
                    List<PcConversation> addConversations = new List<PcConversation>();
                    foreach (var item in addUserIds)
                    {
                        //新增
                        addConversations.Add(new PcConversation(Guid.NewGuid().ToString("N"))
                        {
                            ConversationType = ConversationType.GROUP.GetHashCode(),
                            OwnerId = Convert.ToInt64(item),
                            UpdateDate = messageDate,
                            UpdateTimeStamp = (long)(messageDate - epoch).TotalMilliseconds,
                            TargetId = groupId,
                            LastMessageJson = botName + ": " + text,
                            IsHide = false,
                            IsTop = false,
                            IsUndisturb = false,
                            UnreadCount = 1,
                            Title = chatGroup?.GroupName,
                            CreationTime = DateTime.Now,
                            Creator = senderUser.Name,
                            CreatorId = senderUser.UserId,
                            TenantId = senderUser.EnterpriseId
                        });
                    }
                    await _pcConversationsRepository.InsertManyAsync(addConversations, true);
                }
            }
            catch (Exception ex)
            {
                Logger.LogException(ex);
            }
            return true;
        }
        public async Task<bool> ClearBotConversationUnreadAsync(long botId)
        {
            var model = await (await _pcConversationsRepository.GetQueryableAsync()).IgnoreQueryFilters().FirstOrDefaultAsync(x => x.TargetId == botId.ToString() && x.OwnerId.ToString() == this.CurrentUser.UserId.ToString() && x.ConversationType == ConversationType.ROBOT.GetHashCode());
            if (model != null)
            {
                if(model.UnreadCount>0)
                {
                    model.UnreadCount = 0;
                    await _pcConversationsRepository.UpdateAsync(model, true);
                    return true;
                }
            }
            return false;
        }
    }
}
