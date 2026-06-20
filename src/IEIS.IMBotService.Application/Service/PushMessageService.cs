using IEIS.IMBotService.Application.Contracts.ServiceInterface;
using IEIS.IMBotService.Application.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Qlz.IMWS.PackageModel;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Services;

namespace IEIS.IMBotService.Application.Service
{
    public class PushMessageService : ApplicationService, IPushMessageService
    {
        private readonly ConnectedRedisClient _redisClient;
        public PushMessageService(ConnectedRedisClient redisClient)
        {
            _redisClient = redisClient;
        }
        public async Task PushSyncMessageAsync(PackageMessage message, UserDto senderUser, string sessionId)
        {
            try
            {
                var allEntries = await _redisClient.HGetAllAsync($"{_redisClient._redisPrefix}Online");
                //同步给不同端的自己
                var syncEntries = allEntries.Where(s => s.Value == senderUser.UserId.ToString() && s.Key != sessionId).ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
                List<UserDto> syncUsers = new List<UserDto>();
                foreach (var entry in syncEntries)
                {
                    var userJson = await _redisClient.GetAsync(entry.Key);
                    if (!string.IsNullOrWhiteSpace(userJson))
                    {
                        var syncUser = JsonConvert.DeserializeObject<UserDto>(userJson);
                        if (syncUser.SessionState == "Connected" && syncUser.ReleaseVersion != "y745wfm8yq7hv")
                        {
                            syncUsers.Add(syncUser);
                        }
                    }
                }
                var uniqueSyncUsers = syncUsers.GroupBy(s => s.UniqueHolder);
                foreach (var uniqueUser in uniqueSyncUsers)
                {
                    var uniqueHolder = uniqueUser.Key;
                    ImSendEventArgs sendEventArgs = new ImSendEventArgs(uniqueHolder, ENotifyMode.s_msg, true, message);
                    sendEventArgs.SenderUser = senderUser;
                    foreach (var item in uniqueUser)
                    {
                        sendEventArgs.ReceiveSessionId.Add(item.SessionId);
                    }
                    sendEventArgs.ReceiveUserId.Add(senderUser.UserId.ToString());
                    _redisClient.Publish($"{_redisClient._redisPrefix}Server{uniqueHolder}", JsonConvert.SerializeObject(sendEventArgs));
                }
            }
            catch (System.Exception ex)
            {
                Logger.LogException(
                    ex
                );
            }
        }
        public async Task PushBotChatMessageAsync(PackageMessage message, UserDto senderUser,string toUserId)
        {
            //机器人推送到人，所以不需要同步app端
            var allEntries = await _redisClient.HGetAllAsync($"{_redisClient._redisPrefix}Online");
            //发给目标Id
            var targetEntries = allEntries.Where(s => s.Value == toUserId).ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
            List<UserDto> targetUsers = new List<UserDto>();
            foreach (var entry in targetEntries)
            {
                var userJson = await _redisClient.GetAsync(entry.Key);
                if (!string.IsNullOrWhiteSpace(userJson))
                {
                    var targetUser = JsonConvert.DeserializeObject<UserDto>(userJson);
                    if (targetUser.SessionState == "Connected" && targetUser.ReleaseVersion != "y745wfm8yq7hv")
                    {
                        targetUsers.Add(targetUser);
                    }
                }
            }
            var uniqueTargetUsers = targetUsers.GroupBy(s => s.UniqueHolder);
            foreach (var targetUser in uniqueTargetUsers)
            {
                var uniqueHolder = targetUser.Key;
                ImSendEventArgs sendEventArgs = new ImSendEventArgs(uniqueHolder, ENotifyMode.s_msg, true, message);
                sendEventArgs.SenderUser = senderUser;
                foreach (var item in targetUser)
                {
                    sendEventArgs.ReceiveSessionId.Add(item.SessionId);
                }
                sendEventArgs.ReceiveUserId.Add(message.TargetId);
                _redisClient.Publish($"{_redisClient._redisPrefix}Server{uniqueHolder}", JsonConvert.SerializeObject(sendEventArgs));
            }
        }

        public async Task PushGroupChatMessageAsync(PackageMessage message, UserDto senderUser, List<string> targetUserIds)
        {
            var allEntries = await _redisClient.HGetAllAsync($"{_redisClient._redisPrefix}Online");
            //发给群成员
            var onlineTargetEntries = allEntries.Where(s => targetUserIds.Contains(s.Value)).ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
            List<UserDto> onlineUsers = new List<UserDto>();
            foreach (var entry in onlineTargetEntries)
            {
                var userJson = await _redisClient.GetAsync(entry.Key);
                if (!string.IsNullOrWhiteSpace(userJson))
                {
                    var onlineUser = JsonConvert.DeserializeObject<UserDto>(userJson);
                    if (onlineUser.SessionState == "Connected" && onlineUser.ReleaseVersion != "y745wfm8yq7hv")
                    {
                        onlineUsers.Add(onlineUser);
                    }
                }
            }
            var uniqueOnlineUsers = onlineUsers.GroupBy(s => s.UniqueHolder);
            foreach (var targetUser in uniqueOnlineUsers)
            {
                var uniqueHolder = targetUser.Key;
                ImSendEventArgs sendEventArgs = new ImSendEventArgs(uniqueHolder, ENotifyMode.s_msg, true, message);
                sendEventArgs.SenderUser = senderUser;
                foreach (var item in targetUser)
                {
                    sendEventArgs.ReceiveSessionId.Add(item.SessionId);
                    sendEventArgs.ReceiveUserId.Add(item.UserId.ToString());
                }
                _redisClient.Publish($"{_redisClient._redisPrefix}Server{uniqueHolder}", JsonConvert.SerializeObject(sendEventArgs));
            }
        }

        public async Task PushSyncMessageAsync(PackageMessage message, UserDto senderUser, string toUserId, string sessionId)
        {
            var allEntries = await _redisClient.HGetAllAsync($"{_redisClient._redisPrefix}Online");
            //发给目标Id
            var targetEntries = allEntries.Where(s => s.Value == toUserId && s.Key != sessionId).ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
            List<UserDto> targetUsers = new List<UserDto>();
            foreach (var entry in targetEntries)
            {
                var userJson = await _redisClient.GetAsync(entry.Key);
                if (!string.IsNullOrWhiteSpace(userJson))
                {
                    var targetUser = JsonConvert.DeserializeObject<UserDto>(userJson);
                    if (targetUser.SessionState == "Connected" && targetUser.ReleaseVersion != "y745wfm8yq7hv")
                    {
                        targetUsers.Add(targetUser);
                    }
                }
            }
            var uniqueTargetUsers = targetUsers.GroupBy(s => s.UniqueHolder);
            foreach (var targetUser in uniqueTargetUsers)
            {
                var uniqueHolder = targetUser.Key;
                ImSendEventArgs sendEventArgs = new ImSendEventArgs(uniqueHolder, ENotifyMode.s_sync, true, message);
                sendEventArgs.SenderUser = senderUser;
                foreach (var item in targetUser)
                {
                    sendEventArgs.ReceiveSessionId.Add(item.SessionId);
                }
                sendEventArgs.ReceiveUserId.Add(message.TargetId);
                _redisClient.Publish($"{_redisClient._redisPrefix}Server{uniqueHolder}", JsonConvert.SerializeObject(sendEventArgs));
            }
        }
        public async Task PushModifyBotNameMessageAsync(PackageMessage message, UserDto senderUser, List<string> targetUserIds)
        {
            var allEntries = await _redisClient.HGetAllAsync($"{_redisClient._redisPrefix}Online");
            //发给目标Id
            var targetEntries = allEntries.Where(s => targetUserIds.Contains(s.Value)).ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
            List<UserDto> targetUsers = new List<UserDto>();
            foreach (var entry in targetEntries)
            {
                var userJson = await _redisClient.GetAsync(entry.Key);
                if (!string.IsNullOrWhiteSpace(userJson))
                {
                    var targetUser = JsonConvert.DeserializeObject<UserDto>(userJson);
                    if (targetUser.SessionState == "Connected" && targetUser.ReleaseVersion != "y745wfm8yq7hv")
                    {
                        targetUsers.Add(targetUser);
                    }
                }
            }
            var uniqueTargetUsers = targetUsers.GroupBy(s => s.UniqueHolder);
            foreach (var targetUser in uniqueTargetUsers)
            {
                var uniqueHolder = targetUser.Key;
                ImSendEventArgs sendEventArgs = new ImSendEventArgs(uniqueHolder, ENotifyMode.s_sync, true, message);
                sendEventArgs.SenderUser = senderUser;
                foreach (var item in targetUser)
                {
                    sendEventArgs.ReceiveSessionId.Add(item.SessionId);
                }
                sendEventArgs.ReceiveUserId.Add(message.TargetId);
                _redisClient.Publish($"{_redisClient._redisPrefix}Server{uniqueHolder}", JsonConvert.SerializeObject(sendEventArgs));
            }
        }

        public async Task PushAllBotMessageAsync(PackageMessage message, UserDto senderUser, long tenantId)
        {
            var allEntries = await _redisClient.HGetAllAsync($"{_redisClient._redisPrefix}Online");
            //发给目标Id
            List<UserDto> targetUsers = new List<UserDto>();
            foreach (var entry in allEntries)
            {
                var userJson = await _redisClient.GetAsync(entry.Key);
                if (!string.IsNullOrWhiteSpace(userJson))
                {
                    var targetUser = JsonConvert.DeserializeObject<UserDto>(userJson);
                    if (targetUser.SessionState == "Connected" && targetUser.ReleaseVersion != "y745wfm8yq7hv" && targetUser.EnterpriseId == tenantId)
                    {
                        targetUsers.Add(targetUser);
                    }
                }
            }
            var uniqueTargetUsers = targetUsers.GroupBy(s => s.UniqueHolder);
            foreach (var targetUser in uniqueTargetUsers)
            {
                var uniqueHolder = targetUser.Key;
                ImSendEventArgs sendEventArgs = new ImSendEventArgs(uniqueHolder, ENotifyMode.s_sync, true, message);
                sendEventArgs.SenderUser = senderUser;
                foreach (var item in targetUser)
                {
                    sendEventArgs.ReceiveSessionId.Add(item.SessionId);
                }
                sendEventArgs.ReceiveUserId.Add(message.TargetId);
                _redisClient.Publish($"{_redisClient._redisPrefix}Server{uniqueHolder}", JsonConvert.SerializeObject(sendEventArgs));
            }
        }
    }
}
