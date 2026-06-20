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
    [ConnectionStringName(IMBotServiceConsts.ImConnectionStringName)]
    public interface IIMServerDbContext: IEfCoreDbContext
    {
        DbSet<ChatGroup> ChatGroup { get; set; }
        DbSet<PcConversation> PcConversation { get; set; }
        DbSet<GroupChatMessage> GroupChatMessage { get; set; }
    }
}
