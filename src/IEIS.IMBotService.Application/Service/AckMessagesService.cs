using IEIS.ContentModel.Contents;
using IEIS.IMBotService.Application.Contracts.ServiceInterface;
using IEIS.IMBotService.Application.Model;
using IEIS.IMBotService.Domain.Entities;
using IEIS.IMServer.Domain.Shared.Enum;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Qlz.IMWS.PackageModel;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Uow;

namespace IEIS.IMBotService.Application.Service
{
    public class AckMessagesService : ApplicationService, IAckMessagesService
    {
        private readonly IRepository<BotAckMessage> _botAckMessageRepository;
        private readonly IRepository<BotChatMessage> _botChatMessageRepository;
        private readonly IPushMessageService _pushMessageService;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        public AckMessagesService(IRepository<BotAckMessage> botAckMessageRepository, 
            IRepository<BotChatMessage> botChatMessageRepository,
            IPushMessageService pushMessageService,
            IUnitOfWorkManager unitOfWorkManager) 
        {
            _botAckMessageRepository = botAckMessageRepository;
            _botChatMessageRepository = botChatMessageRepository;
            _pushMessageService = pushMessageService;
            _unitOfWorkManager = unitOfWorkManager;
        }
        public async Task AddAckMessageAsync(string messageId, string senderId, UserDto user)
        {
            try
            {
                using var timeoutCts = new CancellationTokenSource(TimeSpan.FromSeconds(5));

                using var uow = _unitOfWorkManager.Begin(
                    requiresNew: true,
                    isTransactional: false
                );
                await _botAckMessageRepository.InsertAsync(new BotAckMessage()
                {
                    AckTime = DateTime.Now,
                    BotId = user.UserId,
                    CreationTime = DateTime.Now,
                    CreatorId = user.UserId,
                    Creator = user.Name,
                    MessageId = messageId,
                    TenantId = user.EnterpriseId
                }, autoSave: false, cancellationToken: timeoutCts.Token);

                var date = DateTime.Now;
                DateTime epoch = new DateTime(1970, 1, 1).Add(TimeZoneInfo.Local.GetUtcOffset(DateTime.Now));
                long timestamp = (long)(date - epoch).TotalMilliseconds;
                var readReceipt = new ReadReceiptMessage()
                {
                    RecallMessageId = messageId
                };
                PackageMessage pm = new PackageMessage
                {
                    MessageId = SnowflakeUtility.NewId(),
                    Date = date,
                    Status = 1,
                    ClassName = "RC:ReadNtf",
                    Content = JsonConvert.SerializeObject(readReceipt),
                    ContentType = ContentType.ReadReceipt.GetHashCode(),
                    ConversationType = ConversationType.ROBOT.GetHashCode(),
                    Direction = EDirection.Send,
                    Sender = user.UserId.ToString(),
                    TargetId = senderId,
                    TargetEnterpriseId = user.EnterpriseId
                };
                await _pushMessageService.PushBotChatMessageAsync(pm, user, senderId);
                var messageModel = await (await _botChatMessageRepository.GetQueryableAsync()).IgnoreQueryFilters().FirstOrDefaultAsync(x => x.MessageId == messageId);
                if (messageModel != null)
                {
                    messageModel.IsReach = true;
                    await _botChatMessageRepository.UpdateAsync(messageModel, autoSave: false, cancellationToken: timeoutCts.Token);
                }
                else
                {
                    Thread.Sleep(500);
                    messageModel = await (await _botChatMessageRepository.GetQueryableAsync()).IgnoreQueryFilters().FirstOrDefaultAsync(x => x.MessageId == messageId);
                    if (messageModel != null)
                    {
                        messageModel.IsReach = true;
                        await _botChatMessageRepository.UpdateAsync(messageModel, autoSave: false, cancellationToken: timeoutCts.Token);
                    }
                }
                await uow.CompleteAsync(timeoutCts.Token);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "AddAckMessageAsync failed. MessageId={MessageId}, UserName={UserName}", messageId, user?.Name);
            }
        }
    }
}
