using IEIS.IMBotService.Application.Contracts;
using IEIS.IMBotService.Application.Contracts.Input;
using IEIS.IMBotService.Application.Contracts.Model;
using IEIS.IMBotService.Application.Contracts.ServiceInterface;
using IEIS.IMBotService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Uow;

namespace IEIS.IMBotService.Application.Service
{
    public class SignalrConnectionService : ApplicationService, ISignalrConnectionService
    {
        private readonly IRepository<SignalrConnection> _signalrConnectionRepository;
        private readonly IConnectionTracker _connectionTracker;
        private readonly IUnitOfWorkManager _unitOfWorkManager;
        public SignalrConnectionService(
            IRepository<SignalrConnection> signalrConnectionRepository,
            IConnectionTracker connectionTracker,
            IUnitOfWorkManager unitOfWorkManager) 
        {
            _signalrConnectionRepository = signalrConnectionRepository;
            _connectionTracker = connectionTracker;
            _unitOfWorkManager = unitOfWorkManager;
        }
        public virtual async Task ConnectedAsync(SignalRConnectionInfo input)
        {
            try
            {
                _connectionTracker.Add(input);
                using var timeoutCts = new CancellationTokenSource(TimeSpan.FromSeconds(5));

                using var uow = _unitOfWorkManager.Begin(
                    requiresNew: true,
                    isTransactional: false
                );
                await _signalrConnectionRepository.InsertAsync(new SignalrConnection()
                {
                    AppId = input.AppId,
                    BotId = input.BotId,
                    ClientIp = input.ClientIp,
                    ConnectedTime = input.ConnectedTime,
                    ConnectionId = input.ConnectionId,
                    HubName = input.HubName,
                    Name = input.Name,
                    CreatorId = CurrentUser.Id,
                    Creator = CurrentUser.Name
                }, autoSave: false, cancellationToken: timeoutCts.Token);
                await uow.CompleteAsync(timeoutCts.Token);
            }
            catch(Exception ex)
            {
                Logger.LogError(
                ex,
                "Save SignalR connection failed. ConnectionId={ConnectionId}, UserName={UserName}",
                input?.ConnectionId,
                CurrentUser?.UserName);
            }
        }
        public async Task DisconnectedAsync(SignalRDisconnectedInput input)
        {
            try
            {
                _connectionTracker.Remove(input.ConnectionId);
                using var timeoutCts = new CancellationTokenSource(TimeSpan.FromSeconds(5));

                using var uow = _unitOfWorkManager.Begin(
                    requiresNew: true,
                    isTransactional: false
                );
                var entity = await _signalrConnectionRepository.FirstOrDefaultAsync(x => x.ConnectionId == input.ConnectionId, cancellationToken: timeoutCts.Token);
                if (entity == null)
                {
                    await uow.CompleteAsync(timeoutCts.Token);
                    return;
                }
                entity.DisconnectReason = input.DisconnectReason;
                entity.IsDeleted = true;
                entity.DeletionTime = DateTime.Now;
                entity.DeleterId = CurrentUser.Id;
                await _signalrConnectionRepository.UpdateAsync(entity, autoSave: false, cancellationToken: timeoutCts.Token);
                await uow.CompleteAsync(timeoutCts.Token);
            }
            catch (Exception ex)
            {
                Logger.LogError(
                    ex,
                    "Update SignalR disconnected status failed. ConnectionId={ConnectionId}",
                    input?.ConnectionId
                );
            }
        }
    }
}
