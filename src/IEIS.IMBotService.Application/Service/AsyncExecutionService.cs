using IEIS.IMBotService.Application.Contracts.Input;
using IEIS.IMBotService.Application.Contracts.ServiceInterface;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using NewLife.Messaging;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Services;
using Volo.Abp.Uow;

namespace IEIS.IMBotService.Application.Service
{
    public class AsyncExecutionService : ApplicationService, IAsyncExecutionService
    {
        protected IServiceScopeFactory _serviceScopeFactory { get; }
        public AsyncExecutionService(IServiceScopeFactory serviceScopeFactory)
        {
            _serviceScopeFactory = serviceScopeFactory;
        }
        public async Task AddOfflineInboundMessageAsync(OfflineBotInboundMessageInput input)
        {
            using (var scope = _serviceScopeFactory.CreateScope())
            {
                var uowManager = scope.ServiceProvider.GetRequiredService<IUnitOfWorkManager>();
                var _offlineService = scope.ServiceProvider.GetRequiredService<IOfflineInboundService>();

                // 手动开启一个新的，独立的 UoW
                using (var uow = uowManager.Begin(requiresNew: true, isTransactional: false))
                {
                    await _offlineService.AddOfflineInboundMessageAsync(input);
                    await uow.CompleteAsync();
                }
            }
        }

        public async Task MessageToBotAsync(string connectionId, long botId)
        {
            try
            {
                using (var scope = _serviceScopeFactory.CreateScope())
                {
                    var uowManager = scope.ServiceProvider.GetRequiredService<IUnitOfWorkManager>();
                    var _pushOfflineToBotService = scope.ServiceProvider.GetRequiredService<IPushOfflineToBotService>();

                    // 手动开启一个新的，独立的 UoW
                    using (var uow = uowManager.Begin(requiresNew: true, isTransactional: false))
                    {
                        await _pushOfflineToBotService.MessageToBotAsync(connectionId, botId);
                        await uow.CompleteAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "MessageToBotAsync failed. ConnectionId={ConnectionId}, BotId={BotId}", connectionId, botId);
            }
        }
    }
}
