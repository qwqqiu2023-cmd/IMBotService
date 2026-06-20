using IEIS.ContentModel;
using IEIS.ContentModel.Contents;
using IEIS.IMBotService.Application.Contracts.Input;
using IEIS.IMBotService.Application.Contracts.ServiceInterface;
using IEIS.IMBotService.Application.Contracts.Vo;
using IEIS.IMBotService.Application.Model;
using IEIS.IMBotService.Domain.Entities;
using IEIS.IMBotService.Domain.Shared;
using IEIS.IMServer.Domain.Shared.Enum;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using NUglify.JavaScript.Syntax;
using Qlz.IMWS.PackageModel;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace IEIS.IMBotService.Application.Service;

/// <summary>
/// 此类处理机器人应用回复的消息
/// </summary>
public class AgentMessageService : ApplicationService, IAgentMessageService
{
    private readonly IRepository<BotChatMessage> _botChatMessageRepository;
    private readonly IRepository<GroupChatMessage> _groupChatMessageRepository;
    private readonly IPushMessageService _pushMessageService;
    private readonly IPcConversationService _pcConversationService;
    private readonly ServerRedisClient _serverRedisClient;
    public AgentMessageService(IRepository<BotChatMessage> botChatMessageRepository,
        IRepository<GroupChatMessage> groupChatMessageRepository,
        IPushMessageService pushMessageService,
        IPcConversationService pcConversationService,
        ServerRedisClient serverRedisClient)
    {
        _botChatMessageRepository = botChatMessageRepository;
        _groupChatMessageRepository = groupChatMessageRepository;
        _pushMessageService = pushMessageService;
        _pcConversationService = pcConversationService;
        _serverRedisClient = serverRedisClient;
    }
    public async Task<ClientReplyResponse> ClientReplyAsync(BotMessageRequest request)
    {
        //第一步,插入数据到BotChatMessage
        //第二步是修改聊天列表
        //第三步推送到客户端
        try
        {
            ContentBase contentBase = null;
            switch (request.ContentType)
            {
                case "plain_text":
                    //纯文本
                    var content = request.PlainText;
                    if (string.IsNullOrWhiteSpace(content))
                    {
                        content = request.Content;
                    }
                    if (string.IsNullOrWhiteSpace(content))
                    {
                        content = request.Text;
                    }
                    contentBase = new TextMessage() { Content = content };
                    break;
                case "markdown":
                    //markdown格式
                    contentBase = new MarkdownMessage()
                    {
                        Content = request.Content,
                        PlainText = request.PlainText
                    };
                    break;
                case "rich":
                    //富文本格式
                    contentBase = new RichContentMessage()
                    {
                        PlainText = request.PlainText,
                        Blocks = request.Blocks
                    };
                    break;
                default:
                    contentBase = new TextMessage() { Content = request.Text };
                    break;
            }
            contentBase.RecallMessageId = request.ReplyToMessageId;
            if (request.ConversationId == ConversationType.ROBOT.GetHashCode().ToString())
            {
                //
                return await InsertBotChatTextAsync(contentBase, request.PlainText, Convert.ToInt64(request.SenderId));
            }
            else if (request.ConversationId == ConversationType.GROUP.GetHashCode().ToString())
            {
                //群聊
                return await InsertTextToGroupMessageAsync(contentBase,request.PlainText, request.SenderId);
            }
        }
        catch (Exception ex) 
        {
            Logger.LogException(ex);
        }
        return new ClientReplyResponse() { MessageId = Guid.NewGuid().ToString("N") };
    }
    public async Task<ClientReplyResponse> InsertBotChatTextAsync(ContentBase contentBase, string text, long ownerId)
    {
        var date = DateTime.Now;
        DateTime epoch = new DateTime(1970, 1, 1).Add(TimeZoneInfo.Local.GetUtcOffset(DateTime.Now));
        long timestamp = (long)(date - epoch).TotalMilliseconds;
        var model = new BotChatMessage()
        {
            SenderId = this.CurrentUser.Id.ToString(),
            SendTime = date,
            SendTimeStamp = timestamp,
            BotId = this.CurrentUser.Id.GetValueOrDefault(),
            OwnerId = ownerId,
            ContentType = contentBase.ContentType,
            ConversationType = ConversationType.ROBOT,
            Creator = this.CurrentUser.Name,
            CreatorId= ownerId,
            Describe = text,
            Type = GroupSendType.Bot,
            TenantId = this.CurrentUser.TenantId,
            MessageId = SnowflakeUtility.NewId().ToString(),
            ContentJson = JsonConvert.SerializeObject(contentBase)
        };
        await _botChatMessageRepository.InsertAsync(model);
        var senderUser = new UserDto { EnterpriseId = this.CurrentUser.TenantId.GetValueOrDefault(), Name = this.CurrentUser.GivenName, UserName = this.CurrentUser.UserName, UserId = this.CurrentUser.Id.GetValueOrDefault() };
        await _pcConversationService.UpdateBotChatTextConversationAsync(date, text, ownerId, this.CurrentUser.Id.ToString(), this.CurrentUser.Name, senderUser,1);
        PackageMessage pm = new PackageMessage
        {
            MessageId = Convert.ToInt64(model.MessageId),
            Date = model.SendTime,
            Status = 1,
            ClassName = contentBase.ObjectName,
            Content = model.ContentJson,
            ContentType = model.ContentType.GetHashCode(),
            ConversationType = model.ConversationType.GetHashCode(),
            Direction = EDirection.Send,
            Sender = model.SenderId,
            TargetId = this.CurrentUser.Id.ToString(),
            TargetEnterpriseId = model.TenantId.GetValueOrDefault()
        };
        await _pushMessageService.PushBotChatMessageAsync(pm, senderUser, ownerId.ToString());
        return new ClientReplyResponse() { MessageId = model.MessageId };
    }
    public async Task<ClientReplyResponse> InsertTextToGroupMessageAsync(ContentBase contentBase,string text, string groupId)
    {
        var targetUserIds = _serverRedisClient.HKeys($"{_serverRedisClient._groupPrefix}{groupId}").ToList();
        if (!targetUserIds.Any())
        {
            throw new UserFriendlyException("群已清空或解散");
        }
        var date = DateTime.Now;
        DateTime epoch = new DateTime(1970, 1, 1).Add(TimeZoneInfo.Local.GetUtcOffset(DateTime.Now));
        long timestamp = (long)(date - epoch).TotalMilliseconds;
        var message = new GroupChatMessage(Guid.NewGuid().ToString("N"))
        {
            MessageId = SnowflakeUtility.NewId().ToString(),
            SendUserId = this.CurrentUser.UserId.GetValueOrDefault().ToString(),
            GroupId = groupId,
            SendTime = date,
            Describe = text,
            SendTimeStamp = timestamp,
            ConversationType = ConversationType.GROUP,
            ContentType = contentBase.ContentType,
            ContentJson = JsonConvert.SerializeObject(contentBase),
            ToUserIds = string.Join(",", targetUserIds),
            MessageUser = targetUserIds,
            ReadUser = targetUserIds,
            SendType= GroupSendType.Bot
        };
        await _groupChatMessageRepository.InsertAsync(message);
        var senderUser = new UserDto { EnterpriseId = this.CurrentUser.TenantId.GetValueOrDefault(), Name = this.CurrentUser.GivenName, UserName = this.CurrentUser.UserName, UserId = this.CurrentUser.Id.GetValueOrDefault() };
        await _pcConversationService.UpdateGroupConversationsAsync(date, text, groupId, this.CurrentUser.Name, senderUser, targetUserIds);
        PackageMessage pm = new PackageMessage
        {
            MessageId = Convert.ToInt64(message.MessageId),
            Date = message.SendTime,
            Status = 1,
            ClassName = contentBase.ObjectName,
            Content = message.ContentJson,
            ContentType = message.ContentType.GetHashCode(),
            ConversationType = message.ConversationType.GetHashCode(),
            Direction = EDirection.Send,
            Sender = message.SendUserId,
            TargetId = message.GroupId,
            TargetEnterpriseId = senderUser.EnterpriseId
        };
        await _pushMessageService.PushGroupChatMessageAsync(pm, senderUser, targetUserIds);
        return new ClientReplyResponse() { MessageId = message.MessageId };
    }
}
