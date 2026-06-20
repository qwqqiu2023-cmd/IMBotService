using IEIS.IMBotService.Application.Contracts.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace IEIS.IMBotService.Application.Contracts
{
    public interface IConnectionTracker
    {
        void Add(SignalRConnectionInfo connection);
        void Remove(string connectionId);
        IReadOnlyList<SignalRConnectionInfo> GetAll();
    }
}
