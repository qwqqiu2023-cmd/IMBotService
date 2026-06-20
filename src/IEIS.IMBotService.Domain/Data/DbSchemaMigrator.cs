using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;

namespace IEIS.IMBotService.Domain.Data
{
    public class DbSchemaMigrator: ITransientDependency
    {
        public ILogger<DbSchemaMigrator> Logger { get; set; }

        private readonly IDataSeeder _dataSeeder;
        private readonly IEnumerable<IDbMigrationService> _dbSchemaMigrators;
        public DbSchemaMigrator(IDataSeeder dataSeeder, IEnumerable<IDbMigrationService> dbSchemaMigrators) 
        {
            _dataSeeder = dataSeeder;
            _dbSchemaMigrators = dbSchemaMigrators;
            Logger = NullLogger<DbSchemaMigrator>.Instance;
        }
        /// <summary>
        /// 执行迁移
        /// </summary>
        /// <returns></returns>
        public async Task MigrateAsync()
        {
            await MigrateDatabaseSchemaAsync();
        }
        private async Task MigrateDatabaseSchemaAsync()
        {
            foreach (var migrator in _dbSchemaMigrators)
            {
                await migrator.MigrateAsync();
            }
        }
    }
}
