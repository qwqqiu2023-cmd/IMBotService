using IEIS.IMBotService.Domain;
using IEIS.IMBotService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Npgsql.NameTranslation;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace IEIS.IMBotService.EntityFrameworkCore;

[ConnectionStringName(IMBotServiceConsts.ConnectionStringName)]
public class IMBotServiceDbContext : AbpDbContext<IMBotServiceDbContext>, IIMBotServiceDbContext
{
    public DbSet<RobotAgent> RobotAgent { get; set; }
    public DbSet<SignalrConnection> SignalrConnection { get; set; }
    public DbSet<ApiPermission> ApiPermission { get; set; }
    public DbSet<BotChatMessage> BotChatMessage { get; set; }
    public DbSet<RobotReplyMessageLog> RobotReplyMessageLog { get; set; }
    public DbSet<RobotRoles> RobotRoles { get; set; }
    public DbSet<Domain.Entities.System> System { get; set; }
    public DbSet<ExternalApplication> ExternalApplication { get; set; }
    public DbSet<BotAckMessage> BotAckMessage { get; set; }
    public DbSet<OfflineInboundMessages> OfflineInboundMessages { get; set; }
    public DbSet<StreamMessageLog> StreamMessageLog { get; set; }
    public DbSet<CheckPermissionLog> CheckPermissionLog { get; set; }
    public DbSet<RobotUsers> RobotUsers { get; set; }
    public IMBotServiceDbContext(DbContextOptions<IMBotServiceDbContext> options) : base(options)
    {
    }
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ConfigureRobotAgentEntity();
        var mapper = new NpgsqlSnakeCaseNameTranslator();
        var types = builder.Model.GetEntityTypes().ToList();
        builder.HasDefaultSchema(mapper.TranslateMemberName(IMBotServiceConsts.DbSchema));
        // Refer to tables in snake_case internally
        types.ForEach(e => e.SetTableName(mapper.TranslateMemberName(clrName: e.GetTableName())));

        // Refer to columns in snake_case internally
        types.SelectMany(e => e.GetProperties())
            .ToList()
            .ForEach(p => p.SetColumnName(mapper.TranslateMemberName(p.GetColumnName())));
    }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
    }
}
