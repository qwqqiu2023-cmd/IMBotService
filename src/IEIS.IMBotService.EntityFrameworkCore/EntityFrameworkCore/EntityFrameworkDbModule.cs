using IEIS.IMBotService.Domain;
using IEIS.IMBotService.Domain.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.PostgreSql;
using Volo.Abp.Modularity;
using Volo.Abp.Uow;

namespace IEIS.IMBotService.EntityFrameworkCore
{
    [DependsOn(
        typeof(IMBotServiceDomainModule),
        typeof(AbpEntityFrameworkCoreModule),
        typeof(AbpEntityFrameworkCorePostgreSqlModule))]
    public class EntityFrameworkDbModule: AbpModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            Configure<AbpUnitOfWorkDefaultOptions>(options =>
            {
                options.CalculateIsTransactional(false); // 默认不使用事务
            });
            FrameworkConfigureServices(context);
        }
        private void FrameworkConfigureServices(ServiceConfigurationContext context)
        {
            var configuration = context.Services.GetConfiguration();
            context.Services.AddAbpDbContext<IMServerDbContext>(options =>
            {
                options.AddDefaultRepositories(includeAllEntities: true);
                options.ReplaceDbContext<IIMServerDbContext>();
            });
            context.Services.AddAbpDbContext<IMBotServiceDbContext>(options =>
            {
                options.AddDefaultRepositories(includeAllEntities: true);
                options.ReplaceDbContext<IIMBotServiceDbContext>();
            });
            Configure<AbpDbContextOptions>(options =>
            {
                options.UseNpgsql();
            });
            Configure<AbpDbContextOptions>(options =>
            {
                options.UseNpgsql(option => {
                    option.EnableRetryOnFailure(
                        maxRetryCount: 5,
                        maxRetryDelay: TimeSpan.FromSeconds(30), // 重试之间的最大延迟
                        errorCodesToAdd: null  //错误码
                        );
                });
                // PostgreSQL 配置
                options.Configure(dbContextOptions =>
                {
                    dbContextOptions.UseNpgsql();
                    // 检查当前的数据库提供程序是否为 PostgreSQL
                    if (dbContextOptions.ExistingConnection != null)
                    {
                        // 使用已存在的数据库连接
                        dbContextOptions.DbContextOptions.UseNpgsql(dbContextOptions.ExistingConnection, npgsqlOptions =>
                        {
                            npgsqlOptions.CommandTimeout(60); // 设置超时时间为60秒
                        });
                    }
                    else
                    {
                        // 使用新的数据库连接字符串
                        dbContextOptions.DbContextOptions.UseNpgsql(dbContextOptions.ConnectionString, npgsqlOptions =>
                        {
                            npgsqlOptions.CommandTimeout(60); // 设置超时时间为60秒
                        });
                    }
                });
            });
            context.Services.AddTransient<IDbMigrationService, DbMigrationService>();
        }
    }
}
