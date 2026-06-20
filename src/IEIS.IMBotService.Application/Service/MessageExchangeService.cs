using IEIS.ContentModel;
using IEIS.ContentModel.Contents;
using IEIS.IMBotService.Application.Contracts;
using IEIS.IMBotService.Application.Contracts.Dto;
using IEIS.IMBotService.Application.Contracts.Model;
using IEIS.IMBotService.Application.Contracts.ServiceInterface;
using IEIS.IMBotService.Application.Contracts.Vo;
using IEIS.IMBotService.Application.Model;
using IEIS.IMBotService.Domain.Entities;
using IEIS.IMBotService.Domain.Shared;
using IEIS.IMServer.Domain.Shared.Enum;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NewLife.Messaging;
using Newtonsoft.Json;
using NUglify.JavaScript.Syntax;
using Qlz.IMWS.PackageModel;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq.Dynamic.Core.Tokenizer;
using System.Security;
using System.Text;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Caching;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Uow;
using static Volo.Abp.Ui.LayoutHooks.LayoutHooks;

namespace IEIS.IMBotService.Application.Service
{
    public class MessageExchangeService : ApplicationService, IMessageExchangeService
    {
        private readonly IRepository<BotChatMessage> _botChatMessageRepository;
        private readonly IRepository<PcConversation> _pcConversationsRepository;
        private readonly IRepository<RobotAgent> _robotAgentRepository;
        private readonly IRepository<RobotRoles> _robotRolesRepository;
        private readonly IRepository<RobotUsers> _robotUsersRepository;
        private readonly IHubContext<MessagingHub> _hubContext;
        private readonly IPushMessageService _pushMessageService;
        private readonly IPcConversationService _pcConversationService;
        private readonly IAsyncExecutionService _asyncExecutionService;
        private readonly IDistributedCache<List<RobotAgentModel>> _robotAgentCache;
        private readonly IDistributedCache<List<long>> _robotIdsCache;
        private readonly IDistributedCache<List<long>> _userRobotIdsCache;
        private readonly IConfiguration _configuration;
        private readonly SignalRRedisClient _redisClient;
        private const string EnterprisesRobotCacheKey = "robot:enterprises_";
        private const string RobotRoleCacheKey = "robot:role_";
        private const string RobotUserCacheKey = "robot:user_";
        public MessageExchangeService(IRepository<BotChatMessage> botChatMessageRepository,
            IRepository<PcConversation> pcConversationsRepository,
            IRepository<RobotAgent> robotAgentRepository,
            IRepository<RobotRoles> robotRolesRepository,
            IRepository<RobotUsers> robotUsersRepository,
            IHubContext<MessagingHub> hubContext,
            IPushMessageService pushMessageService,
            IPcConversationService pcConversationService,
            IAsyncExecutionService asyncExecutionService,
            IConfiguration configuration,
            SignalRRedisClient redisClient,
            IDistributedCache<List<RobotAgentModel>> robotAgentCache,
            IDistributedCache<List<long>> robotIdsCache,
            IDistributedCache<List<long>> userRobotIdsCache) 
        {
            _botChatMessageRepository = botChatMessageRepository;
            _pcConversationsRepository = pcConversationsRepository;
            _robotAgentRepository = robotAgentRepository;
            _robotRolesRepository = robotRolesRepository;
            _robotUsersRepository = robotUsersRepository;
            _hubContext = hubContext;
            _pushMessageService = pushMessageService;
            _pcConversationService = pcConversationService;
            _robotAgentCache = robotAgentCache;
            _asyncExecutionService = asyncExecutionService;
            _configuration = configuration;
            _robotIdsCache = robotIdsCache;
            _userRobotIdsCache = userRobotIdsCache;
            _redisClient = redisClient;
        }
        public async Task<MessageAckVo> SendBotChatMessageAsync(SendToBotDto input, string token)
        {
            #region 校验
            if (this.CurrentUser.Id == null)
            {
                throw new UserFriendlyException("用户id为空，可能是token已失效");
            }
            if (this.CurrentTenant.Id == null)
            {
                throw new UserFriendlyException("企业id为空，可能是token已失效");
            }
            var botId = Convert.ToInt64(input.BotId);
            RobotAgentModel robot = null;
            List<RobotAgentModel> cachedData = await _robotAgentCache.GetAsync(EnterprisesRobotCacheKey + this.CurrentTenant.Id.GetValueOrDefault());
            if (cachedData != null && cachedData.Any())
            {
                robot = cachedData.FirstOrDefault(x => x.Id == botId);
            }
            else
            {
                var robotList = await (await _robotAgentRepository.GetQueryableAsync()).Select(x => new RobotAgentModel()
                {
                    Id = x.Id,
                    AppSecret = x.AppSecret,
                    AppId = x.AppId,
                    Code = x.Code,
                    Creator = x.Creator,
                    Description = x.Description,
                    IconColor = x.IconColor,
                    IconFileId = x.IconFileId,
                    IconName = x.IconName,
                    IconType = x.IconType,
                    IsEnabled = x.IsEnabled,
                    JobDescription = x.JobDescription,
                    Name = x.Name,
                    TenantId = x.TenantId,
                }).ToListAsync();
                if (robotList.Any())
                {
                    await _robotAgentCache.SetAsync(EnterprisesRobotCacheKey + this.CurrentTenant.Id.GetValueOrDefault(), robotList);
                    robot = robotList.FirstOrDefault(x => x.Id == botId);
                }
            }

            if (robot == null || !robot.IsEnabled)
            {
                throw new UserFriendlyException("机器人应用不存在或者未启用");
            }
            #endregion
            #region 判断用户角色
            bool isPermission = false;
            var roleIdsStr = this.CurrentUser.FindClaim("role_ids")?.Value;
            if (!string.IsNullOrWhiteSpace(roleIdsStr))
            {
                var roleIds = JsonConvert.DeserializeObject<List<long>>(roleIdsStr);
                foreach (var roleId in roleIds)
                {
                    var robotIdsData = await _robotIdsCache.GetAsync(RobotRoleCacheKey + roleId);
                    if (robotIdsData != null && robotIdsData.Any())
                    {
                        if (robotIdsData.Contains(botId))
                        {
                            //有权限
                            isPermission = true;
                            break;
                        }
                    }
                    else
                    {
                        var robotRoleIds = await (await _robotRolesRepository.GetQueryableAsync()).IgnoreQueryFilters().Where(x => x.RoleId == roleId)
                            .Select(x => x.RobotId).ToListAsync();
                        if (robotRoleIds.Any())
                        {
                            await _robotIdsCache.SetAsync(RobotRoleCacheKey + roleId, robotRoleIds);
                            if (robotRoleIds.Contains(botId))
                            {
                                //有权限
                                isPermission = true;
                                break;
                            }
                        }
                    }
                }
            }
            var userRobotIds = await _userRobotIdsCache.GetAsync(RobotUserCacheKey + this.CurrentUser.Id);
            if(userRobotIds!=null && userRobotIds.Any())
            {
                if (userRobotIds.Contains(botId))
                {
                    //有权限
                    isPermission = true;
                }
            }
            else
            {
                var robotUserIds = await (await _robotUsersRepository.GetQueryableAsync()).IgnoreQueryFilters().Where(x => x.UserId == this.CurrentUser.Id).Select(x => x.RobotId).ToListAsync();
                if (robotUserIds.Any())
                {
                    await _userRobotIdsCache.SetAsync(RobotUserCacheKey + this.CurrentUser.Id, robotUserIds);
                    if (robotUserIds.Contains(botId))
                    {
                        //有权限
                        isPermission = true;
                    }
                }
            }
            if (!isPermission)
            {
                //没有权限操作机器人
                throw new UserFriendlyException("没有权限操作机器人");
            }
            #endregion
            ContentBase contentBase = null;
            switch (input.MessageType)
            {
                case "Text":
                    if (string.IsNullOrWhiteSpace(input.Text))
                    {
                        throw new UserFriendlyException("消息不能为空");
                    }
                    contentBase = new TextMessage() { Content = input.Text };
                    break;
                case "Image":
                    if (input.ImageAttachments == null || input.ImageAttachments.Count == 0)
                    {
                        throw new UserFriendlyException("图片不能为空");
                    }
                    if (input.ImageAttachments.Count > 1)
                    {
                        //大于1张图片是Combination类型
                        List<CombinationMessageDetailed> deaileds = new List<CombinationMessageDetailed>();
                        foreach (var item in input.ImageAttachments)
                        {
                            deaileds.Add(new CombinationMessageDetailed()
                            {
                                ContentType = ContentType.Image,
                                ContentJson = JsonConvert.SerializeObject(new ImageMessage()
                                {
                                    Name = item.FileName,
                                    Url = item.ImageUri,
                                    FileId = item.FileId,
                                    Width = item.Width,
                                    Height = item.Height,
                                }),
                                MetaJson = JsonConvert.SerializeObject(new MessageExtraMeta()
                                {
                                    FileId = item.FileId,
                                    Name = item.FileName,
                                    MessageType = ContentType.Image.GetHashCode(),
                                    RemoteUri = item.ImageUri
                                })
                            });
                        }
                        contentBase = new CombinationMessage() { Content = JsonConvert.SerializeObject(deaileds) };
                    }
                    else
                    {
                        //只有一张图片是Image类型
                        var imageAttachment = input.ImageAttachments[0];
                        contentBase = new ImageMessage()
                        {
                            Name = imageAttachment.FileName,
                            FileId = imageAttachment.FileId,
                            Width = imageAttachment.Width,
                            Height = imageAttachment.Height,
                        };
                    }
                    break;
                case "Mixed":
                    if (string.IsNullOrWhiteSpace(input.Text))
                    {
                        throw new UserFriendlyException("文本消息不能为空");
                    }
                    if (input.ImageAttachments == null || input.ImageAttachments.Count == 0)
                    {
                        throw new UserFriendlyException("图片不能为空");
                    }
                    List<CombinationMessageDetailed> cmds = new List<CombinationMessageDetailed>();
                    foreach (var item in input.ImageAttachments)
                    {
                        cmds.Add(new CombinationMessageDetailed()
                        {
                            ContentType = ContentType.Image,
                            ContentJson = JsonConvert.SerializeObject(new ImageMessage()
                            {
                                Name = item.FileName,
                                Url = item.ImageUri,
                                FileId = item.FileId,
                                Width = item.Width,
                                Height = item.Height,
                            }),
                            MetaJson = JsonConvert.SerializeObject(new MessageExtraMeta()
                            {
                                FileId = item.FileId,
                                Name = item.FileName,
                                MessageType = ContentType.Image.GetHashCode(),
                                RemoteUri = item.ImageUri
                            })
                        });
                    }
                    cmds.Add(new CombinationMessageDetailed()
                    {
                        ContentJson = JsonConvert.SerializeObject(new TextMessage() { Content = input.Text }),
                        ContentType = ContentType.Text
                    });
                    contentBase = new CombinationMessage() { Content = JsonConvert.SerializeObject(cmds) };
                    break;
                default:
                    if (string.IsNullOrWhiteSpace(input.Text))
                    {
                        throw new UserFriendlyException("消息不能为空");
                    }
                    contentBase = new TextMessage() { Content = input.Text };
                    break;
            }
            var date = DateTime.Now;
            DateTime epoch = new DateTime(1970, 1, 1).Add(TimeZoneInfo.Local.GetUtcOffset(DateTime.Now));
            long timestamp = (long)(date - epoch).TotalMilliseconds;
            var model = new BotChatMessage()
            {
                SenderId = this.CurrentUser.Id.GetValueOrDefault().ToString(),
                SendTime = date,
                SendTimeStamp = timestamp,
                BotId = Convert.ToInt64(input.BotId),
                OwnerId = this.CurrentUser.Id.GetValueOrDefault(),
                ContentType = contentBase.ContentType,
                ConversationType = ConversationType.ROBOT,
                Creator = this.CurrentUser.Name,
                Describe = input.Text,
                Type = GroupSendType.User,
                TenantId = this.CurrentTenant.Id,
                MessageId = SnowflakeUtility.NewId().ToString(),
                ContentJson = JsonConvert.SerializeObject(contentBase)
            };
            await _botChatMessageRepository.InsertAsync(model, true);
            var senderUser = new UserDto { EnterpriseId = this.CurrentUser.TenantId.GetValueOrDefault(), Name = this.CurrentUser.GivenName, UserName = this.CurrentUser.UserName, UserId = this.CurrentUser.UserId.GetValueOrDefault(), SdkVer = input.Platform };
            await _pcConversationService.UpdateBotChatTextConversationAsync(date, input.Text, this.CurrentUser.Id.GetValueOrDefault(), robot.Id.ToString(), robot.Name, senderUser,0);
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
                TargetId = input.BotId,
                TargetEnterpriseId = model.TenantId.GetValueOrDefault()
            };
            await _pushMessageService.PushSyncMessageAsync(pm, senderUser, input.SessionId);
            List<BotInboundMedia> Media = null;
            if (input.ImageAttachments?.Any() == true)
            {
                //
                Media = new List<BotInboundMedia>();
                foreach (var item in input.ImageAttachments)
                {
                    Media.Add(new BotInboundMedia()
                    {
                        Type = "image",
                        Url = _configuration["Configure:Host"] + "/api/object-storage/FileUpDown/DownloadImageById?fileId=" + item.FileId,
                        FileId = item.FileId.ToString(),
                        ContentType = item.ContentType,
                        FileName = item.FileName
                    });
                }
            }
            var botMessage = new BotInboundMessage
            {
                BotAppId = robot.AppId,
                SenderId = this.CurrentUser.UserId.GetValueOrDefault().ToString(),
                SenderName = this.CurrentUser.Name,
                ChatType = "dm",
                MessageId = model.MessageId,
                ConversationId = ConversationType.ROBOT.GetHashCode().ToString(),
                Text = input.Text,
                UserToken = token,
                Timestamp = timestamp.ToString(),
                MessageType = input.MessageType.ToLower(),
                Media = Media
            };
            _redisClient.Publish($"{_redisClient._redisPrefix}ServerAll", JsonConvert.SerializeObject(new BotInboundMessageEvent()
            {
                BotId = input.BotId,
                Message = botMessage
            }));
            //await _hubContext.Clients.User(input.BotId).SendAsync("InboundMessage", botMessage);
            long fromUserId = this.CurrentUser.UserId.GetValueOrDefault();
            _ = Task.Run(() =>
            {
                Thread.Sleep(30 * 1000);
                _asyncExecutionService.AddOfflineInboundMessageAsync(new Contracts.Input.OfflineBotInboundMessageInput()
                {
                    BotId = botId,
                    FromUserId = fromUserId,
                    BotAppId = botMessage.BotAppId,
                    SenderId = botMessage.SenderId,
                    SenderName = botMessage.SenderName,
                    ChatType = botMessage.ChatType,
                    MessageId = botMessage.MessageId,
                    ConversationId = botMessage.ConversationId,
                    Text = botMessage.Text,
                    UserToken = botMessage.UserToken,
                    Timestamp = botMessage.Timestamp,
                    MessageType = botMessage.MessageType,
                    MediaJson = JsonConvert.SerializeObject(botMessage.Media)
                });
            });
            return new MessageAckVo()
            {
                Status = EPubAckStatus.OK,
                Message = new ResMessage
                {
                    SendTime = model.SendTime,
                    SendTimeStamp = model.SendTimeStamp,
                    SendUserId = model.SenderId,
                    ContentJson = model.ContentJson,
                    ContentType = model.ContentType,
                    ConversationType = model.ConversationType,
                    MessageId = model.MessageId
                }
            };
        }

        public async Task<MessageAckVo> SendBotGroupChatMessageAsync(SendGroupMessageToBotsDto input, string token)
        {
            #region 校验
            if (this.CurrentUser.Id == null)
            {
                throw new UserFriendlyException("用户id为空，可能是token已失效");
            }
            if (this.CurrentTenant.Id == null)
            {
                throw new UserFriendlyException("企业id为空，可能是token已失效");
            }
            List<RobotAgentModel> robots = new List<RobotAgentModel>();
            List<RobotAgentModel> cachedData = await _robotAgentCache.GetAsync(EnterprisesRobotCacheKey + this.CurrentTenant.Id.GetValueOrDefault());
            if (cachedData != null && cachedData.Any())
            {
                robots = cachedData.Where(x => input.BotIds.Contains(x.Id.ToString())).ToList();
            }
            else
            {
                var robotList = await (await _robotAgentRepository.GetQueryableAsync()).Select(x => new RobotAgentModel()
                {
                    Id = x.Id,
                    AppSecret = x.AppSecret,
                    AppId = x.AppId,
                    Code = x.Code,
                    Creator = x.Creator,
                    Description = x.Description,
                    IconColor = x.IconColor,
                    IconFileId = x.IconFileId,
                    IconName = x.IconName,
                    IconType = x.IconType,
                    IsEnabled = x.IsEnabled,
                    JobDescription = x.JobDescription,
                    Name = x.Name,
                    TenantId = x.TenantId,
                }).ToListAsync();
                if (robotList.Any())
                {
                    await _robotAgentCache.SetAsync(EnterprisesRobotCacheKey + this.CurrentTenant.Id.GetValueOrDefault(), robotList);
                    robots = robotList.Where(x => input.BotIds.Contains(x.Id.ToString())).ToList();
                }
            }
            robots = robots.Where(x => x.IsEnabled).ToList();
            #endregion
            #region 判断用户角色
            List<RobotAgentModel> permissionRobots = new List<RobotAgentModel>();
            var roleIdsStr = this.CurrentUser.FindClaim("role_ids")?.Value;
            if (!string.IsNullOrWhiteSpace(roleIdsStr))
            {
                var roleIds = JsonConvert.DeserializeObject<List<long>>(roleIdsStr);
                foreach (var roleId in roleIds)
                {
                    var robotIdsData = await _robotIdsCache.GetAsync(RobotRoleCacheKey + roleId);
                    if (robotIdsData != null && robotIdsData.Any())
                    {
                        foreach (var robot in robots)
                        {
                            if (robotIdsData.Contains(robot.Id))
                            {
                                //有权限的机器人
                                permissionRobots.Add(robot);
                            }
                        }
                    }
                    else
                    {
                        var robotRoleIds = await (await _robotRolesRepository.GetQueryableAsync()).Where(x => x.RoleId == roleId)
                            .Select(x => x.RobotId).ToListAsync();
                        if (robotRoleIds.Any())
                        {
                            await _robotIdsCache.SetAsync(RobotRoleCacheKey + roleId, robotRoleIds);
                            foreach (var robot in robots)
                            {
                                if (robotIdsData.Contains(robot.Id))
                                {
                                    //有权限的机器人
                                    permissionRobots.Add(robot);
                                }
                            }
                        }
                    }
                }
            }
            var userRobotIds = await _userRobotIdsCache.GetAsync(RobotUserCacheKey + this.CurrentUser.Id);
            if(userRobotIds!=null && userRobotIds.Any())
            {
                foreach (var robot in robots)
                {
                    if (userRobotIds.Contains(robot.Id))
                    {
                        //有权限的机器人
                        permissionRobots.Add(robot);
                    }
                }
            }
            else
            {
                var robotUserIds = await (await _robotUsersRepository.GetQueryableAsync()).Where(x => x.UserId == this.CurrentUser.Id).Select(x => x.RobotId).ToListAsync();
                if (robotUserIds.Any())
                {
                    await _userRobotIdsCache.SetAsync(RobotUserCacheKey + this.CurrentUser.Id, robotUserIds);
                    foreach (var robot in robots)
                    {
                        if (robotUserIds.Contains(robot.Id))
                        {
                            //有权限的机器人
                            permissionRobots.Add(robot);
                        }
                    }
                }
            }
            #endregion
            if (permissionRobots.Any())
            {
                var date = DateTime.Now;
                DateTime epoch = new DateTime(1970, 1, 1).Add(TimeZoneInfo.Local.GetUtcOffset(DateTime.Now));
                long timestamp = (long)(date - epoch).TotalMilliseconds;
                List<BotInboundMedia> Media = null;
                if (input.ImageAttachments?.Any() == true)
                {
                    //
                    Media = new List<BotInboundMedia>();
                    foreach (var item in input.ImageAttachments)
                    {
                        Media.Add(new BotInboundMedia()
                        {
                            Type = "image",
                            Url = _configuration["Configure:Host"] + "/api/object-storage/FileUpDown/DownloadImageById?fileId=" + item.FileId,
                            FileId = item.FileId.ToString(),
                            ContentType = item.ContentType,
                            FileName = item.FileName
                        });
                    }
                }
                foreach (var robot in permissionRobots)
                {
                    var botMessage = new BotInboundMessage
                    {
                        BotAppId = robot.AppId,
                        SenderId = input.GroupId,
                        SenderName = input.GroupName,
                        ChatType = "group",
                        MessageId = input.MessageId,
                        ConversationId = ConversationType.GROUP.GetHashCode().ToString(),
                        Text = input.Text,
                        UserToken = token,
                        Timestamp = timestamp.ToString(),
                        MessageType = input.MessageType.ToLower(),
                        Media = Media
                    };
                    _redisClient.Publish($"{_redisClient._redisPrefix}ServerAll", JsonConvert.SerializeObject(new BotInboundMessageEvent()
                    {
                        BotId = robot.Id.ToString(),
                        Message = botMessage
                    }));
                    //await _hubContext.Clients.User(robot.Id.ToString()).SendAsync("InboundMessage", new BotInboundMessage
                    //{
                    //    BotAppId = robot.AppId,
                    //    SenderId = input.GroupId,
                    //    SenderName = input.GroupName,
                    //    ChatType = "group",
                    //    MessageId = input.MessageId,
                    //    ConversationId = ConversationType.GROUP.GetHashCode().ToString(),
                    //    Text = input.Text,
                    //    UserToken = token,
                    //    Timestamp = timestamp.ToString(),
                    //    MessageType = input.MessageType.ToLower(),
                    //    Media = Media
                    //});
                }
            }
            return new MessageAckVo() { Status = EPubAckStatus.OK };
        }

        public async Task<bool> ClearConversationUnreadCountAsync(ClearConversationUnreadDto input)
        {
            if(await _pcConversationService.ClearBotConversationUnreadAsync(input.BotId))
            {
                var content = new
                {
                    Command = "ClearUnread"
                };
                PackageMessage pm = new PackageMessage
                {
                    Content = JsonConvert.SerializeObject(content),
                    ConversationType = ConversationType.ROBOT.GetHashCode(),
                    Direction = EDirection.Send,
                    TargetId = input.BotId.ToString(),
                    TargetEnterpriseId = this.CurrentTenant.Id.GetValueOrDefault()
                };
                var senderUser = new UserDto { EnterpriseId = this.CurrentUser.TenantId.GetValueOrDefault(), Name = this.CurrentUser.GivenName, UserName = this.CurrentUser.UserName, UserId = this.CurrentUser.UserId.GetValueOrDefault(), SdkVer = input.Platform };
                await _pushMessageService.PushSyncMessageAsync(pm, senderUser, this.CurrentUser.UserId.ToString(), input.SessionId);
            }
            return true;
        }

        public async Task<bool> ClearBotRecordAsync(ClearBotDataDto input)
        {
            await _botChatMessageRepository.DeleteAsync(x => x.OwnerId == this.CurrentUser.UserId && x.BotId == input.BotId);
            var pcModel = await (await _pcConversationsRepository.GetQueryableAsync()).IgnoreQueryFilters().FirstOrDefaultAsync(x => x.OwnerId == this.CurrentUser.UserId && x.TargetId == input.BotId.ToString() && x.ConversationType == 12);
            if (pcModel != null)
            {
                pcModel.LastMessageJson = null;
                await _pcConversationsRepository.UpdateAsync(pcModel);
            }
            var content = new
            {
                Command = "ClearBotRecord"
            };
            PackageMessage pm = new PackageMessage
            {
                Content = JsonConvert.SerializeObject(content),
                ConversationType = ConversationType.ROBOT.GetHashCode(),
                Direction = EDirection.Send,
                TargetId = input.BotId.ToString(),
                TargetEnterpriseId = this.CurrentTenant.Id.GetValueOrDefault()
            };
            var senderUser = new UserDto { EnterpriseId = this.CurrentUser.TenantId.GetValueOrDefault(), Name = this.CurrentUser.GivenName, UserName = this.CurrentUser.UserName, UserId = this.CurrentUser.UserId.GetValueOrDefault(), SdkVer = input.Platform };
            await _pushMessageService.PushSyncMessageAsync(pm, senderUser, this.CurrentUser.UserId.ToString(), input.SessionId);
            return true;
        }
    }
}
