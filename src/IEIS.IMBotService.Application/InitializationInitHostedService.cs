using IEIS.IMBotService.Domain.Data;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Text;

namespace IEIS.IMBotService.Application
{
    public class InitializationInitHostedService : IHostedService
    {
        private readonly IServiceProvider _serviceProvider;
        public InitializationInitHostedService(IServiceProvider serviceProvider) 
        {
            _serviceProvider = serviceProvider;
        }
        public async Task StartAsync(CancellationToken cancellationToken)
        {
            await _serviceProvider.GetRequiredService<DbSchemaMigrator>().MigrateAsync();
        }
        public async Task StopAsync(CancellationToken cancellationToken)
        {
            await Task.CompletedTask;
        }
    }
}
