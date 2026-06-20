using IEIS.IMBotService.Domain;
using IEIS.IMBotService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace IEIS.IMBotService.EntityFrameworkCore
{
    [ConnectionStringName(IMBotServiceConsts.ConnectionStringName)]
    public interface IIMBotServiceDbContext: IEfCoreDbContext
    {
        DbSet<RobotAgent> RobotAgent { get; set; }
        DbSet<SignalrConnection> SignalrConnection { get; set; }
        DbSet<ApiPermission> ApiPermission {  get; set; }
        DbSet<BotChatMessage> BotChatMessage { get; set; }
        DbSet<RobotReplyMessageLog> RobotReplyMessageLog {  get; set; }
        DbSet <RobotRoles> RobotRoles { get; set; }
        DbSet <Domain.Entities.System> System { get; set; }
        DbSet<ExternalApplication> ExternalApplication {  get; set; }
        DbSet<BotAckMessage> BotAckMessage { get; set; }
        DbSet<OfflineInboundMessages> OfflineInboundMessages { get; set; }
        DbSet<StreamMessageLog> StreamMessageLog { get; set; }
        DbSet<CheckPermissionLog> CheckPermissionLog { get; set; }
        DbSet<RobotUsers> RobotUsers { get; set; }
    }
}
