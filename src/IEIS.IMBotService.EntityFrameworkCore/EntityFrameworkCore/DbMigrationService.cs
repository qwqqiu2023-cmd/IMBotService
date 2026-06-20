using IEIS.IMBotService.Domain.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace IEIS.IMBotService.EntityFrameworkCore
{
    public class DbMigrationService : IDbMigrationService
    {
        private readonly IServiceProvider _serviceProvider;
        public DbMigrationService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }
        public async Task MigrateAsync()
        {
            await _serviceProvider
            .GetRequiredService<IIMBotServiceDbContext>()
            .Database
            .MigrateAsync();
        }
    }
}
