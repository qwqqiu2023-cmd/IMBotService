using IEIS.IMBotService.Domain;
using IEIS.IMBotService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Npgsql.NameTranslation;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace IEIS.IMBotService.EntityFrameworkCore
{
    [ConnectionStringName(IMBotServiceConsts.ImConnectionStringName)]
    public class IMServerDbContext : AbpDbContext<IMServerDbContext>, IIMServerDbContext
    {
        public DbSet<ChatGroup> ChatGroup { get; set; }
        public DbSet<PcConversation> PcConversation { get; set; }
        public DbSet<GroupChatMessage> GroupChatMessage { get; set; }
        public IMServerDbContext(DbContextOptions<IMServerDbContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            var mapper = new NpgsqlSnakeCaseNameTranslator();
            var types = builder.Model.GetEntityTypes().ToList();
            builder.HasDefaultSchema(mapper.TranslateMemberName(IMBotServiceConsts.ImDbSchema));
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
}
