using IEIS.IMBotService.Application.Contracts;
using IEIS.IMBotService.Application.Contracts.Input;
using IEIS.IMBotService.Application.Contracts.Model;
using IEIS.IMBotService.Application.Contracts.ServiceInterface;
using IEIS.IMBotService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Uow;

namespace IEIS.IMBotService.Application.Service
{
    public class ConnectionTracker : IConnectionTracker
    {
        private readonly ConcurrentDictionary<string, SignalRConnectionInfo> _connections = new();
        public void Add(SignalRConnectionInfo connection)
        {
            _connections[connection.ConnectionId] = connection;
        }

        public IReadOnlyList<SignalRConnectionInfo> GetAll()
        {
            return _connections.Values.OrderBy(x => x.ConnectedTime).ToList();
        }

        public void Remove(string connectionId)
        {
            _connections.TryRemove(connectionId, out _);
        }
    }
}
